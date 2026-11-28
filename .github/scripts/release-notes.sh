#!/usr/bin/env bash
# Prints the body of one section of CHANGELOG.md (Keep a Changelog format).
#
# Usage: release-notes.sh <changelog> <section>
#
# <section> is a version ("0.1.0-alpha") or "Unreleased". It is matched literally,
# not as a pattern, against the start of a heading "## [<section>]"; anything may
# follow the bracket (" - 2027-01-31"). The body ends at the next "## " heading or at
# the link reference definitions ("[x]: url") at the bottom of the file. Leading and
# trailing blank lines are dropped.
#
# Exit status: 0 when the section exists (its body may be empty), 1 when it does
# not, 2 on a usage error. Used by .github/workflows/release.yml.
set -euo pipefail

if [[ $# -ne 2 ]]; then
  echo "usage: $0 <changelog> <section>" >&2
  exit 2
fi

changelog=$1
section=$2

if [[ ! -f "$changelog" ]]; then
  echo "error: $changelog does not exist" >&2
  exit 2
fi

awk -v heading="## [$section]" '
  found && (/^## / || /^\[[^]]+\]: /) { exit }
  found { lines[++n] = $0; next }
  index($0, heading) == 1 { found = 1 }
  END {
    if (!found) exit 1
    first = 1
    while (first <= n && lines[first] ~ /^[[:space:]]*$/) first++
    last = n
    while (last >= first && lines[last] ~ /^[[:space:]]*$/) last--
    for (i = first; i <= last; i++) print lines[i]
  }
' "$changelog"
