![fluent email logo](https://raw.githubusercontent.com/lukencode/FluentEmail/master/assets/fluentemail_logo_64x64.png "FluentEmail")

# FluentEmail - All in one email sender for .NET and .NET Core

## MailKit Email Sender for [FluentEmail](https://github.com/jcamp-code/FluentEmail)

Send emails using the [MailKit](https://github.com/jstedfast/MailKit) email library.

This is the recommended replacement for DotNet's built-in `SmtpClient`

## Usage

```csharp
services
    .AddFluentEmail("fromemail@test.test")
    .AddMailKitSender(); // binds the "SmtpClientOptions" configuration section
```

When configured from a configuration section, the sender reads the current options on every send, so configuration reloads take effect without recreating the sender.
