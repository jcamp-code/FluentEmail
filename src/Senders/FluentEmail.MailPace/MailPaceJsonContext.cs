using System.Text.Json;
using System.Text.Json.Serialization;
using FluentEmail.Shared;

namespace FluentEmail.MailPace;

[JsonSerializable(typeof(MailPaceSendRequest))]
[JsonSerializable(typeof(MailPaceResponse))]
internal partial class MailPaceJsonContext : JsonSerializerContext
{
    // Matches what Newtonsoft.Json sent and accepted before: unescaped text, case-insensitive property names
    internal static MailPaceJsonContext Compatible { get; } = new(new JsonSerializerOptions
    {
        Encoder = NewtonsoftCompatibleJsonEncoder.Instance,
        PropertyNameCaseInsensitive = true
    });
}
