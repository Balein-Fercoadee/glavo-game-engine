using GameEngine.GameData;
using GameEngine.Utilities;

namespace GameEngine;

/// <summary>
/// Engine contains the main game loop as well as 
/// all of the supporting function of a game:
/// <list type="bullet">
/// <item>Loading of a game database.</item>
/// <item>Loading and saving of a game session.</item>
/// <item>Iterpreting user input into game actions.</item>
/// </list>
/// </summary>
public class Engine
{
    private bool _outputDebugStatements;
    private readonly IGameOutput _output;
    private readonly Processor _processor;

    public Engine() : this(new ConsoleGameOutput())
    {
    }

    /// <summary>
    /// Creates an engine that writes its output to the provided output surface.
    /// </summary>
    /// <param name="output">The output surface for game messages.</param>
    public Engine(IGameOutput output)
    {
        _output = output ?? throw new ArgumentNullException(nameof(output));
        _processor = new Processor(_output);
    }

    /// <summary>
    /// The main game loop. I.e The code that actually drives the game.
    /// </summary>
    /// <param name="args"></param>
    public int GameLoop(string[] args)
    {
        // Check if the console output is redirected (happens when debugging). If it is, we don't want to clear the screen.
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        // Show the engine intro text.
        _output.WriteLine(Constants.GetLoadingText());

        var setupReturn = EngineSetup.StartSetup(args);

        if (!setupReturn.SetupSuccessful)
        {
            _output.WriteLine(MessageFormatter.Error(setupReturn.ErrorMessages));
            return 1;
        }

        // Command line was parsed so now we load!
        _outputDebugStatements = setupReturn.OutputDebugStatements;

        GameState gameState = new GameState();
        // If there's no save file, load the game data. Otherwise, load the save.
        if (string.IsNullOrWhiteSpace(setupReturn.SaveFilePath))
        {
            gameState.GameData.Load(string.Empty, setupReturn.GameDatabaseFilePath, _outputDebugStatements, _output);
            gameState.PlayerData.CurrentRoomId = gameState.GameData.StartingRoomId;
        }
        else
        {
            gameState.Load(string.Empty, setupReturn.SaveFilePath, _outputDebugStatements, _output);
        }

        // Show the game name & description
        _output.Write(MessageFormatter.GameLoaded(gameState.GameData));

        // Force a Look to start the game.
        _output.WriteLine(MessageFormatter.Look(gameState.PlayerData.CurrentRoomId, gameState.GameData, gameState.PlayerData, true));
        // Game Loop
        while (true)
        {
            string? playerInput = string.Empty;
            do
            {
                Console.Write(Constants.INPUT_PROMPT);
                playerInput = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(playerInput));

            string cleanedInput = InputFormatter.CleanPlayerInput(playerInput);
            (Word? verb, Word? noun) = Parser.GetWordsFromInput(cleanedInput, gameState.GameData.Words);

            bool quitGame = _processor.ProcessWords(verb, noun, gameState);

            if (quitGame)
                break;
        }
        
        return 0;
    }
}
