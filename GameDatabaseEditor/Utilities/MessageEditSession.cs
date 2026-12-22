using GameEngine.GameData;

namespace GameDatabaseEditor.Utilities;

/// <summary>
/// Holds a draft copy of a <c>Message</c> so edits are only committed to the
/// original when Save is called. Mirrors <see cref="RoomEditSession"/>.
/// </summary>
internal sealed class MessageEditSession
{
    private readonly Message _message;

    /// <summary>
    /// Gets the draft message that the editor binds to.
    /// </summary>
    public Message Draft { get; }

    public MessageEditSession(Message message)
    {
        _message = message;
        Draft = new Message
        {
            Id = message.Id,
            Text = message.Text
        };
    }

    /// <summary>
    /// Commits the draft's text to the original message. The Id is never changed.
    /// </summary>
    public void Save()
    {
        _message.Text = Draft.Text;
    }
}