using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace GameEngine.GameData;

/// <summary>
/// The <c>Action</c> class is used to define interactions beyond the built-in words.
/// </summary>
public class Action : BaseGameObject, IIdentifiable
{
    private string _description = string.Empty;
    private int _triggerNounId;
    private int _triggerVerbId;
    private ObservableCollection<ActionCommand> _commands = new();
    private ObservableCollection<ActionCondition> _conditions = new();

    /// <summary>
    /// Gets or sets the internal ID of the Action. Players never know about these.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the description of the Action.
    /// <para>The description is purely for documentation purposes. It won't be displayed in-game.</para>
    /// </summary>
    public string Description
    {
        get => _description;
        set
        {
            if (_description != value)
            {
                _description = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets the <c>Word.Id</c> of the Noun that triggers the Action. A value of -1 means unset.
    /// </summary>
    public int TriggerNounId
    {
        get => _triggerNounId;
        set
        {
            if (_triggerNounId != value)
            {
                _triggerNounId = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets the <c>Word.Id</c> of the Verb that triggers the Action. A value of -1 means unset.
    /// </summary>
    public int TriggerVerbId
    {
        get => _triggerVerbId;
        set
        {
            if (_triggerVerbId != value)
            {
                _triggerVerbId = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets a collection of <c>ActionCommands</c>.
    /// </summary>
    [JsonInclude]
    public ObservableCollection<ActionCommand> Commands
    {
        get => _commands;
        set
        {
            if (!ReferenceEquals(_commands, value))
            {
                _commands = value;
                OnPropertyChanged();
            }
        }
    }
    /// <summary>
    /// Gets a collection of <c>ActionConditions</c>.
    /// </summary>
    [JsonInclude]
    public ObservableCollection<ActionCondition> Conditions
    {
        get => _conditions;
        set
        {
            if (!ReferenceEquals(_conditions, value))
            {
                _conditions = value;
                OnPropertyChanged();
            }
        }
    }

    public Action()
    {
        TriggerNounId = Constants.WORD_ID_UNSET;
        TriggerVerbId = Constants.WORD_ID_UNSET;
    }
}

/// <summary>
/// <c>ActionCommand</c> defines a command which is executed when all of an <c>Action's ActionConditions</c> are true.
/// </summary>
public class ActionCommand : BaseGameObject
{
    private ActionCommands _command;
    private int _objectId;
    private int _parameter2 = Constants.WORD_ID_UNSET;

    /// <summary>
    /// Gets or sets which command to execute. Defined in the <c>ActionCommands</c> enum.
    /// </summary>
    public ActionCommands Command
    {
        get => _command;
        set
        {
            if (_command != value)
            {
                _command = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets the object this command operates on. Its meaning depends on the <c>Command</c>:
    /// a <c>Message.Id</c>, an <c>Item.Id</c>, a <c>Room.Id</c>, a flag id, or a counter value.
    /// </summary>
    public int ObjectId
    {
        get => _objectId;
        set
        {
            if (_objectId != value)
            {
                _objectId = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets the command's second parameter. For commands that move or exchange items,
    /// it holds the destination <c>Room.Id</c>. A value of -1 means unset.
    /// </summary>
    public int Parameter2
    {
        get => _parameter2;
        set
        {
            if (_parameter2 != value)
            {
                _parameter2 = value;
                OnPropertyChanged();
            }
        }
    }
}

/// <summary>
/// <c>ActionCondition</c> defines a condition, when true, allows the <c>Action</c> to execute its <c>ActionCommands</c>.
/// <para>Conditions are defined in the <c>ActionConditions</c> enum.</para>
/// </summary>
public class ActionCondition : BaseGameObject
{
    private ActionConditions _condition;
    private int _objectId;

    /// <summary>
    /// Gets or sets which condition to evaluate. Defined in the <c>ActionConditions</c> enum.
    /// </summary>
    public ActionConditions Condition
    {
        get => _condition;
        set
        {
            if (_condition != value)
            {
                _condition = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets the object this condition evaluates against. Its meaning depends on the
    /// <c>Condition</c>: an <c>Item.Id</c>, a <c>Room.Id</c>, a flag id, or a counter value.
    /// </summary>
    public int ObjectId
    {
        get => _objectId;
        set
        {
            if (_objectId != value)
            {
                _objectId = value;
                OnPropertyChanged();
            }
        }
    }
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
    /// <summary>
    /// The player has the Item, defined in <c>ActionCondition.ObjectId</c>, or the Item is in the current Room.
    /// </summary>
    PlayerHasItemOrItemInRoom = 3,
    /// <summary>
    /// The player is in the Room, defined in <c>ActionCondition.ObjectId</c>.
    /// </summary>
    PlayerInRoom = 4,
    /// <summary>
    /// The player is not in the same Room as the Item, defined in <c>ActionCondition.ObjectId</c>.
    /// </summary>
    PlayerNotInRoomWithItem = 5,
    /// <summary>
    /// The player does not have the Item, defined in <c>ActionCondition.ObjectId</c>, in inventory.
    /// </summary>
    PlayerDoesNotHaveItem = 6,
    /// <summary>
    /// The player is not in the Room, defined in <c>ActionCondition.ObjectId</c>.
    /// </summary>
    PlayerNotInRoom = 7,
    /// <summary>
    /// The flag, defined in <c>ActionCondition.ObjectId</c>, is set for the player.
    /// </summary>
    FlagIsSet = 8,
    /// <summary>
    /// The flag, defined in <c>ActionCondition.ObjectId</c>, is not set for the player.
    /// </summary>
    FlagIsClear = 9,
    /// <summary>
    /// The player is carrying at least one Item.
    /// </summary>
    PlayerHasAnyItems = 10,
    /// <summary>
    /// The player is carrying no Items.
    /// </summary>
    PlayerHasNoItems = 11,
    /// <summary>
    /// The Item, defined in <c>ActionCondition.ObjectId</c>, is neither in the player's inventory nor in the current Room.
    /// </summary>
    ItemIsUnavailable = 12,
    /// <summary>
    /// The Item, defined in <c>ActionCondition.ObjectId</c>, is not in the store Room (Room Id 0).
    /// </summary>
    ItemIsNotInStoreRoom = 13,
    /// <summary>
    /// The Item, defined in <c>ActionCondition.ObjectId</c>, is in the store Room (Room Id 0).
    /// </summary>
    ItemIsInStoreRoom = 14,
    /// <summary>
    /// The player's counter is less than or equal to the value in <c>ActionCondition.ObjectId</c>.
    /// </summary>
    CounterIsLessThanOrEqualTo = 15,
    /// <summary>
    /// The player's counter is greater than the value in <c>ActionCondition.ObjectId</c>.
    /// </summary>
    CounterIsGreaterThan = 16,
    /// <summary>
    /// The Item, defined in <c>ActionCondition.ObjectId</c>, is in its original Room.
    /// </summary>
    ItemIsInOriginalRoom = 17,
    /// <summary>
    /// The Item, defined in <c>ActionCondition.ObjectId</c>, is not in its original Room.
    /// </summary>
    ItemIsNotInOriginalRoom = 18,
    /// <summary>
    /// The player's counter is equal to the value in <c>ActionCondition.ObjectId</c>.
    /// </summary>
    CounterIsEqualTo = 19,
}

/// <summary>
/// Enumeration of available commands to use within an <c>Action</c>.
/// </summary>
public enum ActionCommands
{
    /// <summary>
    /// No command; does nothing.
    /// </summary>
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
    /// <summary>
    /// Takes the Item, defined in <c>ActionCommand.ObjectId</c>, into the player's inventory.
    /// </summary>
    GetItem = 52,
    /// <summary>
    /// Drops the Item, defined in <c>ActionCommand.ObjectId</c>, into the current Room.
    /// </summary>
    DropItem = 53,
    /// <summary>
    /// Moves the player to the Room, defined in <c>ActionCommand.ObjectId</c>, without describing it.
    /// </summary>
    GoToRoom = 54,
    /// <summary>
    /// Moves the Item, defined in <c>ActionCommand.ObjectId</c>, to the store Room (Room Id 0).
    /// </summary>
    MoveItemToStoreRoom = 55,
    /// <summary>
    /// Turns on darkness for the player.
    /// </summary>
    SetDarkness = 56,
    /// <summary>
    /// Turns off darkness for the player.
    /// </summary>
    ClearDarkness = 57,
    /// <summary>
    /// Sets the flag, defined in <c>ActionCommand.ObjectId</c>, for the player.
    /// </summary>
    SetFlag = 58,
    /// <summary>
    /// Moves the Item, defined in <c>ActionCommand.ObjectId</c>, to the store Room (Room Id 0) without showing its description.
    /// </summary>
    MoveItemToStoreRoomAndSuppressDescription = 59,
    /// <summary>
    /// Clears the flag, defined in <c>ActionCommand.ObjectId</c>, for the player.
    /// </summary>
    ClearFlag = 60,
    /// <summary>
    /// Ends the game: clears darkness, shows the current Room, and quits.
    /// </summary>
    Die = 61,
    /// <summary>
    /// Moves the Item, defined in <c>ActionCommand.ObjectId</c>, to the Room, defined in <c>ActionCommand.Parameter2</c>.
    /// </summary>
    MoveItemToRoom = 62,
    /// <summary>
    /// Ends the game immediately.
    /// </summary>
    Finish = 63,
    /// <summary>
    /// Displays the current Room.
    /// </summary>
    DisplayRoom = 64,
    /// <summary>
    /// Displays the player's score.
    /// </summary>
    DisplayScore = 65,
    /// <summary>
    /// Displays the player's inventory.
    /// </summary>
    DisplayInventory = 66,
    /// <summary>
    /// Sets flag 0 for the player.
    /// </summary>
    SetFlagZero = 67,
    /// <summary>
    /// Clears flag 0 for the player.
    /// </summary>
    ClearFlagZero = 68,
    /// <summary>
    /// Refills the lamp: clears the out-of-fuel flag and gives the lamp back to the player if it exists.
    /// </summary>
    RefillLight = 69,
    /// <summary>
    /// Reserved; currently does nothing.
    /// </summary>
    ClearScreen = 70,
    /// <summary>
    /// Saves the game. Requires a configured save destination.
    /// </summary>
    SaveGame = 71,
    /// <summary>
    /// Exchanges the locations of the Items, defined in <c>ActionCommand.ObjectId</c> and <c>ActionCommand.Parameter2</c>.
    /// </summary>
    ExchangeItemRooms = 72,
    /// <summary>
    /// Reserved for chaining further actions; currently does nothing.
    /// </summary>
    ContinueActions = 73,
    /// <summary>
    /// Takes the Item, defined in <c>ActionCommand.ObjectId</c>, into the player's inventory even if it cannot normally be taken.
    /// </summary>
    AlwaysGetItem = 74,
    /// <summary>
    /// Moves the Item, defined in <c>ActionCommand.Parameter2</c>, to wherever the Item, defined in <c>ActionCommand.ObjectId</c>, is.
    /// </summary>
    PutItemWhereOtherItemIs = 75,
    /// <summary>
    /// Displays the current Room using its alternate description.
    /// </summary>
    DisplayRoomAlternate = 76,
    /// <summary>
    /// Decrements the player's counter by one.
    /// </summary>
    DecrementCounter = 77,
    /// <summary>
    /// Displays the player's counter value.
    /// </summary>
    DisplayCounter = 78,
    /// <summary>
    /// Sets the player's counter to the value in <c>ActionCommand.ObjectId</c>.
    /// </summary>
    SetCounter = 79,
    /// <summary>
    /// Swaps the player's current Room with the first alternate room register.
    /// </summary>
    ExchangeRoomWithStore = 80,
    /// <summary>
    /// Swaps the player's counter with the counter register, defined in <c>ActionCommand.ObjectId</c>.
    /// </summary>
    ExchangeCounter = 81,
    /// <summary>
    /// Adds the value in <c>ActionCommand.ObjectId</c> to the player's counter.
    /// </summary>
    IncrementCounter = 82,
    /// <summary>
    /// Subtracts the value in <c>ActionCommand.ObjectId</c> from the player's counter.
    /// </summary>
    SubtractFromCounter = 83,
    /// <summary>
    /// Writes the trigger Noun's name to the output without a newline.
    /// </summary>
    SayNoun = 84,
    /// <summary>
    /// Writes the trigger Noun's name to the output followed by a newline.
    /// </summary>
    SayNounAndNewLine = 85,
    /// <summary>
    /// Writes an empty line to the output.
    /// </summary>
    NewLine = 86,
    /// <summary>
    /// Swaps the player's current Room with the alternate room register, defined in <c>ActionCommand.ObjectId</c>.
    /// </summary>
    ExchangeRoomRegister = 87,
    /// <summary>
    /// Pauses the game for one second.
    /// </summary>
    Delay = 88,

    /// <summary>
    /// Runs the engine's built-in drop processing against the trigger Noun.
    /// </summary>
    ProcessDrop = 100,
    /// <summary>
    /// Runs the engine's built-in go/direction processing against the trigger Noun.
    /// </summary>
    ProcessGo = 101,
    /// <summary>
    /// Runs the engine's built-in help display.
    /// </summary>
    ProcessHelp = 102,
    /// <summary>
    /// Runs the engine's built-in look processing against the trigger Noun.
    /// </summary>
    ProcessLook = 103,
    /// <summary>
    /// Runs the engine's built-in score display.
    /// </summary>
    ProcessScore = 104,
    /// <summary>
    /// Runs the engine's built-in take processing against the trigger Noun.
    /// </summary>
    ProcessTake = 105,
    /// <summary>
    /// Runs the engine's built-in quit processing, shows the score, and ends the game.
    /// </summary>
    ProcessQuit = 106
}
