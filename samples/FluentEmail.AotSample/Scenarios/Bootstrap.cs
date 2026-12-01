#if AOT_BOOTSTRAP
using FluentEmail.Core;
using FluentEmail.Core.Defaults;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> Bootstrap()
    {
        var email = NewEmail(new SaveToDiskSender(Output))
            .UsingBootstrapTemplate("<a class=\"btn btn-primary\" href=\"https://example.test\">Hello ##Name##</a>", new { Name = "Ann" });

        Expect(email.Data.Body.Contains("Hello Ann") && email.Data.Body.Contains("<table"), "the Bootstrap template compiled to tables");
        Expect(email.Data.PlaintextAlternativeBody?.Contains("Hello Ann") == true, "a plain text alternative");
        return Describe(await email.SendAsync());
    }
}
#endif
