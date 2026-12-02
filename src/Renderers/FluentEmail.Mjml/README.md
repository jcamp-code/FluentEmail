![fluent email logo](https://raw.githubusercontent.com/lukencode/FluentEmail/master/assets/fluentemail_logo_64x64.png "FluentEmail")

# FluentEmail - All in one email sender for .NET and .NET Core

## MJML Compiler for [FluentEmail](https://github.com/jcamp-code/FluentEmail)

Processes email templates after rendering through [Mjml.Net](https://github.com/jcamp-code/mjml-net), so templates written in [MJML](https://mjml.io/) render to responsive HTML emails. Requires .NET 10, and is Native AOT and trimming compatible.

Write the template in MJML, with the placeholders of whichever template renderer you use, and FluentEmail renders it and then compiles the MJML to HTML.

```csharp
var template = """
               <mjml>
                 <mj-body>
                   <mj-section>
                     <mj-column>
                       <mj-text>Hi ##Name##</mj-text>
                       <mj-button href="https://example.com">Open</mj-button>
                     </mj-column>
                   </mj-section>
                 </mj-body>
               </mjml>
               """;

var email = Email
    .From("bob@hotmail.com")
    .To("somedude@gmail.com")
    .Subject("woo nuget")
    .UsingMjmlTemplate(template, new { Name = "Luke" });
```

`UsingMjmlBody`, `UsingMjmlTemplateFromEmbedded`, `UsingMjmlTemplateFromFile` and `UsingMjmlCultureTemplateFromFile` work the same way, and `CompileMjml()` compiles a body that is already set.

Each takes optional `MjmlOptions` for Mjml.Net, such as `Beautify` (on by default), `KeepComments`, fonts, the validator or `PostProcessors`:

```csharp
email.UsingMjmlTemplate(template, model, new MjmlOptions { Beautify = false });
```

As with MJML's default soft validation, validation errors don't stop the HTML from being produced.
