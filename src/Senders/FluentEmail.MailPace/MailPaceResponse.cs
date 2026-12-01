using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FluentEmail.MailPace;

public class MailPaceResponse
{
    [JsonPropertyName("id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull), JsonConverter(typeof(LenientStringConverter))] public string Id { get; set; }
    [JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull), JsonConverter(typeof(LenientStringConverter))] public string Status { get; set; }
    [JsonPropertyName("error"), JsonConverter(typeof(LenientStringConverter))] public string Error { get; set; }
    [JsonPropertyName("errors")] public Dictionary<string, List<string>> Errors { get; set; } = new();
}