#!/usr/bin/env bash
# Puts the changes into the WordCraft source in the folder given. Fails if one no longer fits.
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
base=v0.22.0   # the release the changes were written against; Git merges from it
cd "$1"
git fetch --quiet --depth 1 origin "refs/tags/$base:refs/tags/$base" || true
if grep -q 'policy::.*decide_for' apps/wordcraft/src/main.rs; then
  echo "WordCraft now has the single title bar itself: skipped"
else
  git apply --3way "$here/patches/title-bar.patch"
fi
git apply --3way "$here/patches/ribbon.patch"
echo "Changes applied"
