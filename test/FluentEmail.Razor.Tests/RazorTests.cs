using FluentEmail.Core;
using Xunit;
using AwesomeAssertions;
using System;
using System.Dynamic;
using System.IO;

namespace FluentEmail.Razor.Tests
{
	public class RazorTests
    {
        private const string ToEmail = "bob@test.com";
        private const string FromEmail = "johno@test.com";
        private const string Subject = "sup dawg";

        [Fact]
        public void Anonymous_Model_With_List_Template_Matches()
        {
            var template = "sup @Model.Name here is a list @foreach(var i in Model.Numbers) { @i }";

            var email = new Email(FromEmail)
                {
                    Renderer = new RazorRenderer()
                }
                .To(ToEmail)
                .Subject(Subject)
                .UsingTemplate(template, new { Name = "LUKE", Numbers = (string[])["1", "2", "3"] });

            email.Data.Body.Should().Be("sup LUKE here is a list 123");
        }

        [Fact]
        public void Reuse_Cached_Templates()
        {
            var template = "sup @Model.Name here is a list @foreach(var i in Model.Numbers) { @i }";
            var template2 = "sup @Model.Name this is the second template";

            for (var i = 0; i < 10; i++)
            {
                var email = new Email(FromEmail)
                    {
                        Renderer = new RazorRenderer()
                    }
                    .To(ToEmail)
                    .Subject(Subject)
                    .UsingTemplate(template, new { Name = i, Numbers = (string[])["1", "2", "3"] });

                email.Data.Body.Should().Be("sup " + i + " here is a list 123");

                var email2 = new Email(FromEmail)
                    {
                        Renderer = new RazorRenderer()
                    }
                    .To(ToEmail)
                    .Subject(Subject)
                    .UsingTemplate(template2, new { Name = i });

                email2.Data.Body.Should().Be("sup " + i + " this is the second template");
            }
        }

        [Fact]
        public void New_Anonymous_Model_Template_Matches()
        {
            var template = "sup @Model.Name";

            var email = new Email(FromEmail)
                {
                    Renderer = new RazorRenderer()
                }
                .To(ToEmail)
                .Subject(Subject)
                .UsingTemplate(template, new { Name = "LUKE" });

            email.Data.Body.Should().Be("sup LUKE");
        }

        [Fact]
        public void New_Anonymous_Model_With_List_Template_Matches()
        {
            var template = "sup @Model.Name here is a list @foreach(var i in Model.Numbers) { @i }";

            var email = new Email(FromEmail)
                {
                    Renderer = new RazorRenderer()
                }
                .To(ToEmail)
                .Subject(Subject)
                .UsingTemplate(template, new { Name = "LUKE", Numbers = (string[])["1", "2", "3"] });

            email.Data.Body.Should().Be("sup LUKE here is a list 123");
        }

        [Fact]
        public void New_Reuse_Cached_Templates()
        {
            var template = "sup @Model.Name here is a list @foreach(var i in Model.Numbers) { @i }";
            var template2 = "sup @Model.Name this is the second template";

            for (var i = 0; i < 10; i++)
            {
                var email = new Email(FromEmail)
                    {
                        Renderer = new RazorRenderer()
                    }
                    .To(ToEmail)
                    .Subject(Subject)
                    .UsingTemplate(template, new { Name = i, Numbers = (string[])["1", "2", "3"] });

                email.Data.Body.Should().Be("sup " + i + " here is a list 123");

                var email2 = new Email(FromEmail)
                    {
                        Renderer = new RazorRenderer()
                    }
                    .To(ToEmail)
                    .Subject(Subject)
                    .UsingTemplate(template2, new { Name = i });

                email2.Data.Body.Should().Be("sup " + i + " this is the second template");
            }
        }


	    [Fact]
	    public void Should_be_able_to_use_project_layout_with_viewBag()
	    {
		    var projectRoot = Directory.GetCurrentDirectory();
		    Email.DefaultRenderer = new RazorRenderer(projectRoot);

		    var template = @"
@{
	Layout = ""./Shared/_Layout.cshtml"";
}
sup @Model.Name here is a list @foreach(var i in Model.Numbers) { @i }";

			dynamic viewBag = new ExpandoObject();
			viewBag.Title = "Hello!";
            var email = new Email(FromEmail)
                {
                    Renderer = new RazorRenderer()
                }
			    .To(ToEmail)
			    .Subject(Subject)
			    .UsingTemplate(template, new ViewModelWithViewBag{ Name = "LUKE", Numbers = ["1", "2", "3"], ViewBag = viewBag});

		    email.Data.Body.Should().Be($"<h1>Hello!</h1>{Environment.NewLine}<div>{Environment.NewLine}sup LUKE here is a list 123</div>");
	    }

