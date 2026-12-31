#!/usr/bin/env bash
# Puts up and down arrows on the measurement boxes of the Paragraph, Columns and Tabs dialogs. Those dialogs come with
# craft-libs, a library WordCraft downloads, so this changes the downloaded copy, before the build. Run it in the
# WordCraft source folder. If the library has changed, the boxes stay as WordCraft makes them and the build goes on.
set -euo pipefail
cargo fetch --locked
rev=$(sed -nE 's#^source = "git\+https://github.com/storytold/craft-libs\?rev=[0-9a-f]+\#([0-9a-f]{7})[0-9a-f]*"#\1#p' Cargo.lock | sort -u | head -1)
arrows='.step_arrows(craft_ui::text::StepArrows::Trailing)'
home=${CARGO_HOME:-$HOME/.cargo}
if command -v cygpath >/dev/null; then home=$(cygpath -u "$home"); fi
for ui in "$home"/git/checkouts/craft-libs-*/"$rev"/crates/text/src/ui; do
  [ -d "$ui" ] || { echo "::warning::craft-libs was not found; the dialogs keep their boxes without arrows"; exit 0; }
  grep -q "$arrows" "$ui/length.rs" && continue
  sed -i "s/^    NumberField::length(label, Bind::given(points), unit.lengths()).range(range)/&$arrows/" "$ui/length.rs"
  sed -i "s/NumberField::new(caption.clone(), Bind::given(shown)).codec(codec)/&$arrows/" "$ui/character/paragraph_dialog.rs"
  sed -i "s/^ *\.codec(codec\.clone())/&$arrows/; s/NumberField::length(words.spacing.clone(), bind, lengths)/&$arrows/" "$ui/columns.rs"
  for file in length.rs character/paragraph_dialog.rs columns.rs; do
    grep -q "$arrows" "$ui/$file" && echo "$file: arrows added" || echo "::warning::$file has changed; its boxes stay without arrows"
  done
done
