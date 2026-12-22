using GameEngine.GameData;

namespace GameDatabaseEditor.Views;

public partial class ItemEditorView : ContentView
{
    private Item? _editedItem;

    /// <summary>
    /// Gets or sets the <c>Item</c> to be added/edited.
    /// </summary>
    public Item? EditedItem
    {
        get { return _editedItem; }
        set
        {
            _editedItem = value;
            this.BindingContext = _editedItem;
        }
    }

    public ItemEditorView()
    {
        InitializeComponent();
    }
}