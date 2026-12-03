using System.Buffers;
using System.Text;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Removes the first instance of the specified needle from the input.
/// </summary>
[FilterName("removeFirst")]
public class RemoveFirstFilter(string needle) : IFilterFactory
{
    private readonly byte[] needle = Encoding.UTF8.GetBytes(needle);

    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new RemoveFirstFilter(args[0]);

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        int found = input.IndexOf(needle);
        if (found == -1)
        {
            output.Write(input);
            return input.Length;
        }

        int length = input.Length - needle.Length;
        Span<byte> outSpan = output.GetSpan(length);
        input[..found].CopyTo(outSpan);
        input[(found + needle.Length)..].CopyTo(outSpan[found..]);
        output.Advance(length);
        return length;
    }
}