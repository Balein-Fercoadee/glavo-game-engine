using GameEngine;
using GameEngine.GameData;
using GameEngine.Utilities;

namespace GameEngine_Tests;

/// <summary>
/// Debug harness that plays commands and prints full state after each one.
/// Used to diagnose regression game test failures without guessing.
/// </summary>
[TestClass]
[DoNotParallelize]
public class DebugHarness
{
    private static GameState LoadGame()
    {
        var state = new GameState();
        state.GameData.Load(@"test_data\", "regression_game.gge");
        state.PlayerData.CurrentRoomId = state.GameData.StartingRoomId;
        return state;
    }

    private static string Run(GameState state, string input)
    {
        var output = new RecordingGameOutput();
        var (verb, noun) = Parser.GetWordsFromInput(InputFormatter.CleanPlayerInput(input), state.GameData.Words);
        new Processor(output).ProcessWords(verb, noun, state);
        return output.Text.Trim();
    }

    private static void PrintState(GameState state, string label)
    {
        var p = state.PlayerData;
        Console.WriteLine($"--- {label} ---");
        Console.WriteLine($"  Room: {p.CurrentRoomId}, Counter: {p.Counter}");
        Console.WriteLine($"  Inventory: [{string.Join(", ", p.ItemInventory)}]");
        Console.WriteLine($"  Flags: [{string.Join(", ", p.Flags)}]");
    }

    [TestMethod]
    public void TraceLeverCounter()
    {
        var state = LoadGame();
        PrintState(state, "START");

        Console.WriteLine($"\n> pull lever (at gate)");
        var out1 = Run(state, "pull lever");
        Console.WriteLine($"  Output: {out1}");
        PrintState(state, "after pull@gate");

        Console.WriteLine($"\n> east");
        Run(state, "east");
        PrintState(state, "after east");

        Console.WriteLine($"\n> east");
        Run(state, "east");
        PrintState(state, "after east (control room)");

        Console.WriteLine($"\n> pull lever (1st)");
        var out2 = Run(state, "pull lever");
        Console.WriteLine($"  Output: {out2}");
        PrintState(state, "after pull#1");

        Console.WriteLine($"\n> pull lever (2nd)");
        var out3 = Run(state, "pull lever");
        Console.WriteLine($"  Output: {out3}");
        PrintState(state, "after pull#2");

        Console.WriteLine($"\n> pull lever (3rd)");
        var out4 = Run(state, "pull lever");
        Console.WriteLine($"  Output: {out4}");
        PrintState(state, "after pull#3");
    }

    [TestMethod]
    public void TraceSecretDoor()
    {
        var state = LoadGame();

        // Get key and open vault first
        Run(state, "east"); Run(state, "east"); Run(state, "east");
        PrintState(state, "after 3x east (should be storage)");
        
        Run(state, "search under rug");
        Run(state, "take key");
        PrintState(state, "after search+take");
        
        Run(state, "west"); 
        PrintState(state, "after 1x west (should be control room with lever)");
        
        Console.WriteLine("\n> pull lever");
        var out1 = Run(state, "pull lever");
        Console.WriteLine($"  Output: {out1}");
        PrintState(state, "after pull lever");

        // Go to gallery
        Run(state, "east"); Run(state, "east"); Run(state, "east");
        PrintState(state, "in gallery");

        Console.WriteLine($"\n> open secret door");
        var output = Run(state, "open secret door");
        Console.WriteLine($"  Output: {output}");
        PrintState(state, "after open door");
    }

    [TestMethod]
    public void TraceDarkness()
    {
        var state = LoadGame();

        Run(state, "east"); Run(state, "east");
        PrintState(state, "in control room");

        Console.WriteLine($"\n> trap trapdoor");
        var out1 = Run(state, "trap trapdoor");
        Console.WriteLine($"  Output: {out1}");
        PrintState(state, "after trapdoor");

        Console.WriteLine($"\n> look (should show darkness)");
        var out2 = Run(state, "look");
        Console.WriteLine($"  Output: {out2}");
        PrintState(state, "after look");

        Console.WriteLine($"\n> take lamp");
        var out3 = Run(state, "take lamp");
        Console.WriteLine($"  Output: {out3}");
        PrintState(state, "after take lamp");

        Console.WriteLine($"\n> look (should clear darkness)");
        var out4 = Run(state, "look");
        Console.WriteLine($"  Output: {out4}");
        PrintState(state, "after look with lamp");
    }

    [TestMethod]
    public void TraceRefillDepot()
    {
        var state = LoadGame();
        state.PlayerData.Flags.Add(Constants.LAMP_OUT_OF_FUEL_FLAG_ID);

        // Move lamp to control room
        state.PlayerData.ItemInventory.Remove(Constants.LAMP_ITEM_ID);
        foreach (var room in state.GameData.Rooms)
            room.ContainedItemIds.Remove(Constants.LAMP_ITEM_ID);
        state.GameData.Rooms.First(r => r.Id == 2).ContainedItemIds.Add(Constants.LAMP_ITEM_ID);

        Run(state, "east"); Run(state, "east");
        PrintState(state, "in control room with lamp");

        Console.WriteLine($"\n> refill depot");
        var output = Run(state, "refill depot");
        Console.WriteLine($"  Output: {output}");
        PrintState(state, "after refill");
    }

    [TestMethod]
    public void TraceTeleporter()
    {
        var state = LoadGame();

        // Setup: get amulet via counter > 2
        Run(state, "east"); Run(state, "east");
        Run(state, "pull lever");
        Run(state, "east"); Run(state, "east"); Run(state, "east");
        Run(state, "search under rug");
        Run(state, "west");
        Run(state, "pull lever");
        Run(state, "east"); Run(state, "east"); Run(state, "east"); Run(state, "east");
        Run(state, "push statue");
        Run(state, "take amulet");
        PrintState(state, "have amulet, in gallery");

        // Go to round chamber
        Run(state, "west"); Run(state, "west");
        PrintState(state, "in round chamber");

        Console.WriteLine($"\n> use pad");
        var out1 = Run(state, "use pad");
        Console.WriteLine($"  Output: {out1}");
        PrintState(state, "after use pad");

        Console.WriteLine($"\n> pray pad");
        var out2 = Run(state, "pray pad");
        Console.WriteLine($"  Output: {out2}");
        PrintState(state, "after pray pad");
    }
}