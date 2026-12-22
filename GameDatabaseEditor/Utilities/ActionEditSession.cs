using GameEngine.GameData;
using GgeAction = GameEngine.GameData.Action;

namespace GameDatabaseEditor.Utilities;

/// <summary>
/// Holds a draft copy of an <c>Action</c> so edits are only committed to the
/// original when Save is called. Mirrors <see cref="RoomEditSession"/>.
/// </summary>
internal sealed class ActionEditSession
{
    private readonly GgeAction _action;

    /// <summary>
    /// Gets the draft action that the editor binds to.
    /// </summary>
    public GgeAction Draft { get; }

    public ActionEditSession(GgeAction action)
    {
        _action = action;
        Draft = new GgeAction
        {
            Id = action.Id,
            Description = action.Description,
            TriggerVerbId = action.TriggerVerbId,
            TriggerNounId = action.TriggerNounId,
            Commands = new System.Collections.ObjectModel.ObservableCollection<ActionCommand>(
                action.Commands.Select(c => CloneCommand(c))),
            Conditions = new System.Collections.ObjectModel.ObservableCollection<ActionCondition>(
                action.Conditions.Select(c => CloneCondition(c)))
        };
    }

    /// <summary>
    /// Commits the draft's fields to the original action. The Id is never changed.
    /// </summary>
    public void Save()
    {
        _action.Description = Draft.Description;
        _action.TriggerVerbId = Draft.TriggerVerbId;
        _action.TriggerNounId = Draft.TriggerNounId;

        _action.Commands.Clear();
        foreach (var command in Draft.Commands)
        {
            _action.Commands.Add(CloneCommand(command));
        }

        _action.Conditions.Clear();
        foreach (var condition in Draft.Conditions)
        {
            _action.Conditions.Add(CloneCondition(condition));
        }
    }

    private static ActionCommand CloneCommand(ActionCommand command) => new ActionCommand
    {
        Command = command.Command,
        ObjectId = command.ObjectId,
        Parameter2 = command.Parameter2
    };

    private static ActionCondition CloneCondition(ActionCondition condition) => new ActionCondition
    {
        Condition = condition.Condition,
        ObjectId = condition.ObjectId
    };
}