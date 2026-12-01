using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using FluentEmail.Core.Interfaces;

namespace FluentEmail.Core.Defaults
{
    /// <summary>
    /// Replaces ##Property## placeholders with the public properties of the model's compile-time type T,
    /// or of its runtime type when T is object and dynamic code is supported (not under native AOT).
    /// </summary>
    public class ReplaceRenderer : ITemplateRenderer
    {
        public string Parse<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(string template, T model, bool isHtml = true)
        {
            // Reading T rather than model.GetType() keeps exactly what is read in a trimmed app
            var properties = typeof(T) == typeof(object) ? GetRuntimeTypeProperties(model) : typeof(T).GetProperties();

            foreach (PropertyInfo pi in properties)
            {
                template = template.Replace($"##{pi.Name}##", pi.GetValue(model, null)?.ToString());
            }

            return template;            
        }

        public Task<string> ParseAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(string template, T model, bool isHtml = true)
        {
            return Task.FromResult(Parse(template, model, isHtml));
        }

        private static PropertyInfo[] GetRuntimeTypeProperties(object model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            if (!IsDynamicCodeSupported)
            {
                throw new ArgumentException(
                    "ReplaceRenderer reads the properties of the model's compile-time type, and the model was passed as object, which native AOT cannot read. Pass it as its own type, for example an anonymous type or a class.",
                    nameof(model));
            }

            return ReadRuntimeTypeProperties(model);
        }

        [UnconditionalSuppressMessage("Trimming", "IL2075",
            Justification = "Reached only when dynamic code is supported, so never under native AOT. An app trimmed without native AOT can lose these properties, which leaves their placeholders unfilled; models passed as their own type are not affected.")]
        private static PropertyInfo[] ReadRuntimeTypeProperties(object model)
        {
            return model.GetType().GetProperties();
        }

#if NETSTANDARD2_0
        private static bool IsDynamicCodeSupported => true;
#else
        private static bool IsDynamicCodeSupported => RuntimeFeature.IsDynamicCodeSupported;
#endif
    }
}
