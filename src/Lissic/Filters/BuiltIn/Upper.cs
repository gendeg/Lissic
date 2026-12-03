using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Converts the input to uppercase.
/// </summary>
[FilterName("upper")]
public class UpperFilter : IFilterFactory
{
    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new UpperFilter();

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        Span<byte> outSpan = output.GetSpan(input.Length * 2);
        OperationStatus status = Ascii.ToUpper(input, outSpan, out int bytesWritten);

        if (status == OperationStatus.Done)
        {
            output.Advance(bytesWritten);
            return bytesWritten;
        }

        return ApplyMixed(input, output, outSpan, bytesWritten);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ApplyMixed(ReadOnlySpan<byte> input, IBufferWriter<byte> output, Span<byte> outSpan, int bytesWritten)
    {
        OperationStatus status;
        Span<byte> buffer = stackalloc byte[4];
        int totalRead = bytesWritten;
        int totalWritten = bytesWritten;
        outSpan = outSpan[bytesWritten..];

        while (totalRead < input.Length)
        {
            if (input[totalRead] < 0x80)
            {
                if (totalRead + 1 < input.Length && input[totalRead + 1] < 0x80)
                {
                    // an ASCII run
                    Ascii.ToUpper(input[totalRead..], outSpan, out int asciiRun);
                    outSpan = outSpan[asciiRun..];
                    totalRead += asciiRun;
                    totalWritten += asciiRun;
                    continue;
                }

                if ((uint)(input[totalRead] - 'a') <= 'z' - 'a')
                    outSpan[0] = (byte)(input[totalRead] - 32);
                else
                    outSpan[0] = input[totalRead];
                outSpan = outSpan[1..];
                totalRead++;
                totalWritten++;
                continue;
            }

            status = Rune.DecodeFromUtf8(input[totalRead..], out Rune currentRune, out int bytesConsumed);
            if (status != OperationStatus.Done)
            {
                input[totalRead..].CopyTo(outSpan);
                totalWritten += input.Length - totalRead;
                break;
            }

            if (Rune.IsLower(currentRune))
            {
                currentRune = Rune.ToUpperInvariant(currentRune);
                bytesWritten = currentRune.EncodeToUtf8(buffer);
                buffer[..bytesWritten].CopyTo(outSpan);
                outSpan = outSpan[bytesWritten..];
                totalRead += bytesConsumed;
                totalWritten += bytesWritten;
            }
            else
            {
                input[totalRead..(totalRead + bytesConsumed)].CopyTo(outSpan);
                outSpan = outSpan[bytesConsumed..];
                totalRead += bytesConsumed;
                totalWritten += bytesConsumed;
            }
        }
        output.Advance(totalWritten);
        return totalWritten;
    }
}