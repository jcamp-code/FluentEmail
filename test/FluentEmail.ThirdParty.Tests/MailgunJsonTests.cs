using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using FluentEmail.Mailgun;
using FluentEmail.Mailgun.HttpHelpers;
using Newtonsoft.Json;

namespace FluentEmail.ThirdParty.Tests;

/// <summary>
/// Offline checks that the System.Text.Json Mailgun sender sends and reads the same JSON as it did with Newtonsoft.Json.
/// </summary>
public class MailgunJsonTests
{
    public static readonly TheoryData<string> Strings = new()
    {
        "plain",
        "quote \" backslash \\ slash /",
        "<b>html & 'apos'</b> + = ` ~",
        "tab\t newline\n cr\r backspace\b formfeed\f",
        "\u0000\u0001\u001f\u007f",
        "é ü ß 中文 עברית",
        "emoji 😀 👍🏽",
        "\u0085 \u2028 \u2029 \u00a0 \ufeff",
        ""
    };

    [Theory]
    [MemberData(nameof(Strings))]
    public void TemplateData_Strings_MatchNewtonsoft(string value)
    {
        AssertSameAsNewtonsoft(new { value, nested = new { value } });
    }

    [Fact]
    public void TemplateData_Primitives_MatchNewtonsoft()
    {
        AssertSameAsNewtonsoft(new
        {
            Null = (string)null,
            NullableNull = (int?)null,
            NullableValue = (int?)5,
            Int = 42,
            Long = long.MaxValue,
            Bool = true,
            Doubles = new[] { 0d, 1d, -0d, 1.5, 0.1, 1e20, 1.7976931348623157e308, double.Epsilon, double.NaN, double.PositiveInfinity, double.NegativeInfinity },
            Floats = new[] { 1f, 2.5f, 0.1f, float.NaN },
            Decimals = new[] { 1m, 1.50m, -0.001m, decimal.MaxValue },
            Char = 'c',
            Guid = Guid.Parse("7f3a3e0e-8f6e-4f5c-9e1a-2b3c4d5e6f70"),
            Enum = DayOfWeek.Friday,
            Bytes = new byte[] { 1, 2, 3, 250 },
            TimeSpan = new TimeSpan(1, 2, 3, 4, 5),
            Uri = new Uri("https://example.com/path?q=1&r=2")
        });
    }

    [Fact]
    public void TemplateData_Dates_MatchNewtonsoft()
    {
        AssertSameAsNewtonsoft(new
        {
            Unspecified = new DateTime(2024, 1, 2, 3, 4, 5, DateTimeKind.Unspecified),
            Utc = new DateTime(2024, 1, 2, 3, 4, 5, DateTimeKind.Utc),
            Local = new DateTime(2024, 1, 2, 3, 4, 5, DateTimeKind.Local),
            Fraction = new DateTime(2024, 1, 2, 3, 4, 5, 120, DateTimeKind.Utc),
            Ticks = new DateTime(638397638451234567, DateTimeKind.Utc),
            Offset = new DateTimeOffset(2024, 1, 2, 3, 4, 5, TimeSpan.FromHours(-5)),
            OffsetZero = new DateTimeOffset(2024, 1, 2, 3, 4, 5, 678, TimeSpan.Zero),
            Min = DateTime.MinValue
        });
    }

    [Fact]
    public void TemplateData_Collections_MatchNewtonsoft()
    {
        AssertSameAsNewtonsoft(new
        {
            List = new List<string> { "a", null, "c" },
            Dictionary = new Dictionary<string, object> { ["first"] = 1, ["Second"] = "two", ["third"] = new { deep = true } },
            IntKeys = new Dictionary<int, string> { [1] = "one" },
            Empty = new object[0],
            Objects = new object[] { 1, "two", null, new { three = 3.0 } }
        });
    }

    [Fact]
    public void TemplateData_ClassWithFields_MatchNewtonsoft()
    {
        AssertSameAsNewtonsoft(new TemplateModel { Name = "Ann", Field = "field", Count = 2 });
    }

    [Fact]
    public void TemplateData_DerivedClass_MatchNewtonsoft()
    {
        AssertSameAsNewtonsoft(new DerivedModel { Name = "Ann", Field = "field", Count = 2, Extra = "extra", ExtraField = 1.5 });
    }

    [Fact]
    public void TemplateData_Null_MatchNewtonsoft()
    {
        AssertSameAsNewtonsoft(null);
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, "{\"id\":\"<20240102.1@example.com>\",\"message\":\"Queued. Thank you.\"}")]
    [InlineData(HttpStatusCode.OK, "{\"Id\":\"<x@y>\",\"MESSAGE\":\"ok\",\"extra\":[1,2]}")]
    [InlineData(HttpStatusCode.OK, "not json")]
    [InlineData(HttpStatusCode.Unauthorized, "Forbidden")]
    [InlineData(HttpStatusCode.BadRequest, "{\"message\":\"'from' parameter is missing\"}")]
    [InlineData(HttpStatusCode.BadRequest, "[{\"errorCode\":\"E1\",\"ErrorMessage\":\"bad\",\"propertyName\":\"to\"}]")]
    [InlineData(HttpStatusCode.BadRequest, "[]")]
    [InlineData(HttpStatusCode.InternalServerError, "")]
    public async Task Response_ParsesLikeNewtonsoft(HttpStatusCode status, string body)
    {
        var response = await QuickResponse<MailgunResponse>.FromMessage(
            new HttpResponseMessage(status) { Content = new StringContent(body) },
            MailgunJsonContext.Compatible.MailgunResponse);

        var expected = LegacyParse(status, body);

        response.Data.Should().BeEquivalentTo(expected.Data);
        response.Errors.Should().BeEquivalentTo(expected.Errors, o => o.WithStrictOrdering());
    }

    private static void AssertSameAsNewtonsoft(object templateData)
    {
#pragma warning disable IL2026, IL3050
        var actual = MailgunSender.SerializeTemplateData(templateData);
#pragma warning restore IL2026, IL3050

        JsonAssert.SameJson(actual, JsonConvert.SerializeObject(templateData));
    }

    // QuickResponse<T>.FromMessage and HandleFailedCall as they were with Newtonsoft.Json
    private static (MailgunResponse Data, List<ApiError> Errors) LegacyParse(HttpStatusCode status, string body)
    {
        List<ApiError> HandleFailedCall()
        {
            var fallback = new ApiError { ErrorMessage = !string.IsNullOrEmpty(body) ? body : status.ToString() };
            try
            {
                var errors = JsonConvert.DeserializeObject<List<ApiError>>(body) ?? new List<ApiError>();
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
            return (JsonConvert.DeserializeObject<MailgunResponse>(body), new List<ApiError>());
        }
        catch (Exception)
        {
            return (null, HandleFailedCall());
        }
    }

    private class TemplateModel
    {
        public string Name { get; set; }
        public string Field;
        public readonly int ReadOnlyField = 7;
        public int Count { get; set; }
        public string Computed => Name + "!";
        public static string Static { get; set; } = "not serialized";
    }

    private sealed class DerivedModel : TemplateModel
    {
        public double ExtraField;
        public string Extra { get; set; }
    }
}
