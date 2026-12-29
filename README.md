# WordCraft, patched

An unofficial build of [WordCraft](https://github.com/storytold/wordcraft) for Windows on ARM, with two changes:

- **One title bar.** WordCraft's own bar is the title bar, with the window buttons at its right, in place of a second bar under the Windows one.
- **A ribbon that opens from its tabs.** While the ribbon is collapsed (Ctrl+F1), a click on a tab opens it over the page. A click anywhere else, Escape, typing, or the same tab again closes it. A double click on a tab keeps it open.

WordCraft is made by the ArtCraft team, who neither make nor support this build. It is not signed.

## How it works

Every six hours, GitHub looks for a new WordCraft release. If there is one, it adds the changes in `patches`, tests them, builds the installer and publishes it under Releases. **WordCraft Patcher** installs the newest one.

If the changes no longer fit a new version, nothing is published, an issue here says so, and the last patched version stays the newest.

## Files

- `patches/title-bar.patch`: the title bar change, by awillfox ([WordCraft pull request 8199](https://github.com/storytold/wordcraft/pull/8199))
- `patches/ribbon.patch`: the ribbon change, with its tests
- `apply.sh`: adds both to the WordCraft source
- `.github/workflows/build.yml`: the automatic build
- `patcher/`: the source of WordCraft Patcher

The patches are under WordCraft's own licence (MIT or Apache 2.0).
