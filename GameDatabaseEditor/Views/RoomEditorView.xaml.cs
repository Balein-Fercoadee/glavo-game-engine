using GameEngine.GameData;

namespace GameDatabaseEditor.Views;

public partial class RoomEditorView : ContentView
{
    private Room? _editedRoom;
    private List<Room> _rooms = new();

    /// <summary>
    /// Gets or sets the <c>Room</c> to be added/edited.
    /// </summary>
    public Room? EditedRoom
    {
        get { return _editedRoom; }
        set
        {
            _editedRoom = value;
            this.BindingContext = _editedRoom;
        }
    }

    /// <summary>
    /// Gets or sets the collection of Rooms shown in the editor, including an "Unset" entry.
    /// </summary>
    public IEnumerable<Room>? Rooms
    {
        get { return _rooms; }
        set
        {
            var roomList = SetupRoomCollection(value);
            _rooms = roomList;
            SetRoomItemsSource();
        }
    }

    /// <summary>
    /// Gets or sets the collection of Items available to the editor.
    /// </summary>
    public IEnumerable<Item>? Items { get; set; }

    public RoomEditorView()
    {
        InitializeComponent();
    }

    private List<Room> SetupRoomCollection(IEnumerable<Room>? rooms)
    {
        List<Room> roomList = new List<Room>();

        roomList.Add(new Room() { Id = -1, Name = "Unset" });
        if (rooms != null && rooms.Any())
        {
            roomList.AddRange(rooms);
        }

        return roomList;
    }

    private void SetRoomItemsSource()
    {
        pckDownExitRoomId.ItemsSource = _rooms;
        pckEastExitRoomId.ItemsSource = _rooms;
        pckNorthExitRoomId.ItemsSource = _rooms;
        pckSouthExitRoomId.ItemsSource = _rooms;
        pckUpExitRoomId.ItemsSource = _rooms;
        pckWestExitRoomId.ItemsSource = _rooms;
    }
}