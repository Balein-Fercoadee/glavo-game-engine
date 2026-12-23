# Game Database Editor

Game Database Editor is a .NET MAUI application for creating and editing game
databases for the Glavo Game Engine's text-based games. It provides a graphical
alternative to editing `.gge` database files by hand.

## Current capabilities

- Start a new in-memory database with the engine's built-in words, or open an
  existing `.gge` file using the Windows file picker.
- Save the database and its changes to a `.gge` file using the Windows file
  picker. Saving is blocked when the whole-database check (`DatabaseValidator`)
  finds duplicate IDs, dangling references (exits, starting/treasure room,
  action conditions and commands), or missing required data.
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
  that refer to it. Each popup validates its draft (`DraftValidator`) before
  Save: required fields must be filled and references must point at objects that
  exist in the database.

## Resolved build warnings

Publishing the editor previously produced `XC0045` compiled-binding warnings for
the room ID picker bindings in `MainPage.xaml` (Starting/Treasure Room) and
`RoomEditorView.xaml` (the six exit dropdowns). They are now gone, along with a
latent runtime bug where the MainPage pickers stayed empty after loading a
database.

### What the fix is

`IdToObjectConverter` is an `IValueConverter` bound to the id property with the
target `Picker` passed as a literal `ConverterParameter="{x:Reference pckX}"`.
The converter reads `picker.ItemsSource` live at conversion time. This avoids
two traps:

1. **Nested `ConverterParameter={Binding ...}`** — what XamlC could not
   validate (the XC0045 warnings), and whose reflection-based `Binding`
   inspection broke under Release optimization.
2. **A second binding feeding the item list** (e.g., a MultiBinding input of
   `ItemsSource` via `x:Reference`) — the compiled binding captured the empty
   pre-load collection and never re-read it when `GameDatabase.Load` replaced
   the collections, leaving the MainPage pickers permanently empty while the
   CollectionViews (plain `{Binding Rooms}`) refreshed fine.

The old reflection helper (`BindingUtilities`) was removed. Release publishes
are warning-free; verify dropdown population and id write-back in a Release
smoke test after changes to these pickers.

## Upcoming work

Planned polish items, roughly in priority order:

1. **Object pickers for action conditions and commands** — replace the raw
   object ID entries with pickers populated from the database's items, messages,
   rooms, and words, keyed by the condition or command type.
2. **Save/load safety** — warn about unsaved changes before opening a new or
   different database, and consider a recent-files list so playtesting doesn't
   require re-picking the `.gge` file every time.
3. **Validation and general polish** — Edit checks are in: popup editors validate
   their draft before Save (required names/short names/text, unique word terms,
   exits and action references must point at existing objects), and saving a
   database runs a whole-database check (`DatabaseValidator`) that blocks the save
   when it finds duplicate IDs, dangling references, or missing required data.
   Remaining polish: quality-of-life touches such as keyboard shortcuts.
4. ~~**Make the data models notify on change**~~ — Done. `Word`, `Item`,
   `Message`, `Action`, and the nested `ActionCommand`/`ActionCondition` types
   now extend `BaseGameObject` with backing-field + notify properties, joining
   `Room` and `GameDatabase`. Editor bindings to these types now refresh via
   `PropertyChanged` when the bound object is assigned after the view is
   constructed; `WordEditorView` dropped its BindingContext-refresh workaround
   (the Type picker is still selected in code-behind because its items come
   from an enum list). JSON round-trips are covered by tests in
   `EditSessionTests`.

See the [repository README](../README.md) for requirements and Windows
publishing instructions.
