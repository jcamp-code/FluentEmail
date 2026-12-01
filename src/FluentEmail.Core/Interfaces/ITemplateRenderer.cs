using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace FluentEmail.Core.Interfaces
{
    public interface ITemplateRenderer
    {
        string Parse<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(string template, T model, bool isHtml = true);
        Task<string> ParseAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(string template, T model, bool isHtml = true);
    }
}
