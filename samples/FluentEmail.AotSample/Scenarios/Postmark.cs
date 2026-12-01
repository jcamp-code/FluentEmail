#if AOT_POSTMARK
using FluentEmail.Postmark;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> Postmark()
    {
        var sender = new PostmarkSender(new PostmarkSenderOptions("fake-token") { Tag = "sample", Metadata = new() { ["a"] = "b" } });
        var email = NewEmail(sender).Body("<p>Hello</p>", true).PlaintextAlternativeBody("Hello");

        return Describe(await email.SendAsync());
    }
}
#endif