	    [Fact]
	    public void Should_be_able_to_use_embedded_layout_with_viewBag()
	    {
		    var template = @"
@{
	Layout = ""_EmbeddedLayout.cshtml"";
}
sup @Model.Name here is a list @foreach(var i in Model.Numbers) { @i }";

		    dynamic viewBag = new ExpandoObject();
		    viewBag.Title = "Hello!";
            var email = new Email(FromEmail)
                {
                    Renderer = new RazorRenderer(typeof(RazorTests))
                }
			    .To(ToEmail)
			    .Subject(Subject)
			    .UsingTemplate(template, new ViewModelWithViewBag{ Name = "LUKE", Numbers = ["1", "2", "3"], ViewBag = viewBag});

		    email.Data.Body.Should().Be($"<h2>Hello!</h2>{Environment.NewLine}<div>{Environment.NewLine}sup LUKE here is a list 123</div>");
	    }

        [Fact]
        public void Should_find_template_file_under_renderer_root()
        {
            var root = CreateTemplateRoot();
            try
            {
                File.WriteAllText(Path.Combine(root, "Welcome.cshtml"), "hi @Model.Name from the root");
                File.WriteAllText(Path.Combine(root, "Welcome.txt"), "plain @Model.Name");

                var email = new Email(FromEmail) { Renderer = new RazorRenderer(root) }
                    .To(ToEmail)
                    .UsingTemplateFromFile("Welcome.cshtml", new { Name = "LUKE" })
                    .PlaintextAlternativeUsingTemplateFromFile("Welcome.txt", new { Name = "LUKE" });

                email.Data.Body.Should().Be("hi LUKE from the root");
                email.Data.PlaintextAlternativeBody.Should().Be("plain LUKE");
            }
            finally
            {
                DeleteTemplateRoot(root);
            }
        }

        [Fact]
        public void Should_still_find_template_file_relative_to_current_directory()
        {
            var root = CreateTemplateRoot();
            var cwdFile = Path.Combine(Directory.GetCurrentDirectory(), $"cwd-{Guid.NewGuid():N}.cshtml");
            try
            {
                File.WriteAllText(cwdFile, "hi @Model.Name from the current directory");

                var email = new Email(FromEmail) { Renderer = new RazorRenderer(root) }
                    .To(ToEmail)
                    .UsingTemplateFromFile(Path.GetFileName(cwdFile), new { Name = "LUKE" });

                email.Data.Body.Should().Be("hi LUKE from the current directory");
            }
            finally
            {
                File.Delete(cwdFile);
                DeleteTemplateRoot(root);
            }
        }

        [Fact]
        public void Should_find_culture_template_file_under_renderer_root()
        {
            var root = CreateTemplateRoot();
            try
            {
                File.WriteAllText(Path.Combine(root, "Welcome.cshtml"), "hi @Model.Name");
                File.WriteAllText(Path.Combine(root, "Welcome.fr-FR.cshtml"), "salut @Model.Name");

                var email = new Email(FromEmail) { Renderer = new RazorRenderer(root) }
                    .To(ToEmail)
                    .UsingCultureTemplateFromFile("Welcome.cshtml", new { Name = "LUKE" }, new System.Globalization.CultureInfo("fr-FR"));

                email.Data.Body.Should().Be("salut LUKE");
            }
            finally
            {
                DeleteTemplateRoot(root);
            }
        }

        [Fact]
        public void Should_find_culture_only_template_file_under_renderer_root()
        {
            var root = CreateTemplateRoot();
            try
            {
                File.WriteAllText(Path.Combine(root, "Welcome.fr-FR.cshtml"), "salut @Model.Name");

                var email = new Email(FromEmail) { Renderer = new RazorRenderer(root) }
                    .To(ToEmail)
                    .UsingCultureTemplateFromFile("Welcome.cshtml", new { Name = "LUKE" }, new System.Globalization.CultureInfo("fr-FR"));

                email.Data.Body.Should().Be("salut LUKE");
            }
            finally
            {
                DeleteTemplateRoot(root);
            }
        }

        private static string CreateTemplateRoot()
        {
            var root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "EmailTemplates");
            Directory.CreateDirectory(root);
            return root;
        }

        private static void DeleteTemplateRoot(string root)
        {
            Directory.Delete(Path.GetDirectoryName(root), true);
        }
    }

	public class ViewModelWithViewBag : IViewBagModel
	{
		public ExpandoObject ViewBag { get; set;}
		public string Name {get;set;}
		public string[] Numbers {get;set;}
	}
}
