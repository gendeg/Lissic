using System.Buffers;
using System.Text;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Appends the specified text to the input.
/// </summary>
[FilterName("append")]
public class AppendFilter(string text) : IFilterFactory
{
    private readonly byte[] text = Encoding.UTF8.GetBytes(text);

    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new AppendFilter(args[0]);

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        int length = input.Length + text.Length;
        Span<byte> outSpan = output.GetSpan(length);

        input.CopyTo(outSpan);
        text.CopyTo(outSpan[input.Length..]);
        output.Advance(length);
        return length;
    }
}