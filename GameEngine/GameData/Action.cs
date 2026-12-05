using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace GameEngine.GameData;

/// <summary>
/// The <c>Action</c> class is used to define interactions beyond the built-in words.
/// </summary>
public class Action : IIdentifiable
{
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the description of the Action.
    /// <para>The description is purely for documentation purposes. It won't be displayed in-game.</para>
    /// </summary>
    public string Description { get; set; }

    public int TriggerNounId { get; set; }
    public int TriggerVerbId { get; set; }

    /// <summary>
    /// Gets a collection of <c>ActionCommands</c>.
    /// </summary>
    [JsonInclude]
    public ObservableCollection<ActionCommand> Commands { get; set; }
    /// <summary>
    /// Gets a collection of <c>ActionConditions</c>.
    /// </summary>
    [JsonInclude]
    public ObservableCollection<ActionCondition> Conditions { get; set; }

    public Action()
    {
        TriggerNounId = Constants.WORD_ID_UNSET;
        TriggerVerbId = Constants.WORD_ID_UNSET;

        Commands = new ObservableCollection<ActionCommand>();
        Conditions = new ObservableCollection<ActionCondition>();
        Description = string.Empty;
    }
}

/// <summary>
/// <c>ActionCommand</c> defines a command which is executed when all of an <c>Action's ActionConditions</c> are true.
/// </summary>
public class ActionCommand
{
    public ActionCommands Command { get; set; }
    public int ObjectId { get; set; }
    public int Parameter2 { get; set; } = Constants.WORD_ID_UNSET;
}

/// <summary>
/// <c>ActionCondition</c> defines a condition, when true, allows the <c>Action</c> to execute its <c>ActionCommands</c>.
/// <para>Conditions are defined in the <c>ActionConditions</c> enum.</para>
/// </summary>
public class ActionCondition
{
    public ActionConditions Condition { get; set; }
    public int ObjectId { get; set; }
}

/// <summary>
/// Enumeration of available conditions to use within an <c>Action</c>.
/// </summary>
public enum ActionConditions
{
    /// <summary>
    /// Always passes; the object id can be used as a command parameter.
    /// </summary>
    Parameter = 0,
    /// <summary>
    /// Player has the item, defined in <c>ActionCondition.ObjectId</c>, in inventory.
    /// </summary>
    PlayerHasItem = 1,
    /// <summary>
    /// Player and item, defined in <c>ActionCondition.ObjectId</c>, are in the same room.
    /// </summary>
    PlayerInRoomWithItem = 2,
    PlayerHasItemOrItemInRoom = 3,
    PlayerInRoom = 4,
    PlayerNotInRoomWithItem = 5,
    PlayerDoesNotHaveItem = 6,
    PlayerNotInRoom = 7,
    FlagIsSet = 8,
    FlagIsClear = 9,
    PlayerHasAnyItems = 10,
    PlayerHasNoItems = 11,
    ItemIsUnavailable = 12,
    ItemIsNotInStoreRoom = 13,
    ItemIsInStoreRoom = 14,
    CounterIsLessThanOrEqualTo = 15,
    CounterIsGreaterThan = 16,
    ItemIsInOriginalRoom = 17,
    ItemIsNotInOriginalRoom = 18,
    CounterIsEqualTo = 19,
}

/// <summary>
/// Enumeration of available commands to use within an <c>Action</c>.
/// </summary>
public enum ActionCommands
{
    NoCommand = 0,
    /// <summary>
    /// Display the message defined in <c>ActionCommand.ObjectId</c>.
    /// </summary>
    DisplayMessage = 1,
    /// <summary>
    /// Adds the item, defined in <c>ActionCommand.ObjectId</c>, into the current room.
    /// </summary>
    PutItemInRoom = 2,
    /// <summary>
    /// Removes the item, defined in <c>ActionCommand.ObjectId</c>, from the current room.
    /// </summary>
    RemoveItemFromRoom = 3,
    /// <summary>
    /// Changes the CurrentRoom to the <c>ActionCommand.ObjectId</c>.
    /// </summary>
    MoveToRoom = 4,
    GetItem = 52,
    DropItem = 53,
    GoToRoom = 54,
    MoveItemToStoreRoom = 55,
    SetDarkness = 56,
    ClearDarkness = 57,
    SetFlag = 58,
    MoveItemToStoreRoomAndSuppressDescription = 59,
    ClearFlag = 60,
    Die = 61,
    MoveItemToRoom = 62,
    Finish = 63,
    DisplayRoom = 64,
    DisplayScore = 65,
    DisplayInventory = 66,
    SetFlagZero = 67,
    ClearFlagZero = 68,
    RefillLight = 69,
    ClearScreen = 70,
    SaveGame = 71,
    ExchangeItemRooms = 72,
    ContinueActions = 73,
    AlwaysGetItem = 74,
    PutItemWhereOtherItemIs = 75,
    DisplayRoomAlternate = 76,
    DecrementCounter = 77,
    DisplayCounter = 78,
    SetCounter = 79,
    ExchangeRoomWithStore = 80,
    ExchangeCounter = 81,
    IncrementCounter = 82,
    SubtractFromCounter = 83,
    SayNoun = 84,
    SayNounAndNewLine = 85,
    NewLine = 86,
    ExchangeRoomRegister = 87,
    Delay = 88,

    ProcessDrop = 100,
    ProcessGo = 101,
    ProcessHelp = 102,
    ProcessLook = 103,
    ProcessScore = 104,
    ProcessTake = 105,
    ProcessQuit = 106
}
