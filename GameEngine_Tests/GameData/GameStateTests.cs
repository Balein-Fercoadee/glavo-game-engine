using GameEngine.GameData;

namespace GameEngine_Tests.GameData;

[TestClass]
public class GameStateTests
{
    [TestMethod]
    public void ConstructorInitializesGameDataAndPlayerData()
    {
        GameState gameState = new();

        Assert.IsNotNull(gameState.GameData);
        Assert.IsNotNull(gameState.PlayerData);
    }
}