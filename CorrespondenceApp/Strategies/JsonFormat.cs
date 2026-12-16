using System.Text.Json;
using System.Text.Encodings.Web;
namespace CorrespondenceApp.Strategies;
public class JsonFormat : IFormatStrategy
{
    public string Name => "JSON";
    public string Format(Correspondence[] items) => JsonSerializer.Serialize(
        items.Select(item => new
        {
            Type = item.GetType().Name,
            Date = item.Date.ToString("dd.MM.yyyy"),
            item.Subject,
            item.Sender,
            Address = item switch
            {
                Email email => email.EmailAddress,
                PostalLetter letter => letter.PostalAddress,
                _ => null
            }
        }), new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
}
