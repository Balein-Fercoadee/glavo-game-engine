namespace GameEngine.GameData;

/// <summary>
/// A string that will be displayed to the player. Usually triggered as part of an <c>Action</c>.
/// </summary>
public class Message : BaseGameObject, IIdentifiable
{
    private string _text = string.Empty;

    /// <summary>
    /// Gets or sets the internal ID of the Message. Players never know about these.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the text of the Message.
    /// </summary>
    public string Text
    {
        get => _text;
        set
        {
            if (_text != value)
            {
                _text = value;
                OnPropertyChanged();
            }
        }
    }

    public Message()
    {
    }
}