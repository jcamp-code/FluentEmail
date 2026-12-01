using System.Collections.Generic;
using System.Threading.Tasks;
using AwesomeAssertions;
using FluentEmail.Core;
using FluentEmail.Razor;
using FluentEmail.RazorComponents.Tests.Components;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FluentEmail.RazorComponents.Tests
{
    public class RazorComponentsTests
    {
        private const string ToEmail = "bob@test.com";
        private const string FromEmail = "johno@test.com";
        private const string Subject = "sup dawg";

        [Fact]
        public void Model_Is_Passed_To_Model_Parameter()
        {
            var email = Email
                .From(FromEmail)
                .To(ToEmail)
                .Subject(Subject)
                .UsingComponent<WelcomeEmail, WelcomeModel>(new WelcomeModel { Name = "LUKE" });

            email.Data.IsHtml.Should().BeTrue();
            email.Data.Body.Should().Be("<h1>Welcome, LUKE</h1>");
        }

        [Fact]
        public async Task Dictionary_Parameters_Are_Passed_By_Name()
        {
            var email = await Email
                .From(FromEmail)
                .UsingComponentAsync<GreetingEmail>(new Dictionary<string, object> { ["Name"] = "Ann", ["Count"] = 3 });

            email.Data.Body.Should().Be("<p>Hello Ann, you have 3 messages</p>");
        }

        [Fact]
        public async Task Parameter_Values_Are_Html_Encoded()
        {
            var email = await Email
                .From(FromEmail)
                .UsingComponentAsync<WelcomeEmail, WelcomeModel>(new WelcomeModel { Name = "<b>Tom & Jerry</b>" });

            email.Data.Body.Should().Be("<h1>Welcome, &lt;b&gt;Tom &amp; Jerry&lt;/b&gt;</h1>");
        }

        [Fact]
        public async Task Nested_Layouts_Wrap_The_Component()
        {
            var email = await Email
                .From(FromEmail)
                .UsingComponentAsync<LayoutEmail>(new Dictionary<string, object> { ["Name"] = "Ann" });

            email.Data.Body.Should().Be("<html><body><div class=\"inner\"><p>Content for Ann</p></div></body></html>");
        }

        [Fact]
        public async Task Async_Initialization_Completes_Before_Output_Is_Taken()
        {
            var email = await Email.From(FromEmail).UsingComponentAsync<AsyncEmail>();

            email.Data.Body.Should().Be("<p>loaded</p>");
        }

        [Fact]
        public async Task Plaintext_Alternative_Is_Decoded_Text()
        {
            var model = new WelcomeModel { Name = "Tom & Jerry" };
            var email = await (await Email
                    .From(FromEmail)
                    .UsingComponentAsync<WelcomeEmail, WelcomeModel>(model))
                .PlaintextAlternativeUsingComponentAsync<WelcomeText, WelcomeModel>(model);

            email.Data.Body.Should().Be("<h1>Welcome, Tom &amp; Jerry</h1>");
            email.Data.PlaintextAlternativeBody.Should().Be("Welcome, Tom & Jerry\nEnjoy your stay.\n");
        }

        [Fact]
        public void Sync_Plaintext_Alternative_Is_Decoded_Text()
        {
            var email = Email
                .From(FromEmail)
                .PlaintextAlternativeUsingComponent<WelcomeText, WelcomeModel>(new WelcomeModel { Name = "<Ann>" });

            email.Data.PlaintextAlternativeBody.Should().Be("Welcome, <Ann>\nEnjoy your stay.\n");
        }

        [Fact]
        public async Task Body_Can_Be_Rendered_As_Text()
        {
            var email = await Email
                .From(FromEmail)
                .UsingComponentAsync<WelcomeText, WelcomeModel>(new WelcomeModel { Name = "Ann & Bob" }, isHtml: false);

            email.Data.IsHtml.Should().BeFalse();
            email.Data.Body.Should().Be("Welcome, Ann & Bob\nEnjoy your stay.\n");
        }

        [Fact]
        public async Task Components_Inject_Services_From_The_Scope_That_Resolved_The_Email()
        {
            var services = new ServiceCollection();
            services.AddScoped<ScopedGreeting>();
            services.AddFluentEmail(FromEmail).AddRazorComponentsRenderer();
            await using var provider = services.BuildServiceProvider(validateScopes: true);

            foreach (var _ in new[] { 1, 2 })
            {
                await using var scope = provider.CreateAsyncScope();
                var greeting = scope.ServiceProvider.GetRequiredService<ScopedGreeting>();

                var email = await scope.ServiceProvider.GetRequiredService<IFluentEmail>().UsingComponentAsync<InjectedEmail>();

                email.Data.Body.Should().Be($"<p>{greeting.Id}</p>");
            }
        }

        [Fact]
        public void Explicit_Renderer_Is_Used_Without_Dependency_Injection()
        {
            var services = new ServiceCollection();
            services.AddSingleton<ScopedGreeting>();
            using var provider = services.BuildServiceProvider();
            var renderer = new ComponentRenderer(provider);

            var email = Email.From(FromEmail).UsingComponent<InjectedEmail>(renderer: renderer);

            email.Data.Body.Should().Be($"<p>{provider.GetRequiredService<ScopedGreeting>().Id}</p>");
        }

        [Fact]
        public async Task Works_Beside_A_Template_Renderer()
        {
            var services = new ServiceCollection();
            services.AddFluentEmail(FromEmail).AddRazorRenderer().AddRazorComponentsRenderer();
            await using var provider = services.BuildServiceProvider();

            var email = provider.GetRequiredService<IFluentEmail>()
                .To(ToEmail)
                .Subject(Subject)
                .PlaintextAlternativeUsingTemplate("Hi @Model.Name", new WelcomeModel { Name = "Ann" });
            email = await email.UsingComponentAsync<WelcomeEmail, WelcomeModel>(new WelcomeModel { Name = "Ann" });

            email.Renderer.Should().BeOfType<RazorRenderer>();
            email.Data.Body.Should().Be("<h1>Welcome, Ann</h1>");
            email.Data.IsHtml.Should().BeTrue();
            email.Data.PlaintextAlternativeBody.Should().Be("Hi Ann");
        }
    }
}
