using System.Collections.ObjectModel;
using GameEngine.GameData;
using GgeAction = GameEngine.GameData.Action;

namespace GameDatabaseEditor.Views;

public partial class ActionEditorView : ContentView
{
    private GgeAction? _editedAction;

    /// <summary>
    /// Gets or sets the <c>Action</c> to be added/edited.
    /// </summary>
    public GgeAction? EditedAction
    {
        get { return _editedAction; }
        set
        {
            _editedAction = value;
            this.BindingContext = _editedAction;
        }
    }

    /// <summary>
    /// Gets or sets the collection of Words shown in the trigger pickers, including an "Unset" entry.
    /// </summary>
    public IEnumerable<Word>? Words
    {
        set
        {
            var wordList = SetupWordCollection(value);
            pckTriggerVerbId.ItemsSource = wordList;
            pckTriggerNounId.ItemsSource = wordList;
        }
    }

    /// <summary>
    /// Gets the list of condition types offered by the condition editors.
    /// </summary>
    public IList<ActionConditions> ConditionTypes { get; }

    /// <summary>
    /// Gets the list of command types offered by the command editors.
    /// </summary>
    public IList<ActionCommands> CommandTypes { get; }

    public ActionEditorView()
    {
        InitializeComponent();

        ConditionTypes = Enum.GetValues(typeof(ActionConditions)).Cast<ActionConditions>().ToList();
        CommandTypes = Enum.GetValues(typeof(ActionCommands)).Cast<ActionCommands>().ToList();
    }

    private List<Word> SetupWordCollection(IEnumerable<Word>? words)
    {
        List<Word> wordList = new List<Word>();

        wordList.Add(new Word() { Id = -1, Name = "Unset" });
        if (words != null && words.Any())
        {
            wordList.AddRange(words);
        }

        return wordList;
    }

    private void btnAddCondition_Clicked(object sender, EventArgs e)
    {
        _editedAction?.Conditions.Add(new ActionCondition());
    }

    private void btnRemoveCondition_Clicked(object sender, EventArgs e)
    {
        if (sender is Button { BindingContext: ActionCondition condition })
        {
            _editedAction?.Conditions.Remove(condition);
        }
    }

    private void btnAddCommand_Clicked(object sender, EventArgs e)
    {
        _editedAction?.Commands.Add(new ActionCommand());
    }

    private void btnRemoveCommand_Clicked(object sender, EventArgs e)
    {
        if (sender is Button { BindingContext: ActionCommand command })
        {
            _editedAction?.Commands.Remove(command);
        }
    }
}