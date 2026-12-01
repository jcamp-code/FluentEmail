using System.Collections.Generic;
using System.Text;
using FluentEmail.Core;
using FluentEmail.MailPace;
using Newtonsoft.Json;

namespace FluentEmail.ThirdParty.Tests;

/// <summary>
/// Offline checks that the System.Text.Json MailPace sender sends and reads the same JSON as it did with Newtonsoft.Json.
/// </summary>
public class MailPaceJsonTests
{
    [Theory]
    [MemberData(nameof(MailgunJsonTests.Strings), MemberType = typeof(MailgunJsonTests))]
    public void Request_MatchesNewtonsoft(string text)
    {
        var email = new Email("from@test.test", text)
            .To("to@test.test", text)
            .To("plain@test.test")
            .CC("cc@test.test", "CC")
            .BCC("bcc@test.test")
            .ReplyTo("reply@test.test", "Reply")
            .Subject(text)
            .Body($"<p>{text}</p>", true)
            .PlaintextAlternativeBody(text)
            .Tag(text)
            .Tag("second")
            .Attach(new Attachment { Filename = "a.txt", ContentType = "text/plain", Data = new MemoryStream(Encoding.UTF8.GetBytes(text)) })
            .Attach(new Attachment { Filename = "logo.png", Data = new MemoryStream(new byte[] { 1, 2, 3 }), IsInline = true, ContentId = "logo" });

        AssertSameAsNewtonsoft(MailPaceSender.BuildSendRequestFor(email));
    }

    [Fact]
    public void MinimalRequest_MatchesNewtonsoft()
    {
        var email = new Email("from@test.test").To("to@test.test").Subject("subject").Body("text only", false);

        AssertSameAsNewtonsoft(MailPaceSender.BuildSendRequestFor(email));
    }

    [Fact]
    public void RequestWithNulls_MatchesNewtonsoft()
    {
        AssertSameAsNewtonsoft(new MailPaceSendRequest
        {
            Attachments = { new MailPaceAttachment() }
        });
    }

    [Theory]
    [InlineData("{\"id\":123,\"status\":\"queued\"}")]
    [InlineData("{\"id\":\"123\",\"status\":\"queued\"}")]
    [InlineData("{\"id\":1.5,\"status\":true,\"error\":false}")]
    [InlineData("{\"ID\":\"1\",\"Status\":\"sent\",\"unknown\":{\"a\":1}}")]
    [InlineData("{\"error\":\"Unauthorized\"}")]
    [InlineData("{\"errors\":{\"to\":[\"is invalid\",\"is missing\"],\"from\":[\"bad\"]}}")]
    [InlineData("{\"errors\":null}")]
    [InlineData("{}")]
    [InlineData("null")]
    [InlineData("<html>Bad Gateway</html>")]
    [InlineData("")]
    public void Response_ParsesLikeNewtonsoft(string body)
    {
        var actual = TryOrNull(() => MailPaceSender.Deserialize(body));
        var expected = TryOrNull(() => JsonConvert.DeserializeObject<LegacyResponse>(body));

        if (expected is null)
        {
            actual.Should().BeNull();
            return;
        }

        actual.Should().NotBeNull();
        actual.Id.Should().Be(expected.Id);
        actual.Status.Should().Be(expected.Status);
        actual.Error.Should().Be(expected.Error);
        actual.Errors.Should().BeEquivalentTo(expected.Errors);
    }

    private static void AssertSameAsNewtonsoft(MailPaceSendRequest request)
    {
        var legacy = new LegacySendRequest
        {
            From = request.From,
            To = request.To,
            Cc = request.Cc,
            Bcc = request.Bcc,
            Subject = request.Subject,
            HtmlBody = request.HtmlBody,
            TextBody = request.TextBody,
            ReplyTo = request.ReplyTo,
            Attachments = request.Attachments.Select(a => new LegacyAttachment { Name = a.Name, Content = a.Content, ContentType = a.ContentType, Cid = a.Cid }).ToList(),
            Tags = request.Tags
        };

        JsonAssert.SameJson(MailPaceSender.Serialize(request), JsonConvert.SerializeObject(legacy));
    }

    private static T TryOrNull<T>(Func<T> method) where T : class
    {
        try
        {
            return method();
        }
        catch
        {
            return null;
        }
    }

    // The MailPace models as they were with Newtonsoft.Json
    private sealed class LegacyAttachment
    {
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("content")] public string Content { get; set; }
        [JsonProperty("content_type")] public string ContentType { get; set; }
        [JsonProperty("cid", NullValueHandling = NullValueHandling.Ignore)] public string Cid { get; set; }
    }

    private sealed class LegacyResponse
    {
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)] public string Id { get; set; }
        [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)] public string Status { get; set; }
        [JsonProperty("error")] public string Error { get; set; }
        [JsonProperty("errors")] public Dictionary<string, List<string>> Errors { get; set; } = new();
    }

    private sealed class LegacySendRequest
    {
        [JsonProperty("from")] public string From { get; set; }
        [JsonProperty("to")] public string To { get; set; }
        [JsonProperty("cc", NullValueHandling = NullValueHandling.Ignore)] public string Cc { get; set; }
        [JsonProperty("bcc", NullValueHandling = NullValueHandling.Ignore)] public string Bcc { get; set; }
        [JsonProperty("subject")] public string Subject { get; set; }
        [JsonProperty("htmlbody", NullValueHandling = NullValueHandling.Ignore)] public string HtmlBody { get; set; }
        [JsonProperty("textbody", NullValueHandling = NullValueHandling.Ignore)] public string TextBody { get; set; }
        [JsonProperty("replyto", NullValueHandling = NullValueHandling.Ignore)] public string ReplyTo { get; set; }
        [JsonProperty("attachments")] public List<LegacyAttachment> Attachments { get; set; } = new(0);
        [JsonProperty("tags")] public List<string> Tags { get; set; } = new(0);
    }
}
