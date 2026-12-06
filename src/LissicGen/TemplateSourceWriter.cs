using Lissic.Parsing;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Text;

namespace LissicGen;


internal static class TemplateSourceWriter
{
    public static string Generate(TemplateRecord templateRecord, TemplateNode[] templateNodes, bool ignoreRequiredProperties)
    {

        (string properties, string argFields, string branchKeys, string loops, string parts, string variableStrings, string streamProperties, string propertyComments, string variableUtf8)
            = ParseNodes(templateNodes, templateRecord, ignoreRequiredProperties);

        string visibility = LissicGenUtils.GetVisibility(templateRecord.TargetClass);

        StringBuilder sb = new();

        sb.Append($$"""
#nullable enable
using Lissic;
using Lissic.Tools;
using System;
using System.Buffers;

{{(templateRecord.Namespace.Length > 0 ? $"namespace {templateRecord.Namespace};" : "")}}
{{GetParentHeader(templateRecord)}}
/// <summary>
/// {{templateRecord.ClassName}} has the following properties:<br/>{{(string.IsNullOrEmpty(propertyComments) ? "\n/// <em>No properties required for this template</em>" : propertyComments)}}
/// </summary>
{{visibility}} partial class {{templateRecord.ClassName}} : LissicTemplate
{
{{properties}}{{argFields}}
    public override string Get_BranchKey(ReadOnlySpan<char> keyName) => keyName switch
    {
{{branchKeys}}        _ => ""
    };

    public override LoopValue? Get_Loop(ReadOnlySpan<char> name)
    {
        switch (name)
        {
{{loops}}            default: return null;
        }
    }

    public override LissicTemplate? Get_Part(ReadOnlySpan<char> name) => name switch
    {
{{parts}}        _ => null
    };

    public override string? Get_VariableString(ReadOnlySpan<char> name)
    {
        switch (name)
        {
{{variableStrings}}            default: return null;
        }
    }

    public override bool Get_VariableUtf8(ReadOnlySpan<char> name, out ReadOnlySpan<byte> utf8)
    {
        switch (name)
        {
{{variableUtf8}}            default: break;
        }
        utf8 = default;
        return false;
    }

    public override int Stream_Variable(ReadOnlySpan<char> variableName, IBufferWriter<byte> writer)
    {
        switch (variableName)
        {
{{streamProperties}}            default: return -1;
        }
    }
}
{{GetParentFooter(templateRecord)}}
""");

        return sb.ToString();
    }

    internal static string GetParentHeader(TemplateRecord templateRecord)
    {
        if (templateRecord.NestedTypes.Length == 0)
        {
            return "";
        }

        StringBuilder sb = new("\n");
        foreach (INamedTypeSymbol nestedType in templateRecord.NestedTypes)
        {
            sb.Append($"{GetTypeSignature((nestedType.DeclaringSyntaxReferences[0].GetSyntax() as TypeDeclarationSyntax)!)} {{ ");
        }
        return sb.ToString();
    }

    internal static string GetParentFooter(TemplateRecord templateRecord)
    {
        return new string('}', templateRecord.NestedTypes.Length) + "\n";
    }

    internal static (string returnString, string streamVariable, string argField, string variableUtf8) GetVariableStrings(VariableNode node, TemplateRecord templateRecord)
    {
        int formatterIndex = templateRecord.FormattedProperties.FindIndex(prop => prop.VariableName == node.Name);

        if (formatterIndex < 0) // No formatter, write the value directly
        {
            return ($"            case \"{node.Name}\": return this.{node.Name}.ToString();",
                    $"            case \"{node.Name}\": if (this.{node.Name}.IsEmpty) return -1; return this.{node.Name}.WriteTo(writer);",
                    "",
                    $"            case \"{node.Name}\": if (this.{node.Name}.Kind == global::Lissic.VariableValueType.Utf8Text) {{ utf8 = this.{node.Name}.AsUtf8Text(); return true; }} break;"
            );
        }

        FormattedVariableRecord formatter = templateRecord.FormattedProperties[formatterIndex];
        string formatterName = GetFullTypeName(formatter);
        string argsRef = "[]";
        string argField = "";

        if (formatter.Args.Length > 0)
        {
            argsRef = $"_args_{node.Name.TrimStart('@')}"; // field name can't contain the '@' of a verbatim identifier
            argField = $"    private static readonly string[] {argsRef} = [{formatter.ArgsToString()}];";
        }

        string returnString = $$"""
            case "{{node.Name}}":
            {
                if (this.{{node.Name}}.IsEmpty) return string.Empty;
                using PooledByteWriter buffer = new();
                global::{{formatterName}}.Format(this.{{node.Name}}, buffer, {{argsRef}});
                return buffer.GetString();
            }
""";
        string streamVariable = $"            case \"{node.Name}\": if (this.{node.Name}.IsEmpty) return -1; return global::{formatterName}.Format(this.{node.Name}, writer, {argsRef});";

        return (returnString, streamVariable, argField, "");
    }


    internal static string GetFullTypeName(FormattedVariableRecord record)
    {
        string typeNamespace = record.FormatterType.ContainingNamespace.IsGlobalNamespace ? "" : record.FormatterType.ContainingNamespace + ".";
        return typeNamespace + record.FormatterType.Name;
    }

