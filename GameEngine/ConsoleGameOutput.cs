namespace GameEngine;

/// <summary>
/// An <see cref="IGameOutput"/> implementation that writes to the console.
/// </summary>
public class ConsoleGameOutput : IGameOutput
{
    public void Write(string? text) => Console.Write(text);

    public void WriteLine(string? text = null) => Console.WriteLine(text);
}