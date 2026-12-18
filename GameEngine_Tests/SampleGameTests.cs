using GameEngine.GameData;
using GameEngine.Utilities;

namespace GameEngine_Tests;

[TestClass]
[DoNotParallelize]
public class SampleGameTests
{
    [TestMethod]
    public void OriginalTreasureRouteStillWins()
    {
        var state = LoadSample();

        Run(state, "climb tree");
        Assert.AreEqual(0, state.PlayerData.CurrentRoomId);
        Run(state, "north");
        Run(state, "climb tree");
        Assert.AreEqual(3, state.PlayerData.CurrentRoomId);
        Run(state, "take egg");
        Run(state, "down");
        Run(state, "east");
        Run(state, "east");
        Run(state, "drop egg");

        var score = Run(state, "score");
        Assert.IsTrue(score.Quit);
        StringAssert.Contains(score.Output, "CONGRATULATIONS!!! YOU WIN!!!");
    }

    [TestMethod]
    public void FeatherInteractionRequiresTreeAndCanOnlyBeShakenLooseOnce()
    {
        var state = LoadSample();

        StringAssert.Contains(Run(state, "shake tree").Output, "The tree is not here.");
        Assert.IsFalse(state.PlayerData.Flags.Contains(1));
        Assert.AreEqual(0, state.PlayerData.Counter);
        Assert.IsTrue(state.GameData.Rooms.Single(room => room.Id == 3).ContainedItemIds.Contains(4));

        Run(state, "north");
        StringAssert.Contains(Run(state, "shake tree").Output, "A soft feather falls from the tree.");
        Assert.IsTrue(state.PlayerData.Flags.Contains(1));
        Assert.AreEqual(1, state.PlayerData.Counter);
        Assert.IsTrue(state.GameData.Rooms.Single(room => room.Id == 2).ContainedItemIds.Contains(4));
        Assert.IsFalse(state.GameData.Rooms.Single(room => room.Id == 3).ContainedItemIds.Contains(4));

        StringAssert.Contains(Run(state, "shake tree").Output, "already shaken");
        Assert.AreEqual(1, state.PlayerData.Counter);
        Assert.AreEqual(1, state.GameData.Rooms.Single(room => room.Id == 2).ContainedItemIds.Count(id => id == 4));
    }

    [TestMethod]
    public void OfferingFeatherRequiresAllConditionsAndResetsInteraction()
    {
        var state = LoadSample();
        Run(state, "north");
        Run(state, "shake tree");
        StringAssert.Contains(Run(state, "offer feather").Output, "carry the feather");
        Run(state, "take feather");
        StringAssert.Contains(Run(state, "offer feather").Output, "treasure room");
        Assert.IsTrue(state.PlayerData.ItemInventory.Contains(4));
        Run(state, "east");
        Run(state, "east");
        StringAssert.Contains(Run(state, "offer feather").Output, "You offer the feather in the treasure room.");
        Assert.IsFalse(state.PlayerData.ItemInventory.Contains(4));
        Assert.IsTrue(state.GameData.Rooms.Single(room => room.Id == 1).ContainedItemIds.Contains(4));
        Assert.IsFalse(state.PlayerData.Flags.Contains(1));
        Assert.AreEqual(0, state.PlayerData.Counter);
        StringAssert.Contains(Run(state, "offer feather").Output, "carry the feather");

        Run(state, "west");
        Run(state, "west");
        StringAssert.Contains(Run(state, "shake tree").Output, "no feather in the tree");
        Assert.IsTrue(state.GameData.Rooms.Single(room => room.Id == 1).ContainedItemIds.Contains(4));
    }

    [TestMethod]
    public void FeatherFoundInTreeCannotBeOfferedBeforeShaking()
    {
        var state = LoadSample();
        Run(state, "north");
        Run(state, "climb tree");
        Run(state, "take feather");
        Run(state, "down");
        StringAssert.Contains(Run(state, "shake tree").Output, "no feather in the tree");
        Assert.IsTrue(state.PlayerData.ItemInventory.Contains(4));
        Run(state, "east");
        Run(state, "east");

        StringAssert.Contains(Run(state, "offer feather").Output, "First shake the feather");
        Assert.IsTrue(state.PlayerData.ItemInventory.Contains(4));
    }

    [TestMethod]
    public void OfferingFeatherRequiresPositiveCounter()
    {
        var state = LoadSample();
        Run(state, "north");
        Run(state, "shake tree");
        Run(state, "take feather");
        Run(state, "east");
        Run(state, "east");
        state.PlayerData.Counter = 0;

        StringAssert.Contains(Run(state, "offer feather").Output, "First shake the feather");
        Assert.IsTrue(state.PlayerData.ItemInventory.Contains(4));
        Assert.IsTrue(state.PlayerData.Flags.Contains(1));
    }

    private static GameState LoadSample()
    {
        var state = new GameState();
        state.GameData.Load("", Path.Combine(AppContext.BaseDirectory, "sample_game", "sample_game.gge"));
        state.PlayerData.CurrentRoomId = state.GameData.StartingRoomId;
        return state;
    }

    private static (bool Quit, string Output) Run(GameState state, string input)
    {
        var originalOutput = Console.Out;
        using var output = new StringWriter();
        try
        {
            Console.SetOut(output);
            var (verb, noun) = Parser.GetWordsFromInput(InputFormatter.CleanPlayerInput(input), state.GameData.Words);
            bool quit = new Processor().ProcessWords(verb, noun, state);
            return (quit, output.ToString().Trim());
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
    }
}
