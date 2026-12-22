using System.ComponentModel;

namespace GameEngine.GameData;

/// <summary>
/// Verbs and Nouns that the game understands. There are certain Words that are common within every GGE game.
/// </summary>
public class Word : IIdentifiable
{
    /// <summary>
    /// Gets or sets the internal ID of the Word. Players never know about these.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the alternate spellings or abbreviations the player can type for the Word
    /// (for example, <c>n</c> for <c>north</c>).
    /// </summary>
    public List<string> Aliases { get; set; }

    /// <summary>
    /// Gets or sets the Word as it is known by the game.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets whether the Word is a Noun or a Verb.
    /// </summary>
    public WordTypes WordType { get; set; }

    public Word()
    {
        Aliases = new List<string>();
        Name = string.Empty;
    }
}

/// <summary>
/// Enumeration of the types a <c>Word</c> can be.
/// </summary>
public enum WordTypes
{
    /// <summary>
    /// A thing in the game world that the player can refer to.
    /// </summary>
    Noun = 1,
    /// <summary>
    /// An action the player can perform.
    /// </summary>
    Verb = 2
}