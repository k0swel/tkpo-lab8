namespace CorrespondenceApp;
public class Email : Correspondence
{
    private InputReader input_reader = new();

    public string EmailAddress { get; set; }
    public Email() : base() { EmailAddress = ""; }
    public Email(DateTime date, string subject, string sender, string address)
        : base(date, subject, sender) { EmailAddress = address; }
    public Email(Email other) : base(other) { EmailAddress = other.EmailAddress; }
    ~Email() { }
    public override void Input()
    { base.Input(); EmailAddress = input_reader.Read("Email: "); }
    public override string Describe() =>
        $"Электронное письмо | {Date:dd.MM.yyyy} | {Subject} | {Sender} | {EmailAddress}";
    public override Correspondence Copy() => new Email(this);
}
