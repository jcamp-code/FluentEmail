using FluentEmail.RazorComponents;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class FluentEmailRazorComponentsBuilderExtensions
    {
        /// <summary>
        /// Add the Razor component renderer, giving components the services of the scope that resolves the email
        /// </summary>
        /// <param name="builder"></param>
        /// <returns></returns>
        public static FluentEmailServicesBuilder AddRazorComponentsRenderer(this FluentEmailServicesBuilder builder)
        {
            builder.Services.TryAddTransient(services => new ComponentRenderer(services));
            return builder;
        }
    }
}
