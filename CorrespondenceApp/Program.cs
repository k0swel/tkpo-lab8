using ColoredConsole;
namespace CorrespondenceApp;
internal static class Program
{
    internal static IConsole Output { get; } = new TimestampDecorator(new ConsoleOutput());

    static void Main() {
        Application app = new();
        app.Run();
    }
}
