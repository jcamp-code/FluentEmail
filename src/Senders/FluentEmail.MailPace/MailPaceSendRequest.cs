using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FluentEmail.MailPace;

public class MailPaceSendRequest
{
    [JsonPropertyName("from")] public string From { get; set; }
    [JsonPropertyName("to")] public string To { get; set; }
    [JsonPropertyName("cc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string Cc { get; set; }
    [JsonPropertyName("bcc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string Bcc { get; set; }
    [JsonPropertyName("subject")] public string Subject { get; set; }
    [JsonPropertyName("htmlbody"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string HtmlBody { get; set; }
    [JsonPropertyName("textbody"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string TextBody { get; set; }
    [JsonPropertyName("replyto"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string ReplyTo { get; set; }
    [JsonPropertyName("attachments")] public List<MailPaceAttachment> Attachments { get; set; } = new(0);
    [JsonPropertyName("tags")] public List<string> Tags { get; set; } = new(0);
}