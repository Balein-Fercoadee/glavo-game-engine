using GameEngine.GameData;

namespace GameDatabaseEditor.Utilities;

/// <summary>
/// Holds a draft copy of a <c>Word</c> so edits are only committed to the
/// original when Save is called. Mirrors <see cref="RoomEditSession"/>.
/// </summary>
internal sealed class WordEditSession
{
    private readonly Word _word;

    /// <summary>
    /// Gets the draft word that the editor binds to.
    /// </summary>
    public Word Draft { get; }

    public WordEditSession(Word word)
    {
        _word = word;
        Draft = new Word
        {
            Id = word.Id,
            Name = word.Name,
            WordType = word.WordType,
            Aliases = new List<string>(word.Aliases)
        };
    }

    /// <summary>
    /// Commits the draft's editable fields to the original word. The Id is never changed.
    /// </summary>
    public void Save()
    {
        _word.Name = Draft.Name;
        _word.WordType = Draft.WordType;
        _word.Aliases = new List<string>(Draft.Aliases);
    }
}