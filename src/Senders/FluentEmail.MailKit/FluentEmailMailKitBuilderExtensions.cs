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
            var services = builder.Services;

            services.AddOptions<SmtpClientOptions>()
                .BindConfiguration(configPath)
                .PostConfigure(smtpOptions =>
                {
                    if (!string.IsNullOrEmpty(smtpOptions.User) && !string.IsNullOrEmpty(smtpOptions.Password))
                    {
                        smtpOptions.RequiresAuthentication = true;
                        smtpOptions.UseSsl = true;
                        if (smtpOptions.SocketOptions is null)
                            smtpOptions.SocketOptions = SecureSocketOptions.StartTls;
                    }
                });

            var monitorOptions = ServiceDescriptor.Scoped<SmtpClientOptions>(resolver =>
                resolver.GetRequiredService<IOptionsMonitor<SmtpClientOptions>>().CurrentValue);
            services.TryAdd(monitorOptions);

            // An app that registers its own SmtpClientOptions, before or after this call, keeps getting them.
            services.TryAddScoped<ISender>(resolver =>
                services.Last(d => d.ServiceType == typeof(SmtpClientOptions)) == monitorOptions
                    ? new MailKitSender(resolver.GetRequiredService<IOptionsMonitor<SmtpClientOptions>>(), resolver.GetService<IProtocolLogger>())
                    : new MailKitSender(resolver.GetRequiredService<SmtpClientOptions>(), resolver.GetService<IProtocolLogger>()));
            return builder;
        }

    }
}
