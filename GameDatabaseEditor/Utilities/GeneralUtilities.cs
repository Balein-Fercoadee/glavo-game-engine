using GameEngine.GameData;
using System.Collections.ObjectModel;
using System.Text.Json;
using GgeAction = GameEngine.GameData.Action;

namespace GameDatabaseEditor.Utilities
{
    public static class GeneralUtilities
    {
        private static string sacredWordJson = "[\r\n{\r\n\"Aliases\": [\r\n\"enter\"\r\n],\r\n\"Id\": 0,\r\n\"Name\": \"go\",\r\n\"WordType\": 2\r\n},\r\n{\r\n\"Aliases\": [\r\n\"l\",\r\n\"examine\",\r\n\"read\"\r\n],\r\n\"Id\": 1,\r\n\"Name\": \"look\",\r\n    \"WordType\": 2\r\n  },\r\n  {\r\n    \"Aliases\": [\r\n      \"n\"\r\n    ],\r\n    \"Id\": 2,\r\n    \"Name\": \"north\",\r\n    \"WordType\": 1\r\n  },\r\n  {\r\n    \"Aliases\": [\r\n      \"s\"\r\n    ],\r\n    \"Id\": 3,\r\n    \"Name\": \"south\",\r\n    \"WordType\": 1\r\n  },\r\n  {\r\n    \"Aliases\": [\r\n      \"e\"\r\n    ],\r\n    \"Id\": 4,\r\n    \"Name\": \"east\",\r\n    \"WordType\": 1\r\n  },\r\n  {\r\n    \"Aliases\": [\r\n      \"w\"\r\n    ],\r\n    \"Id\": 5,\r\n    \"Name\": \"west\",\r\n    \"WordType\": 1\r\n  },\r\n  {\r\n    \"Aliases\": [\r\n      \"u\"\r\n    ],\r\n    \"Id\": 6,\r\n    \"Name\": \"up\",\r\n    \"WordType\": 1\r\n  },\r\n  {\r\n    \"Aliases\": [\r\n      \"d\"\r\n    ],\r\n    \"Id\": 7,\r\n    \"Name\": \"down\",\r\n    \"WordType\": 1\r\n  },\r\n  {\r\n    \"Aliases\": [\r\n      \"i\",\r\n      \"inv\"\r\n    ],\r\n    \"Id\": 8,\r\n    \"Name\": \"inventory\",\r\n    \"WordType\": 1\r\n  },\r\n  {\r\n    \"Aliases\": [\r\n      \"h\"\r\n    ],\r\n    \"Id\": 9,\r\n    \"Name\": \"help\",\r\n    \"WordType\": 2\r\n  },\r\n  {\r\n    \"Aliases\": [\r\n      \"q\"\r\n    ],\r\n    \"Id\": 10,\r\n    \"Name\": \"quit\",\r\n    \"WordType\": 2\r\n  },\r\n  {\r\n    \"Aliases\": [\r\n      \"get\"\r\n    ],\r\n    \"Id\": 11,\r\n    \"Name\": \"take\",\r\n    \"WordType\": 2\r\n  },\r\n  {\r\n    \"Aliases\": [\r\n      \"leave\"\r\n    ],\r\n    \"Id\": 12,\r\n    \"Name\": \"drop\",\r\n    \"WordType\": 2\r\n  },\r\n  {\r\n    \"Aliases\": [\r\n      \"everything\"\r\n    ],\r\n    \"Id\": 13,\r\n    \"Name\": \"all\",\r\n    \"WordType\": 1\r\n  },\r\n  {\r\n    \"Aliases\": [],\r\n    \"Id\": 14,\r\n    \"Name\": \"score\",\r\n    \"WordType\": 2\r\n  },\r\n  {\r\n    \"Aliases\": [],\r\n    \"Id\": 15,\r\n    \"Name\": \"any\",\r\n    \"WordType\": 1\r\n  }\r\n]";

        /// <summary>
        /// Gets a list of the base 16 'sacred' words. These words are the only words that the GGE understands innately.
        /// </summary>
        /// <returns>A collection of the sacred Words.</returns>
        public static ObservableCollection<Word> GetSacredWords()
        {
            return JsonSerializer.Deserialize<ObservableCollection<Word>>(sacredWordJson)
                ?? throw new InvalidOperationException("The built-in word list could not be loaded.");
        }

        /// <summary>
        /// Given a list of <c>IIdentifiable</c> objects, this method returns the lowest integer available for an id.
        /// </summary>
        /// <param name="identifiableList">The list of identifiable objects whose ids are already in use.</param>
        /// <returns>The lowest integer not present in the list.</returns>
        public static int GetIdNumber(List<IIdentifiable> identifiableList)
        {
            List<int> ids = identifiableList.Select(item => item.Id).ToList();
            int id = ids.Count;

            for (int index = 0; index < ids.Count; index++)
            {
                if (ids[index] > index)
                {
                    return index;
                }
            }

            return id;
        }

