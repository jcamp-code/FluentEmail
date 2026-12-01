using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading.Tasks;
using FluentEmail.Core.Interfaces;

namespace FluentEmail.Core.Defaults
{
    /// <summary>
    /// Replaces ##Property## placeholders with the public properties of the model's compile-time type T.
    /// </summary>
    public class ReplaceRenderer : ITemplateRenderer
    {
        public string Parse<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(string template, T model, bool isHtml = true)
        {
            // The properties are read from T rather than model.GetType(), so a trimmed app keeps exactly what is read.
            // A model typed as object has no properties to read, so fail loudly rather than leave the placeholders in.
            if (typeof(T) == typeof(object))
            {
                throw new ArgumentException(
                    "ReplaceRenderer reads the properties of the model's compile-time type, and the model was passed as object. Pass it as its own type, for example an anonymous type or a class.",
                    nameof(model));
            }

            foreach (PropertyInfo pi in typeof(T).GetProperties())
            {
                template = template.Replace($"##{pi.Name}##", pi.GetValue(model, null)?.ToString());
            }

            return template;
        }

        public Task<string> ParseAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(string template, T model, bool isHtml = true)
        {
            return Task.FromResult(Parse(template, model, isHtml));
        }
    }
}
