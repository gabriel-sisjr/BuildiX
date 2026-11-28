#!/usr/bin/env bash
# Checks that a release tag may publish the package built from it (branch and release
# model: DECISIONS.md, D6).
#
# Usage: check-release-tag.sh <tag> <package-version>
#
# - The tag must be "v" followed by the package version that MinVer computed, so a
#   tag that is not a valid version, or that is not on the built commit, fails.
# - A pre-release (a version with "-", such as 0.1.0-alpha) must be tagged on a commit
#   of origin/develop; a stable version (1.0.0) on a commit of origin/main.
#
# Needs the full history and the remote branches: actions/checkout with
# fetch-depth: 0. Used by .github/workflows/release.yml.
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

if ! git merge-base --is-ancestor "$commit" "refs/remotes/origin/$branch"; then
  echo "::error::$version is a $kind, so its tag must be on a commit of $branch, and $commit is not on origin/$branch (DECISIONS.md, D6)."
  exit 1
fi

echo "Tag $tag: $kind $version on commit $commit, which is on origin/$branch."
