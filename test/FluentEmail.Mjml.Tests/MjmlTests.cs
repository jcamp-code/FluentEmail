using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AwesomeAssertions;
using FluentEmail.Core;
using FluentEmail.Liquid;
using Microsoft.Extensions.Options;
using Mjml.Net;
using Xunit;

namespace FluentEmail.Mjml.Tests;

public class MjmlTests
{
    private const string ToEmail = "bob@test.com";
    private const string FromEmail = "johno@test.com";
    private const string Subject = "sup dawg";

    private const string Body = """
                                <mjml>
                                  <mj-body>
                                    <mj-section>
                                      <mj-column>
                                        <mj-text>This is simple text, no templating</mj-text>
                                      </mj-column>
                                    </mj-section>
                                  </mj-body>
                                </mjml>
                                """;

    private const string Template = """
                                    <mjml>
                                      <mj-body>
                                        <mj-section>
                                          <mj-column>
                                            <mj-text>Hi ##Name##</mj-text>
                                          </mj-column>
                                        </mj-section>
                                      </mj-body>
                                    </mjml>
                                    """;

    private static Email NewEmail() => (Email)new Email(FromEmail).To(ToEmail).Subject(Subject);

    [Fact]
    public void UsingMjmlBody_Compiles()
    {
        var email = NewEmail().UsingMjmlBody(Body);

        email.Data.IsHtml.Should().BeTrue();
        email.Data.Body.Should().Contain("This is simple text, no templating")
            .And.Contain("<table")
            .And.NotContain("<mj-");
    }

    [Fact]
    public void UsingMjmlTemplate_RendersThenCompiles()
    {
        var email = NewEmail().UsingMjmlTemplate(Template, new { Name = "LUKE" });

        email.Data.Body.Should().Contain("Hi LUKE").And.NotContain("<mj-");
    }

    [Fact]
    public void CompileMjml_CompilesTheRenderedLiquidTemplate()
    {
        const string template = """
                                <mjml>
                                  <mj-body>
                                    <mj-section>
                                      <mj-column>
                                        <mj-text>Hi {{ Name }} here is a list {% for i in Numbers %}{{ i }}{% endfor %}</mj-text>
                                      </mj-column>
                                    </mj-section>
                                  </mj-body>
                                </mjml>
                                """;
        var email = NewEmail();
        email.Renderer = new LiquidRenderer(Options.Create(new LiquidRendererOptions()));

        email.UsingTemplate(template, new ViewModel { Name = "LUKE", Numbers = ["1", "2", "3"] })
            .CompileMjml();

        email.Data.Body.Should().Contain("Hi LUKE here is a list 123").And.NotContain("<mj-");
    }

    [Fact]
    public void UsingMjmlTemplateFromFile_Compiles()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Path.GetRandomFileName()}.mjml");
        File.WriteAllText(path, Template);
        try
        {
            var email = NewEmail().UsingMjmlTemplateFromFile(path, new { Name = "LUKE" });

            email.Data.Body.Should().Contain("Hi LUKE").And.NotContain("<mj-");
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void CompileMjml_UsesTheGivenOptions()
    {
        var beautified = NewEmail().UsingMjmlBody(Body);
        var compact = NewEmail().UsingMjmlBody(Body, new MjmlOptions { Beautify = false });

        compact.Data.Body.Should().Contain("This is simple text, no templating");
        compact.Data.Body.Split('\n').Length.Should().BeLessThan(beautified.Data.Body.Split('\n').Length);
    }

    [Fact]
    public void CompileMjml_RunsPostProcessors()
    {
        var email = NewEmail().UsingMjmlBody(Body, new MjmlOptions { PostProcessors = [new MarkerPostProcessor()] });

        email.Data.Body.Should().EndWith("<!-- post processed -->");
    }

    private sealed class MarkerPostProcessor : IPostProcessor
    {
        public ValueTask<string> PostProcessAsync(string html, MjmlOptions options, CancellationToken ct) => new(html + "<!-- post processed -->");
    }

    private sealed class ViewModel
    {
        public string Name { get; set; }
        public string[] Numbers { get; set; }
    }
}
