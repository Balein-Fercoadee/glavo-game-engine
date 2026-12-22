using GameEngine.GameData;

namespace GameEngine.Utilities;

internal static class MessageFormatter
{
    /// <summary>
    /// Creates a formatted error message used during game startup.
    /// </summary>
    /// <param name="errorMessages">A collection of error messages from the startup process.</param>
    /// <returns>A nicely formatted string.</returns>
    public static string Error(IEnumerable<string> errorMessages)
    {
        string errorMessage = string.Join("\n", errorMessages);
        string fullErrorMessage = string.Empty;

        fullErrorMessage += "\n";
        fullErrorMessage += Constants.SETUP_ERROR_HEADER_TEXT + "\n";
        fullErrorMessage += errorMessage + "\n";
        fullErrorMessage += "\n";
        fullErrorMessage += Constants.LOADING_HELP_TEXT + "\n";

        return fullErrorMessage;
    }

    /// <summary>
    /// Creates a formatted message that contains the game database name and description.
    /// </summary>
    /// <param name="gameDatabase">The game database whose name and description to display.</param>
    /// <returns>A nicely formatted string.</returns>
    public static string GameLoaded(GameDatabase gameDatabase)
    {
        string message = string.Empty;

        message += "\n";
        message += new string('-', 20) + "\n";
        message += $"{gameDatabase.Name}\n";
        message += $"{gameDatabase.Description}\n";
        message += "\n";

        return message;
    }

    /// <summary>
    /// Creates a formatted help message listing the standard words the player can try.
    /// </summary>
    /// <returns>A nicely formatted string.</returns>
    public static string Help()
    {
        string helpMessage = string.Empty;

        helpMessage += "Try these words (there are more than just these!):\n";
        helpMessage += Constants.HELP_STANDARD_VERBS + "\n";
        helpMessage += Constants.HELP_STANDARD_DIRECTIONS + "\n";
        helpMessage += Constants.HELP_STANDARD_MISC + "\n";
        helpMessage += "All items have some usefulness. You need to find out how to use them.\n";
        helpMessage += "Items enclosed in '*' are treasures (ex. *large diamond*). Collect them!\n";

        return helpMessage;
    }

    /// <summary>
    /// Creates a formatted message of what the player has in their inventory.
    /// </summary>
    /// <param name="player">The player whose inventory to display.</param>
    /// <param name="gameDb">The game database containing the items.</param>
    /// <returns>A nicely formatted string.</returns>
    public static string Inventory(Player player, GameDatabase gameDb)
    {
        string inv = string.Empty;

        var items = ObjectFinder.GetItems(gameDb.Items, player.ItemInventory).Select(i => i.IsTreasure ? $"*{i.Name}*" : i.Name).ToList();

        if (items.Count != 0)
        {
            inv = string.Join(", ", items);
        }
        else
        {
            inv = "You're not carrying anything!";
        }

        return inv;
    }

    /// <summary>
    /// Creates a formatted message of what the player sees in a <c>Room</c>.
    /// </summary>
    /// <param name="currentRoomId">The <c>Room.Id</c> of the room where the player is currently at.</param>
    /// <param name="gameDb">The game database containing the room and items.</param>
    /// <param name="player">The player whose visited rooms determine the displayed description.</param>
    /// <param name="overrideToFullDescription">Whether the full description should be returned regardless of whether the <c>Player</c> has already visited the <c>Room</c>.</param>
    /// <returns>A nicely formatted string.</returns>
    public static string Look(int currentRoomId, GameDatabase gameDb, Player player, bool overrideToFullDescription = false)
    {
        // Check for darkness first - if player is in darkness without light, show limited info
        if (player.Flags.Contains(Constants.DARKNESS_FLAG_ID))
        {
            return "It is pitch black. You cannot see anything.";
        }

        Room currentRoom = ObjectFinder.GetRoom(gameDb.Rooms, currentRoomId);
        List<string> itemsInRoom = ObjectFinder.GetItems(gameDb.Items, currentRoom.ContainedItemIds).Select(i => i.IsTreasure ? $"*{i.Name}*" : i.Name).ToList();
        List<string> exitsFromRoom = currentRoom.AvailableExits();

        string description = (!player.HasAlreadyVisitedRoom(currentRoomId) || overrideToFullDescription) ? currentRoom.Description : string.Empty;
        string items = string.Join(", ", itemsInRoom);
        string exits = RoomAvailableExits(exitsFromRoom);
        string availableExits = exits.Length > 0 ? $"Available exits: {exits}" : "Available exits: none apparent";
        string visibleItems = items.Length > 0 ? $"Also visible: {items}" : string.Empty;

        string lookResponse = $"{currentRoom.Name}\n{description}\n{visibleItems}\n{availableExits}";

        return lookResponse;
    }

