using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GameEngine.GameData;

/// <summary>
/// Holds all of the game's data in memory and is what is saved to and loaded from a <c>.gge</c> file.
/// </summary>
public class GameDatabase : BaseGameObject
{
    private string _description;
    private string _name;
    private int _startingRoomId;
    private int _treasureRoomId;

    /// <summary>
    /// Gets or sets the name of the Game.
    /// </summary>
    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            _name = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets the description of the Game.
    /// <para>The description will be displayed once the Game is loaded
    /// and before the first <c>Room</c> is displayed.</para>
    /// </summary>
    public string Description
    {
        get
        {
            return _description;
        }
        set
        {
            _description = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets the <c>Room.Id</c> where the <c>Player</c> will start the Game.
    /// </summary>
    public int StartingRoomId
    {
        get
        {
            return _startingRoomId;
        }
        set
        {
            _startingRoomId = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets the <c>Room.Id</c> where <c>Items</c> need to be placed
    /// in order to be scored.
    /// </summary>
    public int TreasureRoomId
    {
        get
        {
            return _treasureRoomId;
        }
        set
        {
            _treasureRoomId = value;
            OnPropertyChanged();
        }
    }

    private ObservableCollection<Action> _actions = new();
    private ObservableCollection<Item> _items = new();
    private ObservableCollection<Message> _messages = new();
    private ObservableCollection<Room> _rooms = new();
    private ObservableCollection<Word> _words = new();

    /// <summary>
    /// Gets a collection of <c>Actions</c> available in the game.
    /// </summary>
    [JsonInclude]
    public ObservableCollection<Action> Actions
    {
        get => _actions;
        set
        {
            if (!ReferenceEquals(_actions, value))
            {
                _actions = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets a collection of <c>Items</c> available in the game.
    /// </summary>
    [JsonInclude]
    public ObservableCollection<Item> Items
    {
        get => _items;
        set
        {
            if (!ReferenceEquals(_items, value))
            {
                _items = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets a collection of <c>Messages</c> available in the game.
    /// </summary>
    [JsonInclude]
    public ObservableCollection<Message> Messages
    {
        get => _messages;
        set
        {
            if (!ReferenceEquals(_messages, value))
            {
                _messages = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets a collection of <c>Rooms</c> available in the game.
    /// </summary>
    [JsonInclude]
    public ObservableCollection<Room> Rooms
    {
        get => _rooms;
        set
        {
            if (!ReferenceEquals(_rooms, value))
            {
                _rooms = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets a collection of <c>Words</c> available in the game.
    /// </summary>
    [JsonInclude]
    public ObservableCollection<Word> Words
    {
        get => _words;
        set
        {
            if (!ReferenceEquals(_words, value))
            {
                _words = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets all <c>Words</c> that are nouns.
    /// </summary>
    [JsonIgnore]
    internal IEnumerable<Word> Nouns
    {
        get { return Words.Where(w => w.WordType == WordTypes.Noun); }
    }

    /// <summary>
    /// Gets all <c>Words</c> that are verbs.
    /// </summary>
    [JsonIgnore]
    internal IEnumerable<Word> Verbs
    {
        get { return Words.Where(w => w.WordType == WordTypes.Verb); }
    }

    public GameDatabase()
    {
        _description = string.Empty;
        _name = string.Empty;
        StartingRoomId = Constants.ROOM_ID_UNSET;
        TreasureRoomId = Constants.ROOM_ID_UNSET;

    }

    /// <summary>
    /// Save the <c>GameDatabase</c> object to a JSON file.
    /// </summary>
    /// <param name="saveDirectory">The directory to save file.</param>
    /// <param name="databaseFileName">The file name for the database.</param>
    /// <param name="debug">Whether to write the serialized database to the console.</param>
    /// <param name="output">The output surface for debug statements. Defaults to the console.</param>
    public void Save(string saveDirectory, string databaseFileName, bool debug = false, IGameOutput? output = null)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string gameDatabaseJson = JsonSerializer.Serialize(this, options);
        string fileFullPath = Path.Join(saveDirectory, databaseFileName);

        if (debug)
        {
            (output ?? new ConsoleGameOutput()).WriteLine(gameDatabaseJson);
        }

        File.WriteAllText(fileFullPath, gameDatabaseJson);
    }

    /// <summary>
    /// Load the <c>GameDatabase</c> object from a JSON file.
    /// </summary>
    /// <param name="saveDirectory">The directory to load the file from.</param>
    /// <param name="databaseFileName">The file name for the database.</param>
    /// <param name="debug">Whether to write a summary of the loaded database to the console.</param>
    /// <param name="output">The output surface for debug statements. Defaults to the console.</param>
    public void Load(string saveDirectory, string databaseFileName, bool debug = false, IGameOutput? output = null)
    {
        string fileFullPath = Path.Join(saveDirectory, databaseFileName);
        string gameDatabaseJson = File.ReadAllText(fileFullPath);
        var loadedDatabase = JsonSerializer.Deserialize<GameDatabase>(gameDatabaseJson);

        if (loadedDatabase != null && debug)
        {
            output ??= new ConsoleGameOutput();
            output.WriteLine();
            output.WriteLine($"Game Database Name: {loadedDatabase.Name}");
            output.WriteLine($"  Game Description: {loadedDatabase.Description}");
            output.WriteLine($"  Starting Room Id: {loadedDatabase.StartingRoomId}");
            output.WriteLine($"      # of Actions: {loadedDatabase.Actions.Count}");
            output.WriteLine($"        # of Items: {loadedDatabase.Items.Count}");
            output.WriteLine($"     # of Messages: {loadedDatabase.Messages.Count}");
            output.WriteLine($"        # of Rooms: {loadedDatabase.Rooms.Count}");
            output.WriteLine($"        # of Words: {loadedDatabase.Words.Count}");
        }

        if (loadedDatabase != null)
        {
            Description = loadedDatabase.Description;
            Name = loadedDatabase.Name;
            StartingRoomId = loadedDatabase.StartingRoomId;
            TreasureRoomId = loadedDatabase.TreasureRoomId;

            Actions = loadedDatabase.Actions;
            Items = loadedDatabase.Items;
            Messages = loadedDatabase.Messages;
            Rooms = loadedDatabase.Rooms;
            Words = loadedDatabase.Words;

            foreach (var item in Items)
            {
                item.OriginalRoomId = Rooms
                    .FirstOrDefault(room => room.ContainedItemIds.Contains(item.Id))?.Id
                    ?? Constants.ROOM_ID_UNSET;
            }
        }
    }
}
