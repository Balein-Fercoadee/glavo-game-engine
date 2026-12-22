namespace GameEngine.GameData;

/// <summary>
/// A string that will be displayed to the player. Usually triggered as part of an <c>Action</c>.
/// </summary>
public class Message : IIdentifiable
{
    /// <summary>
    /// Gets or sets the internal ID of the Message. Players never know about these.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the text of the Message.
    /// </summary>
    public string Text { get; set; }

    public Message()
    {
        Text = string.Empty;
    }
}