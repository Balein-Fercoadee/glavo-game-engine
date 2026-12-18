using System.Diagnostics.CodeAnalysis;
using GameEngine.GameData;
using GameEngine.Utilities;

namespace GameEngine_Tests.Utilities;

[TestClass]
public class ProcessorTests
{
    [TestMethod]
    public void Drop()
    {
        var gameState = SetupTestingGameState();
        var player = gameState.PlayerData;
        player.ItemInventory.Add(2);
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "drop");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "ruby");
        bool quit;

        string expectedOutput = "You dropped: small ruby";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void DropAll()
    {
        var gameState = SetupTestingGameState();
        var player = gameState.PlayerData;
        player.ItemInventory.Add(2);
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "drop");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "all");
        bool quit;

        string expectedOutput = "You dropped all carried items into the room!";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void DropAllEmptyInventory()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "drop");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "all");
        bool quit;

        string expectedOutput = "";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void DropItemNotPresent()
    {
        var gameState = SetupTestingGameState();
        var player = gameState.PlayerData;
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "drop");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "rock");
        bool quit;

        string expectedOutput = "You're not carrying that item!";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void DropWithoutItem()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "drop");
        bool quit;

        string expectedOutput = "Drop what??";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, null, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void GoNoDirection()
    {
        GameState gameState = SetupTestingGameState();
        var gameDb = gameState.GameData;

        Word? verb = ObjectFinder.GetWord(gameDb.Words, "go");

        bool quit = false;
        string expectedOutput = "Go where??";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, null, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);        
    }

    [TestMethod]
    public void GoBadDirection()
    {
        GameState gameState = SetupTestingGameState();
        var gameDb = gameState.GameData;
        var player = gameState.PlayerData;
        player.CurrentRoomId = gameDb.StartingRoomId;

        Word? verb = ObjectFinder.GetWord(gameDb.Words, "go");
        Word? noun = ObjectFinder.GetWord(gameDb.Words, "down");

        bool quit = false;
        string expectedOutput = "You can't go in that direction!!";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);        
    }

    [DataTestMethod]
    [DataRow("north")]
    [DataRow("south")]
    [DataRow("east")]
    [DataRow("west")]
    [DataRow("up")]
    [DataRow("down")]
    public void GoThroughAvailableExit(string direction)
    {
        var gameState = SetupTestingGameState();
        var currentRoom = ObjectFinder.GetRoom(gameState.GameData.Rooms, gameState.PlayerData.CurrentRoomId);

        switch (direction)
        {
            case "north":
                currentRoom.ExitIdNorth = 1;
                break;
            case "south":
                currentRoom.ExitIdSouth = 1;
                break;
            case "east":
                currentRoom.ExitIdEast = 1;
                break;
            case "west":
                currentRoom.ExitIdWest = 1;
                break;
            case "up":
                currentRoom.ExitIdUp = 1;
                break;
            case "down":
                currentRoom.ExitIdDown = 1;
                break;
        }

        var output = CaptureOutput(() =>
            new Processor().ProcessWords(
                ObjectFinder.GetWord(gameState.GameData.Words, "go"),
                ObjectFinder.GetWord(gameState.GameData.Words, direction),
                gameState));

        Assert.IsFalse(output.Result);
        Assert.AreEqual(1, gameState.PlayerData.CurrentRoomId);
        StringAssert.Contains(output.Text, "Second Room");
    }

    [TestMethod]
    public void GoUnknownDirection()
    {
        var gameState = SetupTestingGameState();
        var output = CaptureOutput(() =>
            new Processor().ProcessWords(
                ObjectFinder.GetWord(gameState.GameData.Words, "go"),
                new Word { Name = "northeast" },
                gameState));

        Assert.IsFalse(output.Result);
        Assert.AreEqual("You can't go in that direction!!", CleanConsoleOutput(output.Text));
    }

    [TestMethod]
    public void Help()
    {
        GameState gameState = SetupTestingGameState();
        var gameDb = gameState.GameData;

        Word? verb = ObjectFinder.GetWord(gameDb.Words, "help");

        bool quit = false;
        string expectedOutput = MessageFormatter.Help();
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, null, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void Look()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "look");
        bool quit;

        string expectedOutput = "Starting Room\n" +
        "This is the first room. It's very interesting.\n" +
        "Also visible: smooth rock\nAvailable exits: (N)orth";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, null, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void LookInventoryEmpty()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "look");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "inventory");
        bool quit;

        string expectedOutput = "You're not carrying anything!";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void LookInventoryFilled()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "look");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "inventory");
        var player = gameState.PlayerData;
        player.ItemInventory.Add(0);
        player.ItemInventory.Add(2);
        bool quit;

        string expectedOutput = "smooth rock, *small ruby*";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void LookItemInventory()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "look");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "ruby");
        var player = gameState.PlayerData;
        player.ItemInventory.Add(2);
        bool quit;

        string expectedOutput = "small ruby: A brilliant, red, precious stone.";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void LookItemRoom()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "look");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "rock");
        bool quit;

        string expectedOutput = "smooth rock: A very smooth rock.";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void LookItemNotPresent()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "look");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "ruby");
        bool quit;

        string expectedOutput = "You don't see that here!";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void QuitNoTreasuresStored()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "quit");
        bool quit;

        string expectedOutput = "Such a quiter. BOOOOOOOO!\n" +
        "You have stored 0 out of 1 treasures in the treasure room.\nYou have a score of 0 %.";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, null, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsTrue(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void ScoreAllTreasuresStored()
    {
        var gameState = SetupTestingGameState();
        var treasureRoom = ObjectFinder.GetRoom(gameState.GameData.Rooms, gameState.GameData.TreasureRoomId);
        treasureRoom.ContainedItemIds.Add(2);
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "score");
        bool quit;

        string expectedOutput = "You have stored 1 out of 1 treasures in the treasure room.\nYou have a score of 100 %.\n";
        expectedOutput += "CONGRATULATIONS!!! YOU WIN!!!\n";

        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, null, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsTrue(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void ScoreNoTreasuresStored()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "score");
        bool quit;

        string expectedOutput = "You have stored 0 out of 1 treasures in the treasure room.\nYou have a score of 0 %.";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, null, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void ScorePartialProgressReportsFractionalPercent()
    {
        var gameState = SetupTestingGameState();
        // Add a second treasure so that storing one yields 50%, not 0% or 100%.
        var extraTreasure = new Item { Id = 100, Name = "extra treasure", ShortName = "treasure", IsTreasure = true };
        gameState.GameData.Items.Add(extraTreasure);
        var treasureRoom = ObjectFinder.GetRoom(gameState.GameData.Rooms, gameState.GameData.TreasureRoomId);
        treasureRoom.ContainedItemIds.Add(2);
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "score");
        bool quit;

        string expectedOutput = "You have stored 1 out of 2 treasures in the treasure room.\nYou have a score of 50 %.";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, null, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void ScoreGameWithoutTreasuresDoesNotDivideByZero()
    {
        var gameState = SetupTestingGameState();
        foreach (var item in gameState.GameData.Items.Where(i => i.IsTreasure).ToList())
            gameState.GameData.Items.Remove(item);
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "score");
        bool quit;

        string expectedOutput = "This game has no treasures to score.";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, null, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void Take()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "take");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "rock");
        bool quit;

        string expectedOutput = "You picked up: smooth rock";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void TakeAll()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "take");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "all");
        bool quit;

        string expectedOutput = "You picked all the items from the room!";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void TakeItemNotInRoom()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "take");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "stick");
        bool quit;

        string expectedOutput = "You don't see that here!";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void TakeUntakableItem()
    {
        var gameState = SetupTestingGameState();
        var room = ObjectFinder.GetRoom(gameState.GameData.Rooms, 0);
        room.ContainedItemIds.Add(5);
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "take");
        var noun = ObjectFinder.GetWord(gameState.GameData.Words, "tree");
        bool quit;

        string expectedOutput = "You can't take that!";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, noun, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void TakeWithoutItem()
    {
        var gameState = SetupTestingGameState();
        var verb = ObjectFinder.GetWord(gameState.GameData.Words, "take");
        bool quit;

        string expectedOutput = "Take what??";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(verb, null, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    [TestMethod]
    public void ActionRunsWhenAllConditionsAreMet()
    {
        var gameState = SetupTestingGameState();
        gameState.PlayerData.CurrentRoomId = 2;
        gameState.PlayerData.ItemInventory.Add(1);
        gameState.GameData.Actions[0].Conditions.Add(new ActionCondition
        {
            Condition = ActionConditions.PlayerHasItem,
            ObjectId = 1
        });

        var output = CaptureOutput(() =>
            new Processor().ProcessWords(
                ObjectFinder.GetWord(gameState.GameData.Words, "chop"),
                ObjectFinder.GetWord(gameState.GameData.Words, "tree"),
                gameState));

        Assert.IsFalse(output.Result);
        Assert.AreEqual("TIMBER!", CleanConsoleOutput(output.Text));
    }

    [TestMethod]
    public void ExpandedConditionsAndCommandsProcessThroughActions()
    {
        var gameState = SetupTestingGameState();
        gameState.PlayerData.CurrentRoomId = 2;
        gameState.PlayerData.Counter = 3;
        gameState.GameData.Actions.Clear();
        gameState.GameData.Actions.Add(new GameEngine.GameData.Action
        {
            TriggerVerbId = 20,
            TriggerNounId = 21,
            Conditions =
            [
                new ActionCondition { Condition = ActionConditions.PlayerInRoom, ObjectId = 2 },
                new ActionCondition { Condition = ActionConditions.CounterIsGreaterThan, ObjectId = 2 },
                new ActionCondition { Condition = ActionConditions.FlagIsClear, ObjectId = 7 },
                new ActionCondition { Condition = ActionConditions.Parameter, ObjectId = 2 }
            ],
            Commands =
            [
                new ActionCommand { Command = ActionCommands.IncrementCounter, ObjectId = 2 },
                new ActionCommand { Command = ActionCommands.SetFlag, ObjectId = 7 }
            ]
        });

        new Processor().ProcessWords(
            ObjectFinder.GetWord(gameState.GameData.Words, "chop"),
            ObjectFinder.GetWord(gameState.GameData.Words, "tree"),
            gameState);

        Assert.AreEqual(5, gameState.PlayerData.Counter);
        Assert.IsTrue(gameState.PlayerData.Flags.Contains(7));
    }

    [TestMethod]
    public void ContinuedActionRunsFollowingAutomaticEntry()
    {
        var gameState = SetupTestingGameState();
        gameState.GameData.Actions.Clear();
        gameState.GameData.Actions.Add(new GameEngine.GameData.Action
        {
            TriggerVerbId = 20,
            TriggerNounId = -1,
            Commands =
            [
                new ActionCommand { Command = ActionCommands.ContinueActions }
            ]
        });
        gameState.GameData.Actions.Add(new GameEngine.GameData.Action
        {
            TriggerVerbId = 0,
            TriggerNounId = 0,
            Commands =
            [
                new ActionCommand { Command = ActionCommands.IncrementCounter, ObjectId = 1 }
            ]
        });

        new Processor().ProcessWords(
            ObjectFinder.GetWord(gameState.GameData.Words, "chop"),
            null,
            gameState);

        Assert.AreEqual(1, gameState.PlayerData.Counter);
    }

    [DataTestMethod]
    [DataRow(ActionConditions.PlayerHasItemOrItemInRoom, "room", true)]
    [DataRow(ActionConditions.PlayerHasItemOrItemInRoom, "inventory", true)]
    [DataRow(ActionConditions.PlayerHasItemOrItemInRoom, "other", false)]
    [DataRow(ActionConditions.PlayerNotInRoomWithItem, "room", false)]
    [DataRow(ActionConditions.PlayerNotInRoomWithItem, "inventory", true)]
    [DataRow(ActionConditions.PlayerDoesNotHaveItem, "inventory", false)]
    [DataRow(ActionConditions.PlayerDoesNotHaveItem, "other", true)]
    [DataRow(ActionConditions.ItemIsUnavailable, "room", false)]
    [DataRow(ActionConditions.ItemIsUnavailable, "inventory", false)]
    [DataRow(ActionConditions.ItemIsUnavailable, "other", true)]
    [DataRow(ActionConditions.ItemIsInStoreRoom, "store", true)]
    [DataRow(ActionConditions.ItemIsInStoreRoom, "inventory", false)]
    [DataRow(ActionConditions.ItemIsNotInStoreRoom, "store", false)]
    [DataRow(ActionConditions.ItemIsNotInStoreRoom, "other", true)]
    [DataRow(ActionConditions.ItemIsInOriginalRoom, "room", true)]
    [DataRow(ActionConditions.ItemIsInOriginalRoom, "inventory", false)]
    [DataRow(ActionConditions.ItemIsInOriginalRoom, "other", false)]
    [DataRow(ActionConditions.ItemIsNotInOriginalRoom, "room", false)]
    [DataRow(ActionConditions.ItemIsNotInOriginalRoom, "inventory", true)]
    [DataRow(ActionConditions.ItemIsNotInOriginalRoom, "other", true)]
    public void ItemLocationConditionsGateActions(ActionConditions condition, string location, bool expected)
    {
        var gameState = SetupTestingGameState();
        gameState.PlayerData.CurrentRoomId = 2;
        var originalRoom = ObjectFinder.GetRoom(gameState.GameData.Rooms, 2);
        originalRoom.ContainedItemIds.Remove(5);
        switch (location)
        {
            case "room":
                originalRoom.ContainedItemIds.Add(5);
                break;
            case "inventory":
                gameState.PlayerData.ItemInventory.Add(5);
                break;
            case "other":
                ObjectFinder.GetRoom(gameState.GameData.Rooms, 1).ContainedItemIds.Add(5);
                break;
            case "store":
                ObjectFinder.GetRoom(gameState.GameData.Rooms, 0).ContainedItemIds.Add(5);
                break;
        }

        RunTestAction(gameState,
            [new ActionCommand { Command = ActionCommands.SetFlag, ObjectId = 42 }],
            new ActionCondition { Condition = condition, ObjectId = 5 });

        Assert.AreEqual(expected, gameState.PlayerData.Flags.Contains(42));
    }

    [DataTestMethod]
    [DataRow(ActionConditions.CounterIsLessThanOrEqualTo, 2, true)]
    [DataRow(ActionConditions.CounterIsLessThanOrEqualTo, 3, true)]
    [DataRow(ActionConditions.CounterIsLessThanOrEqualTo, 4, false)]
    [DataRow(ActionConditions.CounterIsGreaterThan, 2, false)]
    [DataRow(ActionConditions.CounterIsGreaterThan, 3, false)]
    [DataRow(ActionConditions.CounterIsGreaterThan, 4, true)]
    [DataRow(ActionConditions.CounterIsEqualTo, 2, false)]
    [DataRow(ActionConditions.CounterIsEqualTo, 3, true)]
    [DataRow(ActionConditions.CounterIsEqualTo, 4, false)]
    public void CounterConditionsGateActionsAtBoundary(ActionConditions condition, int counter, bool expected)
    {
        var gameState = SetupTestingGameState();
        gameState.PlayerData.Counter = counter;

        RunTestAction(gameState,
            [new ActionCommand { Command = ActionCommands.SetFlag, ObjectId = 42 }],
            new ActionCondition { Condition = condition, ObjectId = 3 });

        Assert.AreEqual(expected, gameState.PlayerData.Flags.Contains(42));
    }

    [DataTestMethod]
    [DataRow(ActionConditions.FlagIsSet, false, false)]
    [DataRow(ActionConditions.FlagIsSet, true, true)]
    [DataRow(ActionConditions.FlagIsClear, false, true)]
    [DataRow(ActionConditions.FlagIsClear, true, false)]
    public void FlagConditionsGateActions(ActionConditions condition, bool flagIsSet, bool expected)
    {
        var gameState = SetupTestingGameState();
        if (flagIsSet)
            gameState.PlayerData.Flags.Add(7);

        RunTestAction(gameState,
            [new ActionCommand { Command = ActionCommands.SetFlag, ObjectId = 42 }],
            new ActionCondition { Condition = condition, ObjectId = 7 });

        Assert.AreEqual(expected, gameState.PlayerData.Flags.Contains(42));
    }

    [DataTestMethod]
    [DataRow(ActionConditions.PlayerHasAnyItems, false, false)]
    [DataRow(ActionConditions.PlayerHasAnyItems, true, true)]
    [DataRow(ActionConditions.PlayerHasNoItems, false, true)]
    [DataRow(ActionConditions.PlayerHasNoItems, true, false)]
    public void InventoryConditionsGateActions(ActionConditions condition, bool hasItem, bool expected)
    {
        var gameState = SetupTestingGameState();
        if (hasItem)
            gameState.PlayerData.ItemInventory.Add(1);

        RunTestAction(gameState,
            [new ActionCommand { Command = ActionCommands.SetFlag, ObjectId = 42 }],
            new ActionCondition { Condition = condition });

        Assert.AreEqual(expected, gameState.PlayerData.Flags.Contains(42));
    }

    [DataTestMethod]
    [DataRow(ActionConditions.PlayerInRoom, 0, true)]
    [DataRow(ActionConditions.PlayerInRoom, 1, false)]
    [DataRow(ActionConditions.PlayerNotInRoom, 0, false)]
    [DataRow(ActionConditions.PlayerNotInRoom, 1, true)]
    public void RoomConditionsGateActions(ActionConditions condition, int roomId, bool expected)
    {
        var gameState = SetupTestingGameState();

        RunTestAction(gameState,
            [new ActionCommand { Command = ActionCommands.SetFlag, ObjectId = 42 }],
            new ActionCondition { Condition = condition, ObjectId = roomId });

        Assert.AreEqual(expected, gameState.PlayerData.Flags.Contains(42));
    }

    [DataTestMethod]
    [DataRow(ActionCommands.GetItem)]
    [DataRow(ActionCommands.AlwaysGetItem)]
    public void GetItemMovesItemFromAnotherRoomToInventory(ActionCommands command)
    {
        var gameState = SetupTestingGameState();

        RunTestAction(gameState, [new ActionCommand { Command = command, ObjectId = 1 }]);

        CollectionAssert.Contains(gameState.PlayerData.ItemInventory, 1);
        Assert.IsFalse(gameState.GameData.Rooms.Any(room => room.ContainedItemIds.Contains(1)));
    }

    [DataTestMethod]
    [DataRow(ActionCommands.DropItem, 2)]
    [DataRow(ActionCommands.MoveItemToStoreRoom, 0)]
    [DataRow(ActionCommands.MoveItemToStoreRoomAndSuppressDescription, 0)]
    public void ItemCommandsMoveCarriedItemToDestination(ActionCommands command, int destination)
    {
        var gameState = SetupTestingGameState();
        gameState.PlayerData.CurrentRoomId = 2;
        gameState.PlayerData.ItemInventory.Add(1);
        ObjectFinder.GetRoom(gameState.GameData.Rooms, 1).ContainedItemIds.Remove(1);

        RunTestAction(gameState, [new ActionCommand { Command = command, ObjectId = 1 }]);

        CollectionAssert.DoesNotContain(gameState.PlayerData.ItemInventory, 1);
        Assert.AreEqual(destination, gameState.GameData.Rooms.Single(room => room.ContainedItemIds.Contains(1)).Id);
    }

    [TestMethod]
    public void ExchangeItemsSwapsInventoryAndRoomLocations()
    {
        var gameState = SetupTestingGameState();
        gameState.PlayerData.ItemInventory.Add(1);
        ObjectFinder.GetRoom(gameState.GameData.Rooms, 1).ContainedItemIds.Remove(1);

        RunTestAction(gameState,
            [new ActionCommand { Command = ActionCommands.ExchangeItemRooms, ObjectId = 1, Parameter2 = 5 }]);

        CollectionAssert.Contains(gameState.PlayerData.ItemInventory, 5);
        CollectionAssert.DoesNotContain(gameState.PlayerData.ItemInventory, 1);
        Assert.IsTrue(ObjectFinder.GetRoom(gameState.GameData.Rooms, 2).ContainedItemIds.Contains(1));
        Assert.IsFalse(ObjectFinder.GetRoom(gameState.GameData.Rooms, 2).ContainedItemIds.Contains(5));
    }

    [TestMethod]
    public void PutItemWhereOtherItemIsMovesSecondItemToInventory()
    {
        var gameState = SetupTestingGameState();
        gameState.PlayerData.ItemInventory.Add(1);
        ObjectFinder.GetRoom(gameState.GameData.Rooms, 1).ContainedItemIds.Remove(1);

        RunTestAction(gameState,
            [new ActionCommand { Command = ActionCommands.PutItemWhereOtherItemIs, ObjectId = 1, Parameter2 = 5 }]);

        CollectionAssert.Contains(gameState.PlayerData.ItemInventory, 1);
        CollectionAssert.Contains(gameState.PlayerData.ItemInventory, 5);
        Assert.IsFalse(gameState.GameData.Rooms.Any(room => room.ContainedItemIds.Contains(5)));
    }

    [TestMethod]
    public void CounterAndFlagCommandsExecuteInOrder()
    {
        var gameState = SetupTestingGameState();

        RunTestAction(gameState,
        [
            new ActionCommand { Command = ActionCommands.SetCounter, ObjectId = 10 },
            new ActionCommand { Command = ActionCommands.DecrementCounter },
            new ActionCommand { Command = ActionCommands.IncrementCounter, ObjectId = 4 },
            new ActionCommand { Command = ActionCommands.SubtractFromCounter, ObjectId = 2 },
            new ActionCommand { Command = ActionCommands.SetFlag, ObjectId = 7 },
            new ActionCommand { Command = ActionCommands.SetFlagZero },
            new ActionCommand { Command = ActionCommands.SetDarkness },
            new ActionCommand { Command = ActionCommands.ClearFlag, ObjectId = 7 },
            new ActionCommand { Command = ActionCommands.ClearFlagZero },
            new ActionCommand { Command = ActionCommands.ClearDarkness }
        ]);

        Assert.AreEqual(11, gameState.PlayerData.Counter);
        Assert.AreEqual(0, gameState.PlayerData.Flags.Count);
    }

    [TestMethod]
    public void FlagsSetByOneActionCanBeTestedAndClearedByAnother()
    {
        var gameState = SetupTestingGameState();
        RunTestAction(gameState,
        [
            new ActionCommand { Command = ActionCommands.SetFlagZero },
            new ActionCommand { Command = ActionCommands.SetDarkness }
        ]);
        Assert.IsTrue(gameState.PlayerData.Flags.Contains(0));
        Assert.IsTrue(gameState.PlayerData.Flags.Contains(GameEngine.Constants.DARKNESS_FLAG_ID));

        RunTestAction(gameState,
        [
            new ActionCommand { Command = ActionCommands.ClearFlagZero },
            new ActionCommand { Command = ActionCommands.ClearDarkness },
            new ActionCommand { Command = ActionCommands.SetFlag, ObjectId = 42 }
        ], new ActionCondition { Condition = ActionConditions.FlagIsSet, ObjectId = GameEngine.Constants.DARKNESS_FLAG_ID });

        Assert.IsTrue(gameState.PlayerData.Flags.Contains(42));
        Assert.IsFalse(gameState.PlayerData.Flags.Contains(0));
        Assert.IsFalse(gameState.PlayerData.Flags.Contains(GameEngine.Constants.DARKNESS_FLAG_ID));
    }

    [TestMethod]
    public void MoveItemToRoomUsesSecondParameterAsDestination()
    {
        var gameState = SetupTestingGameState();
        RunTestAction(gameState,
            [new ActionCommand { Command = ActionCommands.MoveItemToRoom, ObjectId = 1, Parameter2 = 3 }]);

        Assert.IsFalse(ObjectFinder.GetRoom(gameState.GameData.Rooms, 1).ContainedItemIds.Contains(1));
        Assert.IsTrue(ObjectFinder.GetRoom(gameState.GameData.Rooms, 3).ContainedItemIds.Contains(1));
    }

    [TestMethod]
    public void GoToRoomWaitsForDisplayRoomCommand()
    {
        var gameState = SetupTestingGameState();
        var output = RunTestAction(gameState,
        [
            new ActionCommand { Command = ActionCommands.GoToRoom, ObjectId = 1 },
            new ActionCommand { Command = ActionCommands.DisplayRoom }
        ]);

        Assert.AreEqual(1, gameState.PlayerData.CurrentRoomId);
        StringAssert.Contains(output.Text, "Second Room");
        Assert.IsFalse(output.Result);
    }

    [TestMethod]
    public void DisplayCounterAndInventoryUsesCurrentPlayerState()
    {
        var gameState = SetupTestingGameState();
        gameState.PlayerData.Counter = 7;
        gameState.PlayerData.ItemInventory.Add(2);
        var output = RunTestAction(gameState,
        [
            new ActionCommand { Command = ActionCommands.DisplayCounter },
            new ActionCommand { Command = ActionCommands.DisplayInventory }
        ]);

        Assert.AreEqual("7" + Environment.NewLine + "*small ruby*" + Environment.NewLine, output.Text);
    }

    [DataTestMethod]
    [DataRow(-1, false)]
    [DataRow(-1, true)]
    [DataRow(0, false)]
    [DataRow(0, true)]
    public void WildcardNounMatchesWithOrWithoutNoun(int triggerNounId, bool includeNoun)
    {
        var gameState = SetupTestingGameState();
        gameState.GameData.Actions.Clear();
        gameState.GameData.Actions.Add(new GameEngine.GameData.Action
        {
            TriggerVerbId = 20,
            TriggerNounId = triggerNounId,
            Commands = [new ActionCommand { Command = ActionCommands.SetFlag, ObjectId = 42 }]
        });

        var output = CaptureOutput(() => new Processor().ProcessWords(
            ObjectFinder.GetWord(gameState.GameData.Words, "chop"),
            includeNoun ? ObjectFinder.GetWord(gameState.GameData.Words, "tree") : null,
            gameState));

        Assert.IsFalse(output.Result);
        Assert.IsTrue(gameState.PlayerData.Flags.Contains(42));
    }

    [TestMethod]
    public void ContinuationStopsAtNextNonAutomaticAction()
    {
        var gameState = SetupTestingGameState();
        gameState.GameData.Actions.Clear();
        gameState.GameData.Actions.Add(new GameEngine.GameData.Action
        {
            TriggerVerbId = 20,
            TriggerNounId = 21,
            Commands = [new ActionCommand { Command = ActionCommands.ContinueActions }]
        });
        gameState.GameData.Actions.Add(new GameEngine.GameData.Action
        {
            TriggerVerbId = 19,
            TriggerNounId = 21
        });
        gameState.GameData.Actions.Add(new GameEngine.GameData.Action
        {
            TriggerVerbId = 0,
            TriggerNounId = 0,
            Commands = [new ActionCommand { Command = ActionCommands.SetFlag, ObjectId = 42 }]
        });

        CaptureOutput(() => new Processor().ProcessWords(
            ObjectFinder.GetWord(gameState.GameData.Words, "chop"),
            ObjectFinder.GetWord(gameState.GameData.Words, "tree"),
            gameState));

        Assert.IsFalse(gameState.PlayerData.Flags.Contains(42));
    }

    [TestMethod]
    public void ExchangeCounterAndRoomRegistersPreservesPreviousValues()
    {
        var gameState = SetupTestingGameState();
        gameState.PlayerData.Counter = 4;
        gameState.PlayerData.AlternateCounters[2] = 9;
        gameState.PlayerData.AlternateRooms[1] = 2;

        RunTestAction(gameState,
        [
            new ActionCommand { Command = ActionCommands.ExchangeCounter, ObjectId = 2 },
            new ActionCommand { Command = ActionCommands.ExchangeRoomRegister, ObjectId = 1 }
        ]);

        Assert.AreEqual(9, gameState.PlayerData.Counter);
        Assert.AreEqual(4, gameState.PlayerData.AlternateCounters[2]);
        Assert.AreEqual(2, gameState.PlayerData.CurrentRoomId);
        Assert.AreEqual(0, gameState.PlayerData.AlternateRooms[1]);
    }

    [TestMethod]
    public void SayNounCommandsPreserveLineBreaks()
    {
        var gameState = SetupTestingGameState();

        var output = RunTestAction(gameState,
        [
            new ActionCommand { Command = ActionCommands.SayNoun },
            new ActionCommand { Command = ActionCommands.SayNounAndNewLine },
            new ActionCommand { Command = ActionCommands.NewLine }
        ]);

        Assert.AreEqual("treetree" + Environment.NewLine + Environment.NewLine, output.Text);
    }

    [TestMethod]
    public void FinishCommandRequestsQuit()
    {
        var gameState = SetupTestingGameState();
        var output = RunTestAction(gameState, [new ActionCommand { Command = ActionCommands.Finish }]);
        Assert.IsTrue(output.Result);
    }

    [TestMethod]
    public void SaveCommandReportsMissingSaveDestination()
    {
        var gameState = SetupTestingGameState();
        var error = Assert.ThrowsException<NotSupportedException>(() =>
            RunTestAction(gameState, [new ActionCommand { Command = ActionCommands.SaveGame }]));
        StringAssert.Contains(error.Message, "save destination");
    }

    [TestMethod]
    public void ActionDoesNotRunWhenPlayerLacksRequiredItem()
    {
        var gameState = SetupTestingGameState();
        gameState.PlayerData.CurrentRoomId = 2;
        gameState.GameData.Actions[0].Conditions.Add(new ActionCondition
        {
            Condition = ActionConditions.PlayerHasItem,
            ObjectId = 1
        });

        var output = CaptureOutput(() =>
            new Processor().ProcessWords(
                ObjectFinder.GetWord(gameState.GameData.Words, "chop"),
                ObjectFinder.GetWord(gameState.GameData.Words, "tree"),
                gameState));

        Assert.IsFalse(output.Result);
        Assert.AreEqual(string.Empty, output.Text);
    }

    [TestMethod]
    public void ActionDoesNotRunWhenRequiredItemIsNotInCurrentRoom()
    {
        var gameState = SetupTestingGameState();

        var output = CaptureOutput(() =>
            new Processor().ProcessWords(
                ObjectFinder.GetWord(gameState.GameData.Words, "chop"),
                ObjectFinder.GetWord(gameState.GameData.Words, "tree"),
                gameState));

        Assert.IsFalse(output.Result);
        Assert.AreEqual(string.Empty, output.Text);
    }

    [TestMethod]
    public void ActionMovesPlayerToTargetRoom()
    {
        var gameState = SetupTestingGameState();
        gameState.GameData.Actions.Clear();
        gameState.GameData.Actions.Add(new GameEngine.GameData.Action
        {
            TriggerVerbId = 20,
            TriggerNounId = 21,
            Commands =
            [
                new ActionCommand
                {
                    Command = ActionCommands.MoveToRoom,
                    ObjectId = 1
                }
            ]
        });

        var output = CaptureOutput(() =>
            new Processor().ProcessWords(
                ObjectFinder.GetWord(gameState.GameData.Words, "chop"),
                ObjectFinder.GetWord(gameState.GameData.Words, "tree"),
                gameState));

        Assert.IsFalse(output.Result);
        Assert.AreEqual(1, gameState.PlayerData.CurrentRoomId);
        StringAssert.Contains(output.Text, "Second Room");
    }

    [TestMethod]
    public void ActionWithUnknownConditionStillRuns()
    {
        var gameState = SetupTestingGameState();
        gameState.GameData.Actions.Clear();
        gameState.GameData.Actions.Add(new GameEngine.GameData.Action
        {
            TriggerVerbId = 20,
            TriggerNounId = 21,
            Conditions =
            [
                new ActionCondition
                {
                    Condition = (ActionConditions)int.MaxValue
                }
            ],
            Commands =
            [
                new ActionCommand
                {
                    Command = ActionCommands.DisplayMessage,
                    ObjectId = 0
                }
            ]
        });

        var output = CaptureOutput(() =>
            new Processor().ProcessWords(
                ObjectFinder.GetWord(gameState.GameData.Words, "chop"),
                ObjectFinder.GetWord(gameState.GameData.Words, "tree"),
                gameState));

        Assert.IsFalse(output.Result);
        Assert.AreEqual("TIMBER!", CleanConsoleOutput(output.Text));
    }

    [TestMethod]
    public void ActionWithUnknownCommandProducesNoOutput()
    {
        var gameState = SetupTestingGameState();
        gameState.GameData.Actions.Clear();
        gameState.GameData.Actions.Add(new GameEngine.GameData.Action
        {
            TriggerVerbId = 20,
            TriggerNounId = 21,
            Commands =
            [
                new ActionCommand
                {
                    Command = (ActionCommands)int.MaxValue
                }
            ]
        });

        var output = CaptureOutput(() =>
            new Processor().ProcessWords(
                ObjectFinder.GetWord(gameState.GameData.Words, "chop"),
                ObjectFinder.GetWord(gameState.GameData.Words, "tree"),
                gameState));

        Assert.IsFalse(output.Result);
        Assert.AreEqual(string.Empty, output.Text);
    }

    [TestMethod]
    public void ActionDoesNotRunWhenVerbAndNounDoNotMatch()
    {
        var gameState = SetupTestingGameState();
        gameState.PlayerData.CurrentRoomId = 2;

        var output = CaptureOutput(() =>
            new Processor().ProcessWords(
                ObjectFinder.GetWord(gameState.GameData.Words, "chop"),
                ObjectFinder.GetWord(gameState.GameData.Words, "stump"),
                gameState));

        Assert.IsFalse(output.Result);
        Assert.AreEqual(string.Empty, output.Text);
    }

    [TestMethod]
    public void UnknownVerbWithNounProducesNoOutput()
    {
        var gameState = SetupTestingGameState();
        var output = CaptureOutput(() =>
            new Processor().ProcessWords(new Word { Name = "unknown" }, null, gameState));

        Assert.IsFalse(output.Result);
        Assert.AreEqual(string.Empty, output.Text);
    }

    [TestMethod]
    public void NullVerb()
    {
        GameState gameState = SetupTestingGameState();
        bool quit = false;
        // For some reason the actual output appends a carrage return and line feed.
        string expectedOutput = "You don't know how to do that!";
        string actualOutput;
        using (StringWriter sw = new StringWriter())
        {
            Console.SetOut(sw);
            quit = new Processor().ProcessWords(null, null, gameState);
            sw.Flush();

            actualOutput = CleanConsoleOutput(sw.ToString());
        }

        Assert.IsFalse(quit);
        Assert.AreEqual(expectedOutput, actualOutput);
    }

    /// <summary>
    /// Takes <c>Console</c> output and removes the trailing EOL character(s).
    /// <para>EOL characters differ between Linux and Windows OSes. The removal makes output comparison possible.</para>
    /// </summary>
    /// <param name="consoleOutput"></param>
    /// <returns></returns>
    [ExcludeFromCodeCoverage]
    private string CleanConsoleOutput(string consoleOutput)
    {
        string cleanOutput = consoleOutput;
        // The IF below makes the Console output work regardless of OS
        // WriteLine on Windows uses '\r\n', Linux uses '\n'.
        if (consoleOutput.EndsWith("\r\n"))
            cleanOutput = consoleOutput[..^2];
        else if (consoleOutput.EndsWith("\n")) // the string ends in '\n'
            cleanOutput = consoleOutput[..^1];

        return cleanOutput;
    }

    [ExcludeFromCodeCoverage]
    private static (bool Result, string Text) CaptureOutput(Func<bool> action)
    {
        TextWriter originalOutput = Console.Out;
        using StringWriter writer = new();
        try
        {
            Console.SetOut(writer);
            bool result = action();
            writer.Flush();
            return (result, writer.ToString());
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
    }

    private static (bool Result, string Text) RunTestAction(
        GameState gameState, ActionCommand[] commands, params ActionCondition[] conditions)
    {
        gameState.GameData.Actions.Clear();
        var action = new GameEngine.GameData.Action { TriggerVerbId = 20, TriggerNounId = 21 };
        foreach (var command in commands)
            action.Commands.Add(command);
        foreach (var condition in conditions)
            action.Conditions.Add(condition);
        gameState.GameData.Actions.Add(action);

        return CaptureOutput(() => new Processor().ProcessWords(
            ObjectFinder.GetWord(gameState.GameData.Words, "chop"),
            ObjectFinder.GetWord(gameState.GameData.Words, "tree"),
            gameState));
    }

    [ExcludeFromCodeCoverage]
    private GameState SetupTestingGameState()
    {
        GameState gameState = new GameState();
        Player player = new Player();
        GameDatabase gameDb = new GameDatabase();
        gameDb.Load(@"test_data/", "test_game_database.gge", true);
        gameState.PlayerData = player;
        gameState.GameData = gameDb;
        player.CurrentRoomId = gameDb.StartingRoomId;

        return gameState;
    }
}
