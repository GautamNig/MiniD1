using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MiniD1.WPF.CodeGeneration.Readers;
using MiniD1.WPF.CodeGeneration.Writers;

namespace MiniD1.WPF.CodeGeneration;

[Generator]
public sealed class ControlGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<Models.ControlModel?> controls =
            context.SyntaxProvider
                .CreateSyntaxProvider(
                    predicate: static (node, _) => IsSyntaxTargetForGeneration(node),
                    transform: static (ctx, _) => ControlReader.Read(ctx))
                .Where(static model => model is not null);

        context.RegisterSourceOutput(
            controls,
            static (spc, model) =>
            {
                if (model is null)
                    return;

                string source = ControlWriter.Generate(model);

                spc.AddSource(
                    $"{model.Name}.g.cs",
                    source);
            });
    }

    private static bool IsSyntaxTargetForGeneration(SyntaxNode node)
    {
        return node is ClassDeclarationSyntax c &&
               c.AttributeLists.Count > 0;
    }
}