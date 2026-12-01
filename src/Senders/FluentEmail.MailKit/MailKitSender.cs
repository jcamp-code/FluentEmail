using FluentEmail.Core;
using FluentEmail.Core.Interfaces;
using FluentEmail.Core.Models;
using MailKit.Net.Smtp;
using MimeKit;
using System;
using System.IO;
using System.Net.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MailKit;
using Microsoft.Extensions.Options;

namespace FluentEmail.MailKitSmtp
{
    /// <summary>
    /// Send emails with the MailKit Library.
    /// </summary>
    public class MailKitSender : ISender
    {
        private readonly SmtpClientOptions _smtpClientOptions;
        private readonly IOptionsMonitor<SmtpClientOptions> _smtpClientOptionsMonitor;
        private readonly IProtocolLogger _protocolLogger;

        /// <summary>
        /// Creates a sender that uses the given SmtpClientOptions when sending with MailKit. Since the client is internal this will dispose of the client.
        /// </summary>
        /// <param name="smtpClientOptions">The SmtpClientOptions to use to create the MailKit client</param>
        public MailKitSender(SmtpClientOptions smtpClientOptions)
        {
            _smtpClientOptions = smtpClientOptions;
        }

        public MailKitSender(SmtpClientOptions smtpClientOptions, IProtocolLogger protocolLogger)
        {
            _smtpClientOptions = smtpClientOptions;
            _protocolLogger = protocolLogger;
        }

        /// <summary>
        /// Creates a sender that reads the current SmtpClientOptions on every send, so configuration reloads take effect without a new sender.
        /// </summary>
        /// <param name="smtpClientOptions">The monitor providing the SmtpClientOptions to use to create the MailKit client</param>
        public MailKitSender(IOptionsMonitor<SmtpClientOptions> smtpClientOptions)
        {
            _smtpClientOptionsMonitor = smtpClientOptions;
        }

        public MailKitSender(IOptionsMonitor<SmtpClientOptions> smtpClientOptions, IProtocolLogger protocolLogger)
        {
            _smtpClientOptionsMonitor = smtpClientOptions;
            _protocolLogger = protocolLogger;
        }

