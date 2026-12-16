namespace CorrespondenceApp.Strategies;
public class TextFormat : IFormatStrategy
{
    public string Name => "Text";
    public string Format(Correspondence[] items) =>
        string.Join(Environment.NewLine, items.Select(x => x.Describe()));
}
