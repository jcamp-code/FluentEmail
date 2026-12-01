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
    public void ModelTypedAsObject_FallsBackToRuntimeType()
    {
        ITemplateRenderer templateRenderer = new ReplaceRenderer();
        object model = new { Name = "james", Count = 2 };

        templateRenderer.Parse("##Name## has ##Count##", model).Should().Be("james has 2");
    }

    [Fact]
    public void ModelTypedAsObjectThroughEmail_FallsBackToRuntimeType()
    {
        object model = new Address("james@test.com", "james");

        var email = new Email(new ReplaceRenderer(), new SaveToDiskSender(Path.GetTempPath()))
            .UsingTemplate("hi ##Name##", model);

        email.Data.Body.Should().Be("hi james");
    }

    [Fact]
    public void NullModelTypedAsObject_Throws()
    {
        ITemplateRenderer templateRenderer = new ReplaceRenderer();

        var act = () => templateRenderer.Parse<object>("##Name##", null);

        act.Should().Throw<ArgumentNullException>().WithParameterName("model");
    }

    [Fact]
    public void ModelTypedAsBaseClass_ReadsOnlyDeclaredProperties()
    {
        ITemplateRenderer templateRenderer = new ReplaceRenderer();
        BaseModel model = new DerivedModel { Name = "james", Extra = "extra" };

        templateRenderer.Parse("##Name## ##Extra##", model).Should().Be("james ##Extra##");
    }

    private class BaseModel
    {
        public string Name { get; set; }
    }

    private sealed class DerivedModel : BaseModel
    {
        public string Extra { get; set; }
    }
}