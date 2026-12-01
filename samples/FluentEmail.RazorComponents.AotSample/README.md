# FluentEmail.RazorComponents native AOT sample

Renders an email from a Razor component with a layout and a plaintext alternative, then saves it with `SaveToDiskSender`.
It exits with 1 if the rendered output is not what it expects.

```bash
dotnet publish samples/FluentEmail.RazorComponents.AotSample -c Release -r osx-arm64
samples/FluentEmail.RazorComponents.AotSample/bin/Release/net10.0/osx-arm64/publish/FluentEmail.RazorComponents.AotSample /tmp/fluentemail-pickup
```
