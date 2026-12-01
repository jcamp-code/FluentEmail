using FluentEmail.Core.Interfaces;
using RazorLight;
using RazorLight.Razor;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FluentEmail.Razor
{
	public class RazorRenderer : ITemplateRenderer, ITemplatePathResolver
	{
		private readonly RazorLightEngine _engine;
		private readonly string _root;

		public RazorRenderer(string root = null)
		{
			_root = root;
			_engine = new RazorLightEngineBuilder()
				.UseFileSystemProject(root ?? Directory.GetCurrentDirectory())
				.UseMemoryCachingProvider()
				.Build();
		}

		public RazorRenderer(RazorLightProject project)
		{
			_engine = new RazorLightEngineBuilder()
				.UseProject(project)
				.UseMemoryCachingProvider()
				.Build();
		}

		public RazorRenderer(Type embeddedResRootType)
		{
			_engine = new RazorLightEngineBuilder()
				.UseEmbeddedResourcesProject(embeddedResRootType)
				.UseMemoryCachingProvider()
				.Build();
		}

		public Task<string> ParseAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(string template, T model, bool isHtml = true)
		{
			dynamic viewBag = (model as IViewBagModel)?.ViewBag;
			return _engine.CompileRenderStringAsync<T>(GetHashString(template), template, model, viewBag);
		}

		string ITemplateRenderer.Parse<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(string template, T model, bool isHtml)
		{
			return ParseAsync(template, model, isHtml).GetAwaiter().GetResult();
		}

		public string ResolveTemplatePath(string path)
		{
			return _root == null || Path.IsPathRooted(path) ? path : Path.Combine(_root, path);
		}

		public static string GetHashString(string inputString)
		{
			var sb = new StringBuilder();
			var hashbytes = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(inputString));
			foreach (byte b in hashbytes)
			{
				sb.Append(b.ToString("X2"));
			}

			return sb.ToString();
		}
	}
}
