using GameEngine.GameData;

namespace GameEngine.Utilities;

/// <summary>
/// Processes parsed player input (verb/noun pairs) against the game state,
/// executing built-in commands and database-defined actions.
/// </summary>
internal class Processor
{
    private readonly IGameOutput _output;

    private static readonly IReadOnlyDictionary<string, ActionCommands> BuiltInActions =
        new Dictionary<string, ActionCommands>(StringComparer.OrdinalIgnoreCase)
        {
            ["drop"] = ActionCommands.ProcessDrop,
            ["go"] = ActionCommands.ProcessGo,
            ["help"] = ActionCommands.ProcessHelp,
            ["look"] = ActionCommands.ProcessLook,
            ["score"] = ActionCommands.ProcessScore,
            ["take"] = ActionCommands.ProcessTake,
            ["quit"] = ActionCommands.ProcessQuit
        };

    /// <summary>
    /// Creates a processor that writes its output to the console.
    /// </summary>
    public Processor() : this(new ConsoleGameOutput())
    {
    }

    /// <summary>
    /// Creates a processor that writes its output to the provided output surface.
    /// </summary>
    /// <param name="output">The output surface for game messages.</param>
    public Processor(IGameOutput output)
    {
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    /// <summary>
    /// Takes the provided verb and noun and processes the corresponding actions in the game state.
    /// </summary>
    /// <param name="verb">The verb word to process.</param>
    /// <param name="noun">The noun word to process, if any.</param>
    /// <param name="gameState">The current game state.</param>
    /// <returns>True if the game should quit, otherwise false.</returns>
    public bool ProcessWords(Word? verb, Word? noun, GameState gameState)
    {
        if (verb == null)
        {
            _output.WriteLine("You don't know how to do that!");
            return false;
        }

        return ProcessActions(verb, noun, gameState);
    }

    private bool ProcessActions(Word verb, Word? noun, GameState gameState)
    {
        var gameData = gameState.GameData;
        var player = gameState.PlayerData;
        bool quitGame = false;

        if (BuiltInActions.TryGetValue(verb.Name, out var builtInCommand))
        {
            quitGame = ExecuteCommand(
                new ActionCommand { Command = builtInCommand },
                noun,
                gameState);
        }

        bool continuingActions = false;
        foreach (var action in gameData.Actions)
        {
            bool isContinuation = action.TriggerVerbId == 0 && action.TriggerNounId == 0;
            if (continuingActions && !isContinuation)
                continuingActions = false;

            bool nounMatches = action.TriggerNounId == Constants.WORD_ID_UNSET
                || action.TriggerNounId == 0
                || action.TriggerNounId == (noun?.Id ?? Constants.WORD_ID_UNSET);

            bool matchesInput = action.TriggerVerbId == verb.Id && nounMatches;
            if (!matchesInput && !(continuingActions && isContinuation))
                continue;

            bool conditionsMet = action.Conditions.All(condition =>
                EvaluateCondition(condition, gameData, player));

            if (conditionsMet)
            {
                foreach (var command in action.Commands)
                {
                    quitGame |= ExecuteCommand(command, noun, gameState);
                }
                continuingActions = action.Commands.Any(command =>
                    command.Command == ActionCommands.ContinueActions);
            }
        }

        return quitGame;
    }

    private static bool EvaluateCondition(ActionCondition condition, GameDatabase gameData, Player player)
    {
        Room currentRoom = ObjectFinder.GetRoom(gameData.Rooms, player.CurrentRoomId);
        bool hasItem = player.ItemInventory.Contains(condition.ObjectId);
        bool itemInRoom = currentRoom.ContainedItemIds.Contains(condition.ObjectId);
        int itemRoomId = gameData.Rooms
            .FirstOrDefault(room => room.ContainedItemIds.Contains(condition.ObjectId))?.Id
            ?? Constants.ROOM_ID_UNSET;

        return condition.Condition switch
        {
            ActionConditions.Parameter => true,
            ActionConditions.PlayerHasItem => hasItem,
            ActionConditions.PlayerInRoomWithItem => itemInRoom,
            ActionConditions.PlayerHasItemOrItemInRoom => hasItem || itemInRoom,
            ActionConditions.PlayerInRoom => player.CurrentRoomId == condition.ObjectId,
            ActionConditions.PlayerNotInRoomWithItem => !itemInRoom,
            ActionConditions.PlayerDoesNotHaveItem => !hasItem,
            ActionConditions.PlayerNotInRoom => player.CurrentRoomId != condition.ObjectId,
            ActionConditions.FlagIsSet => player.Flags.Contains(condition.ObjectId),
            ActionConditions.FlagIsClear => !player.Flags.Contains(condition.ObjectId),
            ActionConditions.PlayerHasAnyItems => player.ItemInventory.Count > 0,
            ActionConditions.PlayerHasNoItems => player.ItemInventory.Count == 0,
            ActionConditions.ItemIsUnavailable => !hasItem && !itemInRoom,
            ActionConditions.ItemIsNotInStoreRoom => itemRoomId != 0,
            ActionConditions.ItemIsInStoreRoom => itemRoomId == 0,
            ActionConditions.CounterIsLessThanOrEqualTo => player.Counter <= condition.ObjectId,
            ActionConditions.CounterIsGreaterThan => player.Counter > condition.ObjectId,
            ActionConditions.ItemIsInOriginalRoom =>
                ObjectFinder.GetItem(gameData.Items, condition.ObjectId)?.OriginalRoomId == itemRoomId
                && itemRoomId != Constants.ROOM_ID_UNSET,
            ActionConditions.ItemIsNotInOriginalRoom =>
                ObjectFinder.GetItem(gameData.Items, condition.ObjectId)?.OriginalRoomId != itemRoomId
                || itemRoomId == Constants.ROOM_ID_UNSET,
            ActionConditions.CounterIsEqualTo => player.Counter == condition.ObjectId,
            _ => true
        };
    }

    private bool ExecuteCommand(ActionCommand command, Word? noun, GameState gameState)
    {
        var gameData = gameState.GameData;
        var player = gameState.PlayerData;
        Room currentRoom = ObjectFinder.GetRoom(gameData.Rooms, player.CurrentRoomId);

        switch (command.Command)
        {
            case ActionCommands.DisplayMessage:
                var message = ObjectFinder.GetMessage(gameData.Messages, command.ObjectId);
                if (message != null)
                    _output.WriteLine(message.Text);
                break;
            case ActionCommands.PutItemInRoom:
                if (!currentRoom.ContainedItemIds.Contains(command.ObjectId))
                    currentRoom.ContainedItemIds.Add(command.ObjectId);
                break;
            case ActionCommands.RemoveItemFromRoom:
                currentRoom.ContainedItemIds.Remove(command.ObjectId);
                break;
            case ActionCommands.MoveToRoom:
                player.CurrentRoomId = command.ObjectId;
                ProcessLook(null, gameData, player);
                break;
            case ActionCommands.GoToRoom:
                player.CurrentRoomId = command.ObjectId;
                break;
            case ActionCommands.ProcessDrop:
                ProcessDrop(noun, gameData, player);
                break;
            case ActionCommands.ProcessGo:
                ProcessGo(noun, gameData, player);
                break;
            case ActionCommands.ProcessHelp:
                _output.WriteLine(MessageFormatter.Help());
                break;
            case ActionCommands.ProcessLook:
                ProcessLook(noun, gameData, player);
                break;
            case ActionCommands.ProcessScore:
                return ProcessScore(gameData);
            case ActionCommands.ProcessTake:
                ProcessTake(noun, gameData, player);
                break;
            case ActionCommands.ProcessQuit:
                _output.Write("Such a quiter. BOOOOOOOO!\n");
                ProcessScore(gameData);
                return true;
            case ActionCommands.GetItem:
            case ActionCommands.AlwaysGetItem:
                if (!player.ItemInventory.Contains(command.ObjectId))
                    MoveItemToRoom(command.ObjectId, Constants.ROOM_ID_UNSET, gameData, player);
                break;
            case ActionCommands.DropItem:
                MoveItemToRoom(command.ObjectId, currentRoom.Id, gameData, player);
                break;
            case ActionCommands.MoveItemToStoreRoom:
            case ActionCommands.MoveItemToStoreRoomAndSuppressDescription:
                MoveItemToRoom(command.ObjectId, 0, gameData, player);
                break;
            case ActionCommands.SetFlag:
                player.Flags.Add(command.ObjectId);
                break;
            case ActionCommands.ClearFlag:
                player.Flags.Remove(command.ObjectId);
                break;
            case ActionCommands.SetFlagZero:
                player.Flags.Add(0);
                break;
            case ActionCommands.ClearFlagZero:
                player.Flags.Remove(0);
                break;
            case ActionCommands.SetDarkness:
                player.Flags.Add(Constants.DARKNESS_FLAG_ID);
                break;
            case ActionCommands.ClearDarkness:
                player.Flags.Remove(Constants.DARKNESS_FLAG_ID);
                break;
            case ActionCommands.DisplayRoom:
            case ActionCommands.DisplayRoomAlternate:
                ProcessLook(null, gameData, player);
                break;
            case ActionCommands.DisplayScore:
                return ProcessScore(gameData);
            case ActionCommands.DisplayInventory:
                _output.WriteLine(MessageFormatter.Inventory(player, gameData));
                break;
            case ActionCommands.DecrementCounter:
                player.Counter--;
                break;
            case ActionCommands.DisplayCounter:
                _output.WriteLine(player.Counter.ToString());
                break;
            case ActionCommands.SetCounter:
                player.Counter = command.ObjectId;
                break;
            case ActionCommands.IncrementCounter:
                player.Counter += command.ObjectId;
                break;
            case ActionCommands.SubtractFromCounter:
                player.Counter -= command.ObjectId;
                break;
            case ActionCommands.Die:
                player.Flags.Remove(Constants.DARKNESS_FLAG_ID);
                ProcessLook(null, gameData, player);
                return true;
            case ActionCommands.MoveItemToRoom:
                MoveItemToRoom(command.ObjectId, command.Parameter2, gameData, player);
                break;
            case ActionCommands.ExchangeItemRooms:
                ExchangeItemLocations(command.ObjectId, command.Parameter2, gameData, player);
                break;
            case ActionCommands.PutItemWhereOtherItemIs:
                MoveItemToRoom(command.Parameter2, GetItemLocation(command.ObjectId, gameData, player), gameData, player);
                break;
            case ActionCommands.ExchangeRoomWithStore:
                int storedRoomId = player.AlternateRooms[0];
                player.AlternateRooms[0] = player.CurrentRoomId;
                player.CurrentRoomId = storedRoomId;
                break;
            case ActionCommands.ExchangeRoomRegister:
                int roomRegister = command.ObjectId;
                if (roomRegister >= 0 && roomRegister < player.AlternateRooms.Count)
                {
                    int previousRoomId = player.AlternateRooms[roomRegister];
                    player.AlternateRooms[roomRegister] = player.CurrentRoomId;
                    player.CurrentRoomId = previousRoomId;
                }
                break;
            case ActionCommands.ExchangeCounter:
                int counterRegister = command.ObjectId;
                if (counterRegister >= 0 && counterRegister < player.AlternateCounters.Count)
                {
                    int previousCounter = player.AlternateCounters[counterRegister];
                    player.AlternateCounters[counterRegister] = player.Counter;
                    player.Counter = previousCounter;
                }
                break;
            case ActionCommands.RefillLight:
                player.Flags.Remove(Constants.LAMP_OUT_OF_FUEL_FLAG_ID);
                if (gameData.Items.Any(item => item.Id == Constants.LAMP_ITEM_ID) && !player.ItemInventory.Contains(Constants.LAMP_ITEM_ID))
                    player.ItemInventory.Add(Constants.LAMP_ITEM_ID);
                break;
            case ActionCommands.ClearScreen:
                break;
            case ActionCommands.SaveGame:
                throw new NotSupportedException("The SAVE action requires a configured save destination.");
            case ActionCommands.ContinueActions:
                break;
            case ActionCommands.Delay:
                Thread.Sleep(TimeSpan.FromSeconds(1));
                break;
            case ActionCommands.SayNoun:
                _output.Write(noun?.Name);
                break;
            case ActionCommands.SayNounAndNewLine:
                _output.WriteLine(noun?.Name);
                break;
            case ActionCommands.NewLine:
                _output.WriteLine();
                break;
            case ActionCommands.Finish:
                return true;
        }

        return false;
    }

    private static void MoveItemToRoom(int itemId, int roomId, GameDatabase gameData, Player player)
    {
        player.ItemInventory.Remove(itemId);
        foreach (var room in gameData.Rooms)
            room.ContainedItemIds.Remove(itemId);

        if (roomId == Constants.ROOM_ID_UNSET)
            player.ItemInventory.Add(itemId);
        else
            ObjectFinder.GetRoom(gameData.Rooms, roomId).ContainedItemIds.Add(itemId);
    }

    private static int GetItemLocation(int itemId, GameDatabase gameData, Player player)
    {
        if (player.ItemInventory.Contains(itemId))
            return Constants.ROOM_ID_UNSET;

        return gameData.Rooms
            .FirstOrDefault(room => room.ContainedItemIds.Contains(itemId))?.Id
            ?? Constants.ROOM_ID_UNSET;
    }

    private static void ExchangeItemLocations(int firstItemId, int secondItemId, GameDatabase gameData, Player player)
    {
        int firstLocation = GetItemLocation(firstItemId, gameData, player);
        int secondLocation = GetItemLocation(secondItemId, gameData, player);
        MoveItemToRoom(firstItemId, secondLocation, gameData, player);
        MoveItemToRoom(secondItemId, firstLocation, gameData, player);
    }

    private void ProcessDrop(Word? noun, GameDatabase gameData, Player player)
    {
        if (noun == null)
        {
            _output.WriteLine("Drop what??");
        }
        else
        {
            var currentRoom = ObjectFinder.GetRoom(gameData.Rooms, player.CurrentRoomId);
            switch (noun.Name)
            {
                case "all":
                    List<int> carriedItemIds = new List<int>(player.ItemInventory);
                    foreach (int itemId in carriedItemIds)
                    {
                        currentRoom.ContainedItemIds.Add(itemId);
                        player.ItemInventory.Remove(itemId);
                        _output.WriteLine("You dropped all carried items into the room!");
                    }
                    break;
                default:
                    var carriedItems = ObjectFinder.GetItems(gameData.Items, player.ItemInventory);
                    var carriedItem = ObjectFinder.GetItem(carriedItems, noun.Name);
                    if (carriedItem != null)
                    {
                        currentRoom.ContainedItemIds.Add(carriedItem.Id);
                        player.ItemInventory.Remove(carriedItem.Id);
                        _output.WriteLine($"You dropped: {carriedItem.Name}");
                    }
                    else
                    {
                        _output.Write("You're not carrying that item!\n");
                    }
                    break;
            }
        }
    }

    private void ProcessGo(Word? noun, GameDatabase gameData, Player player)
    {
        if (noun != null)
        {
            Room currentRoom = ObjectFinder.GetRoom(gameData.Rooms, player.CurrentRoomId);
            int roomId = Constants.ROOM_ID_UNSET;
            switch (noun.Name)
            {
                case "north":
                    roomId = currentRoom.ExitIdNorth;
                    break;
                case "south":
                    roomId = currentRoom.ExitIdSouth;
                    break;
                case "east":
                    roomId = currentRoom.ExitIdEast;
                    break;
                case "west":
                    roomId = currentRoom.ExitIdWest;
                    break;
                case "up":
                    roomId = currentRoom.ExitIdUp;
                    break;
                case "down":
                    roomId = currentRoom.ExitIdDown;
                    break;
            }

            if (roomId != Constants.ROOM_ID_UNSET)
            {
                _output.Write(MessageFormatter.Look(roomId, gameData, player) + "\n");
                player.CurrentRoomId = roomId;
            }
            else
            {
                _output.Write("You can't go in that direction!!\n");
            }
        }
        else
        {
            _output.Write("Go where??\n");
        }
    }

    private void ProcessLook(Word? noun, GameDatabase gameData, Player player)
    {
        if (noun == null) // look with no noun means to look at the room.
            _output.Write(MessageFormatter.Look(player.CurrentRoomId, gameData, player, true) + "\n");
        else
        {
            switch (noun.Name)
            {
                case "inventory":
                    _output.Write(MessageFormatter.Inventory(player, gameData) + "\n");
                    break;
                default:
                    // assume that we're looking at an item either in inventory or in the room
                    Room currentRoom = ObjectFinder.GetRoom(gameData.Rooms, player.CurrentRoomId);
                    var playerItems = ObjectFinder.GetItems(gameData.Items, player.ItemInventory);
                    var roomItems = ObjectFinder.GetItems(gameData.Items, currentRoom.ContainedItemIds);

                    Item? lookedItem = ObjectFinder.GetItem(playerItems, noun.Name);
                    if (lookedItem == null)
                    {
                        lookedItem = ObjectFinder.GetItem(roomItems, noun.Name);
                    }

                    if (lookedItem != null)
                    {
                        _output.Write($"{lookedItem.Name}: {lookedItem.Description}\n");
                    }
                    else
                    {
                        _output.Write("You don't see that here!\n");
                    }

                    break;
            }
        }
    }

    private bool ProcessScore(GameDatabase gameData)
    {
        bool quitGame = false;
        Room treasureRoom = ObjectFinder.GetRoom(gameData.Rooms, gameData.TreasureRoomId);
        int countTreasures = gameData.Items.Where(i => i.IsTreasure).Count();
        int storedTreasures = ObjectFinder.GetItems(gameData.Items, treasureRoom.ContainedItemIds).Count(i => i.IsTreasure);

        if (countTreasures == 0)
        {
            _output.Write("This game has no treasures to score.\n");
            return false;
        }

        float percentComplete = (float)storedTreasures / countTreasures;
        _output.Write($"You have stored {storedTreasures} out of {countTreasures} treasures in the treasure room.\nYou have a score of {percentComplete * 100:F0} %.\n");
        if (percentComplete == 1f)
        {
            _output.Write("CONGRATULATIONS!!! YOU WIN!!!\n\n");
            quitGame = true;
        }

        return quitGame;
    }

    private void ProcessTake(Word? noun, GameDatabase gameData, Player player)
    {
        if (noun == null)
        {
            // Need a noun to pick up
            _output.WriteLine("Take what??");
        }
        else
        {
            Room currentRoom = ObjectFinder.GetRoom(gameData.Rooms, player.CurrentRoomId);
            var itemsInRoom = ObjectFinder.GetItems(gameData.Items, currentRoom.ContainedItemIds);
            switch (noun.Name)
            {
                case "all":
                    // pick everything up from the room that can be taken
                    // and remove everything picked up from the room.
                    foreach (Item item in itemsInRoom.Where(i => i.CanTake))
                    {
                        player.ItemInventory.Add(item.Id);
                        currentRoom.ContainedItemIds.Remove(item.Id);
                    }
                    _output.WriteLine("You picked all the items from the room!");
                    break;
                default:
                    var takenItem = ObjectFinder.GetItem(itemsInRoom, noun.Name);
                    if (takenItem != null)
                    {
                        if (takenItem.CanTake)
                        {
                            player.ItemInventory.Add(takenItem.Id);
                            currentRoom.ContainedItemIds.Remove(takenItem.Id);
                            _output.WriteLine($"You picked up: {takenItem.Name}");
                        }
                        else
                        {
                            _output.WriteLine("You can't take that!");
                        }
                    }
                    else
                    {
                        _output.WriteLine("You don't see that here!");
                    }
                    break;
            }
        }
    }
}