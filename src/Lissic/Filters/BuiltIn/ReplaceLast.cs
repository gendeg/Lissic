using System.Buffers;
using System.Text;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Replaces the last instance of the specified needle with the replacement text.
/// </summary>
[FilterName("replaceLast")]
public class ReplaceLastFilter(string needle, string replacement) : IFilterFactory
{
    private readonly byte[] needle = Encoding.UTF8.GetBytes(needle);
    private readonly byte[] replacement = Encoding.UTF8.GetBytes(replacement);

    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new ReplaceLastFilter(args[0], args[1]);

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        int found = input.LastIndexOf(needle);
        if (found == -1)
        {
            output.Write(input);
            return input.Length;
        }

        int length = input.Length - needle.Length + replacement.Length;
        Span<byte> outSpan = output.GetSpan(length);
        input[..found].CopyTo(outSpan);
        replacement.CopyTo(outSpan[found..]);
        input[(found + needle.Length)..].CopyTo(outSpan[(found + replacement.Length)..]);
        output.Advance(length);
        return length;
    }
}