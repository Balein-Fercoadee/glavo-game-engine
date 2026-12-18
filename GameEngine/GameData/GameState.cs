namespace GameEngine.GameData;

/// <summary>
/// Holds the mutable game data and player state for a running game session.
/// </summary>
internal class GameState
{
    public GameDatabase GameData { get; set; }

    public Player PlayerData { get; set; }

    public GameState()
    {
        GameData = new GameDatabase();
        PlayerData = new Player();
    }
}
