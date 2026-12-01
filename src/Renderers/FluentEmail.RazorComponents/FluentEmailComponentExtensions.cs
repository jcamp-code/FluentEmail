using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FluentEmail.RazorComponents;
using Microsoft.AspNetCore.Components;

namespace FluentEmail.Core
{
    public static class FluentEmailComponentExtensions
    {
        private const string ModelParameter = "Model";

        /// <summary>
        /// Renders a Razor component as the body of the email
        /// </summary>
        /// <param name="parameters">Component parameters by name</param>
        /// <param name="isHtml">True if Body is HTML, false for plain text (Optional)</param>
        /// <param name="renderer">The renderer to use, defaults to the email's services or ComponentRenderer.Default</param>
        /// <returns>Instance of the Email class</returns>
        public static IFluentEmail UsingComponent<[DynamicallyAccessedMembers(ComponentRenderer.Component)] TComponent>(this IFluentEmail email,
            IReadOnlyDictionary<string, object> parameters = null, bool isHtml = true, ComponentRenderer renderer = null)
            where TComponent : IComponent
        {
            return email.UsingComponentAsync<TComponent>(parameters, isHtml, renderer).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Renders a Razor component as the body of the email, passing the model to its Model parameter
        /// </summary>
        /// <param name="model">Value for the component's Model parameter</param>
        /// <param name="isHtml">True if Body is HTML, false for plain text (Optional)</param>
        /// <param name="renderer">The renderer to use, defaults to the email's services or ComponentRenderer.Default</param>
        /// <returns>Instance of the Email class</returns>
        public static IFluentEmail UsingComponent<[DynamicallyAccessedMembers(ComponentRenderer.Component)] TComponent, TModel>(this IFluentEmail email,
            TModel model, bool isHtml = true, ComponentRenderer renderer = null)
            where TComponent : IComponent
        {
            return email.UsingComponent<TComponent>(ModelParameters(model), isHtml, renderer);
        }

        /// <summary>
        /// Renders a Razor component as the body of the email
        /// </summary>
        /// <param name="parameters">Component parameters by name</param>
        /// <param name="isHtml">True if Body is HTML, false for plain text (Optional)</param>
        /// <param name="renderer">The renderer to use, defaults to the email's services or ComponentRenderer.Default</param>
        /// <returns>Instance of the Email class</returns>
        public static async Task<IFluentEmail> UsingComponentAsync<[DynamicallyAccessedMembers(ComponentRenderer.Component)] TComponent>(this IFluentEmail email,
            IReadOnlyDictionary<string, object> parameters = null, bool isHtml = true, ComponentRenderer renderer = null)
            where TComponent : IComponent
        {
            var resolved = ResolveRenderer(email, renderer);
            var result = isHtml
                ? await resolved.RenderAsync<TComponent>(parameters).ConfigureAwait(false)
                : await resolved.RenderTextAsync<TComponent>(parameters).ConfigureAwait(false);
            email.Data.IsHtml = isHtml;
            email.Data.Body = result;

            return email;
        }

        /// <summary>
        /// Renders a Razor component as the body of the email, passing the model to its Model parameter
        /// </summary>
        /// <param name="model">Value for the component's Model parameter</param>
        /// <param name="isHtml">True if Body is HTML, false for plain text (Optional)</param>
        /// <param name="renderer">The renderer to use, defaults to the email's services or ComponentRenderer.Default</param>
        /// <returns>Instance of the Email class</returns>
        public static Task<IFluentEmail> UsingComponentAsync<[DynamicallyAccessedMembers(ComponentRenderer.Component)] TComponent, TModel>(this IFluentEmail email,
            TModel model, bool isHtml = true, ComponentRenderer renderer = null)
            where TComponent : IComponent
        {
            return email.UsingComponentAsync<TComponent>(ModelParameters(model), isHtml, renderer);
        }

        /// <summary>
        /// Renders a Razor component as the plaintext alternative body of the email
        /// </summary>
        /// <param name="parameters">Component parameters by name</param>
        /// <param name="renderer">The renderer to use, defaults to the email's services or ComponentRenderer.Default</param>
        /// <returns>Instance of the Email class</returns>
        public static IFluentEmail PlaintextAlternativeUsingComponent<[DynamicallyAccessedMembers(ComponentRenderer.Component)] TComponent>(this IFluentEmail email,
            IReadOnlyDictionary<string, object> parameters = null, ComponentRenderer renderer = null)
            where TComponent : IComponent
        {
            return email.PlaintextAlternativeUsingComponentAsync<TComponent>(parameters, renderer).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Renders a Razor component as the plaintext alternative body of the email, passing the model to its Model parameter
        /// </summary>
        /// <param name="model">Value for the component's Model parameter</param>
        /// <param name="renderer">The renderer to use, defaults to the email's services or ComponentRenderer.Default</param>
        /// <returns>Instance of the Email class</returns>
        public static IFluentEmail PlaintextAlternativeUsingComponent<[DynamicallyAccessedMembers(ComponentRenderer.Component)] TComponent, TModel>(this IFluentEmail email,
            TModel model, ComponentRenderer renderer = null)
            where TComponent : IComponent
        {
            return email.PlaintextAlternativeUsingComponent<TComponent>(ModelParameters(model), renderer);
        }

        /// <summary>
        /// Renders a Razor component as the plaintext alternative body of the email
        /// </summary>
        /// <param name="parameters">Component parameters by name</param>
        /// <param name="renderer">The renderer to use, defaults to the email's services or ComponentRenderer.Default</param>
        /// <returns>Instance of the Email class</returns>
        public static async Task<IFluentEmail> PlaintextAlternativeUsingComponentAsync<[DynamicallyAccessedMembers(ComponentRenderer.Component)] TComponent>(this IFluentEmail email,
            IReadOnlyDictionary<string, object> parameters = null, ComponentRenderer renderer = null)
            where TComponent : IComponent
        {
            var result = await ResolveRenderer(email, renderer).RenderTextAsync<TComponent>(parameters).ConfigureAwait(false);
            email.Data.PlaintextAlternativeBody = result;

            return email;
        }

        /// <summary>
        /// Renders a Razor component as the plaintext alternative body of the email, passing the model to its Model parameter
        /// </summary>
        /// <param name="model">Value for the component's Model parameter</param>
        /// <param name="renderer">The renderer to use, defaults to the email's services or ComponentRenderer.Default</param>
        /// <returns>Instance of the Email class</returns>
        public static Task<IFluentEmail> PlaintextAlternativeUsingComponentAsync<[DynamicallyAccessedMembers(ComponentRenderer.Component)] TComponent, TModel>(this IFluentEmail email,
            TModel model, ComponentRenderer renderer = null)
            where TComponent : IComponent
        {
            return email.PlaintextAlternativeUsingComponentAsync<TComponent>(ModelParameters(model), renderer);
        }

        private static Dictionary<string, object> ModelParameters<TModel>(TModel model)
        {
            return new Dictionary<string, object> { [ModelParameter] = model };
        }

        private static ComponentRenderer ResolveRenderer(IFluentEmail email, ComponentRenderer renderer)
        {
            return renderer
                ?? (email as Email)?.Services?.GetService(typeof(ComponentRenderer)) as ComponentRenderer
                ?? ComponentRenderer.Default;
        }
    }
}
