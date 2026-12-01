using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using FluentEmail.Core;
using FluentEmail.Core.Interfaces;
using FluentEmail.Core.Models;

namespace FluentEmail.Mailgun;

public interface IMailgunSender : ISender
{
    /// <summary>
    /// Mailgun specific extension method that allows you to use a template instead of a message body.
    /// For more information, see: https://documentation.mailgun.com/en/latest/api-sending.html#sending.
    /// </summary>
    /// <param name="email">Fluent email.</param>
    /// <param name="templateName">Mailgun template name.</param>
    /// <param name="templateData">Mailgun template data, serialized to JSON by reflection.</param>
    /// <param name="token">Optional cancellation token.</param>
    /// <returns>A SendResponse object.</returns>
    [RequiresUnreferencedCode(MailgunSender.TemplateDataByReflection)]
    [RequiresDynamicCode(MailgunSender.TemplateDataByReflection)]
    Task<SendResponse> SendWithTemplateAsync(IFluentEmail email, string templateName, object templateData, CancellationToken? token = null);

    /// <summary>
    /// Mailgun specific extension method that allows you to use a template instead of a message body.
    /// For more information, see: https://documentation.mailgun.com/en/latest/api-sending.html#sending.
    /// </summary>
    /// <param name="email">Fluent email.</param>
    /// <param name="templateName">Mailgun template name.</param>
    /// <param name="templateData">Mailgun template data.</param>
    /// <param name="templateDataTypeInfo">How to serialize the template data, from a JsonSerializerContext. Native AOT and trimming safe.</param>
    /// <param name="token">Optional cancellation token.</param>
    /// <returns>A SendResponse object.</returns>
    Task<SendResponse> SendWithTemplateAsync<T>(IFluentEmail email, string templateName, T templateData, JsonTypeInfo<T> templateDataTypeInfo, CancellationToken? token = null);
}
