#if AOT_GRAPH
using System.Net;
using FluentEmail.Graph;
using Microsoft.Graph;
using Microsoft.Kiota.Abstractions.Authentication;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> Graph()
    {
        var handler = new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.Accepted));
        var client = new GraphServiceClient(new HttpClient(handler), new AnonymousAuthenticationProvider());

        var email = NewEmail(new GraphSender(client))
            .Body("<p>Hello</p>", true)
            .Attach(new Core.Models.Attachment { Filename = "a.txt", ContentType = "text/plain", Data = new MemoryStream("attached"u8.ToArray()) });

        var result = Describe(await email.SendAsync());
        Expect(handler.Requests.Any(r => r.Contains("sendMail") && r.Contains("a.txt")), "a sendMail request carrying the attachment");
        return result;
    }
}
#endif
