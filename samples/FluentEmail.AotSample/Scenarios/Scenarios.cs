using FluentEmail.Core;
using FluentEmail.Core.Defaults;
using FluentEmail.Core.Interfaces;
using FluentEmail.Core.Models;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static string Output { get; set; } = "";

    private static IFluentEmail NewEmail(ISender sender, ITemplateRenderer? renderer = null)
    {
        return new Email(renderer ?? new ReplaceRenderer(), sender, "sender@test.test", "Sender")
            .To("someone@test.test", "Someone")
            .Subject("FluentEmail AOT sample");
    }

    private static string Describe(SendResponse response)
    {
        if (!response.Successful)
        {
            throw new InvalidOperationException("Not sent: " + string.Join("; ", response.ErrorMessages));
        }

        return $"sent, message id {response.MessageId ?? "(none)"}";
    }

    private static void Expect(bool condition, string what)
    {
        if (!condition)
        {
            throw new InvalidOperationException("Expected " + what);
        }
    }
}

public class WelcomeModel
{
    public string Name { get; set; } = "";
    public int Messages { get; set; }
    public List<string> Items { get; set; } = [];
}

/// <summary>
/// Answers every request itself, so senders that take an HttpClient can run their whole path offline.
/// </summary>
internal sealed class FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
{
    public List<string> Requests { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content is null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);
        Requests.Add($"{request.Method} {request.RequestUri} {body}");
        return respond(request);
    }
}
