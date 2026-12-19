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

## Current limitations

Managing words, items, messages, and actions is not yet implemented: the
editor's Add/Edit/Remove buttons for these object types have no handlers, and
**Add Word** does nothing. Only rooms can be created, edited, and removed.

## Upcoming work

Planned polish items, roughly in priority order:

1. **CRUD for the remaining object types** — Items, Words, Messages, and
   Actions. The room editor (popup + draft edit session that commits on Save)
   already establishes the pattern; each new type mostly replicates it. Items
   are the simplest warm-up; Actions are the most complex (verb/noun triggers,
   conditions, and commands with object references) but deliver the most
   value.
2. **Save/load safety** — warn about unsaved changes before opening a new or
   different database, and consider a recent-files list so playtesting doesn't
   require re-picking the `.gge` file every time.
3. **Validation and general polish** — guard against duplicate IDs, validate
   required fields (room names, exit targets, action trigger words), and add
   quality-of-life touches such as keyboard shortcuts.

See the [repository README](../README.md) for requirements and Windows
publishing instructions.
