namespace GameEngine;

/// <summary>
/// Abstraction over the output surface used by the game engine.
/// <para>Mirrors the <see cref="Console.Write(string)"/> and
/// <see cref="Console.WriteLine(string)"/> methods so that game logic can
/// produce output without depending on the console directly.</para>
/// </summary>
public interface IGameOutput
{
    /// <summary>
    /// Writes text without a trailing newline.
    /// </summary>
    void Write(string? text);

    /// <summary>
    /// Writes text followed by a newline.
    /// </summary>
    void WriteLine(string? text = null);

    /// <summary>
    /// Writes text in the specified color without a trailing newline.
    /// </summary>
    void Write(string? text, ConsoleColor color);

    /// <summary>
    /// Writes text in the specified color followed by a newline.
    /// </summary>
    void WriteLine(string? text, ConsoleColor color);
}