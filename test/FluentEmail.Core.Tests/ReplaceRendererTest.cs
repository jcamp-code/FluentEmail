namespace FluentEmail.Core.Tests;

public class ReplaceRendererTest
{
    [Fact]
    public void ModelPropertyValueIsNull_Test()
    {
        ITemplateRenderer templateRenderer = new ReplaceRenderer();

        var address = new Address("james@test.com", "james");
        address.Name.Should().Be("james");
        var template = "this is name: ##Name##";
        templateRenderer.Parse(template, address).Should().Be("this is name: james");

        address.Name = null;
        templateRenderer.Parse(template, address).Should().Be("this is name: ");
    }

    [Fact]
    public void AnonymousTypeModel_Test()
    {
        ITemplateRenderer templateRenderer = new ReplaceRenderer();

        templateRenderer.Parse("##Name## has ##Count## messages, ##Missing##", new { Name = "james", Count = 3, Missing = (string)null })
            .Should().Be("james has 3 messages, ");
    }

    [Fact]
    public async Task AnonymousTypeModelAsync_Test()
    {
        ITemplateRenderer templateRenderer = new ReplaceRenderer();

        (await templateRenderer.ParseAsync("hi ##Name##", new { Name = "james" })).Should().Be("hi james");
    }

    [Fact]
    public void AnonymousTypeModelThroughEmail_Test()
    {
        var email = new Email(new ReplaceRenderer(), new SaveToDiskSender(Path.GetTempPath()))
            .UsingTemplate("hi ##Name##", new { Name = "james" })
            .PlaintextAlternativeUsingTemplate("bye ##Name##", new { Name = "ann" });

        email.Data.Body.Should().Be("hi james");
        email.Data.PlaintextAlternativeBody.Should().Be("bye ann");
    }

    [Fact]
    public void ModelTypedAsObject_Throws()
    {
        ITemplateRenderer templateRenderer = new ReplaceRenderer();
        object model = new { Name = "james" };

        var act = () => templateRenderer.Parse("##Name##", model);

        act.Should().Throw<ArgumentException>().WithParameterName("model");
    }
}