    /// <summary>
    /// Creates a formatted message with a Room's available exits.
    /// </summary>
    /// <param name="exits">The short names of the Room's available exits.</param>
    /// <returns>A nicely formatted string.</returns>
    public static string RoomAvailableExits(List<string> exits)
    {
        string formattedExits = string.Empty;
        List<string> exitList = new List<string>();

        foreach (var exit in exits)
        {
            string formattedExit = string.Empty;

            switch (exit)
            {
                case "n": formattedExit = "(N)orth"; break;
                case "s": formattedExit = "(S)outh"; break;
                case "e": formattedExit = "(E)ast"; break;
                case "w": formattedExit = "(W)est"; break;
                case "u": formattedExit = "(U)p"; break;
                case "d": formattedExit = "(D)own"; break;
            }
            exitList.Add(formattedExit);
        }

        return string.Join(", ", exitList);
    }

    private static string VisibleItems(IEnumerable<Item> items)
    {
        return string.Empty;
    }

    /// <summary>
    /// Writes a room look with colored segments directly to the output surface.
    /// </summary>
    public static void WriteLook(IGameOutput output, int currentRoomId, GameDatabase gameDb, Player player, bool overrideToFullDescription = false)
    {
        if (player.Flags.Contains(Constants.DARKNESS_FLAG_ID))
        {
            output.WriteLine("It is pitch black. You cannot see anything.", ConsoleColor.Red);
            return;
        }

        Room currentRoom = ObjectFinder.GetRoom(gameDb.Rooms, currentRoomId);
        List<string> itemsInRoom = ObjectFinder.GetItems(gameDb.Items, currentRoom.ContainedItemIds).Select(i => i.IsTreasure ? $"*{i.Name}*" : i.Name).ToList();
        List<string> exitsFromRoom = currentRoom.AvailableExits();

        // Room name — cyan
        output.Write(currentRoom.Name, ConsoleColor.Cyan);
        output.Write("\n");

        // Description — default color
        string description = (!player.HasAlreadyVisitedRoom(currentRoomId) || overrideToFullDescription) ? currentRoom.Description : string.Empty;
        if (!string.IsNullOrEmpty(description))
        {
            output.Write(description);
            output.Write("\n");
        }

        // Items — yellow
        if (itemsInRoom.Count > 0)
        {
            output.Write($"Also visible: {string.Join(", ", itemsInRoom)}", ConsoleColor.Yellow);
            output.Write("\n");
        }

        // Exits — green
        string exits = RoomAvailableExits(exitsFromRoom);
        string exitLine = exits.Length > 0 ? $"Available exits: {exits}" : "Available exits: none apparent";
        output.Write(exitLine, ConsoleColor.Green);
        output.Write("\n");
    }

    /// <summary>
    /// Writes the game loaded header with colors.
    /// </summary>
    public static void WriteGameLoaded(IGameOutput output, GameDatabase gameDatabase)
    {
        output.Write("\n");
        output.Write(new string('-', 20), ConsoleColor.DarkGray);
        output.Write("\n");
        output.Write(gameDatabase.Name, ConsoleColor.White);
        output.Write("\n");
        output.Write(gameDatabase.Description);
        output.Write("\n");
        output.Write("\n");
    }

    /// <summary>
    /// Writes inventory with colored items.
    /// </summary>
    public static void WriteInventory(IGameOutput output, Player player, GameDatabase gameDb)
    {
        var items = ObjectFinder.GetItems(gameDb.Items, player.ItemInventory).Select(i => i.IsTreasure ? $"*{i.Name}*" : i.Name).ToList();

        if (items.Count != 0)
            output.WriteLine(string.Join(", ", items), ConsoleColor.Yellow);
        else
            output.WriteLine("You're not carrying anything!");
    }
}