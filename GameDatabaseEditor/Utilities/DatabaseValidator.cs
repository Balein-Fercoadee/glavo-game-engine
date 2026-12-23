using GameEngine;
using GameEngine.GameData;

namespace GameDatabaseEditor.Utilities;

/// <summary>
/// Checks a whole <see cref="GameDatabase"/> for problems that would break the
/// game at runtime. Per-object rules live in <see cref="ValidationRules"/>, the
/// same source of truth the editor popups use, so anything that passes a popup
/// also passes this check.
/// </summary>
public static class DatabaseValidator
{
    /// <summary>
    /// Validates the entire database and returns every problem found.
    /// An empty list means the database is consistent.
    /// </summary>
    public static List<string> Validate(GameDatabase database)
    {
        var problems = new List<string>();
        if (database == null)
        {
            problems.Add("The database is null.");
            return problems;
        }

        ValidateDuplicates(database, problems);

        if (database.Rooms.Count == 0)
        {
            problems.Add("The game needs at least one room.");
        }

        if (!database.Items.Any(i => i.IsTreasure))
        {
            problems.Add("The game needs at least one treasure item; scoring is treasure-based, so the player cannot win without one.");
        }

        var roomIds = database.Rooms.Select(r => r.Id).ToHashSet();
        var itemIds = database.Items.Select(i => i.Id).ToHashSet();
        var messageIds = database.Messages.Select(m => m.Id).ToHashSet();
        var wordIds = database.Words.ToDictionary(w => w.Id);

        foreach (var room in database.Rooms)
        {
            ValidationRules.ValidateRoom(problems, room, roomIds, itemIds, room.Id);
        }

        foreach (var item in database.Items)
        {
            ValidationRules.ValidateItem(problems, item, roomIds);
        }

        ValidateWordTerms(problems, database);

        foreach (var action in database.Actions)
        {
            ValidationRules.ValidateAction(problems, action, wordIds, roomIds, itemIds, messageIds);
        }

        ValidateDatabaseFields(database, problems);

        return problems;
    }

    private static void ValidateDuplicates(GameDatabase database, List<string> problems)
    {
        AddDuplicateIds(problems, "Room", database.Rooms.Select(r => r.Id));
        AddDuplicateIds(problems, "Word", database.Words.Select(w => w.Id));
        AddDuplicateIds(problems, "Item", database.Items.Select(i => i.Id));
        AddDuplicateIds(problems, "Message", database.Messages.Select(m => m.Id));
        AddDuplicateIds(problems, "Action", database.Actions.Select(a => a.Id));
    }

    private static void AddDuplicateIds(List<string> problems, string typeName, IEnumerable<int> ids)
    {
        foreach (var group in ids.GroupBy(id => id).Where(g => g.Count() > 1))
        {
            problems.Add($"{typeName} id {group.Key} is used by {group.Count()} objects.");
        }
    }

    /// <summary>
    /// Checks name/alias uniqueness across every word. Names and aliases share one
    /// lookup space because the parser matches player input against both. Empty
    /// names are skipped here; they are reported per word elsewhere. Messages are
    /// prefixed with the offending word's id.
    /// </summary>
    private static void ValidateWordTerms(List<string> problems, GameDatabase database)
    {
        var seen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var word in database.Words)
        {
            if (string.IsNullOrWhiteSpace(word.Name))
            {
                continue;
            }

            RegisterTerm(problems, $"Word-{word.Id}: ", $"Word-{word.Id}", word.Name, seen);

            foreach (var alias in word.Aliases)
            {
                if (!string.IsNullOrWhiteSpace(alias))
                {
                    RegisterTerm(problems, $"Word-{word.Id}: ", $"Word-{word.Id}", alias.Trim(), seen);
                }
            }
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

    private static void ValidateDatabaseFields(GameDatabase database, List<string> problems)
    {
        var roomIds = database.Rooms.Select(r => r.Id).ToHashSet();

        if (string.IsNullOrWhiteSpace(database.Name))
        {
            problems.Add("The game needs a name.");
        }

        if (string.IsNullOrWhiteSpace(database.Description))
        {
            problems.Add("The game needs a description. It is shown before the first room.");
        }

        if (database.StartingRoomId == Constants.ROOM_ID_UNSET)
        {
            problems.Add("The starting room is not set. A game cannot begin without one.");
        }
        else if (!roomIds.Contains(database.StartingRoomId))
        {
            problems.Add($"Starting room id {database.StartingRoomId} does not exist.");
        }

        if (database.TreasureRoomId == Constants.ROOM_ID_UNSET)
        {
            problems.Add("The treasure room is not set. Players need somewhere to bring treasures.");
        }
        else if (!roomIds.Contains(database.TreasureRoomId))
        {
            problems.Add($"Treasure room id {database.TreasureRoomId} does not exist.");
        }
    }
}