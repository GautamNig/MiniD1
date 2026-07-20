using Microsoft.CodeAnalysis;

namespace MiniD1.WPF.CodeGeneration.Models;

public sealed class ControlModel
{
    public string Namespace { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public INamedTypeSymbol Symbol { get; set; } = null!;

    public IList<TemplatePartModel> TemplateParts { get; } = new List<TemplatePartModel>();
}