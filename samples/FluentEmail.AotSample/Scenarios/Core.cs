#if AOT_CORE
using FluentEmail.Core;
using FluentEmail.Core.Defaults;
using FluentEmail.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> Core()
    {
        var services = new ServiceCollection();
        services.AddFluentEmail("sender@test.test", "Sender");
        services.AddSingleton<ITemplateRenderer, ReplaceRenderer>();
        services.AddSingleton<ISender>(new SaveToDiskSender(Output));
        await using var provider = services.BuildServiceProvider();

        var email = provider.GetRequiredService<IFluentEmailFactory>().Create()
            .To("someone@test.test")
            .Subject("Core")
            .UsingTemplate("Hello ##Name##, you have ##Messages## messages", new { Name = "Ann", Messages = 3 })
            .PlaintextAlternativeUsingTemplate("Hello ##Name##", new WelcomeModel { Name = "Bob" });

        Expect(email.Data.Body == "Hello Ann, you have 3 messages", "the anonymous model rendered");
        Expect(email.Data.PlaintextAlternativeBody == "Hello Bob", "the class model rendered");
        return Describe(await email.SendAsync());
    }
}
#endif
