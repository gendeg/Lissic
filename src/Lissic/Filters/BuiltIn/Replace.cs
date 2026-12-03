using System.Buffers;
using System.Text;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Replaces all instances of the specified needle with the replacement text.
/// </summary>
[FilterName("replace")]
public class ReplaceFilter(string needle, string replacement) : IFilterFactory
{
    private readonly byte[] needle = Encoding.UTF8.GetBytes(needle);
    private readonly byte[] replacement = Encoding.UTF8.GetBytes(replacement);

    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new ReplaceFilter(args[0], args[1]);

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        if (needle.Length == 0) return 0;

        // Fast path for replacing one byte with another byte
        if (needle.Length == 1 && replacement.Length == 1)
        {
            Span<byte> span = output.GetSpan(input.Length);
            input.Replace(span, needle[0], replacement[0]);
            output.Advance(input.Length);
            return input.Length;
        }

        // Replacement longer than needle
        if (replacement.Length > needle.Length)
        {
            int total = 0;
            int match;
            while ((match = input.IndexOf(needle)) >= 0)
            {
                int length = match + replacement.Length;
                Span<byte> destination = output.GetSpan(length);
                input[..match].CopyTo(destination);
                replacement.CopyTo(destination[match..]);
                output.Advance(length);
                total += length;
                input = input[(match + needle.Length)..];
            }
            output.Write(input);
            return total + input.Length;
        }

        // Replacement not longer than needle
        Span<byte> outSpan = output.GetSpan(input.Length);
        int written = 0;
        int index = 0;

        int found = input[index..].IndexOf(needle);
        while (found >= 0)
        {
            input.Slice(index, found).CopyTo(outSpan[written..]);
            written += found;
            replacement.CopyTo(outSpan[written..]);
            written += replacement.Length;
            index += found + needle.Length;
            found = input[index..].IndexOf(needle);
        }
        input[index..].CopyTo(outSpan[written..]);
        written += input.Length - index;

        output.Advance(written);
        return written;
    }
}