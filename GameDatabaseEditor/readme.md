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

## Current limitations

Words, items, messages, and actions can be added, edited, and removed, but the
editors are still basic: action conditions and commands take raw object IDs
rather than pickers for items, messages, and flags, and there is no validation
yet (duplicate IDs, required fields, or dangling references).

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

See the [repository README](../README.md) for requirements and Windows
publishing instructions.
