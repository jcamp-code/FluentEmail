![fluent email logo](https://raw.githubusercontent.com/lukencode/FluentEmail/master/assets/fluentemail_logo_64x64.png "FluentEmail")

# FluentEmail - All in one email sender for .NET and .NET Core

## Razor Renderer for [FluentEmail](https://github.com/jcamp-code/FluentEmail)

Generate emails using Razor templates. Anything you can do in ASP.NET is possible here. Uses the [RazorLight](https://github.com/toddams/RazorLight) project under the hood.

## Native AOT and trimming

This package is not Native AOT or trimming compatible: RazorLight compiles `.cshtml` templates with Roslyn at runtime, which a native AOT app cannot do. For AOT apps, use [FluentEmail.RazorComponents](https://github.com/jcamp-code/FluentEmail/tree/main/src/Renderers/FluentEmail.RazorComponents), which renders `.razor` components compiled with your app.
