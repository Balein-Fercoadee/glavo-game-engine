# Game Database Editor

Game Database Editor is a .NET MAUI application for creating and editing game
databases for the Glavo Game Engine's text-based games. It provides a graphical
alternative to editing `.gge` database files by hand.

## Current capabilities

- Start a new in-memory database with the engine's built-in words, or open an
  existing `.gge` file using the Windows file picker.
- Save the database and its changes to a `.gge` file using the Windows file
  picker.
- View and edit the database name, description, starting room, and treasure room.
- View rooms, words, items, messages, and actions.
- Edit an existing room by double-clicking it or selecting it and choosing
  **Edit Room**. Change its name, description, and exits; **Save** applies the
  changes to the in-memory room, while **Cancel** discards them.
- Add a new room with **Add Room**. It is assigned the lowest unused room ID.
- Remove a selected room from the in-memory database. Exits, the starting and
  treasure rooms, and `MoveToRoom` action commands that refer to it are cleared.
- Add, edit, and remove words, items, messages, and actions following the same
  popup editor pattern as rooms. Removing a word clears action triggers that
  refer to it; removing an item clears room contents and action conditions and
  commands that refer to it; removing a message clears `DisplayMessage` commands
  that refer to it.

## Known build warnings

Publishing the editor produces `XC0045` compiled-binding warnings related to the
room ID picker bindings in `MainPage.xaml` (Starting/Treasure Room) and
`RoomEditorView.xaml` (the six exit dropdowns). These warnings are **harmless** —
the bindings work correctly at runtime in both Debug and Release builds.

### What was tried

Adding `x:DataType=Picker` annotations to suppress these warnings caused the room
ID dropdowns to stop populating in Release builds (while continuing to work in
Debug builds). The annotations broke the converter parameter resolution under
Release optimization. In `MainPage.xaml` they were added in commit `2d716cd`; in
`RoomEditorView.xaml` they had been present since commit `61fbad2`.

The annotations have been removed from both files to restore correct runtime
behavior. The warnings remain as an accepted trade-off: they are false positives
from the compiled binding checker, which cannot verify bindings that use
`x:Reference` to access Picker properties through a converter parameter.

## Upcoming work

Planned polish items, roughly in priority order:

1. **Object pickers for action conditions and commands** — replace the raw
   object ID entries with pickers populated from the database's items, messages,
   rooms, and words, keyed by the condition or command type.
2. **Save/load safety** — warn about unsaved changes before opening a new or
   different database, and consider a recent-files list so playtesting doesn't
   require re-picking the `.gge` file every time.
3. **Validation and general polish** — guard against duplicate IDs, validate
   required fields (room names, exit targets, action trigger words), and add
   quality-of-life touches such as keyboard shortcuts.
4. **Make the data models notify on change** — `Word`, `Item`, `Message`, and
   `Action` implement only `IIdentifiable`; unlike `Room` and `GameDatabase` they
   do not extend `BaseGameObject` and their properties are plain auto-properties
   with no `INotifyPropertyChanged`. As a result, editor bindings to these types
   do not refresh when the bound object is assigned after the view is constructed.
   The Word editor currently works around this for the Id and Name fields in
   code-behind (`WordEditorView` forces a BindingContext refresh in its
   `EditedWord` setter) and selects the Type picker explicitly; the Aliases field
   is handled cleanly by a two-way `AliasesConverter` bound directly to
   `Word.Aliases`. The proper fix is to make these four types extend
   `BaseGameObject` and convert their properties to backing-field + notify
   patterns, then remove the remaining per-view workarounds. Verify `.gge`
   serialization round-trips afterward (events are ignored by `System.Text.Json`,
   so this is expected to be safe, but confirm with a save/load test).

See the [repository README](../README.md) for requirements and Windows
publishing instructions.
