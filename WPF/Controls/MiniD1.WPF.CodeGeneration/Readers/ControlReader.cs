using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MiniD1.WPF.CodeGeneration.Models;

namespace MiniD1.WPF.CodeGeneration.Readers;

internal static class ControlReader
{
    public static ControlModel? Read(GeneratorSyntaxContext context)
    {
        var classDeclaration = (ClassDeclarationSyntax)context.Node;

        if (context.SemanticModel.GetDeclaredSymbol(classDeclaration) is not INamedTypeSymbol classSymbol)
            return null;

        var model = new ControlModel
        {
            Namespace = classSymbol.ContainingNamespace.IsGlobalNamespace
                ? string.Empty
                : classSymbol.ContainingNamespace.ToDisplayString(),

            Name = classSymbol.Name,

            FullName = classSymbol.ToDisplayString(),

            Symbol = classSymbol
        };

        foreach (AttributeData attribute in classSymbol.GetAttributes())
        {
            if (attribute.AttributeClass?.ToDisplayString() !=
                "System.Windows.TemplatePartAttribute")
            {
                continue;
            }

            string? partName = null;
            ITypeSymbol? partType = null;

            //
            // Read constructor arguments
            //
            // TemplatePartAttribute(string name, Type type)
            //
            if (attribute.ConstructorArguments.Length == 2)
            {
                partName = attribute.ConstructorArguments[0].Value as string;
                partType = attribute.ConstructorArguments[1].Value as ITypeSymbol;
            }

            //
            // Read named arguments
            //
            // [TemplatePart(Name="...", Type=typeof(...))]
            //
            foreach (var named in attribute.NamedArguments)
            {
                if (named.Key == "Name")
                {
                    partName = named.Value.Value as string;
                }
                else if (named.Key == "Type")
                {
                    partType = named.Value.Value as ITypeSymbol;
                }
            }

            if (string.IsNullOrWhiteSpace(partName))
                continue;

            if (partType is null)
                continue;

            model.TemplateParts.Add(new TemplatePartModel
            {
                Name = partName,

                TypeName = partType.Name,

                FullTypeName = partType.ToDisplayString(),

                FieldName = BuildFieldName(partName)
            });
        }

        if (model.TemplateParts.Count == 0)
            return null;

        return model;
    }

    private static string BuildFieldName(string templatePart)
    {
        //
        // PART_Border -> _border
        // PART_Header -> _header
        //

        const string prefix = "PART_";

        string name = templatePart;

        if (name.StartsWith(prefix))
        {
            name = name.Substring(prefix.Length);
        }

        if (name.Length == 0)
            return "_part";

        return "_" +
               char.ToLowerInvariant(name[0]) +
               name.Substring(1);
    }
}