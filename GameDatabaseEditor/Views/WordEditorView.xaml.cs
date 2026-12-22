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
            this.BindingContext = value;

            // Word now raises PropertyChanged, but the Picker's SelectedItem is not
            // bound in XAML because its ItemsSource is populated from an enum list in
            // code-behind; select the matching entry here instead.
            if (value != null)
            {
                SelectWordType(value.WordType);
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
}