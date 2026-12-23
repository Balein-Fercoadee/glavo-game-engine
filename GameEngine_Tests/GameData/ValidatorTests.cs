using GameDatabaseEditor.Utilities;
using GameEngine.GameData;
using GgeAction = GameEngine.GameData.Action;

namespace GameEngine_Tests.GameData;

[TestClass]
public class DatabaseValidatorTests
{
    private static GameDatabase BuildDatabase()
    {
        var db = new GameDatabase
        {
            Name = "Test",
            Description = "A test game.",
            StartingRoomId = 0,
            TreasureRoomId = 1
        };

        db.Words.Add(new Word { Id = 0, Name = "go", WordType = WordTypes.Verb });
        db.Words.Add(new Word { Id = 1, Name = "lamp", WordType = WordTypes.Noun });

        db.Rooms.Add(new Room { Id = 0, Name = "West of House" });
        db.Rooms.Add(new Room { Id = 1, Name = "Forest", ExitIdWest = 0 });

        db.Items.Add(new Item { Id = 5, Name = "Lamp", ShortName = "lamp" });
        db.Messages.Add(new Message { Id = 9, Text = "Hello" });

        return db;
    }

    [TestMethod]
    public void DatabaseWithTreasureItemPassesTreasureRule()
    {
        var db = BuildDatabase();
        db.Items[0].IsTreasure = true;

        var problems = DatabaseValidator.Validate(db);
        Assert.IsFalse(problems.Any(p => p.Contains("treasure item")), string.Join(" | ", problems));
    }

    [TestMethod]
    public void ConsistentDatabaseHasNoProblems()
    {
        var db = BuildDatabase();
        db.Items[0].IsTreasure = true;
        db.Actions.Add(new GgeAction
        {
            Id = 0,
            TriggerVerbId = 0,
            TriggerNounId = 1,
            Commands = { new ActionCommand { Command = ActionCommands.DisplayMessage, ObjectId = 9 } }
        });

        CollectionAssert.AreEqual(new string[0], DatabaseValidator.Validate(db));
    }

    [TestMethod]
    public void UnsetStartingOrTreasureRoomIsReported()
    {
        var db = BuildDatabase();
        db.StartingRoomId = -1;
        db.TreasureRoomId = -1;

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("starting room")));
        Assert.IsTrue(problems.Any(p => p.Contains("treasure room")));
    }

    [TestMethod]
    public void DuplicateIdsAreReported()
    {
        var db = BuildDatabase();
        db.Rooms.Add(new Room { Id = 0, Name = "Duplicate" });

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("Room id 0")));
    }

    [TestMethod]
    public void DanglingExitIsReported()
    {
        var db = BuildDatabase();
        db.Rooms[1].ExitIdNorth = 42;

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("north") && p.Contains("42")));
    }

    [TestMethod]
    public void SelfReferencingExitIsReported()
    {
        var db = BuildDatabase();
        db.Rooms[0].ExitIdUp = 0;

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("points at itself")));
    }

    [TestMethod]
    public void UnsetExitsAreNotReported()
    {
        var db = BuildDatabase();
        db.Items[0].IsTreasure = true;
        CollectionAssert.AreEqual(new string[0], DatabaseValidator.Validate(db));
    }

    [TestMethod]
    public void MissingRoomNameIsReported()
    {
        var db = BuildDatabase();
        db.Rooms[0].Name = "  ";

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("Room-0") && p.Contains("name")), string.Join(" | ", problems));
    }

    [TestMethod]
    public void DanglingStartingRoomIsReported()
    {
        var db = BuildDatabase();
        db.StartingRoomId = 77;

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("Starting room")));
    }

    [TestMethod]
    public void ItemWithWrongTriggerTypeIsReported()
    {
        var db = BuildDatabase();
        db.Actions.Add(new GgeAction
        {
            Id = 0,
            TriggerVerbId = 1, // 'lamp' is a noun
            Commands = { new ActionCommand { Command = ActionCommands.DisplayMessage, ObjectId = 9 } }
        });

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("verb") && p.Contains("lamp")));
    }

    [TestMethod]
    public void DisplayMessageWithDanglingIdIsReported()
    {
        var db = BuildDatabase();
        db.Actions.Add(new GgeAction
        {
            Id = 0,
            TriggerVerbId = 0,
            Commands = { new ActionCommand { Command = ActionCommands.DisplayMessage, ObjectId = 123 } }
        });

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("message id 123")));
    }

    [TestMethod]
    public void ActionWithoutCommandsIsReported()
    {
        var db = BuildDatabase();
        db.Actions.Add(new GgeAction { Id = 0, TriggerVerbId = 0 });

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("no commands")));
    }

    [TestMethod]
    public void DuplicateWordTermsAcrossNamesAndAliasesAreReported()
    {
        var db = BuildDatabase();
        db.Words.Add(new Word { Id = 2, Name = "Goose", WordType = WordTypes.Noun, Aliases = { "GO" } });

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("'go'") || p.Contains("'GO'")));
    }

    [TestMethod]
    public void FreshDatabaseReportsWhatIsMissing()
    {
        // A brand-new database has only sacred words; the user must be told
        // exactly what a saveable game needs.
        var db = GeneralUtilities.GetFreshDatabase();

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("starting room")), string.Join(" | ", problems));
        Assert.IsTrue(problems.Any(p => p.Contains("treasure room")), string.Join(" | ", problems));
        Assert.IsTrue(problems.Any(p => p.Contains("needs a name")), string.Join(" | ", problems));
        Assert.IsTrue(problems.Any(p => p.Contains("needs a description")), string.Join(" | ", problems));
        Assert.IsTrue(problems.Any(p => p.Contains("at least one room")), string.Join(" | ", problems));
        Assert.IsTrue(problems.Any(p => p.Contains("treasure item")), string.Join(" | ", problems));
    }

    [TestMethod]
    public void DatabaseWithoutRoomsIsReported()
    {
        var db = BuildDatabase();
        db.Rooms.Clear();
        db.StartingRoomId = -1;
        db.TreasureRoomId = -1;

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("at least one room")), string.Join(" | ", problems));
    }

    [TestMethod]
    public void DatabaseWithoutTreasureItemIsReported()
    {
        var db = BuildDatabase();
        foreach (var item in db.Items)
        {
            item.IsTreasure = false;
        }

        var problems = DatabaseValidator.Validate(db);
        Assert.IsTrue(problems.Any(p => p.Contains("treasure item")), string.Join(" | ", problems));
    }
}

