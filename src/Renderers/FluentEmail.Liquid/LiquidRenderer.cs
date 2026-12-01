using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;
using FluentEmail.Core.Interfaces;
using Fluid;
using Fluid.Ast;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;

namespace FluentEmail.Liquid
{
    public class LiquidRenderer : ITemplateRenderer
    {
        private readonly IOptions<LiquidRendererOptions> _options;
        private readonly LiquidParser _parser;
        private readonly TemplateOptions _templateOptions;

        public LiquidRenderer(IOptions<LiquidRendererOptions> options)
        {
            _options = options;
            _parser = new LiquidParser();
            _options.Value.ConfigureParser?.Invoke(_parser);

            _templateOptions = options.Value.FileProvider is { } fileProvider
                ? options.Value.TemplateOptions.ToBuilder().WithFileProvider(new FileProviderTemplateFileProvider(fileProvider)).Build()
                : options.Value.TemplateOptions;
        }

        public string Parse<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(string template, T model, bool isHtml = true)
        {
            return ParseAsync(template, model, isHtml).GetAwaiter().GetResult();
        }

        public async Task<string> ParseAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(string template, T model, bool isHtml = true)
        {
            var rendererOptions = _options.Value;

            // Check for a custom file provider
            var fileProvider = rendererOptions.FileProvider;
            var viewTemplate = ParseTemplate(template);

            var context = model is null
                ? new TemplateContext(_templateOptions)
                : new TemplateContext(model, _templateOptions);

            // provide some services to all statements
            context.AmbientValues["Sections"] = new Dictionary<string, List<Statement>>();
            if (fileProvider != null)
            {
                context.AmbientValues["FileProvider"] = fileProvider;
            }

            rendererOptions.ConfigureTemplateContext?.Invoke(context, model!);

            var body = await viewTemplate.RenderAsync(context, rendererOptions.TextEncoder);

            // if a layout is specified while rendering a view, execute it
            if (context.AmbientValues.TryGetValue("Layout", out var layoutPath))
            {
                context.AmbientValues["Body"] = body;
                var layoutTemplate = ParseLiquidFile((string)layoutPath, fileProvider!);

                return await layoutTemplate.RenderAsync(context, rendererOptions.TextEncoder);
            }

            return body;
        }

        private IFluidTemplate ParseLiquidFile(
            string path,
            IFileProvider? fileProvider)
        {
            static void ThrowMissingFileProviderException()
            {
                const string message = "Cannot parse external file, file provider missing";
                throw new ArgumentNullException(nameof(LiquidRendererOptions.FileProvider), message);
            }

            if (fileProvider is null)
            {
                ThrowMissingFileProviderException();
            }

            var fileInfo = fileProvider!.GetFileInfo(path);
            using var stream = fileInfo.CreateReadStream();
            using var sr = new StreamReader(stream);

            return ParseTemplate(sr.ReadToEnd());
        }

        private IFluidTemplate ParseTemplate(string content)
        {
            if (!_parser.TryParse(content, out var template, out var errors))
            {
                throw new Exception(string.Join(Environment.NewLine, errors));
            }

            return template;
        }
    }
}