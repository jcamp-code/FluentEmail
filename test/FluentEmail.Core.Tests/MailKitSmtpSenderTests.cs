using System.Collections.Generic;
using FluentEmail.MailKitSmtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FluentEmail.Core.Tests;

public class MailKitSmtpSenderTests
{
    private const string ToEmail = "bob@test.com";
    private const string FromEmail = "johno@test.com";
    private const string Subject = "sup dawg";
    private const string Body = "what be the hipitity hap?";

    private ISender GetSender(out string tempDirectory)
    {
        var path = Path.Combine(Path.GetTempPath(), Random.Shared.NextInt64().ToString(), "EmailTest");

        var sender = new MailKitSender(new SmtpClientOptions
        {
            Server = "localhost",
            Port = 25,
            UseSsl = false,
            RequiresAuthentication = false,
            UsePickupDirectory = true,
            MailPickupDirectory = path
        });

        Directory.CreateDirectory(path);
        tempDirectory = path;
        return sender;
    }

    private void DeleteTemp(string tempDirectory)
    {
        try
        {
            Directory.Delete(tempDirectory, true);
        }
        // ReSharper disable once EmptyGeneralCatchClause
        catch
        {
        }
    }

    [Fact]
    public void CanSendEmail()
    {
        var email = Email
            .From(FromEmail)
            .To(ToEmail)
            .Body("<h2>Test</h2>", true);

        email.Sender = GetSender(out var s);
        
        var response = email.Send();

        var files = Directory.EnumerateFiles(s, "*.eml");
        (response.Successful).Should().BeTrue();
        (files).Should().NotBeEmpty();
        
        DeleteTemp(s);
    }

    [Fact]
    public async Task CanSendEmailWithAttachments()
    {
        var stream = new MemoryStream();
        var sw = new StreamWriter(stream);
        await sw.WriteLineAsync("Hey this is some text in an attachment");
        await sw.FlushAsync(TestContext.Current.CancellationToken);
        stream.Seek(0, SeekOrigin.Begin);

        var attachment = new Attachment
        {
            Data = stream,
            ContentType = "text/plain",
            Filename = "MailKitAttachment.txt"
        };

        var email = Email
            .From(FromEmail)
            .To(ToEmail)
            .Subject(Subject)
            .Body(Body)
            .Attach(attachment);

        email.Sender = GetSender(out var s);

        var response = await email.SendAsync();

        var files = Directory.EnumerateFiles(s, "*.eml");
        (response.Successful).Should().BeTrue();
        (files).Should().NotBeEmpty();
        
        DeleteTemp(s);
    }

    [Theory]
    [InlineData("logotest.png")]
    public async Task CanSendEmailWithInlineImages(string contentId = null)
    {
        await using var stream = File.OpenRead($"{Path.Combine(Directory.GetCurrentDirectory(), "logotest.png")}");
        var attachment = new Attachment
        {
            IsInline = true,
            Data = stream,
            ContentType = "image/png",
            Filename = "logotest.png",
            ContentId = contentId
        };

        var email = Email
            .From(FromEmail)
            .To(ToEmail)
            .Subject(Subject)
            .Body("<html>Inline image here: <img src=\"cid:logotest.png\">" +
                  "<p>You should see an image without an attachment, or without a download prompt, depending on the email client.</p></html>", true)
            .Attach(attachment);

        email.Sender = GetSender(out var s);
        var response = await email.SendAsync();

        var files = Directory.EnumerateFiles(s, "*.eml");
        (response.Successful).Should().BeTrue();
        (files).Should().NotBeEmpty();
        DeleteTemp(s);
    }

    [Fact]
    public async Task EmptyContentIdIsIgnored()
    {
        var email = Email
            .From(FromEmail)
            .To(ToEmail)
            .Subject(Subject)
            .Body("<img src=\"cid:logotest.png\">", true)
            .Attach(new Attachment
            {
                IsInline = true,
                Data = new MemoryStream(new byte[] { 1, 2, 3 }),
                ContentType = "image/png",
                Filename = "logotest.png",
                ContentId = ""
            })
            .Attach(new Attachment
            {
                Data = new MemoryStream(new byte[] { 4, 5, 6 }),
                ContentType = "text/plain",
                Filename = "report.txt",
                ContentId = ""
            });

        email.Sender = GetSender(out var s);
        var response = await email.SendAsync();
        var eml = await File.ReadAllTextAsync(Directory.EnumerateFiles(s, "*.eml").Single(), TestContext.Current.CancellationToken);
        DeleteTemp(s);

        (response.Successful).Should().BeTrue();
        eml.Should().Contain("Content-Id: <logotest.png>");
        eml.Split("Content-Id:").Length.Should().Be(2, "only the inline image has a Content-Id");
    }

