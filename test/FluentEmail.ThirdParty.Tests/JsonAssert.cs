using System.Text.Json;

namespace FluentEmail.ThirdParty.Tests;

internal static class JsonAssert
{
    /// <summary>
    /// Asserts two JSON texts parse to the same document: property names, values, nulls and dates, whatever the escaping or number format.
    /// </summary>
    public static void SameJson(string actual, string expected)
    {
        using var actualDocument = JsonDocument.Parse(actual);
        using var expectedDocument = JsonDocument.Parse(expected);

        JsonElement.DeepEquals(actualDocument.RootElement, expectedDocument.RootElement)
            .Should().BeTrue($"{actual} should be the same JSON as {expected}");
    }
}
