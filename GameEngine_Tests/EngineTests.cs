using GameEngine;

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