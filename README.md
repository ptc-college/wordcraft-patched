# WordCraft, patched

An unofficial build of [WordCraft](https://github.com/storytold/wordcraft) for Windows on ARM and x64, with these changes:

- **One title bar.** WordCraft's own bar is the title bar, with the window buttons at its right, in place of a second bar under the Windows one.
- **A ribbon that opens from its tabs.** While the ribbon is collapsed (Ctrl+F1), a click on a tab opens it over the page. A click anywhere else, Escape, typing, or the same tab again closes it. A double click on a tab keeps it open.
- **The ruler stays off.** Turned off in Options or on the View tab, it is still off the next time WordCraft opens.
- **Headings move in the Navigation pane.** Drag a heading to a new place and its text and sub-headings go with it.
- **Toolbar buttons have icons.** Commands that were blank on the Quick Access Toolbar show an icon.
- **Search options.** An arrow beside the Navigation pane's search box opens Search Options, Advanced Search, Replace and Go To.
- **It fills the screen.** Closed maximized, it opens maximized without a strip left over.
- **Menus on the Quick Access Toolbar.** Breaks, Table, Bullets, Multilevel List and other drop-downs open the same menu there as on the ribbon.
- **Up and down arrows** on the measurement boxes of the ribbon and the dialogs.
- **Find by Formatting.** Style, font, size, bold, italic, underline and alignment, from Advanced Find or the search arrow.
- **Split** shows the document in two views, each with its own scrolling.
- **Right-click on the ribbon** for Show Tabs, Always Show Ribbon and the two Customize dialogs.
- **The Share button** can be turned off in Options.
- **Custom tabs** can hold whole built-in groups and the ribbon's own drop-downs, and the patcher can hand WordCraft a ribbon layout.
- **The ribbon on hover.** An option in File › Options › General: while the ribbon is collapsed, resting the pointer on a tab shows it, after a delay you set.
- **A Reviewing Pane** that lists every tracked change and comment, additions too, with Accept and Reject.
- **Drag and drop.** Selected text can be dragged to a new place. With Ctrl held, it is copied.
- **Touch.** One finger scrolls the page, the panes and the File pages. A tap places the cursor, and a finger held still for a moment selects text.
- **Proper Title Case** under Change Case leaves short words such as "of" and "the" in lower case inside a title. **Always Capitalise the Last Word** in the same menu is off unless you turn it on.
- **PDF options.** Exporting a PDF asks first for the picture resolution and compression, bookmarks, page range, password, links, tags and fast web view, with ready-made settings, and remembers them (not the password).
- **Right-click a heading** in the Navigation pane to promote, demote, select or delete its whole section, save it as a document of its own, or export it as a PDF.
- **Side panels share a side as tabs**, such as Comments and the Reviewing Pane. An option puts them side by side.
- **Shortcut keys for symbols**, from the Symbol dialog.
- **Format Painter** on the Quick Access Toolbar stays on after a double-click.

WordCraft is made by the ArtCraft team, who neither make nor support this build. It is not signed.

## How it works

Every six hours, GitHub looks for a new WordCraft release. If there is one, it adds the changes in `patches`, tests them, builds the installer and publishes it under Releases. **WordCraft Patcher** installs the newest one.

If the changes no longer fit a new version, nothing is published, an issue here says so, and the last patched version stays the newest.

## Files

- `patches/title-bar.patch`: the title bar change, by awillfox ([WordCraft pull request 8199](https://github.com/storytold/wordcraft/pull/8199))
- `patches/ribbon.patch`: the ribbon change
- `patches/ruler.patch`: the ruler change
- `patches/toolbar-icons.patch`: the toolbar icons, starting from batistalucasv's [pull request 11949](https://github.com/storytold/wordcraft/pull/11949)
- `patches/move-headings.patch`: moving headings, by Thân Minh Nghĩa ([pull request 6404](https://github.com/storytold/wordcraft/pull/6404))
- `patches/search-options.patch`: the search arrow
- `patches/menus-split-and-tabs.patch`: the changes from "It fills the screen" to "Custom tabs"
- `patches/touch-review-and-more.patch`: the changes from "The ribbon on hover" on, and the arrows in dialogs
- `patches/pdf-sections-and-side-tabs.patch`: PDF options, the heading menu, side panels as tabs, and the last word in Proper Title Case
- `apply.sh`: adds them to the WordCraft source
- `dialog-arrows.sh`: puts the arrows on the dialogs that come with WordCraft's text library, before the build
- `.github/workflows/build.yml`: the automatic build
- `patcher/`: the source of WordCraft Patcher

The patches are under WordCraft's own licence (MIT or Apache 2.0).

## Warning
Use the app or the source code as is. Not all functions work, and there is no warrant that it's not going to destroy your files. This is not going to replace a well-developed word processer.
