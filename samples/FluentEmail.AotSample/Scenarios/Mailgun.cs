#if AOT_MAILGUN
using System.Text.Json.Serialization;
using FluentEmail.Mailgun;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> Mailgun()
    {
        var sender = new MailgunSender("example.test", "fake-key");
        var email = NewEmail(sender).Body("<p>Hello</p>", true).Tag("sample");

        // Template data goes through a JsonSerializerContext: the overload that takes object needs reflection
        try
        {
            await email.SendWithTemplateAsync("welcome", new WelcomeModel { Name = "Ann" }, SampleJsonContext.Default.WelcomeModel);
        }
        catch (HttpRequestException)
        {
        }

        return Describe(await email.SendAsync());
    }
}

[JsonSerializable(typeof(WelcomeModel))]
internal partial class SampleJsonContext : JsonSerializerContext
{
}
#endif
