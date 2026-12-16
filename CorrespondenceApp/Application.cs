using System.Text;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Linq;
using ColoredConsole;
using CorrespondenceApp.Repositories;
using CorrespondenceApp.Strategies;
namespace CorrespondenceApp;
public class Application
{
    private readonly IConsole console = Program.Output;
    private InputReader input_reader = new();
    public void Run()
    {
        if (OperatingSystem.IsWindows() && !Console.IsInputRedirected)
            Console.InputEncoding = Encoding.Unicode;
        if (!OperatingSystem.IsWindows() || Console.IsOutputRedirected)
            Console.OutputEncoding = Encoding.UTF8;
        var repository = new JournalRepository();
        repository.Add(new RegistrationJournal(1, "Входящая корреспонденция"));
        try
        {
            Menu(ASCII_ARTS.JOURNAL, new()
            {
                ["1"] = ("Создать журнал", () => CreateJournal(repository)),
                ["2"] = ("Список журналов", () => ShowJournals(repository)),
                ["3"] = ("Открыть журнал", () => OpenJournalCallback(repository)),
                ["4"] = ("Удалить журнал", () => DeleteJournal(repository)),
                ["5"] = ("Тестирование", new SelfTests().Run)
            }, "Выход");
        }
        catch (EndOfStreamException) { }
    }
    private void Menu(string title,
        Dictionary<string, (string Label, Action Callback)> actions, string exit)
    {
        bool running = true;
        actions["0"] = (exit, () => running = false);
        while (running)
        {
            if (!Console.IsOutputRedirected) Console.Clear();
            console.Header(title);
            foreach (var entry in actions)
                console.WriteLine($"{entry.Key}. {entry.Value.Label}");
            if (actions.TryGetValue(input_reader.Read("Выберите действие: "), out var action))
                action.Callback();
            else console.Error("Неизвестная команда.");
            if (running && !Console.IsInputRedirected && !Console.IsOutputRedirected)
            {
                console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey(true);
            }
        }
    }
    private void CreateJournal(JournalRepository repository)
    {
        var journal = new RegistrationJournal();
        journal.Input();
        if (repository.Add(journal)) console.Success("Журнал создан.");
        else console.Error("Номер уже занят.");
    }
    private void ShowJournals(JournalRepository repository)
    {
        var journals = repository.GetAll().Select(journal => new
        {
            ID = journal.Number,
            Name = journal.Name,
            Count = journal.Items.Count
        });
        string json = JsonSerializer.Serialize(journals, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
        console.WriteLine(json);
    }
    private void OpenJournalCallback(JournalRepository repository)
    {
        ShowJournals(repository);
        var journal = repository.GetByNumber(input_reader.Number("Номер: "));
        if (journal == null) console.Error("Журнал не найден.");
        else OpenJournal(journal);
    }
    private void DeleteJournal(JournalRepository repository)
    {
        ShowJournals(repository);
        int number = input_reader.Number("Номер: ");
        if (repository.GetByNumber(number) == null)
        { console.Error("Журнал не найден."); return; }
        if (input_reader.Read("Удалить журнал? (да/нет): ")
            .Equals("да", StringComparison.OrdinalIgnoreCase))
        { repository.Remove(number); console.Success("Журнал удалён."); }
    }
    private void OpenJournal(RegistrationJournal journal)
    {
        Menu($"Журнал №{journal.Number}: {journal.Name}", new()
        {
            ["1"] = ("Добавить обычную запись", () => Add(journal, new Correspondence())),
            ["2"] = ("Добавить электронное письмо", () => Add(journal, new Email())),
            ["3"] = ("Добавить почтовое письмо", () => Add(journal, new PostalLetter())),
            ["4"] = ("Показать записи", journal.Output),
            ["5"] = ("Изменить формат вывода", () => SelectFormat(journal)),
            ["8"] = ("Удалить запись", () => Remove(journal))
        }, "Назад");
    }
    private void Add(RegistrationJournal journal, Correspondence item)
    {
        item.Input();
        try { journal.Add(item); }
        catch (ArgumentException ex) { console.Error(ex.Message); return; }
        console.Success("Запись добавлена.");
    }
    private void SelectFormat(RegistrationJournal journal)
    {
        var strategies = FormatStrategyProvider.GetAll();
        console.Header("Доступные форматы");
        for (int i = 0; i < strategies.Count; i++)
            console.WriteLine($"{i + 1}. {strategies[i].Name}");
        console.WriteLine("0. Назад");
        if (!int.TryParse(input_reader.Read("Выберите формат: "), out int choice))
        { console.Error("Неизвестный формат."); return; }
        if (choice == 0) return;
        if (choice < 1 || choice > strategies.Count)
        { console.Error("Неизвестный формат."); return; }
        journal.SetFormatStrategy(strategies[choice - 1]);
        console.Success($"Выбран формат: {strategies[choice - 1].Name}");
        journal.Output();
    }
    private void Remove(RegistrationJournal journal)
    {
        if (journal.Items.Count == 0) { console.Warning("Журнал пуст."); return; }
        for (int i = 0; i < journal.Items.Count; i++)
            console.WriteLine($"{i + 1}. {journal.Items[i].Describe()}");
        if (journal.Remove(input_reader.Number("Номер записи: ") - 1))
            console.Success("Запись удалена.");
        else console.Error("Запись не найдена.");
    }
}
