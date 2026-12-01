using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Fluid;
using Fluid.Ast;

public class LiquidParser : FluidParser
{
    public LiquidParser()
    {
        RegisterExpressionTag("layout", OnRegisterLayoutTag);
        RegisterEmptyTag("renderbody", OnRegisterRenderBodyTag);
        RegisterIdentifierBlock("section", OnRegisterSectionBlock);
        RegisterIdentifierTag("rendersection", OnRegisterSectionTag);
    }

    private static async ValueTask<Completion> OnRegisterLayoutTag(Expression expression, IFluidOutput output, TextEncoder encoder, TemplateContext context)
    {
        const string viewExtension = ".liquid";

        var relativeLayoutPath = (await expression.EvaluateAsync(context)).ToStringValue(context);

        if (!relativeLayoutPath.EndsWith(viewExtension, StringComparison.OrdinalIgnoreCase))
        {
            relativeLayoutPath += viewExtension;
        }

        context.AmbientValues["Layout"] = relativeLayoutPath;

        return Completion.Normal;
    }

    private static ValueTask<Completion> OnRegisterRenderBodyTag(IFluidOutput output, TextEncoder encoder, TemplateContext context)
    {
        static void ThrowParseException()
        {
            throw new ParseException("Could not render body, Layouts can't be evaluated directly.");
        }

        if (context.AmbientValues.TryGetValue("Body", out var body))
        {
            output.Write((string)body);
        }
        else
        {
            ThrowParseException();
        }

        return new ValueTask<Completion>(Completion.Normal);
    }

    private static ValueTask<Completion> OnRegisterSectionBlock(string sectionName, IReadOnlyList<Statement> statements, IFluidOutput output, TextEncoder encoder, TemplateContext context)
    {
        if (context.AmbientValues.TryGetValue("Sections", out var sections))
        {
            var dictionary = (Dictionary<string, List<Statement>>) sections;
              
            dictionary[sectionName] = statements.ToList();
        }

        return new ValueTask<Completion>(Completion.Normal);
    }

    private static async ValueTask<Completion> OnRegisterSectionTag(string sectionName, IFluidOutput output, TextEncoder encoder, TemplateContext context)
    {
        if (context.AmbientValues.TryGetValue("Sections", out var sections))
        {
            var dictionary = (Dictionary<string, List<Statement>>) sections;
               
            if (dictionary.TryGetValue(sectionName, out var section))
            {
                foreach(var statement in section)
                {
                    await statement.WriteToAsync(output, encoder, context);
                }
            }
        }

        return Completion.Normal;
    }
}