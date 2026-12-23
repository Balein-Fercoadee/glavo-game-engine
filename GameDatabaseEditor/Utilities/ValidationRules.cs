using GameEngine;
using GameEngine.GameData;
using GgeAction = GameEngine.GameData.Action;

namespace GameDatabaseEditor.Utilities;

/// <summary>
/// The single source of truth for database edit-check rules. Both the
/// whole-database check (<see cref="DatabaseValidator"/>) and the per-popup
/// draft check (<see cref="DraftValidator"/>) evaluate drafts through these
/// rules, so a draft that passes a popup can never fail the save-time check.
/// <para>
/// Every problem message is prefixed with the type of the object it came from
/// (for example "Action-26:") so the user can tell at a glance which object
/// each problem belongs to.
/// </para>
/// </summary>
internal static class ValidationRules
{
    /// <summary>
    /// Validates one room against the set of rooms and items it may reference.
    /// </summary>
    /// <param name="problems">Accumulator for human-readable problem descriptions.</param>
    /// <param name="draft">The room being validated.</param>
    /// <param name="roomIds">Ids of all existing rooms.</param>
    /// <param name="itemIds">Ids of all existing items.</param>
    /// <param name="selfId">
    /// Id used to detect self-referencing exits. Pass the draft's own id when the
    /// draft is already part of <paramref name="roomIds"/> (save-time check), or
    /// -1 for a new draft that is not yet in the database.
    /// </param>
    public static void ValidateRoom(
        List<string> problems, Room draft, HashSet<int> roomIds, HashSet<int> itemIds, int selfId)
    {
        string scope = Scope("Room", draft.Id);

        if (string.IsNullOrWhiteSpace(draft.Name))
        {
            problems.Add($"{scope}has no name.");
        }

        CheckExit(problems, scope, "north", draft.ExitIdNorth, selfId, roomIds);
        CheckExit(problems, scope, "south", draft.ExitIdSouth, selfId, roomIds);
        CheckExit(problems, scope, "east", draft.ExitIdEast, selfId, roomIds);
        CheckExit(problems, scope, "west", draft.ExitIdWest, selfId, roomIds);
        CheckExit(problems, scope, "up", draft.ExitIdUp, selfId, roomIds);
        CheckExit(problems, scope, "down", draft.ExitIdDown, selfId, roomIds);

        foreach (int itemId in draft.ContainedItemIds)
        {
            if (!itemIds.Contains(itemId))
            {
                problems.Add($"{scope}contains item id {itemId}, which does not exist.");
            }
        }
    }

    /// <summary>
    /// Validates one word against every other word's names and aliases. Names and
    /// aliases share one lookup space because the parser matches player input
    /// against both, so a collision makes input ambiguous.
    /// </summary>
    /// <param name="problems">Accumulator for human-readable problem descriptions.</param>
    /// <param name="others">All words except the draft being validated.</param>
    /// <param name="draft">The word being validated.</param>
    public static void ValidateWord(List<string> problems, IEnumerable<Word> others, Word draft)
    {
        string scope = Scope("Word", draft.Id);

        if (string.IsNullOrWhiteSpace(draft.Name))
        {
            problems.Add($"{scope}has no name.");
            return;
        }

        var seen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var word in others)
        {
            RegisterTerm(problems, scope, $"Word-{word.Id}", word.Name, seen);
            foreach (var alias in word.Aliases)
            {
                if (!string.IsNullOrWhiteSpace(alias))
                {
                    RegisterTerm(problems, scope, $"Word-{word.Id}", alias.Trim(), seen);
                }
            }
        }

