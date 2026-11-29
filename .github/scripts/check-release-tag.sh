#!/usr/bin/env bash
# Checks that a release tag may publish the package built from it (branch and release
# model: DECISIONS.md, D6).
#
# Usage: check-release-tag.sh <tag> <package-version>
#
# - The tag must be "v" followed by the package version that MinVer computed, so a
#   tag that is not a valid version fails.
# - The tag must point at the commit that was built (HEAD), so the package published
#   is the one built from the tagged commit.
# - A pre-release (a version with "-", such as 0.1.0-alpha) must be tagged on a commit
#   of the first-parent history of origin/develop; a stable version (1.0.0) on one of
#   origin/main. The first-parent history holds the commits the branch itself moved to
#   (its merge commits, and the develop commits main was fast-forwarded to), each of
#   which passed the required checks. A commit of a merged feature branch is an
#   ancestor of the branch too, but never passed them on its own, so it is refused.
#
# Needs the full history and the remote branches: actions/checkout with
# fetch-depth: 0. Run from the checked-out repository. Used by
# .github/workflows/release.yml.
set -euo pipefail

if [[ $# -ne 2 ]]; then
  echo "usage: $0 <tag> <package-version>" >&2
  exit 2
fi

tag=$1
version=$2

if [[ "$tag" != "v$version" ]]; then
  echo "::error::Tag '$tag' does not match the package version '$version' (expected tag 'v$version')."
  exit 1
fi

if ! commit=$(git rev-parse --verify --quiet "refs/tags/$tag^{commit}"); then
  echo "::error::Tag '$tag' does not exist in this clone."
  exit 1
fi

head=$(git rev-parse --verify HEAD)
if [[ "$commit" != "$head" ]]; then
  echo "::error::Tag '$tag' points at $commit, but the commit that was built is $head."
  exit 1
fi

if [[ "$version" == *-* ]]; then
  kind="pre-release"
  branch="develop"
else
  kind="stable version"
  branch="main"
fi

if ! git rev-parse --verify --quiet "refs/remotes/origin/$branch" >/dev/null; then
  echo "::error::origin/$branch is not in this clone; check out with fetch-depth: 0."
  exit 1
fi

# The list is read in full before grep runs: with pipefail, "git rev-list | grep -q"
# can fail on a match, because grep exits early and rev-list then dies of SIGPIPE.
first_parent=$(git rev-list --first-parent "refs/remotes/origin/$branch")
if ! grep -qxF -- "$commit" <<<"$first_parent"; then
  echo "::error::$version is a $kind, so its tag must be on a commit of the first-parent history of $branch, and $commit is not on it (DECISIONS.md, D6). Tag the merge commit, not a commit of the merged branch."
  exit 1
fi

echo "Tag $tag: $kind $version on commit $commit, which is HEAD and on the first-parent history of origin/$branch."
