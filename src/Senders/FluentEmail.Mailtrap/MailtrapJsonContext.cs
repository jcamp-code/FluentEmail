using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentEmail.Mailtrap.HttpHelpers;

namespace FluentEmail.Mailtrap
{
    [JsonSerializable(typeof(Dictionary<string, object>))]
    [JsonSerializable(typeof(Dictionary<string, string>))]
    [JsonSerializable(typeof(List<Dictionary<string, string>>))]
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(MailtrapResponse))]
    [JsonSerializable(typeof(List<ApiError>))]
    internal partial class MailtrapJsonContext : JsonSerializerContext
    {
        internal static MailtrapJsonContext Relaxed { get; } = new MailtrapJsonContext(new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }
}
