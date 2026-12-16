namespace ColoredConsole;

public abstract class ConsoleOutputBaseDecorator : IConsole
{
    private readonly IConsole _component;

    protected ConsoleOutputBaseDecorator(IConsole component)
    {
        _component = component ?? throw new ArgumentNullException(nameof(component));
    }

    public override void Write(string text, ConsoleColor color = ConsoleColor.Gray)
        => _component.Write(text, color);
    public override void WriteLine(string text, ConsoleColor color = ConsoleColor.Gray)
        => Write(text + Environment.NewLine, color);

    public override void Header(string text)
        => WriteLine(text, ConsoleColor.Cyan);

    public override void Success(string text)
        => WriteLine(text, ConsoleColor.Green);

    public override void Error(string text)
        => WriteLine(text, ConsoleColor.Red);

    public override void Warning(string text)
        => WriteLine(text, ConsoleColor.Yellow);

    public override void Prompt(string text)
        => Write(text, ConsoleColor.Yellow);

    public override void Field(string name, string value)
        => WriteLine($"{name}: {value}", ConsoleColor.DarkCyan);
}

public sealed class TimestampDecorator : ConsoleOutputBaseDecorator
{
    public TimestampDecorator(IConsole component) : base(component) { }

    public override void Write(string text, ConsoleColor color = ConsoleColor.Gray)
    {
        long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        base.Write($"[{timestamp}] {text}", color);
    }
}
