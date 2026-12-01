using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;
using FluentEmail.Core;
using FluentEmail.Core.Models;

namespace FluentEmail.Mailgun
{
    public static class IFluentEmailExtensions
    {
        [RequiresUnreferencedCode(MailgunSender.TemplateDataByReflection)]
        [RequiresDynamicCode(MailgunSender.TemplateDataByReflection)]
        public static async Task<SendResponse> SendWithTemplateAsync(this IFluentEmail email, string templateName, object templateData)
        {
            var mailgunSender = email.Sender as IMailgunSender;
            return await mailgunSender.SendWithTemplateAsync(email, templateName, templateData);
        }

        public static async Task<SendResponse> SendWithTemplateAsync<T>(this IFluentEmail email, string templateName, T templateData, JsonTypeInfo<T> templateDataTypeInfo)
        {
            var mailgunSender = email.Sender as IMailgunSender;
            return await mailgunSender.SendWithTemplateAsync(email, templateName, templateData, templateDataTypeInfo);
        }
    }
}
