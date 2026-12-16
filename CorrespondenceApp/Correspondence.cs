using ColoredConsole;
namespace CorrespondenceApp;
public class Correspondence
{
    private readonly IConsole console = Program.Output;
    private InputReader input_reader = new();

    public DateTime Date { get; set; }
    public string Subject { get; set; }
    public string Sender { get; set; }
    public Correspondence() : this(DateTime.Today, "", "") { }
    public Correspondence(DateTime date, string subject, string sender)
    { Date = date; Subject = subject; Sender = sender; }
    public Correspondence(Correspondence other)
        : this(other.Date, other.Subject, other.Sender) { }
    ~Correspondence() { }
    public virtual void Input()
    {
        Date = input_reader.Date();
        Subject = input_reader.Read("Тема: ");
        Sender = input_reader.Read("Отправитель: ");
    }
    public virtual string Describe() =>
        $"Корреспонденция | {Date:dd.MM.yyyy} | {Subject} | {Sender}";
    public virtual Correspondence Copy() => new Correspondence(this);
    public void Output() => console.WriteLine(Describe());
}
