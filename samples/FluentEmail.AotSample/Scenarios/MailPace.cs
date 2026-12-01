#if AOT_MAILPACE
using FluentEmail.MailPace;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> MailPace()
    {
        using var sender = new MailPaceSender("fake-token");
        var email = NewEmail(sender)
            .Body("<p>Hello</p>", true)
            .PlaintextAlternativeBody("Hello")
            .Attach(new Core.Models.Attachment { Filename = "a.txt", ContentType = "text/plain", Data = new MemoryStream("attached"u8.ToArray()) });

        return Describe(await email.SendAsync());
    }
}
#endif
