#if AOT_MAILKIT
using FluentEmail.Core;
using FluentEmail.Core.Defaults;
using FluentEmail.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> MailKit()
    {
        var pickup = Directory.CreateDirectory(Path.Combine(Output, "mailkit")).FullName;
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SmtpClientOptions:Server"] = "localhost",
                ["SmtpClientOptions:Port"] = "2525",
                ["SmtpClientOptions:UsePickupDirectory"] = "true",
                ["SmtpClientOptions:MailPickupDirectory"] = pickup
            })
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddFluentEmail("sender@test.test").AddMailKitSender();
        services.AddSingleton<ITemplateRenderer, ReplaceRenderer>();
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();

        var email = scope.ServiceProvider.GetRequiredService<IFluentEmail>()
            .To("someone@test.test")
            .Subject("MailKit")
            .Body("<p>Hello</p>", true)
            .PlaintextAlternativeBody("Hello");

        var result = Describe(await email.SendAsync());
        Expect(Directory.EnumerateFiles(pickup, "*.eml").Any(), "a message in the pickup directory bound from configuration");
        return result;
    }
}
#endif
