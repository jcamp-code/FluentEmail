using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using Mjml.Net;

// ReSharper disable once CheckNamespace
namespace FluentEmail.Core;

public static class FluentEmailMjml
{
    private static readonly MjmlRenderer Renderer = new();

    /// <summary>
    /// Compiles the MJML template from the renderer to HTML through Mjml.Net
    /// </summary>
    /// <param name="email">The IFluentEmail object</param>
    /// <param name="options">Options for Mjml.Net, such as beautify, fonts or the validator (Optional)</param>
    /// <returns>Instance of the Email class</returns>
    // ReSharper disable once MemberCanBePrivate.Global
    public static IFluentEmail CompileMjml(this IFluentEmail email, MjmlOptions? options = null)
    {
        // Mjml.Net only runs MjmlOptions.PostProcessors when rendering asynchronously
        var result = Renderer.RenderAsync(email.Data.Body, options ?? new MjmlOptions()).AsTask().GetAwaiter().GetResult();
        email.Data.Body = result.Html;
        email.Data.IsHtml = true;
        return email;
    }

    /// <summary>
    /// Adds MJML body to the email
    /// </summary>
    /// <param name="email">The IFluentEmail object</param>
    /// <param name="body">The MJML body</param>
    /// <param name="options">Options for Mjml.Net (Optional)</param>
    /// <returns>Instance of the Email class</returns>
    public static IFluentEmail UsingMjmlBody(this IFluentEmail email, string body, MjmlOptions? options = null)
    {
        email.Body(body, true);
        email.CompileMjml(options);
        return email;
    }

    /// <summary>
    /// Adds MJML template to the email
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="email">The IFluentEmail object</param>
    /// <param name="template">The MJML template</param>
    /// <param name="model">Model for the template</param>
    /// <param name="options">Options for Mjml.Net (Optional)</param>
    /// <returns>Instance of the Email class</returns>
    public static IFluentEmail UsingMjmlTemplate<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(this IFluentEmail email, string template, T model,
        MjmlOptions? options = null)
    {
        email.UsingTemplate(template, model);
        email.CompileMjml(options);
        return email;
    }

    /// <summary>
    /// Adds MJML template to email from embedded resource
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="email">The IFluentEmail object</param>
    /// <param name="path">Path the the embedded resource eg [YourAssembly].[YourResourceFolder].[YourFilename.mjml]</param>
    /// <param name="model">Model for the template</param>
    /// <param name="assembly">The assembly your resource is in. Defaults to calling assembly.</param>
    /// <param name="options">Options for Mjml.Net (Optional)</param>
    /// <returns></returns>
    public static IFluentEmail UsingMjmlTemplateFromEmbedded<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(this IFluentEmail email, string path, T model,
        Assembly assembly, MjmlOptions? options = null)
    {
        email.UsingTemplateFromEmbedded(path, model, assembly);
        email.CompileMjml(options);
        return email;
    }

    /// <summary>
    /// Adds MJML template to email from previously configured default embedded resource
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="email">The IFluentEmail object</param>
    /// <param name="path">Path the the embedded resource eg [YourResourceFolder].[YourFilename.mjml]. Will be appended to configured root path</param>
    /// <param name="model">Model for the template</param>
    /// <param name="options">Options for Mjml.Net (Optional)</param>
    /// <returns></returns>
    public static IFluentEmail UsingMjmlTemplateFromEmbedded<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(this IFluentEmail email, string path, T model,
        MjmlOptions? options = null)
    {
        email.UsingTemplateFromEmbedded(path, model);
        email.CompileMjml(options);
        return email;
    }

    /// <summary>
    /// Adds MJML template to email from a file
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="email">The IFluentEmail object</param>
    /// <param name="filename">The path to the file to load</param>
    /// <param name="model">Model for the template</param>
    /// <param name="options">Options for Mjml.Net (Optional)</param>
    /// <returns></returns>
    public static IFluentEmail UsingMjmlTemplateFromFile<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(this IFluentEmail email, string filename, T model,
        MjmlOptions? options = null)
    {
        email.UsingTemplateFromFile(filename, model);
        email.CompileMjml(options);
        return email;
    }

    /// <summary>
    /// Adds MJML template to email from a culture specific file
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="email">The IFluentEmail object</param>
    /// <param name="filename">The path to the file to load</param>
    /// <param name="model">Model for the template</param>
    /// <param name="culture">The culture of the template (Default is the current culture)</param>
    /// <param name="options">Options for Mjml.Net (Optional)</param>
    /// <returns></returns>
    public static IFluentEmail UsingMjmlCultureTemplateFromFile<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(this IFluentEmail email, string filename,
        T model, CultureInfo culture, MjmlOptions? options = null)
    {
        email.UsingCultureTemplateFromFile(filename, model, culture);
        email.CompileMjml(options);
        return email;
    }
}
