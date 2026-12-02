![alt text](https://raw.githubusercontent.com/jcamp-code/FluentEmail/main/assets/fluentemail_logo_64x64.png "FluentEmail")

# FluentEmail - All in one email sender for .NET and .NET Core

Now for .NET 10 and .NET Standard 2.0 (the Razor, RazorComponents and Mjml renderers need .NET 10).

The easiest way to send email from .NET and .NET Core. Use Razor or Liquid for email templates and send using SendGrid, MailGun, MailKit, SMTP and more.

Forked from original by **[@lukencode](https://github.com/lukencode/fluentemail)**

My packages are the same names, but prefixed with `jcamp.` to differentiate them.

The original repo has not been updated in almost a year and I needed some updates to the package that were provided by various PRs. I've tried to give all credit where due.

Original blog post here for a detailed guide [A complete guide to send email in .NET](https://lukelowrey.com/dotnet-email-guide-2021/)

## Nuget Packages

### Core Library

- [FluentEmail.Core](src/FluentEmail.Core) - Just the domain model. Includes very basic defaults, but is also included with every other package here.
- [FluentEmail.Smtp](src/Senders/FluentEmail.Smtp) - Send email via SMTP server.

### Renderers

- [FluentEmail.Razor](src/Renderers/FluentEmail.Razor) - Generate emails using Razor templates. Anything you can do in ASP.NET is possible here. Uses the [RazorLight](https://github.com/toddams/RazorLight) project under the hood.
- [FluentEmail.RazorComponents](src/Renderers/FluentEmail.RazorComponents) - Generate emails from Razor components (`.razor` files) using Microsoft's HtmlRenderer. Components are compiled with your app, with no runtime compilation, and the package is Native AOT compatible. Works alongside any template renderer.
- [FluentEmail.Liquid](src/Renderers/FluentEmail.Liquid) - Generate emails using [Liquid templates](https://shopify.github.io/liquid/). Uses the [Fluid](https://github.com/sebastienros/fluid) project under the hood.
- [FluentEmail.Bootstrap](src/Renderers/FluentEmail.Bootstrap) - Processes email templates after rendering through [UnDotNet.BootstrapEmail](https://github.com/UnDotNet/BootstrapEmail) to allow simpler templates to generate perfect emails.
- [FluentEmail.Mjml](src/Renderers/FluentEmail.Mjml) - Compiles email templates written in [MJML](https://mjml.io/) to responsive HTML after rendering, through [Mjml.Net](https://github.com/jcamp-code/mjml-net). Native AOT compatible.

### Mail Provider Integrations

- [FluentEmail.Azure](src/Senders/FluentEmail.Azure.Email) - Send emails via Azure Email Communication Services API
- [FluentEmail.Postmark](src/Senders/FluentEmail.Postmark) - Send emails via Postmark's REST API. [Original Source/Credit](https://github.com/georg-jung/FluentEmail.Postmark)
- [FluentEmail.Mailgun](src/Senders/FluentEmail.Mailgun) - Send emails via MailGun's REST API.
- [FluentEmail.SendGrid](src/Senders/FluentEmail.SendGrid) - Send email via the SendGrid API.
- [FluentEmail.Mailtrap](src/Senders/FluentEmail.Mailtrap) - Send emails to Mailtrap. Uses [FluentEmail.Smtp](src/Senders/FluentEmail.Smtp) for delivery.
- [FluentEmail.MailKit](src/Senders/FluentEmail.MailKit) - Send emails using the [MailKit](https://github.com/jstedfast/MailKit) email library.
- [FluentEmail.MailPace](src/Senders/FluentEmail.MailPace) - Send emails via the [MailPace](https://www.mailpace.com/) REST API.
- [FluentEmail.MailerSend](https://github.com/marcoatribeiro/FluentEmail.MailerSend.jcamp) - Send email via [MailerSend](https://www.mailersend.com/)'s API.

## Native AOT and trimming

On .NET 10, the packages marked ready below are Native AOT and trimming compatible: each was published as native AOT by
[samples/FluentEmail.AotSample](samples/FluentEmail.AotSample), which calls its main code path, with no trimming or AOT
warnings from it or its third-party dependencies. Warnings from Microsoft's own framework packages, which Microsoft
supports for trimming and AOT, are named in the table but don't count against a package whose own code is clean and
whose sample works.

| Package | AOT ready | Notes |
|---|---|---|
| FluentEmail.Core | Yes | |
| FluentEmail.Smtp | Yes | |
| FluentEmail.MailKit | Yes | |
| FluentEmail.Graph | Yes | |
| FluentEmail.Azure.Email | Yes | |
| FluentEmail.Mailgun | Yes | Pass template data with a `JsonTypeInfo<T>`; the `object` overload serializes by reflection |
| FluentEmail.MailPace | Yes | |
| FluentEmail.Mailtrap | Yes | |
| FluentEmail.Mjml | Yes | |
| FluentEmail.RazorComponents | Yes | Microsoft.AspNetCore.Components itself reports IL2104 (four IL2072, in `ComponentProperties.SetProperties`, `ComponentFactory.PerformPropertyInjection` and `CascadingParameterState.FindCascadingParameters`), as in every HtmlRenderer and Blazor app; [its native AOT sample](samples/FluentEmail.RazorComponents.AotSample) renders correctly |
| FluentEmail.SendGrid | No | The SendGrid SDK serializes with Newtonsoft.Json (IL2026, IL2070, IL2075, IL2080, IL3050) |
| FluentEmail.Postmark | No | The Postmark SDK serializes with reflection-based System.Text.Json (IL2026, IL3050), and fails at runtime in an AOT app |
| FluentEmail.Liquid | No | Fluid reads models by reflection, `dynamic` and `DynamicMethod` (IL2026, IL2075, IL2080, IL3050) |
| FluentEmail.Bootstrap | No | NUglify, used by UnDotNet.BootstrapEmail, reads members by reflection (IL2070, IL2075) |
| FluentEmail.Razor | No | RazorLight compiles templates at runtime; use FluentEmail.RazorComponents instead |

`ReplaceRenderer`, the default renderer, reads the public properties of the model's compile-time type, so a trimmed app
keeps exactly what it reads. A model typed as a base class or interface contributes only that type's properties. A model
typed as `object` falls back to its runtime type, except under native AOT, where it throws an `ArgumentException`; an app
trimmed without native AOT takes the fallback too, and any properties the trimmer removed leave their placeholders
unfilled. Mailtrap's `SendWithTemplateAsync` reads template variables the same way, but throws for data typed as `object`
everywhere. In AOT and trimmed apps, pass models as their own type, for example an anonymous type or a class.

## Basic Usage

```csharp
var email = await Email
    .From("john@email.com")
    .To("bob@email.com", "bob")
    .Subject("hows it going bob")
    .Body("yo bob, long time no see!")
    .SendAsync();
```

## Dependency Injection

Configure FluentEmail in startup.cs with these helper methods. This will inject IFluentEmail (send a single email) and IFluentEmailFactory (used to send multiple emails in a single context) with the
ISender and ITemplateRenderer configured using AddRazorRenderer(), AddSmtpSender() or other packages.

```csharp
public void ConfigureServices(IServiceCollection services)
{
    services
        .AddFluentEmail("fromemail@test.test")
        .AddRazorRenderer()
        .AddSmtpSender("localhost", 25);
}
```

Example to take a dependency on IFluentEmail:

```c#
public class EmailService {

   private IFluentEmail _fluentEmail;

   public EmailService(IFluentEmail fluentEmail) {
     _fluentEmail = fluentEmail;
   }

   public async Task Send() {
     await _fluentEmail.To("hellO@gmail.com")
     .Body("The body").SendAsync();
   }
}

```

## Using a Razor template

```csharp
// Using Razor templating package (or set using AddRazorRenderer in services)
Email.DefaultRenderer = new RazorRenderer();

var template = "Dear @Model.Name, You are totally @Model.Compliment.";

var email = Email
    .From("bob@hotmail.com")
    .To("somedude@gmail.com")
    .Subject("woo nuget")
    .UsingTemplate(template, new { Name = "Luke", Compliment = "Awesome" });
```

## Using a Razor component

`FluentEmail.Razor` compiles `.cshtml` template strings at runtime with RazorLight. `FluentEmail.RazorComponents` instead renders
Razor components (`.razor` files, the same component model as Blazor) that are compiled with your app, using Microsoft's HtmlRenderer.
It needs .NET 10 and the Razor SDK (`<Project Sdk="Microsoft.NET.Sdk.Razor">`), and is Native AOT and trimming compatible.

```razor
@* WelcomeEmail.razor *@
@layout EmailLayout
<h1>Welcome, @Model.Name</h1>

@code {
    [Parameter] public WelcomeModel Model { get; set; }
}
```

```csharp
// or add AddRazorComponentsRenderer() in services, so components can @inject services
var email = await Email
    .From("bob@hotmail.com")
    .To("somedude@gmail.com")
    .Subject("woo nuget")
    .UsingComponentAsync<WelcomeEmail, WelcomeModel>(new WelcomeModel { Name = "Luke" });
```

Components sit beside the template renderer rather than replacing it, so `UsingTemplate` keeps using `AddRazorRenderer()` or `AddLiquidRenderer()`.
See the [package README](src/Renderers/FluentEmail.RazorComponents) for parameters, layouts and plaintext alternatives.

## Using a Liquid template

[Liquid templates](https://shopify.github.io/liquid/) are a more secure option for Razor templates as they run in more restricted environment.
While Razor templates have access to whole power of CLR functionality like file access, they also
are more insecure if templates come from untrusted source. Liquid templates also have the benefit of being faster
to parse initially as they don't need heavy compilation step like Razor templates do.

Model properties are exposed directly as properties in Liquid templates so they also become more compact.

See [Fluid samples](https://github.com/sebastienros/fluid) for more examples.

```csharp
// Using Liquid templating package (or set using AddLiquidRenderer in services)

// file provider is used to resolve layout files if they are in use
var fileProvider = new PhysicalFileProvider(Path.Combine(someRootPath, "EmailTemplates"));
var options = new LiquidRendererOptions
{
    FileProvider = fileProvider
};

Email.DefaultRenderer = new LiquidRenderer(Options.Create(options));

// template which utilizes layout
var template = @"
{% layout '_layout.liquid' %}
Dear {{ Name }}, You are totally {{ Compliment }}.";

var email = Email
    .From("bob@hotmail.com")
    .To("somedude@gmail.com")
    .Subject("woo nuget")
    .UsingTemplate(template, new ViewModel { Name = "Luke", Compliment = "Awesome" });
```

Fluid's `TemplateOptions` can't be changed once built, so build custom options before setting them:

```csharp
var options = new LiquidRendererOptions
{
    TemplateOptions = TemplateOptions.Default.ToBuilder()
        .WithStrictVariables(true)
        .Build()
};
```

## Embedded Templates

There is a set of extensions in `EmbeddedTemplates` that allows for use of embedded templates without specifying the assembly and the path every time.

```csharp
EmbeddedTemplates.Configure(Assembly.GetCallingAssembly(), "FluentEmail.Core.Tests");
var email = Email
    .From(fromEmail)
    .To(toEmail)
    .Subject(subject)
    .UsingTemplateFromEmbedded("templatename.liquid", new ViewModel { Name = "Luke", Compliment = "Awesome" });
```

## Embedded Templates with Liquid Renderer

Because the Liquid templates can also be configured with an embedded provider, there are builder extensions that will configure both the embedded file provider for layouts and the `EmbeddedTemplates` extensions.

There is a default of the executing assembly with Templates in `EmailTemplates`

```csharp
builder.Services.AddFluentEmail("defaultfrom@email.com")
    .AddLiquidRendererWithEmbedded(Assembly.GetCallingAssembly(), "AssemblyName.EmailTemplates")

// These are the same     
builder.Services.AddFluentEmail("defaultfrom@email.com")
    .AddLiquidRendererWithEmbedded()
```

## How to set all templates as embedded in the `csproj` file

If you want all templates in a folder to automatically be embedded, use the following in your `csproj` file.

```xml
  <ItemGroup>
    <EmbeddedResource Include="EmailTemplates/**/*.liquid" />
  </ItemGroup>
```

## Sending Emails

```csharp
// Using Smtp Sender package (or set using AddSmtpSender in services)
Email.DefaultSender = new SmtpSender();

//send normally
email.Send();

//send asynchronously
await email.SendAsync();
```

## Template File from Disk

```csharp
var email = Email
    .From("bob@hotmail.com")
    .To("somedude@gmail.com")
    .Subject("woo nuget")
    .UsingTemplateFromFile($"{Directory.GetCurrentDirectory()}/Mytemplate.cshtml", new { Name = "Rad Dude" });
```

## Embedded Template File

**Note for .NET Core 2 users:** You'll need to add the following line to the project containing any embedded razor views. See [this issue for more details](https://github.com/aspnet/Mvc/issues/6021).

```xml
<MvcRazorExcludeRefAssembliesFromPublish>false</MvcRazorExcludeRefAssembliesFromPublish>
```

```csharp
var email = new Email("bob@hotmail.com")
	.To("benwholikesbeer@twitter.com")
	.Subject("Hey cool name!")
	.UsingTemplateFromEmbedded("Example.Project.Namespace.template-name.cshtml",
		new { Name = "Bob" },
		TypeFromYourEmbeddedAssembly.GetType().GetTypeInfo().Assembly);
```
