using System.Text.Json;
using System.Text.Json.Serialization;

namespace GameEngine.GameData;

internal class GameState
{
    [JsonInclude]
    public GameDatabase GameData { get; set; }

    [JsonInclude]
    public Player PlayerData { get; set; }

    public GameState()
    {
        GameData = new GameDatabase();
        PlayerData = new Player();
    }

    public void Load(string saveDirectory, string databaseFileName, bool debug = false, IGameOutput? output = null)
    {
        string fileFullPath = Path.Join(saveDirectory, databaseFileName);
        string gameStateJson = File.ReadAllText(fileFullPath);
        var loadedState = JsonSerializer.Deserialize<GameState>(gameStateJson);

        if (loadedState == null)
        {
            throw new InvalidOperationException($"Unable to load a valid game state from '{fileFullPath}'.");
        }

        if (debug)
        {
            output ??= new ConsoleGameOutput();
            output.WriteLine();
            output.WriteLine($"Game State Loaded: {loadedState.GameData.Name}");
            output.WriteLine($"  Player Room: {loadedState.PlayerData.CurrentRoomId}");
            output.WriteLine($"  Inventory Count: {loadedState.PlayerData.ItemInventory.Count}");
            output.WriteLine($"  Visited Rooms: {loadedState.PlayerData.VisitedRoomIds.Count}");
        }

        GameData = loadedState.GameData ?? new GameDatabase();
        PlayerData = loadedState.PlayerData ?? new Player();
    }
}
