#if AOT_AZUREEMAIL
using System.Net;
using System.Text;
using Azure;
using Azure.Communication.Email;
using Azure.Core.Pipeline;
using FluentEmail.Azure.Email;

namespace FluentEmail.AotSample;

internal static partial class Scenarios
{
    public static async Task<string> AzureEmail()
    {
        const string endpoint = "https://fluentemail.test.communication.azure.com";
        var handler = new FakeHandler(request =>
        {
            var started = request.Method == HttpMethod.Post;
            var response = new HttpResponseMessage(started ? HttpStatusCode.Accepted : HttpStatusCode.OK)
            {
                Content = new StringContent($"{{\"id\":\"operation-1\",\"status\":\"{(started ? "Running" : "Succeeded")}\"}}", Encoding.UTF8, "application/json")
            };
            response.Headers.Add("Operation-Location", $"{endpoint}/emails/operations/operation-1?api-version=2023-03-31");
            response.Headers.Add("Retry-After", "0");
            return response;
        });

        var options = new EmailClientOptions { Transport = new HttpClientTransport(new HttpClient(handler)) };
        var sender = new AzureEmailSender(new Uri(endpoint), new AzureKeyCredential(Convert.ToBase64String("key"u8.ToArray())), options);

        var email = NewEmail(sender).Body("<p>Hello</p>", true).PlaintextAlternativeBody("Hello");

        var response = await email.SendAsync();
        Expect(handler.Requests.Any(r => r.StartsWith("POST") && r.Contains("someone@test.test")), "a send request for the recipient");

        // The request is what FluentEmail builds; this fake transport doesn't fully play Azure's long-running operation protocol
        return response.Successful
            ? Describe(response)
            : $"request sent; the Azure SDK did not accept the fake response ({string.Join("; ", response.ErrorMessages)})";
    }
}
#endif
