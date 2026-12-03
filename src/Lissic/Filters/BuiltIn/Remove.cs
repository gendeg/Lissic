using System.Buffers;
using System.Text;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Removes all instances of the specified needle from the input.
/// </summary>
[FilterName("remove")]
public class RemoveFilter(string needle) : IFilterFactory
{
    private readonly byte[] needle = Encoding.UTF8.GetBytes(needle);

    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new RemoveFilter(args[0]);

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        if (needle.Length == 0) return 0;

        Span<byte> outSpan = output.GetSpan(input.Length);
        int written = 0;
        int index = 0;
        
        int found = input[index..].IndexOf(needle);
        while (found >= 0)
        {
            input.Slice(index, found).CopyTo(outSpan[written..]);
            written += found;
            index += found + needle.Length;
            found = input[index..].IndexOf(needle);
        }
        input[index..].CopyTo(outSpan[written..]);
        written += input.Length - index;

        output.Advance(written);
        return written;
    }
}