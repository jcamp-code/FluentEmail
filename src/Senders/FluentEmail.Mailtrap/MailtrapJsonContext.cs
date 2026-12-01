using System.Collections.Generic;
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
    }
}
