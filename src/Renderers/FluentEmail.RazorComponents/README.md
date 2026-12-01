![fluent email logo](https://raw.githubusercontent.com/lukencode/FluentEmail/master/assets/fluentemail_logo_64x64.png "FluentEmail")

# FluentEmail - All in one email sender for .NET and .NET Core

## Razor Components Renderer for [FluentEmail](https://github.com/jcamp-code/FluentEmail)

Generate emails from Razor components (`.razor` files, the Blazor component model) using Microsoft's
[HtmlRenderer](https://learn.microsoft.com/aspnet/core/blazor/components/render-components-outside-of-aspnetcore).
Components are compiled with your app, so there is no runtime compilation, and the package is Native AOT and trimming compatible.

This is not [FluentEmail.Razor](../FluentEmail.Razor), which renders `.cshtml` template strings at runtime with RazorLight.
Both can be used in the same app: this package does not replace the `ITemplateRenderer` used by `UsingTemplate`.

Requires .NET 10. The project containing your components needs the Razor SDK: `<Project Sdk="Microsoft.NET.Sdk.Razor">`.

## Usage

```razor
@* WelcomeEmail.razor *@
@layout EmailLayout

<h1>Welcome, @Model.Name</h1>

@code {
    [Parameter] public WelcomeModel Model { get; set; }
}
```

```razor
@* EmailLayout.razor *@
@inherits LayoutComponentBase

<html><body>@Body</body></html>
```

```csharp
var email = await Email
    .From("bob@hotmail.com")
    .To("somedude@gmail.com")
    .Subject("woo nuget")
    .UsingComponentAsync<WelcomeEmail, WelcomeModel>(new WelcomeModel { Name = "Luke" });

await email.SendAsync();
```

- `UsingComponent<TComponent, TModel>(model)` passes the model to the component's `Model` parameter.
- `UsingComponent<TComponent>(parameters)` passes any parameters by name, as an `IReadOnlyDictionary<string, object>`.
- `PlaintextAlternativeUsingComponent` renders the plaintext alternative body. The output is HTML-decoded;
  add `@preservewhitespace true` to text components so their line breaks are kept.
- Each method has an `Async` variant returning `Task<IFluentEmail>`. Prefer it: the sync methods block on the render.
- `@layout` is honored, including nested layouts.

Anonymous objects are not supported as parameters, because reading their properties needs reflection that is not trimming safe.

A Native AOT publish reports `IL2104: Assembly 'Microsoft.AspNetCore.Components' produced trim warnings`. That warning comes from
Microsoft's component library itself, not from this package, and rendering works in the published app.

## Dependency Injection

```csharp
services
    .AddFluentEmail("fromemail@test.test")
    .AddRazorRenderer()            // optional: UsingTemplate keeps working with RazorLight
    .AddRazorComponentsRenderer()
    .AddSmtpSender("localhost", 25);
```

Components rendered for an email resolved from DI can `@inject` services from the scope that resolved it.

The renderer is chosen in this order: the `renderer` argument of the method, the `ComponentRenderer` registered
by `AddRazorComponentsRenderer()`, then `ComponentRenderer.Default`, which is used with `Email.From(...)` and cannot inject services.
