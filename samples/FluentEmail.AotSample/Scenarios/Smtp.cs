#if AOT_SMTP
using System.Net.Mail;
using FluentEmail.Core;
using FluentEmail.Core.Defaults;
using FluentEmail.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> Smtp()
    {
        var pickup = Directory.CreateDirectory(Path.Combine(Output, "smtp")).FullName;
        var services = new ServiceCollection();
        services.AddFluentEmail("sender@test.test")
            .AddSmtpSender(() => new SmtpClient { DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory, PickupDirectoryLocation = pickup });
        services.AddSingleton<ITemplateRenderer, ReplaceRenderer>();
        await using var provider = services.BuildServiceProvider();

        var email = provider.GetRequiredService<IFluentEmail>()
            .To("someone@test.test")
            .Subject("Smtp")
            .Body("<p>Hello</p>", true)
            .Attach(new Core.Models.Attachment { Filename = "a.txt", ContentType = "text/plain", Data = new MemoryStream("attached"u8.ToArray()) });

        var result = Describe(await email.SendAsync());
        Expect(Directory.EnumerateFiles(pickup, "*.eml").Any(), "a message in the pickup directory");
        return result;
    }
}
#endif
