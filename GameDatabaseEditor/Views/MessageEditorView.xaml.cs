using GameEngine.GameData;

namespace GameDatabaseEditor.Views;

public partial class MessageEditorView : ContentView
{
    private Message? _editedMessage;

    /// <summary>
    /// Gets or sets the <c>Message</c> to be added/edited.
    /// </summary>
    public Message? EditedMessage
    {
        get { return _editedMessage; }
        set
        {
            _editedMessage = value;
            this.BindingContext = _editedMessage;
        }
    }

    public MessageEditorView()
    {
        InitializeComponent();
    }
}