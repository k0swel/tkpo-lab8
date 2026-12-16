namespace CorrespondenceApp.Strategies;
public class NumberedFormat : IFormatStrategy
{
    public string Name => "Numbered";
    public string Format(Correspondence[] items) =>
        string.Join(Environment.NewLine, items.Select((x, i) =>
            $"{i + 1}. {x.Describe()}"));
}
