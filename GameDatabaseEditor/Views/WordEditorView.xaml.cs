using GameEngine.GameData;

namespace GameDatabaseEditor.Views;

public partial class WordEditorView : ContentView
{
    private Word? _editedWord;

    /// <summary>
    /// Gets or sets the <c>Word</c> to be added/edited.
    /// </summary>
    public Word? EditedWord
    {
        get { return _editedWord; }
        set
        {
            _editedWord = value;

            // Word does not implement INotifyPropertyChanged, so bindings to its
            // Id/Name will not refresh on their own. Set the BindingContext first,
            // then select the Type picker explicitly and force the plain bindings to
            // re-read. The Aliases entry is handled by a two-way converter bound
            // directly to Word.Aliases. See readme "Upcoming work" for the proper
            // model-wide fix planned for later.
            this.BindingContext = value;

            if (value != null)
            {
                SelectWordType(value.WordType);
                RefreshScalarBindings();
            }
        }
    }

    public WordEditorView()
    {
        InitializeComponent();

        pckWordType.ItemsSource = Enum.GetValues(typeof(WordTypes)).Cast<WordTypes>().ToList();
        pckWordType.SelectedIndexChanged += (sender, e) =>
        {
            if (_editedWord != null && pckWordType.SelectedItem is WordTypes wordType)
            {
                _editedWord.WordType = wordType;
            }
        };
    }

    /// <summary>
    /// Selects the Type picker entry matching the given word type without triggering
    /// the SelectedChanged handler's write-back (the value already matches).
    /// </summary>
    private void SelectWordType(WordTypes wordType)
    {
        var values = (WordTypes[])Enum.GetValues(typeof(WordTypes));
        pckWordType.SelectedIndex = Array.IndexOf(values, wordType);
    }

    /// <summary>
    /// Re-pushes the Id and Name bindings. Because <see cref="Word"/> does not raise
    /// PropertyChanged, temporarily clearing and restoring the BindingContext forces
    /// the plain bindings to re-read the current values.
    /// </summary>
    private void RefreshScalarBindings()
    {
        var context = this.BindingContext;
        this.BindingContext = null;
        this.BindingContext = context;
    }
}