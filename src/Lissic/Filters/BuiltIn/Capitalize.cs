using System.Buffers;
using System.Text;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Capitalizes the first letter of the input. If the first character is already uppercase, the input remains unchanged.
/// </summary>
[FilterName("capitalize")]
public class CapitalizeFilter : IFilterFactory
{
    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new CapitalizeFilter();
    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        int pos = 0;
        Span<byte> outSpan = output.GetSpan(input.Length + 3);

        while (pos < input.Length)
        {
            byte c = input[pos];
            if (c < 0x80)
            {
                if ((uint)((c | 0x20) - 'a') <= 'z' - 'a')
                {
                    input.CopyTo(outSpan);
                    if ((uint)(c - 'a') <= 'z' - 'a')
                        outSpan[pos] = (byte)(c - 32);
                    output.Advance(input.Length);
                    return input.Length;
                }
                pos++;
                continue;
            }

            if (Rune.DecodeFromUtf8(input[pos..], out Rune currentRune, out int bytesConsumed) != OperationStatus.Done)
                break;

            if (Rune.IsLetter(currentRune))
            {
                input[..pos].CopyTo(outSpan);
                int upperLength = Rune.ToUpperInvariant(currentRune).EncodeToUtf8(outSpan[pos..]);
                input[(pos + bytesConsumed)..].CopyTo(outSpan[(pos + upperLength)..]);
                int bytesWritten = input.Length - bytesConsumed + upperLength;
                output.Advance(bytesWritten);
                return bytesWritten;
            }
            pos += bytesConsumed;
        }

        output.Write(input);
        return input.Length;
    }
}