    private static (string name, bool required)? GetNodeProperties(TemplateNode node) => node switch
    {
        BranchNode branch => (branch.BranchName.ToString(), branch.Required),
        LoopNode loop => (loop.Name, loop.Required),
        PartNode part => (part.Name, part.Required),
        VariableNode variable => (variable.Name, variable.Required),
        _ => null,
    };

    internal static string GetTypeSignature(TypeDeclarationSyntax typeDecl)
    {
        var modifierTokens = typeDecl.Modifiers.Select(m => m.Text).ToList();
        if (!modifierTokens.Contains("partial"))
            modifierTokens.Add("partial");

        string modifiersStr = string.Join(" ", modifierTokens) + " ";

        string keyword = typeDecl.Keyword.Text;       // e.g. "class", "struct", "record", "record struct"
        string identifier = typeDecl.Identifier.Text; // Name of the object
        string typeParams = typeDecl.TypeParameterList?.ToString() ?? string.Empty;

        string recordParams = string.Empty;
        if (typeDecl is RecordDeclarationSyntax recordDecl && recordDecl.ParameterList != null)
        {
            recordParams = recordDecl.ParameterList.ToString();
        }

        string constraints = typeDecl.ConstraintClauses.Any()
            ? " " + string.Join(" ", typeDecl.ConstraintClauses.Select(c => c.ToString()))
            : string.Empty;

        // e.g.  public partial  class  MyContainer<T>    (object foo)         where T : class"
        return $"{modifiersStr}{keyword} {identifier}{typeParams}{recordParams}{constraints}";
    }

    internal static (string properties, string argFields, string branchKeys, string loops, string parts, string variableStrings, string streamProperties, string propertyComments, string variableUtf8)
        ParseNodes(TemplateNode[] templateNodes, TemplateRecord templateRecord, bool ignoreRequiredProperties)
    {
        StringBuilder sbProperties = new();
        StringBuilder sbPropertyComments = new();
        StringBuilder sbArgFields = new();
        StringBuilder sbBranchKeys = new();
        StringBuilder sbLoops = new();
        StringBuilder sbParts = new();
        StringBuilder sbVariableStrings = new();
        StringBuilder sbStreamProperties = new();
        StringBuilder sbVariableUtf8 = new();

        TemplateNode[] allNodes = [.. EnumerateAllNodes(templateNodes)];

        Dictionary<string, bool> isRequired = [];
        foreach (TemplateNode node in allNodes)
        {
            if (GetNodeProperties(node) is (string name, bool required))
                isRequired[name] = isRequired.TryGetValue(name, out bool alreadyRequired) ? alreadyRequired | required : required;
        }

        HashSet<string> declared = [];
        foreach (TemplateNode node in allNodes)
        {
            if (GetNodeProperties(node) is not (string name, _) || !declared.Add(name))
                continue;

            string requiredModifier = isRequired[name] && !ignoreRequiredProperties ? "required " : "";
            string requiredNote = isRequired[name] && !ignoreRequiredProperties ? " (required) " : "";

            switch (node)
            {
                case BranchNode:
                    sbProperties.AppendLine($"    public {requiredModifier}BranchValue {name} {{ get; set; }}");
                    sbPropertyComments.Append($"\n/// - BranchValue {name}{requiredNote}<br/>");
                    sbBranchKeys.AppendLine($"        \"{name}\" => this.{name}.Key,");
                    break;
                case LoopNode:
                    sbProperties.AppendLine($"    public {requiredModifier}LoopValue {name} {{ get; set; }}");
                    sbPropertyComments.Append($"\n/// - LoopValue {name}{requiredNote}<br/>");
                    sbLoops.AppendLine($"            case \"{name}\": return this.{name};");
                    break;
                case PartNode:
                    sbProperties.AppendLine($"    public {requiredModifier}PartValue {name} {{ get; set; }}");
                    sbPropertyComments.Append($"\n/// - PartValue {name}{requiredNote}<br/>");
                    sbParts.AppendLine($"        \"{name}\" => this.{name}.Template,");
                    break;
                case VariableNode variableNode:
                    sbProperties.AppendLine($"    public {requiredModifier}VariableValue {name} {{ get; set; }}");
                    sbPropertyComments.Append($"\n/// - VariableValue {name}{requiredNote}<br/>");
                    (string returnString, string streamVariable, string argField, string variableUtf8) = GetVariableStrings(variableNode, templateRecord);
                    if (argField.Length > 0)
                        sbArgFields.AppendLine(argField);
                    sbVariableStrings.AppendLine(returnString);
                    sbStreamProperties.AppendLine(streamVariable);
                    if (variableUtf8.Length > 0)
                        sbVariableUtf8.AppendLine(variableUtf8);
                    break;
            }
        }

        return (sbProperties.ToString(), sbArgFields.ToString(), sbBranchKeys.ToString(), sbLoops.ToString(), sbParts.ToString(), sbVariableStrings.ToString(), sbStreamProperties.ToString(), sbPropertyComments.ToString(), sbVariableUtf8.ToString());
    }

    // Enumerates all template nodes, including nested nodes within branch entries
    internal static IEnumerable<TemplateNode> EnumerateAllNodes(IEnumerable<TemplateNode> nodes)
    {
        foreach (TemplateNode node in nodes)
        {
            yield return node;

            if (node is BranchNode branch)
            {
                foreach (TemplateNode[] entry in branch.BranchEntries.Values)
                {
                    foreach (TemplateNode nested in EnumerateAllNodes(entry))
                        yield return nested;
                }
            }
        }
    }
}