        RegisterTerm(problems, scope, scope, draft.Name.Trim(), seen);
        foreach (var alias in draft.Aliases)
        {
            if (string.IsNullOrWhiteSpace(alias))
            {
                problems.Add($"{scope}has an empty alias; remove it or fill it in.");
                continue;
            }

            RegisterTerm(problems, scope, scope, alias.Trim(), seen);
        }
    }

    /// <summary>
    /// Validates one item against the rooms it may reference.
    /// </summary>
    public static void ValidateItem(List<string> problems, Item draft, HashSet<int> roomIds)
    {
        string scope = Scope("Item", draft.Id);

        if (string.IsNullOrWhiteSpace(draft.Name))
        {
            problems.Add($"{scope}has no name.");
        }

        if (string.IsNullOrWhiteSpace(draft.ShortName))
        {
            problems.Add($"{scope}has no short name; the parser cannot match it without one.");
        }

        if (draft.OriginalRoomId != Constants.ROOM_ID_UNSET && !roomIds.Contains(draft.OriginalRoomId))
        {
            problems.Add($"{scope}original room id {draft.OriginalRoomId} does not exist.");
        }
    }

    /// <summary>
    /// Validates one message.
    /// </summary>
    public static void ValidateMessage(List<string> problems, Message draft)
    {
        string scope = Scope("Message", draft.Id);

        if (string.IsNullOrWhiteSpace(draft.Text))
        {
            problems.Add($"{scope}has no text.");
        }
    }

    /// <summary>
    /// Validates one action against the words, rooms, items, and messages it may reference.
    /// </summary>
    public static void ValidateAction(
        List<string> problems, GgeAction draft,
        Dictionary<int, Word> wordIds, HashSet<int> roomIds, HashSet<int> itemIds, HashSet<int> messageIds)
    {
        string scope = Scope("Action", draft.Id);

        ValidateTrigger(problems, scope, draft.TriggerVerbId, WordTypes.Verb, "verb", wordIds);

        // The trigger noun is optional and may be 0 (the sacred 'go' word) for
        // continuation actions; only a real noun reference is type-checked.
        if (draft.TriggerNounId != Constants.WORD_ID_UNSET && draft.TriggerNounId != 0)
        {
            ValidateTrigger(problems, scope, draft.TriggerNounId, WordTypes.Noun, "noun", wordIds);
        }

        if (draft.Commands.Count == 0)
        {
            problems.Add($"{scope}has no commands; it will do nothing when triggered.");
        }

        foreach (var condition in draft.Conditions)
        {
            // ObjectId meaning depends on the condition type. Flag and counter
            // conditions take plain numbers, so only item/room conditions are checked.
            bool usesItem = condition.Condition is ActionConditions.PlayerHasItem
                or ActionConditions.PlayerInRoomWithItem
                or ActionConditions.PlayerHasItemOrItemInRoom
                or ActionConditions.PlayerNotInRoomWithItem
                or ActionConditions.PlayerDoesNotHaveItem
                or ActionConditions.ItemIsUnavailable
                or ActionConditions.ItemIsNotInStoreRoom
                or ActionConditions.ItemIsInStoreRoom
                or ActionConditions.ItemIsInOriginalRoom
                or ActionConditions.ItemIsNotInOriginalRoom;

            bool usesRoom = condition.Condition is ActionConditions.PlayerInRoom
                or ActionConditions.PlayerNotInRoom;

            if (usesItem && condition.ObjectId != Constants.WORD_ID_UNSET && !itemIds.Contains(condition.ObjectId))
            {
                problems.Add($"{scope}condition {condition.Condition} refers to nonexistent item id {condition.ObjectId}.");
            }

            if (usesRoom && condition.ObjectId != Constants.WORD_ID_UNSET && !roomIds.Contains(condition.ObjectId))
            {
                problems.Add($"{scope}condition {condition.Condition} refers to nonexistent room id {condition.ObjectId}.");
            }
        }

        foreach (var command in draft.Commands)
        {
            switch (command.Command)
            {
                case ActionCommands.DisplayMessage:
                    RequireExisting(problems, scope, "message", command.ObjectId, messageIds);
                    break;
                case ActionCommands.MoveToRoom:
                case ActionCommands.GoToRoom:
                    RequireExisting(problems, scope, "room", command.ObjectId, roomIds);
                    break;
                case ActionCommands.PutItemInRoom:
                case ActionCommands.RemoveItemFromRoom:
                case ActionCommands.GetItem:
                case ActionCommands.AlwaysGetItem:
                case ActionCommands.DropItem:
                case ActionCommands.MoveItemToStoreRoom:
                case ActionCommands.MoveItemToStoreRoomAndSuppressDescription:
                case ActionCommands.MoveItemToRoom:
                case ActionCommands.ExchangeItemRooms:
                case ActionCommands.PutItemWhereOtherItemIs:
                    RequireExisting(problems, scope, "item", command.ObjectId, itemIds);
                    break;
            }

            // Parameter2 holds a destination room for MoveItemToRoom, an item for
            // PutItemWhereOtherItemIs, and a second item for ExchangeItemRooms;
            // -1 means unset.
            switch (command.Command)
            {
                case ActionCommands.MoveItemToRoom:
                    if (command.Parameter2 != Constants.ROOM_ID_UNSET && !roomIds.Contains(command.Parameter2))
                    {
                        problems.Add($"{scope}command {command.Command} parameter 2 refers to nonexistent room id {command.Parameter2}.");
                    }
                    break;
                case ActionCommands.ExchangeItemRooms:
                    if (command.Parameter2 != Constants.WORD_ID_UNSET && !itemIds.Contains(command.Parameter2))
                    {
                        problems.Add($"{scope}command {command.Command} parameter 2 refers to nonexistent item id {command.Parameter2}.");
                    }
                    break;
                case ActionCommands.PutItemWhereOtherItemIs:
                    if (command.Parameter2 != Constants.WORD_ID_UNSET && !itemIds.Contains(command.Parameter2))
                    {
                        problems.Add($"{scope}command {command.Command} parameter 2 refers to nonexistent item id {command.Parameter2}.");
                    }
                    break;
            }
        }
    }

    /// <summary>
    /// Builds the message prefix for an object, e.g. "Action-26: ".
    /// </summary>
    private static string Scope(string typeName, int id) => $"{typeName}-{id}: ";

    private static void CheckExit(List<string> problems, string scope, string direction, int exitId, int selfId, HashSet<int> roomIds)
    {
        if (exitId == Constants.ROOM_ID_UNSET)
        {
            return;
        }

        if (exitId == selfId)
        {
            problems.Add($"{scope}{direction} exit points at itself.");
        }
        else if (!roomIds.Contains(exitId))
        {
            problems.Add($"{scope}{direction} exit points at nonexistent room id {exitId}.");
        }
    }

    private static void RegisterTerm(List<string> problems, string scope, string ownerLabel, string term, Dictionary<string, string> seen)
    {
        if (seen.TryGetValue(term, out var owner))
        {
            problems.Add($"{scope}'{term}' is already used by {owner}; word terms must be unique.");
        }
        else
        {
            seen[term] = ownerLabel;
        }
    }

    private static void ValidateTrigger(List<string> problems, string scope, int wordId, WordTypes expectedType, string typeName, Dictionary<int, Word> wordIds)
    {
        if (wordId == Constants.WORD_ID_UNSET)
        {
            return;
        }

        if (!wordIds.TryGetValue(wordId, out var word))
        {
            problems.Add($"{scope}trigger {typeName} id {wordId} does not exist.");
            return;
        }

        if (word.WordType != expectedType)
        {
            problems.Add($"{scope}trigger {typeName} '{word.Name}' is a {word.WordType}, not a {expectedType}.");
        }
    }

    private static void RequireExisting(List<string> problems, string scope, string kind, int id, HashSet<int> existingIds)
    {
        if (id != Constants.WORD_ID_UNSET && !existingIds.Contains(id))
        {
            problems.Add($"{scope}a command refers to nonexistent {kind} id {id}.");
        }
    }
}