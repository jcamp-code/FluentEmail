using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using FluentEmail.Core;
using FluentEmail.Core.Interfaces;
using FluentEmail.Core.Models;

namespace FluentEmail.Mailtrap;

public interface IMailtrapSender : ISender
{
    /// <summary>
    /// Mailgun specific extension method that allows you to use a template instead of a message body.
    /// For more information, see: https://documentation.mailgun.com/en/latest/api-sending.html#sending.
    /// </summary>
    /// <param name="email">Fluent email.</param>
    /// <param name="templateName">Mailgun template name.</param>
    /// <param name="templateData">Mailgun template data. Its public properties become the template variables.</param>
    /// <param name="token">Optional cancellation token.</param>
    /// <returns>A SendResponse object.</returns>
    Task<SendResponse> SendWithTemplateAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(IFluentEmail email, string templateName, T templateData, CancellationToken? token = null);
}