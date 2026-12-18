using GameEngine;
using GameEngine.GameData;
using GameEngine.Utilities;

namespace GameEngine_Tests;

[TestClass]
public class SecretDoorDebug
{
    [TestMethod]
    public void TraceOpenSecretDoorWithoutKey()
    {
        var state = new GameState();
        state.GameData.Load(@"test_data\", "regression_game.gge");
        state.PlayerData.CurrentRoomId = state.GameData.StartingRoomId;

        // Move to gallery
        Run(state, "east");
        Run(state, "east");
        Run(state, "east");
        Run(state, "east");

        Console.WriteLine($"=== Before taking key ===");
        Console.WriteLine($"Room: {state.PlayerData.CurrentRoomId}");
        Console.WriteLine($"Has key (4): {state.PlayerData.ItemInventory.Contains(4)}");
        Console.WriteLine($"Flag 2 set: {state.PlayerData.Flags.Contains(2)}");

        // Go get the key
        Run(state, "west");
        Run(state, "west");
        Run(state, "west");
        Run(state, "west");
        Run(state, "take key");
        Run(state, "east");
        Run(state, "east");
        Run(state, "east");
        Run(state, "east");

        Console.WriteLine($"\n=== After taking key, before lever ===");
        Console.WriteLine($"Room: {state.PlayerData.CurrentRoomId}");
        Console.WriteLine($"Has key (4): {state.PlayerData.ItemInventory.Contains(4)}");
        Console.WriteLine($"Flag 2 set: {state.PlayerData.Flags.Contains(2)}");

        var output1 = Run(state, "open secret door");
        Console.WriteLine($"\nOutput 1:\n{output1}");

        // Pull the lever
        Run(state, "west");
        Run(state, "west");
        var leverOutput = Run(state, "pull lever");
        Console.WriteLine($"\nLever output:\n{leverOutput}");
        Console.WriteLine($"Flag 2 set after lever: {state.PlayerData.Flags.Contains(2)}");

        Run(state, "east");
        Run(state, "east");
        Run(state, "east");

        Console.WriteLine($"\n=== After lever, back at gallery ===");
        Console.WriteLine($"Room: {state.PlayerData.CurrentRoomId}");
        Console.WriteLine($"Has key (4): {state.PlayerData.ItemInventory.Contains(4)}");
        Console.WriteLine($"Flag 2 set: {state.PlayerData.Flags.Contains(2)}");

        var output2 = Run(state, "open secret door");
        Console.WriteLine($"\nOutput 2:\n{output2}");
        Console.WriteLine($"\nAfter - Room: {state.PlayerData.CurrentRoomId}");
    }

    private static string Run(GameState state, string input)
    {
        var output = new RecordingGameOutput();
        var (verb, noun) = Parser.GetWordsFromInput(InputFormatter.CleanPlayerInput(input), state.GameData.Words);
        new Processor(output).ProcessWords(verb, noun, state);
        return output.Text.Trim();
    }
}