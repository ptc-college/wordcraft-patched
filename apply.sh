#!/usr/bin/env bash
# Puts the changes into the WordCraft source in the folder given. Fails if one no longer fits.
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
base=v0.22.0   # the release the changes were written against; Git merges from it
order=(title-bar ribbon ruler toolbar-icons move-headings search-options menus-split-and-tabs touch-review-and-more pdf-sections-and-side-tabs)
cd "$1"

# Whether this WordCraft already has the change itself.
has() {
  case "$1" in
    title-bar) grep -q 'policy::.*decide_for' apps/wordcraft/src/main.rs ;;
    ruler) grep -q 'pub ruler: bool' crates/ui-egui/src/prefs.rs ;;
    move-headings) grep -q '"outline.moveSubtree"' crates/engine/src/cmd/outline.rs ;;
    *) return 1 ;;
  esac
}

# The changes on the release they were written for: some build on others, and with every step on record Git can merge
# each into a newer release.
git fetch --quiet --depth 1 origin "refs/tags/$base:refs/tags/$base" || true
work=$(mktemp -d)
git worktree add --quiet --detach "$work/base" "$base"
for change in "${order[@]}"; do git -C "$work/base" apply --index "$here/patches/$change.patch"; done
git worktree remove --force "$work/base"

for change in "${order[@]}"; do
  if has "$change"; then
    echo "$change: WordCraft has this itself now, skipped"
  elif git apply --3way "$here/patches/$change.patch"; then
    echo "$change: applied"
  else
    echo "::error::the change '$change' no longer fits this version of WordCraft"
    exit 1
  fi
done
