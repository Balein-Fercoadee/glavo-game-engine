using System.Diagnostics.CodeAnalysis;
using System.Text;
using GameEngine;

namespace GameEngine_Tests;

/// <summary>
/// An <see cref="IGameOutput"/> implementation that collects output in memory
/// so tests can assert on game messages without capturing the console.
/// </summary>
[ExcludeFromCodeCoverage]
public class RecordingGameOutput : IGameOutput
{
    private readonly StringBuilder _builder = new();

    /// <summary>
    /// Gets all text written so far, including newlines.
    /// </summary>
    public string Text => _builder.ToString();

    public void Write(string? text) => _builder.Append(text);

    public void WriteLine(string? text = null) => _builder.AppendLine(text);

    public void Write(string? text, ConsoleColor color) => _builder.Append(text);

    public void WriteLine(string? text, ConsoleColor color) => _builder.AppendLine(text);

    /// <summary>
    /// Clears all collected output.
    /// </summary>
    public void Clear() => _builder.Clear();
}