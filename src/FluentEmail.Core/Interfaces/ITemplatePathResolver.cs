namespace FluentEmail.Core.Interfaces
{
    /// <summary>
    /// Implemented by a template renderer that knows where its template files live,
    /// so relative paths passed to UsingTemplateFromFile are found there.
    /// </summary>
    public interface ITemplatePathResolver
    {
        /// <summary>
        /// Returns the path to read for a template file name.
        /// </summary>
        /// <param name="path">The path passed to UsingTemplateFromFile</param>
        string ResolveTemplatePath(string path);
    }
}
