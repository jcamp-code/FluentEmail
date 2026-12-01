#if AOT_SENDGRID
using FluentEmail.SendGrid;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> SendGrid()
    {
        var sender = new SendGridSender("SG.fake-key");
        var email = NewEmail(sender).Body("<p>Hello</p>", true).PlaintextAlternativeBody("Hello");

        // Both fail to connect offline; SendWithTemplateAsync is the second main path
        try
        {
            await sender.SendWithTemplateAsync(email, "d-template", new WelcomeModel { Name = "Ann" });
        }
        catch (HttpRequestException)
        {
        }

        return Describe(await email.SendAsync());
    }
}
#endif
