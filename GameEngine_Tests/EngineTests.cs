using System.Text.Json;
using GameEngine;
using GameEngine.GameData;

namespace GameEngine_Tests;

[TestClass]
[DoNotParallelize]
public class EngineTests
{
    private static readonly string SampleGamePath =
        Path.Combine(AppContext.BaseDirectory, "sample_game", "sample_game.gge");

    [TestMethod]
    public void ConstructorRejectsNullOutput()
    {
        Assert.ThrowsException<ArgumentNullException>(() => new Engine(null!));
    }

    [TestMethod]
    public void GameLoopFailsWhenNoArgumentsAreProvided()
    {
        var output = new RecordingGameOutput();
        int exitCode = RunGameLoop(output, Array.Empty<string>(), Enumerable.Empty<string>());

        Assert.AreEqual(1, exitCode);
        StringAssert.Contains(output.Text, Constants.GetLoadingText());
        StringAssert.Contains(output.Text, "<game_db_name> is required!");
    }

    [TestMethod]
    public void GameLoopLoadsSampleGameAndQuits()
    {
        var output = new RecordingGameOutput();
        var promptWriter = new StringWriter();
        // The blank line exercises the empty-input retry loop before a real command.
        int exitCode = RunGameLoop(output, new[] { SampleGamePath }, new[] { "", "look", "quit" }, promptWriter);

        Assert.AreEqual(0, exitCode);
        // The prompt goes to the real console (redirected here), not through IGameOutput.
        StringAssert.Contains(promptWriter.ToString(), Constants.INPUT_PROMPT);
        StringAssert.Contains(output.Text, "Such a quiter. BOOOOOOOO!");
    }

    [TestMethod]
    public void GameLoopRestoresSavedGameState()
    {
        // Build a save file from a freshly loaded sample game with the player moved to room 3.
        string savePath = Path.Combine(Path.GetTempPath(), $"engine_test_save_{Guid.NewGuid():N}.gges");
        try
        {
            var state = new GameState();
            state.GameData.Load("", SampleGamePath);
            state.PlayerData.CurrentRoomId = 3;
            // GameState has no Save method; serialize it the way GameState.Load reads it.
            File.WriteAllText(savePath, JsonSerializer.Serialize(state));

            var output = new RecordingGameOutput();
            int exitCode = RunGameLoop(output, new[] { SampleGamePath, savePath }, new[] { "quit" });

            Assert.AreEqual(0, exitCode);
            // Room 3's description should appear in the forced initial Look.
            string roomThreeDescription = state.GameData.Rooms.Single(r => r.Id == 3).Description;
            StringAssert.Contains(output.Text, roomThreeDescription);
        }
        finally
        {
            File.Delete(savePath);
        }
    }

    /// <summary>
    /// Runs <see cref="Engine.GameLoop"/> with console input and output redirected.
    /// Anything written directly to the console (e.g. the input prompt) lands in <paramref name="consoleWriter"/>.
    /// </summary>
    private static int RunGameLoop(IGameOutput output, string[] args, IEnumerable<string> inputLines, StringWriter? consoleWriter = null)
    {
        TextWriter originalOut = Console.Out;
        TextReader originalIn = Console.In;
        try
        {
            Console.SetOut(consoleWriter ?? new StringWriter());
            Console.SetIn(new StringReader(string.Join(Environment.NewLine, inputLines)));
            return new Engine(output).GameLoop(args);
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetIn(originalIn);
        }
    }
}