using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GameEngine.GameData;

internal class Player
{
    int _currentRoomId;
    /// <summary>
    /// Gets or sets the <c>Room.Id</c> where the Player currently is.
    /// </summary>
    public int CurrentRoomId
    {
        get { return _currentRoomId; }
        set
        {
            if (value != Constants.ROOM_ID_UNSET)
            {
                AddVisitedRoom(value);
            }
            _currentRoomId = value;
        }
    }

    /// <summary>
    /// Gets a collection of <c>Item.Id</c> of what the <c>Player</c> is carrying.
    /// </summary>
    [JsonInclude]
    public List<int> ItemInventory { get; set; }

    /// <summary>
    /// Gets a list of <c>Room.Ids</c> where the <c>Player</c> has already visited.
    /// </summary>
    [JsonInclude]
    public List<int> VisitedRoomIds { get; set; }

    /// <summary>
    /// Gets or sets the set of flag ids that are active for the player.
    /// </summary>
    [JsonInclude]
    public HashSet<int> Flags { get; set; }

    /// <summary>
    /// Gets or sets the player's counter value, used by counter conditions and commands.
    /// </summary>
    public int Counter { get; set; }

    /// <summary>
    /// Gets the registers that store and restore counter values via the ExchangeCounter command.
    /// </summary>
    [JsonInclude]
    public List<int> AlternateCounters { get; set; }

    /// <summary>
    /// Gets the registers that store and restore room locations via the ExchangeRoomRegister command.
    /// </summary>
    [JsonInclude]
    public List<int> AlternateRooms { get; set; }

    public Player()
    {
        CurrentRoomId = Constants.ROOM_ID_UNSET;
        ItemInventory = new List<int>();
        VisitedRoomIds = new List<int>();
        Flags = new HashSet<int>();
        AlternateCounters = new List<int>(new int[9]);
        AlternateRooms = Enumerable.Repeat(Constants.ROOM_ID_UNSET, 6).ToList();
    }

    private void AddVisitedRoom(int visitedRoomId)
    {
        if (!HasAlreadyVisitedRoom(visitedRoomId))
        {
            VisitedRoomIds.Add(visitedRoomId);
        }
    }

    internal bool HasAlreadyVisitedRoom(int roomId)
    {
        bool hasVisited = VisitedRoomIds.Contains(roomId);

        return hasVisited;
    }
}
