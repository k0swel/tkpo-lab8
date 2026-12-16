using ColoredConsole;
using CorrespondenceApp.Strategies;
namespace CorrespondenceApp;
public class RegistrationJournal
{
    private InputReader input_reader = new();

    private readonly IConsole console = Program.Output;

    public int Number { get; private set; }
    public string Name { get; private set; }
    private Correspondence[] _items = Array.Empty<Correspondence>();
    private IFormatStrategy _strategy = new TextFormat();
    public IReadOnlyList<Correspondence> Items => Array.AsReadOnly(_items);
    public RegistrationJournal() : this(0, "") { }
    public RegistrationJournal(int number, string name)
    { Number = number; Name = name; }
    public RegistrationJournal(RegistrationJournal other)
        : this(other.Number, other.Name)
    { _items = other._items.Select(x => x.Copy()).ToArray(); _strategy = other._strategy; }
    ~RegistrationJournal() { }
    public void Input()
    {
        if (Number != 0) throw new InvalidOperationException("Номер уже задан.");
        int number = input_reader.Number("Номер: ");
        Name = input_reader.Read("Название: ");
        Number = number;
    }
    public void Add(Correspondence item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (!InputReader.IsValidText(item.Subject) || !InputReader.IsValidText(item.Sender) ||
            (item is Email email && !InputReader.IsValidText(email.EmailAddress)) ||
            (item is PostalLetter letter && !InputReader.IsValidText(letter.PostalAddress)))
            throw new ArgumentException("Тема, отправитель и адрес (если требуется) должны быть заполнены без повреждённых символов.", nameof(item));
        Array.Resize(ref _items, _items.Length + 1);
        _items[^1] = item;
    }
    public bool Remove(int index)
    {
        if (index < 0 || index >= _items.Length) return false;
        _items = _items.Where((_, i) => i != index).ToArray();
        return true;
    }
    public void SetFormatStrategy(IFormatStrategy strategy) => _strategy = strategy;
    public string FormatRecords() => _strategy.Format(_items);
    public void Output()
    {
        console.Header($"Журнал №{Number}: {Name}");
        if (_items.Length == 0) console.Warning("Журнал пуст.");
        else console.WriteLine(FormatRecords());
    }
}
