using System.Text.Json.Serialization;

namespace FluentEmail.MailPace;

public class MailPaceAttachment
{
    [JsonPropertyName("name")] public string Name { get; set; }
    [JsonPropertyName("content")] public string Content { get; set; }
    [JsonPropertyName("content_type")] public string ContentType { get; set; }
    [JsonPropertyName("cid"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string Cid { get; set; }
}