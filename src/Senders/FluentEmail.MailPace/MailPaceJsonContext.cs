using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluentEmail.MailPace;

[JsonSerializable(typeof(MailPaceSendRequest))]
[JsonSerializable(typeof(MailPaceResponse))]
internal partial class MailPaceJsonContext : JsonSerializerContext
{
    // Reads responses as Newtonsoft.Json did, with case-insensitive property names
    internal static MailPaceJsonContext Compatible { get; } = new(new JsonSerializerOptions
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNameCaseInsensitive = true
    });
}
