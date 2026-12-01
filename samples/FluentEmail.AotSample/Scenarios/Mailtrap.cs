#if AOT_MAILTRAP
using FluentEmail.Mailtrap;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> Mailtrap()
    {
        using var sender = new MailtrapSender("user", "password", "127.0.0.1", 2525, "http://127.0.0.1:9/api/send");
        var email = NewEmail(sender).Body("<p>Hello</p>", true);

        try
        {
            await email.SendWithTemplateAsync("template-uuid", new { Name = "Ann", Messages = 3 });
        }
        catch (HttpRequestException)
        {
        }

        return Describe(await email.SendAsync());
    }
}
#endif
