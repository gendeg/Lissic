using Lissic.Parsing;
using Lissic.Tools;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lissic;


public interface ILissicProcessor
{
    public void RenderToBuffer(LissicTemplate template, IBufferWriter<byte> writer);
    public string RenderToString(LissicTemplate template, int sizeHint = 128);
}

public class LissicProcessor(TemplateCache partCache): ILissicProcessor, IDisposable
{
    private PooledByteWriter? scratchA;
    private PooledByteWriter? scratchB;

    public void RenderToBuffer(LissicTemplate template, IBufferWriter<byte> writer)
    {
        RenderState state = new() { BytesWritten = 0, RecursionDepth = 0 };
        if (LissicConfig.EnableCycleDetection)
            state.ProcessedTemplates = new HashSet<LissicTemplate>(ReferenceEqualityComparer.Instance);

        RenderToBuffer(template, writer, ref state);
    }

    private void RenderToBuffer(LissicTemplate template, IBufferWriter<byte> writer, ref RenderState state)
    {
        if (LissicConfig.EnableCycleDetection && !state.ProcessedTemplates.Add(template))
            ThrowCycleDetected(writer, template);

        if (state.RecursionDepth++ >= LissicConfig.RecursionDepthLimit)
            ThrowRecursionLimit(writer);

        try
        {
            TemplateNode[] nodes = partCache.Get(template.Template_Index);
            foreach (TemplateNode node in nodes)
            {
                ProcessNode(node, template, writer, ref state);
                if (LissicConfig.OutputSizeThreshold > 0 && state.BytesWritten > LissicConfig.OutputSizeThreshold)
                    ThrowOutputSize(writer);
            }
        }
        finally
        {
            if (LissicConfig.EnableCycleDetection)
                state.ProcessedTemplates.Remove(template);
            state.RecursionDepth--;
        }
    }

    public string RenderToString(LissicTemplate template, int sizeHint = 128)
    {
        using PooledByteWriter buffer = new(sizeHint);
        RenderToBuffer(template, buffer);
        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }

    private void ProcessBranch(BranchNode branchNode, LissicTemplate template, IBufferWriter<byte> writer, ref RenderState state)
    {
        string key = template.Get_BranchKey(branchNode.BranchName);
        TemplateNode[]? nodes = null;

        if (string.IsNullOrEmpty(key))
        {
            if (!branchNode.HasDefault)
            {
                if (LissicConfig.UnknownTagDebugMode != UnknownTagDebugMode.Skip)
                    ReportEmptyBranchKey(writer, branchNode.BranchName);
                return;
            }
            nodes = branchNode.DefaultOption;
        }
        else
        {
            if (branchNode.Keys.Length <= 8)
            {
                for (int i = 0; i < branchNode.Keys.Length; i++)
                {
                    if (string.Equals(branchNode.Keys[i], key))
                    {
                        nodes = branchNode.Options[i];
                        break;
                    }
                }
            }
            else
                branchNode.BranchEntries.TryGetValue(key, out nodes);

            if (nodes is null && branchNode.HasDefault)
            {
                nodes = branchNode.DefaultOption;
            }
        }

        if (nodes is not null)
        {
            foreach (TemplateNode node in nodes)
            {
                ProcessNode(node, template, writer, ref state);
                if (LissicConfig.OutputSizeThreshold > 0 && state.BytesWritten > LissicConfig.OutputSizeThreshold)
                    ThrowOutputSize(writer);
            }
        }
        else
        {
            if (LissicConfig.UnknownBranchKeyDebugMode != UnknownBranchKeyDebugMode.Skip)
                ReportUnknownBranchKey(writer, key, branchNode.BranchName);
        }
    }

