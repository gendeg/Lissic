using System.Buffers;

namespace Lissic;


public abstract partial class LissicTemplate
{
    public abstract int Template_Index { get; }

    /// <summary>Gets the key for a branch, by name.</summary>
    public abstract string Get_BranchKey(ReadOnlySpan<char> keyName);

    /// <summary>Gets an attached part by name.</summary>
    public abstract LissicTemplate? Get_Part(ReadOnlySpan<char> name);

    /// <summary>Gets the variable's value as a string, by name.</summary>
    public abstract string? Get_VariableString(ReadOnlySpan<char> name);

    /// <summary>Gets a text variable's UTF-8 bytes without copying them.  Returns false for non-text values or text with a formatter.</summary>
    public virtual bool Get_VariableUtf8(ReadOnlySpan<char> name, out ReadOnlySpan<byte> utf8)
    {
        utf8 = default;
        return false;
    }

    /// <summary>Gets the loop value with attached children, by name.</summary>
    public abstract LoopValue? Get_Loop(ReadOnlySpan<char> name);

    /// <summary>Writes the variable's value; returns -1 when the variable is unset or unknown.</summary>
    public abstract int Stream_Variable(ReadOnlySpan<char> name, IBufferWriter<byte> writer);
}