    [Fact]
    public async Task InlineImageWithoutContentIdAndSpaceInFilenameCanSend()
    {
        var email = Email
            .From(FromEmail)
            .To(ToEmail)
            .Subject(Subject)
            .Body("<img src=\"cid:my logo.png\">", true)
            .Attach(new Attachment
            {
                IsInline = true,
                Data = new MemoryStream(new byte[] { 1, 2, 3 }),
                ContentType = "image/png",
                Filename = "my logo.png"
            });

        email.Sender = GetSender(out var s);
        var response = await email.SendAsync();
        var eml = await File.ReadAllTextAsync(Directory.EnumerateFiles(s, "*.eml").Single(), TestContext.Current.CancellationToken);
        DeleteTemp(s);

        response.ErrorMessages.Should().BeEmpty();
        (response.Successful).Should().BeTrue();
        eml.Should().Contain("Content-Id: <mylogo.png>", "MimeKit drops the space, as MimeKit 4 did");
    }

    [Fact]
    public async Task CanSendEmailWithInlineImagesAndAttachmentTogether()
    {
        var attachmentStream = new MemoryStream();
        var sw = new StreamWriter(attachmentStream);
        await sw.WriteLineAsync("Hey this is some text in an attachment");
        await sw.FlushAsync(TestContext.Current.CancellationToken);
        attachmentStream.Seek(0, SeekOrigin.Begin);

        var attachment = new Attachment
        {
            Data = attachmentStream,
            ContentType = "text/plain",
            Filename = "MailKitAttachment.txt",
        };

        await using var inlineStream = File.OpenRead($"{Path.Combine(Directory.GetCurrentDirectory(), "logotest.png")}");

        var attachmentInline = new Attachment
        {
            IsInline = true,
            Data = inlineStream,
            ContentType = "image/png",
            Filename = "logotest.png",
        };

        var email = Email
            .From(FromEmail)
            .To(ToEmail)
            .Subject(Subject)
            .Body("<html>Inline image here: <img src=\"cid:logotest.png\">" +
                  "<p>You should see an image inline without a picture attachment.</p>" +
                  "<p>A single .txt file should also be attached.</p></html>", true)
            .Attach(attachment)
            .Attach(attachmentInline);

        email.Sender = GetSender(out var s);
        
        var response = await email.SendAsync();

        var files = Directory.EnumerateFiles(s, "*.eml");
        (response.Successful).Should().BeTrue();
        (files).Should().NotBeEmpty();
        
        DeleteTemp(s);
    }

    [Fact]
    public async Task CanSendAsyncHtmlAndPlaintextTogether()
    {
        var email = Email
            .From(FromEmail)
            .To(ToEmail)
            .Body("<h2>Test</h2><p>some body text</p>", true)
            .PlaintextAlternativeBody("Test - Some body text");

        email.Sender = GetSender(out var s);
        var response = await email.SendAsync();
        DeleteTemp(s);

        (response.Successful).Should().BeTrue();
    }

    [Fact]
    public void CanSendHtmlAndPlaintextTogether()
    {
        var email = Email
            .From(FromEmail)
            .To(ToEmail)
            .Body("<h2>Test</h2><p>some body text</p>", true)
            .PlaintextAlternativeBody("Test - Some body text");

        email.Sender = GetSender(out var s);
        var response = email.Send();
        DeleteTemp(s);

        (response.Successful).Should().BeTrue();
    }