    private static void ProcessHtml(HtmlNode htmlNode, IBufferWriter<byte> writer, ref RenderState state)
    {
        byte[] html = htmlNode.Html;

        /* This is faster when IBufferWriter is not Lissic's PooledByteWriter.  This seems to be because BuffersExtensions.Write is shared by
           every caller in the process, and Lissic calls it with both PooledByteWriter and the caller's writer, so the runtime can't optimize
           it for either.  This call site only ever sees the caller's writer.

           Calling GetSpan() without parameters returns the amount of space left in the current buffer.  The default for larger writes
           is the Write() method because some implementations that have fixed buffer sizes may throw if a GetSpan(size) is too large.
        */
        Span<byte> outSpan = writer.GetSpan();
        if (html.Length <= outSpan.Length)
        {
            html.CopyTo(outSpan);
            writer.Advance(html.Length);
        }

        // fallback for large writes
        else
            writer.Write(html);

        state.BytesWritten += (uint)html.Length;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ProcessNode(TemplateNode node, LissicTemplate template, IBufferWriter<byte> writer, ref RenderState state)
    {
        switch (node.Type)
        {
            case NodeType.Branch:
                ProcessBranch((BranchNode)node, template, writer, ref state);
                break;
            case NodeType.Html:
                ProcessHtml((HtmlNode)node, writer, ref state);
                break;
            case NodeType.Part:
                ProcessPart((PartNode)node, template, writer, ref state);
                break;
            case NodeType.Variable:
                ProcessVariable((VariableNode)node, template, writer, ref state);
                break;
            case NodeType.FilteredVariable:
                ProcessFilteredVariable((FilteredVariableNode)node, template, writer, ref state);
                break;
            case NodeType.Loop:
                ProcessLoop((LoopNode)node, template, writer, ref state);
                break;
        }
    }

    private void ProcessPart(PartNode partNode, LissicTemplate template, IBufferWriter<byte> writer, ref RenderState state)
    {
        LissicTemplate? part = template.Get_Part(partNode.Name);
        if (part is not null)
            RenderToBuffer(part, writer, ref state);
        else if (LissicConfig.UnknownTagDebugMode != UnknownTagDebugMode.Skip)
            ReportMissingPart(writer, partNode.Name);
    }

    private static void ProcessVariable(VariableNode variableNode, LissicTemplate template, IBufferWriter<byte> writer, ref RenderState state)
    {
        int bytesWritten = template.Stream_Variable(variableNode.Name, writer);
        if (bytesWritten == -1 && variableNode.Required && LissicConfig.UnknownTagDebugMode != UnknownTagDebugMode.Skip)
            ReportMissingVariable(writer, variableNode.Name);
        else if (bytesWritten > 0)
            state.BytesWritten += (uint)bytesWritten;
    }

    private void ProcessFilteredVariable(FilteredVariableNode node, LissicTemplate template, IBufferWriter<byte> writer, ref RenderState state)
    {
        scratchA ??= new PooledByteWriter(256);
        scratchB ??= new PooledByteWriter(256);
        ITemplateFilter[] filters = node.Filters;

        ReadOnlySpan<byte> input;
        PooledByteWriter? holder = null;   // the scratch buffer holding input, or null when input is the variable's own bytes
        if (template.Get_VariableUtf8(node.Name, out ReadOnlySpan<byte> text))
            input = text;
        else
        {
            scratchA.Reset();
            if (template.Stream_Variable(node.Name, scratchA) == -1)
            {
                if (node.Required && LissicConfig.UnknownTagDebugMode != UnknownTagDebugMode.Skip)
                    ReportMissingVariable(writer, node.Name);
                return;
            }
            input = scratchA.WrittenSpan;
            holder = scratchA;
        }

        // Each filter reads the previous result and writes to the other scratch buffer; the last writes to the caller's writer
        for (int i = 0; i < filters.Length - 1; i++)
        {
            PooledByteWriter output = ReferenceEquals(holder, scratchA) ? scratchB : scratchA;
            output.Reset();
            filters[i].Apply(input, output);
            input = output.WrittenSpan;
            holder = output;
        }
        int bytesWritten = filters[^1].Apply(input, writer);
        state.BytesWritten += (uint)bytesWritten;
    }

    private void ProcessLoop(LoopNode loopNode, LissicTemplate template, IBufferWriter<byte> writer, ref RenderState state)
    {
        LoopValue? loop = template.Get_Loop(loopNode.Name);

        if (loop is null)
        {
            if (LissicConfig.UnknownTagDebugMode != UnknownTagDebugMode.Skip)
                ReportMissingLoop(writer, loopNode.Name);
        }

        if (loop is null) return;

        for (int i = 0; i < loop.Value.Count; i++)
        {
            RenderToBuffer(loop.Value.GetChild(i), writer, ref state);
        }
    }

    // The following methods are seaprate from the main logic, and use no inlining,
    // so they are less likley to affect the compiler's inlining decisions
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ReportEmptyBranchKey(IBufferWriter<byte> writer, ReadOnlySpan<char> branchName) =>
        UnknownTagDebug.Handle(writer, $"Branch key for '{branchName}' is empty.  No branch key was provided or the value is empty.");

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ReportUnknownBranchKey(IBufferWriter<byte> writer, string key, ReadOnlySpan<char> branchName) =>
        UnknownTagDebug.HandleKey(writer, $"No option found for branch key '{key}' in branch '{branchName}'");

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ReportMissingPart(IBufferWriter<byte> writer, string name) =>
        UnknownTagDebug.Handle(writer, $"Part '{name}' not found");

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ReportMissingVariable(IBufferWriter<byte> writer, string name) =>
        UnknownTagDebug.Handle(writer, $"Missing value for variable '{name}'");

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ReportMissingLoop(IBufferWriter<byte> writer, string name) =>
        UnknownTagDebug.Handle(writer, $"Loop '{name}' not found");

    private static void ThrowCycleDetected(IBufferWriter<byte> writer, LissicTemplate template) =>
        throw new TemplateRenderException($"Cycle detected: Template of type {template.GetType().Name} is already being processed.");

    private static void ThrowRecursionLimit(IBufferWriter<byte> writer) =>
        throw new TemplateRenderException($"Maximum template recursion depth of {LissicConfig.RecursionDepthLimit} exceeded");

    private static void ThrowOutputSize(IBufferWriter<byte> writer) =>
        throw new TemplateRenderException($"Output size exceeded the threshold of {LissicConfig.OutputSizeThreshold} bytes.");


    public void Dispose()
    {
        scratchA?.Dispose();
        scratchB?.Dispose();
    }


    private ref struct RenderState
    {
        public ulong BytesWritten;
        public int RecursionDepth;
        public HashSet<LissicTemplate> ProcessedTemplates;
    }
}


public class TemplateRenderException : Exception
{
    public TemplateRenderException() : base() { }
    public TemplateRenderException(string message) : base(message) { }
    public TemplateRenderException(string message, Exception inner) : base(message, inner) { }
}
