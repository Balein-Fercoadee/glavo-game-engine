using GameEngine;

namespace GameEngine_Tests;

[TestClass]
public class EngineSetupTests
{
    /// <summary>
    /// Test Setup when an empty args array is passed.
    /// </summary>
    [TestMethod]
    public void ArgsEmpty()
    {
        string[] args = new string[0];

        var result = EngineSetup.StartSetup(args);

        Assert.IsTrue(!result.SetupSuccessful);
        Assert.IsTrue(result.ErrorMessages.Count == 1);
        Assert.IsTrue(result.ErrorMessages[0].Equals("<game_db_name> is required!"));
    }

    /// <summary>
    /// Test when a good path to a game file is passed.
    /// </summary>
    [TestMethod]
    public void ArgsWithGoodGameFileLocation()
    {
        string gameLocation = @"test_data/fake_game.gge";
        string[] args = new string[1];
        args[0] = gameLocation;

        var result = EngineSetup.StartSetup(args);
        Assert.IsTrue(result.SetupSuccessful);
        Assert.AreEqual(gameLocation, result.GameDatabaseFilePath);
        Assert.IsTrue(result.ErrorMessages.Count == 0);
    }

    /// <summary>
    /// Test when a bad path to a game file is passed
    /// </summary>
    [TestMethod]
    public void ArgsWithBadGameFileLocation()
    {
        string gameLocation = @"test_data/bad_fake_game.gge";
        string[] args = new string[1];
        args[0] = gameLocation;

        var result = EngineSetup.StartSetup(args);
        Assert.IsTrue(!result.SetupSuccessful);
        Assert.IsTrue(result.ErrorMessages.Count == 1);

    }

    /// <summary>
    /// Test when an unexpected extra argument is passed after the game file path.
    /// </summary>
    [TestMethod]
    public void ArgsWithUnexpectedExtraArgument()
    {
        string gameLocation = @"test_data/fake_game.gge";
        string[] args = new string[2];
        args[0] = gameLocation;
        args[1] = "stray_argument";

        var result = EngineSetup.StartSetup(args);
        Assert.IsTrue(!result.SetupSuccessful);
        Assert.IsTrue(result.ErrorMessages.Count == 1);
    }

    /// <summary>
    /// Test when the debug flag (-d) is passed.
    /// </summary>
    [TestMethod]
    public void ArgsWithDebugFlag()
    {
        string gameLocation = @"test_data/fake_game.gge";
        string[] args = new string[2];
        args[0] = gameLocation;
        args[1] = "-d";

        var result = EngineSetup.StartSetup(args);
        Assert.IsTrue(result.SetupSuccessful);
        Assert.AreEqual(gameLocation, result.GameDatabaseFilePath);
        Assert.IsTrue(result.OutputDebugStatements);
        Assert.IsTrue(result.ErrorMessages.Count == 0);
    }

    /// <summary>
    /// Test when a bad flag is passed.
    /// </summary>
    [TestMethod]
    public void ArgsWithBadFlag()
    {
        string gameLocation = @"test_data/fake_game.gge";
        string[] args = new string[2];
        args[0] = gameLocation;
        args[1] = "-!";

        var result = EngineSetup.StartSetup(args);
        Assert.IsTrue(!result.SetupSuccessful);
        Assert.IsTrue(result.ErrorMessages.Count == 1);
    }
}