        /// <summary>
        /// Removes a <c>Room</c> from the database and clears every reference to it:
        /// exits of other rooms, the starting and treasure rooms, and any
        /// <c>MoveToRoom</c> commands in actions.
        /// </summary>
        public static void RemoveRoom(GameDatabase database, Room room)
        {
            const int unsetRoomId = -1;
            int roomId = room.Id;

            database.Rooms.Remove(room);

            foreach (Room other in database.Rooms)
            {
                if (other.ExitIdNorth == roomId) other.ExitIdNorth = unsetRoomId;
                if (other.ExitIdSouth == roomId) other.ExitIdSouth = unsetRoomId;
                if (other.ExitIdEast == roomId) other.ExitIdEast = unsetRoomId;
                if (other.ExitIdWest == roomId) other.ExitIdWest = unsetRoomId;
                if (other.ExitIdUp == roomId) other.ExitIdUp = unsetRoomId;
                if (other.ExitIdDown == roomId) other.ExitIdDown = unsetRoomId;
            }

            if (database.StartingRoomId == roomId) database.StartingRoomId = unsetRoomId;
            if (database.TreasureRoomId == roomId) database.TreasureRoomId = unsetRoomId;

            foreach (GgeAction action in database.Actions)
            {
                var staleCommands = action.Commands
                    .Where(c => c.Command == ActionCommands.MoveToRoom && c.ObjectId == roomId)
                    .ToList();
                foreach (ActionCommand command in staleCommands)
                {
                    action.Commands.Remove(command);
                }
            }
        }

        /// <summary>
        /// Removes a <c>Word</c> from the database and clears every reference to it:
        /// action trigger words and any commands that refer to it by id.
        /// </summary>
        public static void RemoveWord(GameDatabase database, Word word)
        {
            int wordId = word.Id;

            database.Words.Remove(word);

            foreach (GgeAction action in database.Actions)
            {
                if (action.TriggerVerbId == wordId) action.TriggerVerbId = -1;
                if (action.TriggerNounId == wordId) action.TriggerNounId = -1;
            }
        }

        /// <summary>
        /// Removes an <c>Item</c> from the database and clears every reference to it:
        /// room contents, the player's starting inventory is not touched here, and any
        /// action conditions or commands that refer to it by id.
        /// </summary>
        public static void RemoveItem(GameDatabase database, Item item)
        {
            int itemId = item.Id;

            database.Items.Remove(item);

            foreach (Room room in database.Rooms)
            {
                room.ContainedItemIds.Remove(itemId);
            }

            foreach (GgeAction action in database.Actions)
            {
                var staleConditions = action.Conditions
                    .Where(c => c.Condition != ActionConditions.Parameter && c.ObjectId == itemId)
                    .ToList();
                foreach (ActionCondition condition in staleConditions)
                {
                    action.Conditions.Remove(condition);
                }

                var staleCommands = action.Commands
                    .Where(c => c.ObjectId == itemId || c.Parameter2 == itemId)
                    .ToList();
                foreach (ActionCommand command in staleCommands)
                {
                    action.Commands.Remove(command);
                }
            }
        }

        /// <summary>
        /// Removes a <c>Message</c> from the database and clears every reference to it:
        /// any DisplayMessage commands that refer to it by id.
        /// </summary>
        public static void RemoveMessage(GameDatabase database, Message message)
        {
            int messageId = message.Id;

            database.Messages.Remove(message);

            foreach (GgeAction action in database.Actions)
            {
                var staleCommands = action.Commands
                    .Where(c => c.Command == ActionCommands.DisplayMessage && c.ObjectId == messageId)
                    .ToList();
                foreach (ActionCommand command in staleCommands)
                {
                    action.Commands.Remove(command);
                }
            }
        }

        public static bool IsDatabaseEmpty(GameDatabase database)
        {
            bool isFilled = false;
            int countOfObjects = 0;

            if (database != null)
            {
                countOfObjects = database.Actions.Count + database.Items.Count + database.Messages.Count + database.Rooms.Count + database.Words.Count;
            }

            isFilled |= countOfObjects > 16;
            isFilled |= database?.Description.Length > 0;
            isFilled |= database?.Name.Length > 0;
            isFilled |= database?.Description.Length > 0;
            isFilled |= database?.StartingRoomId > -1;
            isFilled |= database?.TreasureRoomId > -1;

            return !isFilled;
        }

        /// <summary>
        /// Creates a new <c>GameDatabase</c> that contains only the 'sacred' <c>Words</c>.
        /// </summary>
        /// <returns>A fresh game database containing the sacred Words.</returns>
        public static GameDatabase GetFreshDatabase()
        {
            var db = new GameDatabase();
            db.Words = GetSacredWords();

            return db;
        }
    }
}
