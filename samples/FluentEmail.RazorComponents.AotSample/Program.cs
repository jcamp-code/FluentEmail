using FluentEmail.Core;
using FluentEmail.Core.Defaults;
using FluentEmail.RazorComponents.AotSample;

var directory = args.Length > 0 ? args[0] : Path.Combine(Path.GetTempPath(), "fluentemail-aot-sample");
Directory.CreateDirectory(directory);
Email.DefaultSender = new SaveToDiskSender(directory);

var model = new WelcomeModel { Name = "Ann & Bob", Messages = 3 };
var email = await Email
    .From("sender@test.test")
    .To("someone@test.test")
    .Subject("Welcome")
    .UsingComponentAsync<WelcomeEmail, WelcomeModel>(model);
await email.PlaintextAlternativeUsingComponentAsync<WelcomeText, WelcomeModel>(model);

var response = await email.SendAsync();

Console.WriteLine($"Sent: {response.Successful}, saved to {directory}");
Console.WriteLine(email.Data.Body);
Console.WriteLine(email.Data.PlaintextAlternativeBody);

return response.Successful
    && email.Data.Body == "<html><body><h1>Welcome, Ann &amp; Bob</h1>\n<p>You have 3 new messages.</p></body></html>"
    && email.Data.PlaintextAlternativeBody == "Welcome, Ann & Bob\nYou have 3 new messages.\n"
    ? 0 : 1;

namespace FluentEmail.RazorComponents.AotSample
{
    public class WelcomeModel
    {
        public string Name { get; set; } = "";
        public int Messages { get; set; }
    }
}
