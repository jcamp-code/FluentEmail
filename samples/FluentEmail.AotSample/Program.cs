using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using FluentEmail.AotSample;

// Senders whose HTTP client can't be replaced build and serialize their request, then fail to connect to this proxy,
// so the sample never reaches a real email service.
HttpClient.DefaultProxy = new WebProxy("http://127.0.0.1:9");

Scenarios.Output = args.Length > 0 ? args[0] : Path.Combine(Path.GetTempPath(), "fluentemail-aot-sample");
Directory.CreateDirectory(Scenarios.Output);

var failures = 0;

async Task Run(string package, Func<Task<string>> scenario)
{
    try
    {
        Console.WriteLine($"{package}: {await scenario()}");
    }
    catch (Exception ex) when (IsOffline(ex))
    {
        Console.WriteLine($"{package}: request built, then offline as expected ({ex.GetType().Name})");
    }
    catch (Exception ex)
    {
        failures++;
        Console.WriteLine($"{package}: FAILED {ex}");
    }
}

static bool IsOffline(Exception? ex)
{
    for (; ex != null; ex = ex.InnerException)
    {
        if (ex is HttpRequestException or SocketException or SmtpException) return true;
    }

    return false;
}

#if AOT_CORE
await Run("Core", Scenarios.Core);
#endif
#if AOT_SMTP
await Run("Smtp", Scenarios.Smtp);
#endif
#if AOT_MAILKIT
await Run("MailKit", Scenarios.MailKit);
#endif
#if AOT_GRAPH
await Run("Graph", Scenarios.Graph);
#endif
#if AOT_AZUREEMAIL
await Run("Azure.Email", Scenarios.AzureEmail);
#endif
#if AOT_SENDGRID
await Run("SendGrid", Scenarios.SendGrid);
#endif
#if AOT_POSTMARK
await Run("Postmark", Scenarios.Postmark);
#endif
#if AOT_MAILGUN
await Run("Mailgun", Scenarios.Mailgun);
#endif
#if AOT_MAILPACE
await Run("MailPace", Scenarios.MailPace);
#endif
#if AOT_MAILTRAP
await Run("Mailtrap", Scenarios.Mailtrap);
#endif
#if AOT_LIQUID
await Run("Liquid", Scenarios.Liquid);
#endif
#if AOT_BOOTSTRAP
await Run("Bootstrap", Scenarios.Bootstrap);
#endif
#if AOT_MJML
await Run("Mjml", Scenarios.Mjml);
#endif
#if AOT_RAZOR
await Run("Razor", Scenarios.Razor);
#endif

return failures;
