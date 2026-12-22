namespace GameEngine.GameData;

/// <summary>
/// A thing that the player can interact with. Sometimes they can take them with.
/// </summary>
public class Item : BaseGameObject, IIdentifiable
{
    private bool _canTake;
    private bool _isTreasure;
    private string _description = string.Empty;
    private string _name = string.Empty;
    private string _shortName = string.Empty;

    /// <summary>
    /// Gets or sets whether the item can be taken by the Player.
    /// <para>Typically, items that can't be taken are features of the <c>Room</c>.
    /// </para>
    /// </summary>
    public bool CanTake
    {
        get => _canTake;
        set
        {
            if (_canTake != value)
            {
                _canTake = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets the internal ID of the Item. Players never know about these.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the <c>Room.Id</c> where the Item started. A value of -1 means unset.
    /// </summary>
    public int OriginalRoomId { get; set; } = Constants.ROOM_ID_UNSET;

    /// <summary>
    /// Gets or sets whether the <c>Item</c> is a treasure.
    /// </summary>
    /// <remarks>
    /// Treasure <c>Items</c> are meant to be collected and placed in a <c>Room</c> to score or complete the game.
    /// </remarks>
    public bool IsTreasure
    {
        get => _isTreasure;
        set
        {
            if (_isTreasure != value)
            {
                _isTreasure = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets the description of the <c>Item</c>.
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
    /// Gets or sets the name of the <c>Item</c>.
    /// </summary>
    public string Name
    {
        get => _name;
        set
        {
            if (_name != value)
            {
                _name = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets the short name of the <c>Item</c>.
    /// <para>The short name is what the Parser and Processor understand.
    /// </para>
    /// </summary>
    public string ShortName
    {
        get => _shortName;
        set
        {
            if (_shortName != value)
            {
                _shortName = value;
                OnPropertyChanged();
            }
        }
    }

    public Item()
    {
    }
}