using ColoredConsole;
using CorrespondenceApp.Repositories;
using CorrespondenceApp.Strategies;
namespace CorrespondenceApp;
public class SelfTests
{
    private readonly IConsole console = Program.Output;

    public void Run()
    {
        int passed = 0, failed = 0;
        void Check(string name, bool ok)
        {
            if (ok) { passed++; console.Success("PASS: " + name); }
            else { failed++; console.Error("FAIL: " + name); }
        }
        var date = new DateTime(2026, 1, 1);
        Correspondence[] items = { new Correspondence(date, "<Тема>", "А"),
            new Email(date, "Email", "Б", "b@example.com"),
            new PostalLetter(date, "Письмо", "В", "Адрес") };
        var journal = new RegistrationJournal(10, "Тест");
        foreach (var item in items) journal.Add(item);
        Check("Три типа в массиве", journal.Items.Count == 3 &&
            journal.Items[0].GetType() == typeof(Correspondence) &&
            journal.Items[1] is Email && journal.Items[2] is PostalLetter);
        Check("Конструкторы без параметров", new RegistrationJournal().Number == 0 &&
            new Correspondence().Subject == "" && new Email().EmailAddress == "" &&
            new PostalLetter().PostalAddress == "");
        var copy = new RegistrationJournal(journal);
        copy.Items[0].Subject = "Изменено";
        Check("копия", journal.Items[0].Subject == "<Тема>" &&
            copy.Items[1] is Email e && e.EmailAddress == "b@example.com" &&
            copy.Items[2] is PostalLetter p && p.PostalAddress == "Адрес");
        journal.SetFormatStrategy(new TextFormat());
        Check("Text", journal.FormatRecords().Split(Environment.NewLine).Length == 3);
        journal.SetFormatStrategy(new HtmlFormat());
        Check("HTML", journal.FormatRecords().Contains("&lt;") &&
            journal.FormatRecords().Split(Environment.NewLine).All(x =>
                x.StartsWith("<p>") && x.EndsWith("</p>")));
        Check("HTML: тема и отправитель письма", System.Net.WebUtility.HtmlDecode(
            journal.FormatRecords()).Contains("| Email | Б | b@example.com"));
        bool rejected = false;
        try { journal.Add(new Email(date, "", "", "b@example.com")); }
        catch (ArgumentException) { rejected = true; }
        Check("Запрет пустых полей", rejected && journal.Items.Count == 3);
        var previousInput = Console.In;
        try
        {
            Console.SetIn(new StringReader("07.09.2005\n\nТестовая тема\n \nТестовый отправитель\nb@example.com\n"));
            Correspondence entered = new Email();
            entered.Input();
            var inputJournal = new RegistrationJournal(12, "Ввод");
            inputJournal.Add(entered);
            inputJournal.SetFormatStrategy(new HtmlFormat());
            Check("Ввод Email и HTML", System.Net.WebUtility.HtmlDecode(inputJournal.FormatRecords())
                .Contains("| Тестовая тема | Тестовый отправитель | b@example.com"));
        }
        finally { Console.SetIn(previousInput); }
        Check("Запрет NUL и повреждённых символов", !InputReader.IsValidText("\0 \0") &&
            !InputReader.IsValidText("Ад\0рес") && !InputReader.IsValidText("\uFFFD"));
        try
        {
            Console.SetIn(new StringReader("07.09.2005\n\0\0\nТема\n\0 \0\nОтправитель\n\0 151\nУлица 151\n"));
            var letter = new PostalLetter();
            letter.Input();
            var inputJournal = new RegistrationJournal(13, "Почта");
            inputJournal.Add(letter);
            Check("Повтор повреждённого ввода почтового письма",
                inputJournal.FormatRecords().Contains("| Тема | Отправитель | Улица 151"));
        }
        finally { Console.SetIn(previousInput); }
        Check("Запрет повреждённого имени журнала", !new JournalRepository().Add(
            new RegistrationJournal(228, "\0 \0")));
        journal.SetFormatStrategy(new NumberedFormat());
        Check("Нумерация", journal.FormatRecords().StartsWith("1. "));
        var formats = FormatStrategyProvider.GetAll();
        Check("Автоматическое обнаружение стратегий", new[] { typeof(TextFormat), typeof(HtmlFormat),
            typeof(NumberedFormat), typeof(JsonFormat) }.All(t => formats.Any(x => x.GetType() == t)));
        journal.SetFormatStrategy(new JsonFormat());
        using (var json = System.Text.Json.JsonDocument.Parse(journal.FormatRecords()))
        {
            var records = json.RootElement;
            Check("JSON: типы и поля", records.GetArrayLength() == 3 &&
                records[1].GetProperty("Subject").GetString() == "Email" &&
                records[1].GetProperty("Sender").GetString() == "Б" &&
                records[2].GetProperty("Address").GetString() == "Адрес");
        }
        var repo = new JournalRepository();
        Check("Словарь", repo.Add(journal) && !repo.Add(copy) &&
            repo.GetByNumber(10) == journal);
        var second = new RegistrationJournal(11, "Другой");
        repo.Add(second);
        Check("Независимые журналы", second.Items.Count == 0 && journal.Items.Count == 3);
        Check("Удаление", journal.Remove(1) && !journal.Remove(99) &&
            journal.Items.Count == 2 && repo.Remove(10) && repo.GetByNumber(10) == null);
        console.Header($"Пройдено: {passed}; ошибок: {failed}");
    }
}
