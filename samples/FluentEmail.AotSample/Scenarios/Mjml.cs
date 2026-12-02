#if AOT_MJML
using FluentEmail.Core;
using FluentEmail.Core.Defaults;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> Mjml()
    {
        const string template = "<mjml><mj-body><mj-section><mj-column><mj-text>Hello ##Name##</mj-text></mj-column></mj-section></mj-body></mjml>";
        var email = NewEmail(new SaveToDiskSender(Output))
            .UsingMjmlTemplate(template, new { Name = "Ann" });

        Expect(email.Data.Body.Contains("Hello Ann") && email.Data.Body.Contains("<table") && !email.Data.Body.Contains("<mj-"), "the MJML template compiled to HTML");
        return Describe(await email.SendAsync());
    }
}
#endif
