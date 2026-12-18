# Game Engine Tests

This project contains the unit and integration tests for the Glavo Game Engine. All tests run in the CI/CD pipeline via GitHub Actions.

## Running Tests

From the repository root:

```bash
dotnet test
```

Or run only the regression game tests:

```bash
dotnet test --filter "FullyQualifiedName~RegressionGameTests"
```

## Test Structure

| File | Purpose |
|------|---------|
| `RegressionGameTests.cs` | 35 end-to-end tests that play the full-featured regression game |
| `SampleGameTests.cs` | Tests against the original sample game (treasure hunt) |
| `EngineSetupTests.cs` | Command-line argument parsing and setup validation |
| `DebugHarness.cs` | Interactive tracing harness for diagnosing game state issues |
| `RecordingGameOutput.cs` | In-memory output capture for assertions |
| `Utilities/` | Unit tests for parser, processor, message formatter, etc. |
| `GameData/` | Unit tests for rooms, items, game state, database loading |

## Testing Philosophy

The engine uses **two layers of testing**:

1. **Unit tests** — Verify individual components (parser, processor, message formatter, room/item logic) in isolation with controlled inputs.

2. **Integration tests** — Play complete games from start to finish, exercising the full engine stack: parser → processor → commands → state changes → output.

### The Regression Game

`test_data/regression_game.gge` is a purpose-built game database that exercises **every GGE feature except saving**:

- Built-in verbs (look, take, drop, inventory, score, help, quit)
- Direction movement with aliases (n/s/e/w/u/d)
- Word aliases for verbs and nouns
- Treasure scoring and victory conditions
- Take all / drop all
- Look at items and rooms
- All 20 action condition types
- All action command types (messages, item movement, flags, counters, darkness/lamp mechanics, registers, die, finish, continue actions, say noun, display room/inventory/score/counter, move to room)
- Parser verb/noun handling and rejection of unknown input

The 35 regression tests cover:
- Database loading and initial state
- Opening narration chains
- Item pickup, drop, and inventory management
- Direction movement and blocked exits
- Custom actions (lever, search, secret door, trapdoor, statue, well, mirror, gong, teleporter, shrine)
- Darkness/lamp mechanics and fuel refills
- Victory route completion
- Error cases (missing items, wrong locations, invalid actions)

See [walkthrough.md](walkthrough.md) for a guide to playing the regression game manually.

## Debug Harness

When a test fails or you need to understand game state, use `DebugHarness.cs`:

```csharp
[TestMethod]
public void TraceMyScenario()
{
    var state = LoadGame();
    PrintState(state, "START");
    
    Console.WriteLine("\n> my command");
    var output = Run(state, "my command");
    Console.WriteLine($"  Output: {output}");
    PrintState(state, "after command");
}
```

Run it with:

```bash
dotnet test --filter "FullyQualifiedName~DebugHarness.TraceMyScenario" --logger "console;verbosity=detailed"
```

The harness prints room, counter, inventory, and flags after each step, making it easy to trace state transitions without guessing.

## Test Data

| File | Purpose |
|------|---------|
| `regression_game.gge` | Full-featured regression game (9 rooms, 21 items, 42 actions) |
| `sample_game.gge` | Original treasure hunt demo |
| `fake_game.gge` | Minimal database for setup tests |
| `test_game_database.gge` | Fixture for database loading tests |

All test data files are copied to the output directory automatically by the `.csproj`.

## Continuous Integration

Tests run on every push and pull request via `.github/workflows/dotnet.yml`. Coverage reports are uploaded to Codecov.

Current status: **207 tests passing** (35 regression + 172 unit/integration).