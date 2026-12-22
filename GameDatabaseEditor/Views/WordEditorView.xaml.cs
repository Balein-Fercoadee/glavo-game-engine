using GameEngine.GameData;

namespace GameDatabaseEditor.Views;

public partial class WordEditorView : ContentView
{
    private Word? _editedWord;
    private string _aliasesText = string.Empty;

    /// <summary>
    /// Gets or sets the <c>Word</c> to be added/edited.
    /// </summary>
    public Word? EditedWord
    {
        get { return _editedWord; }
        set
        {
            _editedWord = value;
            if (value != null)
            {
                AliasesText = string.Join(", ", value.Aliases);
            }
            this.BindingContext = value;
        }
    }

    /// <summary>
    /// Gets or sets the comma-separated aliases shown in the editor. Setting it
    /// updates the edited word's alias list.
    /// </summary>
    public string AliasesText
    {
        get => _aliasesText;
        set
        {
            if (_aliasesText == value)
            {
                return;
            }
            _aliasesText = value;
            base.OnPropertyChanged(nameof(AliasesText));

            if (_editedWord != null)
            {
                _editedWord.Aliases = SplitAliases(value);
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

    private static List<string> SplitAliases(string? text)
    {
        return string.IsNullOrWhiteSpace(text)
            ? new List<string>()
            : text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
    }
}