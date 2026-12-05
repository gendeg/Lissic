using System.Buffers;
using System.Runtime.CompilerServices;

namespace Lissic.Tools;

internal static class HtmlSafeSearch
{
    public static readonly SearchValues<byte> Attribute = 
        SearchValues.Create([0x26, 0x3C, 0x3E, 0x22, 0x27, 0x2F, 0x60]);
        //                     &     <     >     "     '     /     `

    private static ReadOnlySpan<byte> HexDigits => "0123456789ABCDEF"u8;

    public static readonly SearchValues<byte> Text = 
        SearchValues.Create([0x26, 0x3C]);
        //                     &     <


    // NOTE: Current implementation assumes all search values are 1 byte and return values are 6 bytes
    [MethodImpl(MethodImplOptions.AggressiveInlining)]  // lets the JIT see which SearchValues field each filter passes
    internal static int Escape(ReadOnlySpan<byte> input, IBufferWriter<byte> output, SearchValues<byte> values)
    {
        int written = 0;
        int next;
        while ((next = input.IndexOfAny(values)) >= 0)
        {
            // One write holds the text before the match and the match's reference
            int length = next + 6;
            Span<byte> destination = output.GetSpan(length);
            input[..next].CopyTo(destination);

            byte c = input[next];
            "&#x"u8.CopyTo(destination[next..]);
            destination[next + 3] = HexDigits[c >> 4];
            destination[next + 4] = HexDigits[c & 0xF];
            destination[next + 5] = (byte)';';

            output.Advance(length);
            written += length;
            input = input[(next + 1)..];
        }

        output.Write(input);
        return written + input.Length;
    }
}
