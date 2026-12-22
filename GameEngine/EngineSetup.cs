namespace GameEngine;

internal class EngineSetup
{
    public EngineSetup()
    {

    }

    /// <summary>
    /// Validates and parses the command-line arguments used to start a game.
    /// </summary>
    /// <param name="args">The command-line arguments. The first is the path to the game database.</param>
    /// <returns>The result of the setup, including any error messages.</returns>
    public static EngineSetupReturn StartSetup(string[] args)
    {
        EngineSetupReturn setupReturn = new EngineSetupReturn();
        setupReturn.SetupSuccessful = true;

        // Check that args contain at least one value.
        // I.e. Has at least a path to a game database.
        if (args.Length == 0)
        {
            setupReturn.ErrorMessages.Add("<game_db_name> is required!");
        }
        else
        {
            setupReturn.GameDatabaseFilePath = args[0].Trim();
            if (!File.Exists(setupReturn.GameDatabaseFilePath))
            {
                setupReturn.ErrorMessages.Add($"Invalid <game_db_name> file/path: {setupReturn.GameDatabaseFilePath}");
            }
            else
            {
                for (int i = 1; i < args.Length; i++)
                {
                    string arg = args[i].Trim();

                    if (string.IsNullOrWhiteSpace(arg))
                    {
                        continue;
                    }

                    if (arg.StartsWith('-'))
                    {
                        string cleanArg = arg.TrimStart('-');

                        switch (cleanArg)
                        {
                            case "d":
                                setupReturn.OutputDebugStatements = true;
                                break;
                            default:
                                setupReturn.ErrorMessages.Add($"Invalid option parameter: {cleanArg}");
                                break;
                        }
                    }
                    else
                    {
                        setupReturn.ErrorMessages.Add($"Unexpected argument: {arg}");
                    }
                }
            }
        }

        if (setupReturn.ErrorMessages.Any())
        {
            setupReturn.SetupSuccessful = false;
        }

        return setupReturn;
    }
}

internal class EngineSetupReturn
{
    public List<string> ErrorMessages { get; set; }
    public string GameDatabaseFilePath { get; set; }
    public bool OutputDebugStatements { get; set; }
    public bool SetupSuccessful { get; set; }

    public EngineSetupReturn()
    {
        ErrorMessages = new List<string>();
        GameDatabaseFilePath = string.Empty;
    }
}