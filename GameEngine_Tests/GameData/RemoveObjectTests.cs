using GameDatabaseEditor.Utilities;
using GameEngine.GameData;
using GgeAction = GameEngine.GameData.Action;

namespace GameEngine_Tests.GameData;

[TestClass]
public class RemoveObjectTests
{
    private static GameDatabase BuildDatabase()
    {
        var db = new GameDatabase();

        db.Words.Add(new Word { Id = 20, Name = "pull", WordType = WordTypes.Verb });
        db.Items.Add(new Item { Id = 30, Name = "Lever", ShortName = "lever" });
        db.Messages.Add(new Message { Id = 40, Text = "Click!" });
        db.Rooms.Add(new Room { Id = 0, Name = "Store Room" });
        db.Rooms.Add(new Room { Id = 1, Name = "Lever Room" });
        db.Rooms.Add(new Room { Id = 2, Name = "Other Room" });
        db.Rooms[1].ExitIdNorth = 2;
        db.StartingRoomId = 1;
        db.TreasureRoomId = 0;
        db.Rooms[1].ContainedItemIds.Add(30);

        var action = new GgeAction
        {
            Id = 50,
            Description = "Pull the lever.",
            TriggerVerbId = 20,
            TriggerNounId = -1
        };
        action.Conditions.Add(new ActionCondition { Condition = ActionConditions.PlayerInRoom, ObjectId = 1 });
        action.Commands.Add(new ActionCommand { Command = ActionCommands.DisplayMessage, ObjectId = 40 });
        action.Commands.Add(new ActionCommand { Command = ActionCommands.MoveToRoom, ObjectId = 2 });
        action.Commands.Add(new ActionCommand { Command = ActionCommands.SetFlag, ObjectId = 30 });
        db.Actions.Add(action);

        return db;
    }

    [TestMethod]
    public void RemoveWordClearsActionTriggers()
    {
        var db = BuildDatabase();

        GeneralUtilities.RemoveWord(db, db.Words[0]);

        Assert.AreEqual(0, db.Words.Count);
        Assert.AreEqual(-1, db.Actions[0].TriggerVerbId);
    }

    [TestMethod]
    public void RemoveItemClearsRoomContentsAndActionReferences()
    {
        var db = BuildDatabase();

        GeneralUtilities.RemoveItem(db, db.Items[0]);

        Assert.AreEqual(0, db.Items.Count);
        Assert.AreEqual(0, db.Rooms[1].ContainedItemIds.Count);
        // The SetFlag command referenced item id 30 and must be removed.
        Assert.AreEqual(2, db.Actions[0].Commands.Count);
        Assert.IsFalse(db.Actions[0].Commands.Any(c => c.ObjectId == 30));
        // The PlayerInRoom condition (ObjectId 1 = room) must survive.
        Assert.AreEqual(1, db.Actions[0].Conditions.Count);
    }

    [TestMethod]
    public void RemoveMessageClearsDisplayMessageCommands()
    {
        var db = BuildDatabase();

        GeneralUtilities.RemoveMessage(db, db.Messages[0]);

        Assert.AreEqual(0, db.Messages.Count);
        Assert.AreEqual(2, db.Actions[0].Commands.Count);
        Assert.IsFalse(db.Actions[0].Commands.Any(c => c.Command == ActionCommands.DisplayMessage));
    }
}