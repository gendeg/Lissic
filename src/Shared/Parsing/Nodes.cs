using System.Buffers;

namespace Lissic.Parsing;



internal abstract class TemplateNode(NodeType type)
{
    public readonly NodeType Type = type;
}


internal sealed class BranchNode : TemplateNode
{
    private readonly string branchName;
    public ReadOnlySpan<char> BranchName => branchName;
    public IReadOnlyDictionary<string, TemplateNode[]> BranchEntries { get; }
    public TemplateNode[] DefaultOption { get; }
    public bool HasDefault { get; }
    internal readonly string[] Keys;
    internal readonly TemplateNode[][] Options;
    public bool Required { get; }   

    public BranchNode(string branchName, Dictionary<string, TemplateNode[]> branchEntries, bool required) : base(NodeType.Branch)
    {
        this.branchName = branchName;
        BranchEntries = branchEntries;
        Keys = new string[branchEntries.Count];
        Options = new TemplateNode[branchEntries.Count][];

        int i = 0;
        foreach (KeyValuePair<string, TemplateNode[]> entry in branchEntries)
        {
            Keys[i] = entry.Key;
            Options[i++] = entry.Value;
        }
        
        Required = required;
        HasDefault = branchEntries.ContainsKey("_");
        DefaultOption = HasDefault ? branchEntries["_"] : [];
    }
}


#if !IN_SOURCE_GENERATOR
internal sealed class FilteredVariableNode(VariableNode variable, ITemplateFilter[] filters) : TemplateNode(NodeType.FilteredVariable)
{
    public ITemplateFilter[] Filters => filters;
    public string Name => variable.Name;
    public bool Required => variable.Required;
}
#endif


internal sealed class HtmlNode(byte[] html) : TemplateNode(NodeType.Html)
{
    public byte[] Html => html;

    public void WriteTo(IBufferWriter<byte> writer)
    {
        writer.Write(html);
    }
}


internal sealed class PartNode(string name, bool required) : TemplateNode(NodeType.Part)
{
    public string Name => name;
    public bool Required => required;
}


internal sealed class VariableNode(string name, bool required, FilterCall[]? filters = null) : TemplateNode(NodeType.Variable)
{
    public FilterCall[] Filters => filters ?? [];
    public string Name => name;
    public bool Required => required;
}


internal sealed class LoopNode(string name, bool required) : TemplateNode(NodeType.Loop)
{
    public string Name => name;
    public bool Required => required;
}


internal readonly struct FilterCall(string name, string[] args)
{
    public string Name => name;
    public string[] Args => args;
}


internal enum NodeType : byte
{
    Html,
    Variable,
    FilteredVariable,
    Part,
    Loop,
    Branch
}
