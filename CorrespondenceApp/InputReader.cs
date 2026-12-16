using System.Globalization;
using ColoredConsole;
namespace CorrespondenceApp;
public class InputReader
{
    private readonly IConsole console = Program.Output;

    public static bool IsValidText(string? value) =>
        !string.IsNullOrWhiteSpace(value) && !value.Any(char.IsControl) &&
        !value.Contains('\uFFFD');

    public  string Read(string prompt)
    {
        while (true)
        {
            console.Prompt(prompt);
            string value = Console.ReadLine() ?? throw new EndOfStreamException();
            if (IsValidText(value)) return value.Trim();
            console.Error("Пустой или повреждённый ввод. Введите значение заново.");
        }
    }
    public  int Number(string prompt)
    {
        while (true)
        {
            if (int.TryParse(Read(prompt), out int n) && n > 0) return n;
            console.Error("Введите положительное целое число.");
        }
    }
    public  DateTime Date()
    {
        while (true)
        {
            if (DateTime.TryParseExact(Read("Дата (дд.мм.гггг): "), "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)) return date;
            console.Error("Некорректная дата.");
        }
    }
}
