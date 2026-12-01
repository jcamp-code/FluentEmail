#if AOT_RAZOR
using FluentEmail.Core.Defaults;
using FluentEmail.Razor;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    // FluentEmail.Razor compiles templates at runtime, so this is expected to fail in a native AOT app
    public static async Task<string> Razor()
    {
        var email = NewEmail(new SaveToDiskSender(Output), new RazorRenderer())
            .UsingTemplate("Hello @Model.Name", new WelcomeModel { Name = "Ann" });

        return Describe(await email.SendAsync());
    }
}
#endif
