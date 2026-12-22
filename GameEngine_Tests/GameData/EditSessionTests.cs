using System.Text.Json;
using GameDatabaseEditor.Utilities;
using GameEngine.GameData;
using GgeAction = GameEngine.GameData.Action;

namespace GameEngine_Tests.GameData;

[TestClass]
public class EditSessionTests
{
    [TestMethod]
    public void WordRaisesPropertyChangedForEditedProperties()
    {
        var word = new Word { Id = 20, Name = "shake", WordType = WordTypes.Verb };
        var raised = new List<string?>();
        ((System.ComponentModel.INotifyPropertyChanged)word).PropertyChanged +=
            (sender, args) => raised.Add(args.PropertyName);

        word.Name = "shaken";
        word.WordType = WordTypes.Noun;
        word.Aliases = new List<string> { "sh" };

        CollectionAssert.AreEqual(
            new[] { nameof(Word.Name), nameof(Word.WordType), nameof(Word.Aliases) }, raised);
    }

    [TestMethod]
    public void WordDoesNotRaisePropertyChangedWhenValueUnchanged()
    {
        var word = new Word { Id = 20, Name = "shake", WordType = WordTypes.Verb };
        var raised = new List<string?>();
        ((System.ComponentModel.INotifyPropertyChanged)word).PropertyChanged +=
            (sender, args) => raised.Add(args.PropertyName);

        word.Name = "shake";
        word.WordType = WordTypes.Verb;

        Assert.AreEqual(0, raised.Count);
    }

    [TestMethod]
    public void WordRoundTripsThroughJsonWithNotifyProperties()
    {
        var word = new Word
        {
            Id = 20,
            Name = "shake",
            WordType = WordTypes.Verb,
            Aliases = new List<string> { "sh", "rattle" }
        };

        var json = JsonSerializer.Serialize(word);
        var deserialized = JsonSerializer.Deserialize<Word>(json);

        Assert.IsNotNull(deserialized);
        Assert.AreEqual(20, deserialized.Id);
        Assert.AreEqual("shake", deserialized.Name);
        Assert.AreEqual(WordTypes.Verb, deserialized.WordType);
        CollectionAssert.AreEqual(new[] { "sh", "rattle" }, deserialized.Aliases.ToArray());
    }
    [TestMethod]
    public void ItemDraftChangesDoNotAffectOriginalUntilSaved()
    {
        var item = new Item { Id = 7, Name = "Lamp", ShortName = "lamp", Description = "A brass lamp", CanTake = true, IsTreasure = false };
        var session = new ItemEditSession(item);

        session.Draft.Name = "Oiled Lamp";
        session.Draft.ShortName = "oiled";
        session.Draft.Description = "Shiny";
        session.Draft.CanTake = false;
        session.Draft.IsTreasure = true;

        Assert.AreEqual("Lamp", item.Name);
        Assert.AreEqual("lamp", item.ShortName);
        Assert.IsTrue(item.CanTake);
        Assert.IsFalse(item.IsTreasure);

        session.Save();

        Assert.AreEqual(7, item.Id);
        Assert.AreEqual("Oiled Lamp", item.Name);
        Assert.AreEqual("oiled", item.ShortName);
        Assert.AreEqual("Shiny", item.Description);
        Assert.IsFalse(item.CanTake);
        Assert.IsTrue(item.IsTreasure);
    }

    [TestMethod]
    public void WordDraftChangesDoNotAffectOriginalUntilSaved()
    {
        var word = new Word { Id = 20, Name = "shake", WordType = WordTypes.Verb, Aliases = new List<string> { "sh" } };
        var session = new WordEditSession(word);

        session.Draft.Name = "shaken";
        session.Draft.WordType = WordTypes.Noun;
        session.Draft.Aliases.Add("rattle");

        Assert.AreEqual("shake", word.Name);
        Assert.AreEqual(WordTypes.Verb, word.WordType);
        CollectionAssert.AreEqual(new[] { "sh" }, word.Aliases.ToArray());

        session.Save();

        Assert.AreEqual(20, word.Id);
        Assert.AreEqual("shaken", word.Name);
        Assert.AreEqual(WordTypes.Noun, word.WordType);
        CollectionAssert.AreEqual(new[] { "sh", "rattle" }, word.Aliases.ToArray());
    }

    [TestMethod]
    public void MessageDraftChangesDoNotAffectOriginalUntilSaved()
    {
        var message = new Message { Id = 3, Text = "You feel a draft." };
        var session = new MessageEditSession(message);

        session.Draft.Text = "Cold air flows past you.";

        Assert.AreEqual("You feel a draft.", message.Text);

        session.Save();

        Assert.AreEqual(3, message.Id);
        Assert.AreEqual("Cold air flows past you.", message.Text);
    }

    [TestMethod]
    public void ActionDraftChangesDoNotAffectOriginalUntilSaved()
    {
        var action = new GgeAction
        {
            Id = 1,
            Description = "Pull the lever."
        };
        var session = new ActionEditSession(action);

        session.Draft.Description = "Edited description";
        session.Draft.TriggerVerbId = 99;
        session.Draft.Conditions.Add(new ActionCondition { Condition = ActionConditions.PlayerHasItem, ObjectId = 5 });
        session.Draft.Commands.Add(new ActionCommand { Command = ActionCommands.DisplayMessage, ObjectId = 10 });

        Assert.AreEqual("Pull the lever.", action.Description);
        Assert.AreEqual(-1, action.TriggerVerbId);
        Assert.AreEqual(0, action.Conditions.Count);
        Assert.AreEqual(0, action.Commands.Count);

        session.Save();

        Assert.AreEqual(1, action.Id);
        Assert.AreEqual("Edited description", action.Description);
        Assert.AreEqual(99, action.TriggerVerbId);
        Assert.AreEqual(1, action.Conditions.Count);
        Assert.AreEqual(ActionConditions.PlayerHasItem, action.Conditions[0].Condition);
        Assert.AreEqual(1, action.Commands.Count);
        Assert.AreEqual(ActionCommands.DisplayMessage, action.Commands[0].Command);
    }

    [TestMethod]
    public void ActionSaveReplacesCollectionsWithDraftContents()
    {
        var action = new GgeAction
        {
            Id = 1,
            Description = "Pull the lever."
        };
        var session = new ActionEditSession(action);

        session.Draft.Commands.Clear();
        session.Draft.Conditions.Clear();
        session.Save();

        Assert.AreEqual(0, action.Commands.Count);
        Assert.AreEqual(0, action.Conditions.Count);
    }
}