[TestClass]
public class DraftValidatorTests
{
    private static GameDatabase BuildDatabase()
    {
        var db = new GameDatabase { Name = "Test", StartingRoomId = 0 };
        db.Words.Add(new Word { Id = 0, Name = "go", WordType = WordTypes.Verb });
        db.Words.Add(new Word { Id = 1, Name = "lamp", WordType = WordTypes.Noun });
        db.Rooms.Add(new Room { Id = 0, Name = "West of House" });
        db.Items.Add(new Item { Id = 5, Name = "Lamp", ShortName = "lamp" });
        db.Messages.Add(new Message { Id = 9, Text = "Hello" });
        return db;
    }

    [TestMethod]
    public void ValidRoomDraftPasses()
    {
        var db = BuildDatabase();
        var draft = new Room { Id = 2, Name = "Attic", ExitIdNorth = 0 };

        CollectionAssert.AreEqual(new string[0], DraftValidator.Validate(draft, db));
    }

    [TestMethod]
    public void RoomDraftRequiresName()
    {
        var db = BuildDatabase();
        var draft = new Room { Id = 2, Name = "" };

        var problems = DraftValidator.Validate(draft, db);
        Assert.IsTrue(problems.Any(p => p.Contains("name")));
    }

    [TestMethod]
    public void RoomDraftRejectsDanglingExit()
    {
        var db = BuildDatabase();
        var draft = new Room { Id = 2, Name = "Attic", ExitIdSouth = 99 };

        var problems = DraftValidator.Validate(draft, db);
        Assert.IsTrue(problems.Any(p => p.Contains("south") && p.Contains("99")));
    }

    [TestMethod]
    public void RoomDraftRejectsSelfExit()
    {
        var db = BuildDatabase();
        // The draft's id is already in the database (edit mode), so an exit
        // pointing at it references itself.
        var draft = new Room { Id = 0, Name = "Attic", ExitIdUp = 0 };

        var problems = DraftValidator.Validate(draft, db);
        Assert.IsTrue(problems.Any(p => p.Contains("points at itself")), string.Join(" | ", problems));
    }

    [TestMethod]
    public void WordDraftRejectsDuplicateNameCaseInsensitively()
    {
        var db = BuildDatabase();
        var draft = new Word { Id = 2, Name = "GO", WordType = WordTypes.Noun };

        var problems = DraftValidator.Validate(draft, db);
        Assert.IsTrue(problems.Any(p => p.Contains("'GO'") || p.Contains("'go'")));
    }

    [TestMethod]
    public void WordDraftAllowsEditingOwnName()
    {
        var db = BuildDatabase();
        var existing = db.Words.First(w => w.Id == 1);
        var draft = new Word { Id = 1, Name = "lamp", WordType = WordTypes.Noun };

        // Re-saving the same word with the same name must not collide with itself.
        CollectionAssert.AreEqual(new string[0], DraftValidator.Validate(draft, db));
        Assert.IsNotNull(existing);
    }