        /// <summary>
        /// Send the specified email.
        /// </summary>
        /// <returns>A response with any errors and a success boolean.</returns>
        /// <param name="email">Email.</param>
        /// <param name="token">Cancellation Token.</param>
        public SendResponse Send(IFluentEmail email, CancellationToken? token = null)
        {
            var response = new SendResponse();
            var options = _smtpClientOptionsMonitor?.CurrentValue ?? _smtpClientOptions;
            var message = CreateMailMessage(email);

            if (token?.IsCancellationRequested ?? false)
            {
                response.ErrorMessages.Add("Message was cancelled by cancellation token.");
                return response;
            }

            try
            {
                if (options.UsePickupDirectory)
                {
                    this.SaveToPickupDirectory(message, options.MailPickupDirectory).Wait();
                    return response;
                }

                using (var client = _protocolLogger == null ? new SmtpClient() : new SmtpClient(_protocolLogger))
                {
                    client.CheckCertificateRevocation = options.CheckCertificateRevocation;

                    if (options.ServerCertificateValidationCallback != null)
                    {
                        client.ServerCertificateValidationCallback = options.ServerCertificateValidationCallback;
                    }

                    if (options.SocketOptions.HasValue)
                    {
                        client.Connect(
                            options.Server,
                            options.Port,
                            options.SocketOptions.Value,
                            token.GetValueOrDefault());
                    }
                    else
                    {
                        client.Connect(
                            options.Server,
                            options.Port,
                            options.UseSsl,
                            token.GetValueOrDefault());
                    }

                    // Note: only needed if the SMTP server requires authentication
                    if (options.RequiresAuthentication)
                    {
                        client.Authenticate(options.User, options.Password, token.GetValueOrDefault());
                    }

                    client.Send(message, token.GetValueOrDefault());
                    client.Disconnect(true, token.GetValueOrDefault());
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessages.Add(ex.Message);
            }

            return response;
        }

        /// <summary>
        /// Send the specified email.
        /// </summary>
        /// <returns>A response with any errors and a success boolean.</returns>
        /// <param name="email">Email.</param>
        /// <param name="token">Cancellation Token.</param>
        public async Task<SendResponse> SendAsync(IFluentEmail email, CancellationToken? token = null)
        {
            var response = new SendResponse();
            var options = _smtpClientOptionsMonitor?.CurrentValue ?? _smtpClientOptions;
            var message = CreateMailMessage(email);

            if (token?.IsCancellationRequested ?? false)
            {
                response.ErrorMessages.Add("Message was cancelled by cancellation token.");
                return response;
            }

            try
            {
                if (options.UsePickupDirectory)
                {
                    var messageId = await this.SaveToPickupDirectory(message, options.MailPickupDirectory);
                    response.MessageId = messageId;
                    return response;
                }

                using (var client = _protocolLogger == null ? new SmtpClient() : new SmtpClient(_protocolLogger))
                {
                    client.CheckCertificateRevocation = options.CheckCertificateRevocation;
                    if (options.ServerCertificateValidationCallback != null)
                    {
                        client.ServerCertificateValidationCallback = options.ServerCertificateValidationCallback;
                    }

                    if (options.SocketOptions.HasValue)
                    {
                        await client.ConnectAsync(
                            options.Server,
                            options.Port,
                            options.SocketOptions.Value,
                            token.GetValueOrDefault());
                    }
                    else
                    {
                        await client.ConnectAsync(
                            options.Server,
                            options.Port,
                            options.UseSsl,
                            token.GetValueOrDefault());
                    }

                    // Note: only needed if the SMTP server requires authentication
                    if (options.RequiresAuthentication)
                    {
                        await client.AuthenticateAsync(options.User, options.Password, token.GetValueOrDefault());
                    }

                    await client.SendAsync(message, token.GetValueOrDefault());
                    await client.DisconnectAsync(true, token.GetValueOrDefault());
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessages.Add(ex.Message);
            }

            return response;
        }

        /// <summary>
        /// Saves email to a pickup directory.
        /// </summary>
        /// <param name="message">Message to save for pickup.</param>
        /// <param name="pickupDirectory">Pickup directory.</param>
        private async Task<string> SaveToPickupDirectory(MimeMessage message, string pickupDirectory)
        {
            // Note: this will require that you know where the specified pickup directory is.
            var messageId = Guid.NewGuid().ToString();
            var path = Path.Combine(pickupDirectory, messageId + ".eml");

            if (File.Exists(path))
                return null;

            try
            {
                //create the directory since it might not exist
                Directory.CreateDirectory(pickupDirectory);

                using (var stream = new FileStream(path, FileMode.CreateNew))
                {
                    await message.WriteToAsync(stream);
                    return messageId;
                }
            }
            catch (IOException)
            {
                // The file may have been created between our File.Exists() check and
                // our attempt to create the stream.
                throw;
            }
        }

        private static void AddAttachment(BodyBuilder builder, Attachment attachment)
        {
            var contentType = ContentType.Parse(attachment.ContentType);

            if (attachment.IsInline)
            {
                var resource = builder.LinkedResources.Add(attachment.Filename, attachment.Data, contentType);
                resource.ContentId = string.IsNullOrWhiteSpace(attachment.ContentId) ? $"<{attachment.Filename}>" : attachment.ContentId;
            }
            else
            {
                var part = builder.Attachments.Add(attachment.Filename, attachment.Data, contentType);
                if (!string.IsNullOrWhiteSpace(attachment.ContentId))
                {
                    part.ContentId = attachment.ContentId;
                }
            }
        }

        /// <summary>
        /// Create a MimMessage so MailKit can send it
        /// </summary>
        /// <returns>The mail message.</returns>
        /// <param name="email">Email data.</param>
        private MimeMessage CreateMailMessage(IFluentEmail email)
        {
            var data = email.Data;

            var message = new MimeMessage();

            // fixes https://github.com/lukencode/FluentEmail/issues/228
            // if for any reason, subject header is not added, add it else update it.
            if (!message.Headers.Contains(HeaderId.Subject))
                message.Headers.Add(HeaderId.Subject, Encoding.UTF8, data.Subject ?? string.Empty);
            else
                message.Headers[HeaderId.Subject] = data.Subject ?? string.Empty;

            message.Headers.Add(HeaderId.Encoding, Encoding.UTF8.EncodingName);

            message.From.Add(new MailboxAddress(data.FromAddress.Name, data.FromAddress.EmailAddress));

            var builder = new BodyBuilder();
            if (!string.IsNullOrEmpty(data.PlaintextAlternativeBody))
            {
                builder.TextBody = data.PlaintextAlternativeBody;
                builder.HtmlBody = data.Body;
            }
            else if (!data.IsHtml)
            {
                builder.TextBody = data.Body;
            }
            else
            {
                builder.HtmlBody = data.Body;
            }

            data.Attachments.ForEach(x => AddAttachment(builder, x));


            message.Body = builder.ToMessageBody();

            foreach (var header in data.Headers)
            {
                message.Headers.Add(header.Key, header.Value);
            }

            data.ToAddresses.ForEach(x =>
            {
                message.To.Add(new MailboxAddress(x.Name, x.EmailAddress));
            });

            data.CcAddresses.ForEach(x =>
            {
                message.Cc.Add(new MailboxAddress(x.Name, x.EmailAddress));
            });

            data.BccAddresses.ForEach(x =>
            {
                message.Bcc.Add(new MailboxAddress(x.Name, x.EmailAddress));
            });

            data.ReplyToAddresses.ForEach(x =>
            {
                message.ReplyTo.Add(new MailboxAddress(x.Name, x.EmailAddress));
            });

            switch (data.Priority)
            {
                case Priority.Low:
                    message.Priority = MessagePriority.NonUrgent;
                    break;
                case Priority.Normal:
                    message.Priority = MessagePriority.Normal;
                    break;
                case Priority.High:
                    message.Priority = MessagePriority.Urgent;
                    break;
            }

            return message;
        }
    }
}
