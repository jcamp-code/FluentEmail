using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using FluentEmail.Core;
using FluentEmail.Mailtrap;
using FluentEmail.Mailtrap.HttpHelpers;

namespace FluentEmail.ThirdParty.Tests;

/// <summary>
/// Offline checks that the source-generated Mailtrap JSON is the same JSON reflection-based System.Text.Json produced.
/// </summary>
public class MailtrapJsonTests
{
    [Theory]
    [MemberData(nameof(MailgunJsonTests.Strings), MemberType = typeof(MailgunJsonTests))]
    public void TemplateRequest_MatchesReflection(string text)
    {
        var email = new Email("from@test.test", text)
            .To("to@test.test", text)
            .To("second@test.test")
            .CC("cc@test.test")
            .BCC("bcc@test.test");
        var templateData = new { text, Count = 3, When = new DateTime(2024, 1, 2, 3, 4, 5, DateTimeKind.Utc), Nested = new { text } };

        var parameters = MailtrapSender.BuildMailtrapParameters(email, "template-id", templateData);

        var legacy = LegacyParameters(email, "template-id", templateData);
        JsonAssert.SameJson(JsonSerializer.Serialize(parameters, MailtrapJsonContext.Relaxed.DictionaryStringObject),
            JsonSerializer.Serialize(legacy));
    }

    [Fact]
    public void TemplateRequest_ToOnly_MatchesReflection()
    {
        var email = new Email("from@test.test").To("to@test.test");
        var templateData = new { var1 = "Test" };

        var parameters = MailtrapSender.BuildMailtrapParameters(email, "template-id", templateData);

        JsonAssert.SameJson(JsonSerializer.Serialize(parameters, MailtrapJsonContext.Relaxed.DictionaryStringObject),
            JsonSerializer.Serialize(LegacyParameters(email, "template-id", templateData)));
    }

    [Fact]
    public void Recipients_ToOnly()
    {
        var email = new Email("from@test.test").To("to@test.test");

        var json = RecipientsJson(email);

        JsonAssert.SameJson(json, """{"to":[{"email":"to@test.test"}]}""");
    }

    [Fact]
    public void Recipients_ToAndCc()
    {
        var email = new Email("from@test.test").To("to@test.test").CC("cc@test.test");

        var json = RecipientsJson(email);

        JsonAssert.SameJson(json, """{"to":[{"email":"to@test.test"}],"cc":[{"email":"cc@test.test"}]}""");
    }

    [Fact]
    public void Recipients_ToAndBccWithoutCc()
    {
        var email = new Email("from@test.test").To("to@test.test").BCC("bcc@test.test");

        var json = RecipientsJson(email);

        JsonAssert.SameJson(json, """{"to":[{"email":"to@test.test"}],"bcc":[{"email":"bcc@test.test"}]}""");
    }

    [Fact]
    public void Recipients_ToCcAndBcc()
    {
        var email = new Email("from@test.test").To("to@test.test").CC("cc@test.test").BCC("bcc@test.test");

        var json = RecipientsJson(email);

        JsonAssert.SameJson(json,
            """{"to":[{"email":"to@test.test"}],"cc":[{"email":"cc@test.test"}],"bcc":[{"email":"bcc@test.test"}]}""");
    }

    // The to, cc and bcc properties of the serialized request, if present
    private static string RecipientsJson(IFluentEmail email)
    {
        var parameters = MailtrapSender.BuildMailtrapParameters(email, "template-id", new { var1 = "Test" });
        using var document = JsonDocument.Parse(JsonSerializer.Serialize(parameters, MailtrapJsonContext.Relaxed.DictionaryStringObject));
        var recipients = document.RootElement.EnumerateObject()
            .Where(p => p.Name is "to" or "cc" or "bcc")
            .ToDictionary(p => p.Name, p => p.Value.Clone());
        return JsonSerializer.Serialize(recipients);
    }

    [Fact]
    public void TemplateData_TypedAsObject_Throws()
    {
        object templateData = new { var1 = "Test" };

        var act = () => MailtrapSender.BuildMailtrapParameters(new Email("from@test.test"), "template-id", templateData);

        act.Should().Throw<ArgumentException>().WithParameterName("templateData");
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, "{\"success\":true,\"message_ids\":[\"abc\"]}")]
    [InlineData(HttpStatusCode.OK, "{\"Id\":\"abc\",\"Message\":\"ok\"}")]
    [InlineData(HttpStatusCode.OK, "{\"id\":\"abc\"}")]
    [InlineData(HttpStatusCode.OK, "not json")]
    [InlineData(HttpStatusCode.Unauthorized, "{\"success\":false,\"errors\":[\"Unauthorized\"]}")]
    [InlineData(HttpStatusCode.BadRequest, "[{\"ErrorCode\":\"E1\",\"ErrorMessage\":\"bad\",\"PropertyName\":\"to\"}]")]
    [InlineData(HttpStatusCode.BadRequest, "")]
    public async Task Response_ParsesLikeReflection(HttpStatusCode status, string body)
    {
        var response = await QuickResponse<MailtrapResponse>.FromMessage(
            new HttpResponseMessage(status) { Content = new StringContent(body) },
            MailtrapJsonContext.Relaxed.MailtrapResponse);

        var expected = LegacyParse(status, body);

        response.Data.Should().BeEquivalentTo(expected.Data);
        response.Errors.Should().BeEquivalentTo(expected.Errors, o => o.WithStrictOrdering());
    }

    // MailtrapSender.BuildMailtrapParameters as it was, reading the template data's runtime type by reflection
    private static Dictionary<string, object> LegacyParameters(IFluentEmail email, string templateName, object templateData)
    {
        var parameters = new Dictionary<string, object>();
        parameters["from"] = new Dictionary<string, string>
        {
            { "email", email.Data.FromAddress.EmailAddress },
            { "name", email.Data.FromAddress.Name }
        };
        var to = email.Data.ToAddresses.Select(x => new Dictionary<string, string> { { "email", x.EmailAddress } }).ToList();
        parameters["to"] = to;
        var cc = email.Data.CcAddresses.Select(x => new Dictionary<string, string> { { "email", x.EmailAddress } }).ToList();
        if (cc.Any())
        {
            parameters["cc"] = cc;
        }
        var bcc = email.Data.BccAddresses.Select(x => new Dictionary<string, string> { { "email", x.EmailAddress } }).ToList();
        if (bcc.Any())
        {
            parameters["bcc"] = bcc;
        }
        parameters["template_uuid"] = templateName;
        parameters["template_variables"] = templateData.GetType().GetProperties()
            .ToDictionary(prop => prop.Name, prop => prop.GetValue(templateData).ToString());
        return parameters;
    }

    private static (MailtrapResponse Data, List<ApiError> Errors) LegacyParse(HttpStatusCode status, string body)
    {
        List<ApiError> HandleFailedCall()
        {
            var fallback = new ApiError { ErrorMessage = !string.IsNullOrEmpty(body) ? body : status.ToString() };
            try
            {
                var errors = JsonSerializer.Deserialize<List<ApiError>>(body) ?? new List<ApiError>();
                if (!errors.Any()) errors.Add(fallback);
                return errors;
            }
            catch (Exception)
            {
                return new List<ApiError> { fallback };
            }
        }

        if ((int)status is < 200 or > 299) return (null, HandleFailedCall());

        try
        {
            return (JsonSerializer.Deserialize<MailtrapResponse>(body), new List<ApiError>());
        }
        catch (Exception)
        {
            return (null, HandleFailedCall());
        }
    }
}
