using System.Net;
namespace CorrespondenceApp.Strategies;
public class HtmlFormat : IFormatStrategy
{
    public string Name => "HTML";
    public string Format(Correspondence[] items) =>
        string.Join(Environment.NewLine, items.Select(x =>
            $"<p>{WebUtility.HtmlEncode(x.Describe())}</p>"));
}