    [Fact]
    public async Task OptionsMonitorSenderUsesCurrentOptionsOnEachSend()
    {
        var root = Path.Combine(Path.GetTempPath(), Random.Shared.NextInt64().ToString());
        var first = Path.Combine(root, "first");
        var second = Path.Combine(root, "second");
        var monitor = new TestOptionsMonitor(new SmtpClientOptions { UsePickupDirectory = true, MailPickupDirectory = first });
        var sender = new MailKitSender(monitor);

        var firstResponse = await sender.SendAsync(Email.From(FromEmail).To(ToEmail).Subject(Subject).Body(Body));
        monitor.CurrentValue = new SmtpClientOptions { UsePickupDirectory = true, MailPickupDirectory = second };
        var secondResponse = sender.Send(Email.From(FromEmail).To(ToEmail).Subject(Subject).Body(Body));

        (firstResponse.Successful).Should().BeTrue();
        (secondResponse.Successful).Should().BeTrue();
        Directory.EnumerateFiles(first, "*.eml").Should().ContainSingle();
        Directory.EnumerateFiles(second, "*.eml").Should().ContainSingle();

        DeleteTemp(root);
    }

    [Fact]
    public async Task ConfiguredSenderPicksUpConfigurationReloadInSameScope()
    {
        var root = Path.Combine(Path.GetTempPath(), Random.Shared.NextInt64().ToString());
        var first = Path.Combine(root, "first");
        var second = Path.Combine(root, "second");
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["SmtpClientOptions:UsePickupDirectory"] = "true",
                ["SmtpClientOptions:MailPickupDirectory"] = first
            })
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddFluentEmail(FromEmail).AddMailKitSender();
        await using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        await sender.SendAsync(Email.From(FromEmail).To(ToEmail).Subject(Subject).Body(Body));
        configuration["SmtpClientOptions:MailPickupDirectory"] = second;
        configuration.Reload();
        await sender.SendAsync(Email.From(FromEmail).To(ToEmail).Subject(Subject).Body(Body));

        Directory.EnumerateFiles(first, "*.eml").Should().ContainSingle();
        Directory.EnumerateFiles(second, "*.eml").Should().ContainSingle();

        DeleteTemp(root);
    }

    [Fact]
    public void ConfiguredOptionsApplyAuthenticationDefaults()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["SmtpClientOptions:Server"] = "smtp.test.com",
                ["SmtpClientOptions:User"] = "user",
                ["SmtpClientOptions:Password"] = "password"
            })
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddFluentEmail(FromEmail).AddMailKitSender();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var options = scope.ServiceProvider.GetRequiredService<SmtpClientOptions>();

        (options.RequiresAuthentication).Should().BeTrue();
        (options.UseSsl).Should().BeTrue();
        (options.SocketOptions).Should().Be(SecureSocketOptions.StartTls);
    }

    [Fact]
    public void ConfiguredOptionsWithoutCredentialsKeepTheirSettings()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["SmtpClientOptions:Server"] = "relay.test.com",
                ["SmtpClientOptions:Port"] = "25"
            })
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddFluentEmail(FromEmail).AddMailKitSender();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var options = scope.ServiceProvider.GetRequiredService<SmtpClientOptions>();

        (options.RequiresAuthentication).Should().BeFalse();
        (options.UseSsl).Should().BeFalse();
        (options.SocketOptions).Should().BeNull();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ConfiguredSenderUsesRegisteredSmtpClientOptions(bool registerBeforeMailKit)
    {
        var root = Path.Combine(Path.GetTempPath(), Random.Shared.NextInt64().ToString());
        var registered = Path.Combine(root, "registered");
        var configured = Path.Combine(root, "configured");
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["SmtpClientOptions:UsePickupDirectory"] = "true",
                ["SmtpClientOptions:MailPickupDirectory"] = configured
            })
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        if (registerBeforeMailKit)
        {
            services.AddScoped(_ => new SmtpClientOptions { UsePickupDirectory = true, MailPickupDirectory = registered });
        }
        services.AddFluentEmail(FromEmail).AddMailKitSender();
        if (!registerBeforeMailKit)
        {
            services.AddScoped(_ => new SmtpClientOptions { UsePickupDirectory = true, MailPickupDirectory = registered });
        }
        await using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ISender>()
            .SendAsync(Email.From(FromEmail).To(ToEmail).Subject(Subject).Body(Body));

        Directory.EnumerateFiles(registered, "*.eml").Should().ContainSingle();
        Directory.Exists(configured).Should().BeFalse();

        DeleteTemp(root);
    }

    private sealed class TestOptionsMonitor(SmtpClientOptions currentValue) : IOptionsMonitor<SmtpClientOptions>
    {
        public SmtpClientOptions CurrentValue { get; set; } = currentValue;

        public SmtpClientOptions Get(string name) => CurrentValue;

        public IDisposable OnChange(Action<SmtpClientOptions, string> listener) => null;
    }
}