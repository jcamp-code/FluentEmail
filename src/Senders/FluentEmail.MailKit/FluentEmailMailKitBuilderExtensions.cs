using System.Linq;
using FluentEmail.Core.Interfaces;
using FluentEmail.MailKitSmtp;
using MailKit;
using MailKit.Security;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class FluentEmailMailKitBuilderExtensions
    {
        public static FluentEmailServicesBuilder AddMailKitSender(this FluentEmailServicesBuilder builder, SmtpClientOptions smtpClientOptions)
        {
            builder.Services.TryAdd(ServiceDescriptor.Scoped<ISender>(_ => new MailKitSender(smtpClientOptions)));
            return builder;
        }
        public static FluentEmailServicesBuilder AddMailKitSender(this FluentEmailServicesBuilder builder, SmtpClientOptions smtpClientOptions, IProtocolLogger protocolLogger)
        {
            builder.Services.TryAdd(ServiceDescriptor.Scoped<ISender>(_ => new MailKitSender(smtpClientOptions, protocolLogger)));
            return builder;
        }
        public static FluentEmailServicesBuilder AddMailKitSender(this FluentEmailServicesBuilder builder, string configPath = "SmtpClientOptions")
        {
            var hasRegisteredOptions = builder.Services.Any(d => d.ServiceType == typeof(SmtpClientOptions));

            builder.Services.AddOptions<SmtpClientOptions>()
                .BindConfiguration(configPath)
                .PostConfigure(smtpOptions =>
                {
                    if (smtpOptions.User is not null && smtpOptions.Password is not null)
                    {
                        smtpOptions.RequiresAuthentication = true;
                        smtpOptions.UseSsl = true;
                        if (smtpOptions.SocketOptions is null)
                            smtpOptions.SocketOptions = SecureSocketOptions.StartTls;
                    }
                });

            if (hasRegisteredOptions)
            {
                builder.Services.TryAddScoped<ISender>(resolver => new MailKitSender(
                    resolver.GetRequiredService<SmtpClientOptions>(),
                    resolver.GetService<IProtocolLogger>()));
                return builder;
            }

            builder.Services.TryAddScoped<SmtpClientOptions>(resolver =>
                resolver.GetRequiredService<IOptionsMonitor<SmtpClientOptions>>().CurrentValue);
            builder.Services.TryAddScoped<ISender>(resolver => new MailKitSender(
                resolver.GetRequiredService<IOptionsMonitor<SmtpClientOptions>>(),
                resolver.GetService<IProtocolLogger>()));
            return builder;
        }

    }
}
