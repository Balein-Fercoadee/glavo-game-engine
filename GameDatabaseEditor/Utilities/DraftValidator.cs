using GameEngine.GameData;
using GgeAction = GameEngine.GameData.Action;

namespace GameDatabaseEditor.Utilities;

/// <summary>
/// Validates a single draft object (plus the rest of the database it will live in)
/// before the editor popup commits it. All rules are delegated to
/// <see cref="ValidationRules"/>, the same source of truth used by the
/// save-time <see cref="DatabaseValidator"/>, so a draft that passes here
/// cannot introduce a save-time failure.
/// </summary>
public static class DraftValidator
{
    /// <summary>
    /// Validates a draft room against the database's rooms and items. A new room
    /// (one whose id is not yet in the database) cannot reference itself, so the
    /// self-exit check only applies when editing an existing room.
    /// </summary>
    public static List<string> Validate(Room draft, GameDatabase database)
    {
        var problems = new List<string>();
        var roomIds = database.Rooms.Select(r => r.Id).ToHashSet();
        var itemIds = database.Items.Select(i => i.Id).ToHashSet();

        // When the draft is already in the database (edit mode), its own id counts
        // as "self" for exit checks; otherwise pass -1 so exits are only checked
        // for existence.
        int selfId = roomIds.Contains(draft.Id) ? draft.Id : -1;

        ValidationRules.ValidateRoom(problems, draft, roomIds, itemIds, selfId, "The room ");
        return problems;
    }

    /// <summary>
    /// Validates a draft word against every other word in the database.
    /// </summary>
    public static List<string> Validate(Word draft, GameDatabase database)
    {
        var problems = new List<string>();
        var others = database.Words.Where(w => w.Id != draft.Id);

        ValidationRules.ValidateWord(problems, others, draft, "this word");
        return problems;
    }

    /// <summary>
    /// Validates a draft item.
    /// </summary>
    public static List<string> Validate(Item draft, GameDatabase database)
    {
        var problems = new List<string>();
        var roomIds = database.Rooms.Select(r => r.Id).ToHashSet();

        ValidationRules.ValidateItem(problems, draft, roomIds);
        return problems;
    }

    /// <summary>
    /// Validates a draft message.
    /// </summary>
    public static List<string> Validate(Message draft, GameDatabase database)
    {
        var problems = new List<string>();

        ValidationRules.ValidateMessage(problems, draft);
        return problems;
    }

    /// <summary>
    /// Validates a draft action against the database's words, rooms, items, and messages.
    /// </summary>
    public static List<string> Validate(GgeAction draft, GameDatabase database)
    {
        var problems = new List<string>();
        var roomIds = database.Rooms.Select(r => r.Id).ToHashSet();
        var itemIds = database.Items.Select(i => i.Id).ToHashSet();
        var messageIds = database.Messages.Select(m => m.Id).ToHashSet();
        var wordIds = database.Words.ToDictionary(w => w.Id);

        ValidationRules.ValidateAction(problems, draft, wordIds, roomIds, itemIds, messageIds);
        return problems;
    }
}