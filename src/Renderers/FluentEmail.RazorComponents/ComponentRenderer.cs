using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.AspNetCore.Components.Web;

namespace FluentEmail.RazorComponents
{
    /// <summary>
    /// Renders Razor components to strings using Microsoft's HtmlRenderer.
    /// </summary>
    public class ComponentRenderer
    {
        internal const DynamicallyAccessedMemberTypes Component = DynamicallyAccessedMemberTypes.All;

        private static ComponentRenderer _default;

        /// <summary>
        /// The renderer used when an email has none of its own. Components rendered by it cannot inject services.
        /// </summary>
        public static ComponentRenderer Default
        {
            get => _default ??= new ComponentRenderer(new EmptyServiceProvider());
            set => _default = value;
        }

        private readonly IServiceProvider _services;
        private readonly ILoggerFactory _loggerFactory;

        /// <param name="services">Services available to components through [Inject]</param>
        /// <param name="loggerFactory">Logger factory for the renderer, defaults to the one in services</param>
        public ComponentRenderer(IServiceProvider services, ILoggerFactory loggerFactory = null)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            _loggerFactory = loggerFactory ?? services.GetService<ILoggerFactory>() ?? NullLoggerFactory.Instance;
        }

        /// <summary>
        /// Renders a component to HTML, wrapped in its layout when it declares one with @layout.
        /// </summary>
        public async Task<string> RenderAsync<[DynamicallyAccessedMembers(Component)] TComponent>(
            IReadOnlyDictionary<string, object> parameters = null) where TComponent : IComponent
        {
            RenderFragment content = builder =>
            {
                builder.OpenComponent<TComponent>(0);
                if (parameters != null)
                {
                    foreach (var parameter in parameters)
                    {
                        builder.AddComponentParameter(1, parameter.Key, parameter.Value);
                    }
                }
                builder.CloseComponent();
            };

            for (var layoutType = GetLayout(typeof(TComponent)); layoutType != null; layoutType = GetLayout(layoutType))
            {
                content = WrapInLayout(layoutType, content);
            }

            var rootParameters = new Dictionary<string, object> { [nameof(FragmentHost.Content)] = content };

            await using var renderer = new HtmlRenderer(_services, _loggerFactory);
            return await renderer.Dispatcher.InvokeAsync(async () =>
            {
                var output = await renderer.RenderComponentAsync<FragmentHost>(ParameterView.FromDictionary(rootParameters));
                return output.ToHtmlString();
            }).ConfigureAwait(false);
        }

        /// <summary>
        /// Renders a component to plain text: the rendered output with HTML entities decoded.
        /// </summary>
        public async Task<string> RenderTextAsync<[DynamicallyAccessedMembers(Component)] TComponent>(
            IReadOnlyDictionary<string, object> parameters = null) where TComponent : IComponent
        {
            return WebUtility.HtmlDecode(await RenderAsync<TComponent>(parameters).ConfigureAwait(false));
        }

        [UnconditionalSuppressMessage("Trimming", "IL2073",
            Justification = "LayoutAttribute's constructor parameter is annotated with DynamicallyAccessedMembers(All), so the layout type's members are preserved; only its LayoutType getter lacks the annotation.")]
        [return: DynamicallyAccessedMembers(Component)]
        private static Type GetLayout(Type componentType)
        {
            return componentType.GetCustomAttribute<LayoutAttribute>()?.LayoutType;
        }

        private static RenderFragment WrapInLayout([DynamicallyAccessedMembers(Component)] Type layoutType, RenderFragment body)
        {
            return builder =>
            {
                builder.OpenComponent(0, layoutType);
                builder.AddComponentParameter(1, nameof(LayoutComponentBase.Body), body);
                builder.CloseComponent();
            };
        }

        internal sealed class FragmentHost : IComponent
        {
            private RenderHandle _renderHandle;

            public RenderFragment Content { get; private set; }

            public void Attach(RenderHandle renderHandle) => _renderHandle = renderHandle;

            public Task SetParametersAsync(ParameterView parameters)
            {
                Content = parameters.GetValueOrDefault<RenderFragment>(nameof(Content));
                _renderHandle.Render(Content);
                return Task.CompletedTask;
            }
        }

        private sealed class EmptyServiceProvider : IServiceProvider
        {
            public object GetService(Type serviceType) => null;
        }
    }
}