    [TestMethod]
    public void WordDraftRejectsAliasCollidingWithAnotherWord()
    {
        var db = BuildDatabase();
        var draft = new Word { Id = 2, Name = "Goose", WordType = WordTypes.Noun, Aliases = { "go" } };

        var problems = DraftValidator.Validate(draft, db);
        Assert.IsTrue(problems.Any(p => p.Contains("'go'")));
    }

    [TestMethod]
    public void ItemDraftRequiresShortName()
    {
        var db = BuildDatabase();
        var draft = new Item { Id = 6, Name = "Torch", ShortName = "" };

        var problems = DraftValidator.Validate(draft, db);
        Assert.IsTrue(problems.Any(p => p.Contains("short name")));
    }

    [TestMethod]
    public void MessageDraftRequiresText()
    {
        var db = BuildDatabase();
        var draft = new Message { Id = 10, Text = " " };

        var problems = DraftValidator.Validate(draft, db);
        Assert.IsTrue(problems.Any(p => p.Contains("text")));
    }

    [TestMethod]
    public void ActionDraftRejectsUnknownMessageId()
    {
        var db = BuildDatabase();
        var draft = new GgeAction
        {
            Id = 0,
            TriggerVerbId = 0,
            Commands = { new ActionCommand { Command = ActionCommands.DisplayMessage, ObjectId = 55 } }
        };

        var problems = DraftValidator.Validate(draft, db);
        Assert.IsTrue(problems.Any(p => p.Contains("message id 55")));
    }

    [TestMethod]
    public void ActionDraftRejectsMoveToUnknownRoom()
    {
        var db = BuildDatabase();
        var draft = new GgeAction
        {
            Id = 0,
            TriggerVerbId = 0,
            Commands = { new ActionCommand { Command = ActionCommands.MoveToRoom, ObjectId = 12 } }
        };

        var problems = DraftValidator.Validate(draft, db);
        Assert.IsTrue(problems.Any(p => p.Contains("room id 12")));
    }

    [TestMethod]
    public void ActionDraftAllowsFlagAndCounterObjectIds()
    {
        var db = BuildDatabase();
        var draft = new GgeAction
        {
            Id = 0,
            TriggerVerbId = 0,
            Conditions = { new ActionCondition { Condition = ActionConditions.FlagIsSet, ObjectId = 3 } },
            Commands = { new ActionCommand { Command = ActionCommands.SetFlag, ObjectId = 4 } }
        };

        CollectionAssert.AreEqual(new string[0], DraftValidator.Validate(draft, db));
    }

    [TestMethod]
    public void ActionDraftAllowsGoWordAsTriggerNoun()
    {
        // Noun id 0 is the sacred 'go' word (a Verb); continuation actions use
        // it as a wildcard trigger and must not be flagged.
        var db = BuildDatabase();
        var draft = new GgeAction
        {
            Id = 1,
            TriggerVerbId = 0,
            TriggerNounId = 0,
            Commands = { new ActionCommand { Command = ActionCommands.NewLine } }
        };

        CollectionAssert.AreEqual(new string[0], DraftValidator.Validate(draft, db));
    }

    [TestMethod]
    public void ActionDraftRejectsNonNounTriggerNoun()
    {
        var db = BuildDatabase();
        // The fixture has only one verb ('go'); add another to misuse as a noun.
        db.Words.Add(new Word { Id = 2, Name = "push", WordType = WordTypes.Verb });

        var draft = new GgeAction
        {
            Id = 1,
            TriggerVerbId = 0,
            // 'go' (id 0) is allowed as a wildcard; 'push' is not a valid noun.
            TriggerNounId = 2,
            Commands = { new ActionCommand { Command = ActionCommands.NewLine } }
        };

        var problems = DraftValidator.Validate(draft, db);
        Assert.IsTrue(problems.Any(p => p.Contains("not a Noun")), string.Join(" | ", problems));
    }

    [TestMethod]
    public void ExchangeItemRoomsTreatsParameter2AsItemId()
    {
        var db = BuildDatabase();
        db.Items.Add(new Item { Id = 6, Name = "Goblet", ShortName = "goblet" });

        var valid = new GgeAction
        {
            Id = 1,
            TriggerVerbId = 0,
            Commands = { new ActionCommand { Command = ActionCommands.ExchangeItemRooms, ObjectId = 5, Parameter2 = 6 } }
        };
        CollectionAssert.AreEqual(new string[0], DraftValidator.Validate(valid, db));

        var invalid = new GgeAction
        {
            Id = 2,
            TriggerVerbId = 0,
            Commands = { new ActionCommand { Command = ActionCommands.ExchangeItemRooms, ObjectId = 5, Parameter2 = 99 } }
        };
        var problems = DraftValidator.Validate(invalid, db);
        Assert.IsTrue(problems.Any(p => p.Contains("item id 99")), string.Join(" | ", problems));
    }
}