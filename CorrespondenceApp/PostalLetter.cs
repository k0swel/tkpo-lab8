namespace CorrespondenceApp;
public class PostalLetter : Correspondence
{
    private InputReader input_reader = new();

    public string PostalAddress { get; set; }
    public PostalLetter() : base() { PostalAddress = ""; }
    public PostalLetter(DateTime date, string subject, string sender, string address)
        : base(date, subject, sender) { PostalAddress = address; }
    public PostalLetter(PostalLetter other) : base(other) { PostalAddress = other.PostalAddress; }
    ~PostalLetter() { }
    public override void Input()
    { base.Input(); PostalAddress = input_reader.Read("Почтовый адрес: "); }
    public override string Describe() =>
        $"Почтовое письмо | {Date:dd.MM.yyyy} | {Subject} | {Sender} | {PostalAddress}";
    public override Correspondence Copy() => new PostalLetter(this);
}
