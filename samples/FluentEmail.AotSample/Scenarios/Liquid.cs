#if AOT_LIQUID
using FluentEmail.Core;
using FluentEmail.Core.Defaults;
using FluentEmail.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> Liquid()
    {
        var services = new ServiceCollection();
        services.AddFluentEmail("sender@test.test").AddLiquidRenderer();
        services.AddSingleton<ISender>(new SaveToDiskSender(Output));
        await using var provider = services.BuildServiceProvider();

        var email = provider.GetRequiredService<IFluentEmail>()
            .To("someone@test.test")
            .Subject("Liquid")
            .UsingTemplate("Hello {{ Name }}, {{ Messages }} messages:{% for item in Items %} {{ item }}{% endfor %}",
                new WelcomeModel { Name = "Ann & Bob", Messages = 2, Items = ["one", "two"] });

        Expect(email.Data.Body == "Hello Ann &amp; Bob, 2 messages: one two", $"the Liquid template rendered, got '{email.Data.Body}'");
        return Describe(await email.SendAsync());
    }
}
#endif
