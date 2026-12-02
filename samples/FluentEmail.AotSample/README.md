# FluentEmail native AOT sample

A console app that calls each FluentEmail package's main path, published with native AOT. It shows how to use the
packages from an AOT app, and is how their AOT compatibility is checked.

Nothing reaches a real email service: senders that take an `HttpClient` are given a fake handler, SMTP senders write
to a pickup directory, and the rest build their request and then fail to connect to a proxy on `127.0.0.1:9`.

```bash
dotnet publish samples/FluentEmail.AotSample -c Release -r osx-arm64 -p:TrimmerSingleWarn=false
```

The default publish includes every package that is AOT compatible. To see what one package brings on its own, name it,
for example `-p:AotPackages=SendGrid`. The names are `Core`, `Smtp`, `MailKit`, `Graph`, `AzureEmail`, `SendGrid`,
`Postmark`, `Mailgun`, `MailPace`, `Mailtrap`, `Liquid`, `Bootstrap`, `Mjml` and `Razor`; separate several with `%3B`.
FluentEmail.RazorComponents has its own sample, [FluentEmail.RazorComponents.AotSample](../FluentEmail.RazorComponents.AotSample).

Run the published app with an output folder as its argument; it prints one line per package and exits with the number
of packages that failed.

## Template data in AOT apps

- `ReplaceRenderer` and Mailtrap's `SendWithTemplateAsync` read the public properties of the model's compile-time type,
  so pass an anonymous type or a class, as every scenario here does. Under native AOT a value typed as `object` throws,
  and one typed as a base class or interface contributes only that type's properties.
- Mailgun's `SendWithTemplateAsync` serializes template data by reflection unless you pass a `JsonTypeInfo<T>` from your
  own `JsonSerializerContext`, as `Scenarios/Mailgun.cs` does.
