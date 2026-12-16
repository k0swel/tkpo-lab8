namespace ColoredConsole;

public abstract class IConsole 
{
    public abstract void Write(string text, ConsoleColor color = ConsoleColor.Gray);

    public abstract void WriteLine(string text, ConsoleColor color = ConsoleColor.Gray);

    public abstract void Header(string text);
    public abstract void Success(string text);
    public abstract void Error(string text);
    public abstract void Warning(string text);
    public abstract void Prompt(string text);
    public abstract void Field(string name, string value);
}

public class ConsoleOutput : IConsole
{
    public override void Write(string text, ConsoleColor color = ConsoleColor.Gray)
    {
        var previous = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = color;
            Console.Write(text);
        }
        finally
        {
            Console.ForegroundColor = previous;
        }
    }
    public override void WriteLine(string text, ConsoleColor color = ConsoleColor.Gray)
    {
        Write($"{text + "\n"}", color);
    }
    public override void Header(string text) => WriteLine(text, ConsoleColor.Cyan);
    public override void Success(string text) => WriteLine(text, ConsoleColor.Green);
    public override void Error(string text) => WriteLine(text, ConsoleColor.Red);
    public override void Warning(string text) => WriteLine(text, ConsoleColor.Yellow);
    public override void Prompt(string text) => Write(text, ConsoleColor.Yellow);
    public override void Field(string name, string value) => WriteLine($"{name}: {value}", ConsoleColor.DarkCyan);
}
