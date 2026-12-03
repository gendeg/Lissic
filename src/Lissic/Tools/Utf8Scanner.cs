using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lissic.Tools;


internal static class Utf8Scan
{
    // Returns number of bytes taken by the first "count" characters
    public static int SkipForward(ReadOnlySpan<byte> input, int count)
    {
        int chars = 0;
        int bytes = 0;
        while (chars < count && bytes < input.Length)
        {
            if (input[bytes] < 0x80)
            {
                if (bytes + 1 < input.Length && input[bytes + 1] < 0x80)
                {
                    // An ASCII run: skip it with one vectorized search (one byte per character, so at most count - chars bytes)
                    int limit = Math.Min(count - chars, input.Length - bytes);
                    int asciiRun = input.Slice(bytes, limit).IndexOfAnyExceptInRange<byte>(0, 0x7F);
                    if (asciiRun < 0)
                        asciiRun = limit;
                    chars += asciiRun;
                    bytes += asciiRun;
                }
                else
                {
                    // A lone ASCII byte, such as a space between words
                    chars++;
                    bytes++;
                }
                continue;
            }

            if (Rune.DecodeFromUtf8(input[bytes..], out _, out int consumed) != OperationStatus.Done)
                break;
            chars++;
            bytes += consumed;
        }
        return bytes;
    }

    // Returns number of bytes taken by the last "count" characters
    // "count" is unsigned so callers can pass the magnitude of int.MinValue: (uint)-(long)value
    public static int SkipBackward(ReadOnlySpan<byte> input, uint count)
    {
        uint chars = 0;
        int end = input.Length;
        while (chars < count && end > 0)
        {
            if (input[end - 1] < 0x80)
            {
                if (end > 1 && input[end - 2] < 0x80)
                {
                    // An ASCII run: skip it with one vectorized search (at most count - chars bytes)
                    int limit = (int)Math.Min(count - chars, (uint)end);
                    int asciiRun = limit - (input.Slice(end - limit, limit).LastIndexOfAnyExceptInRange<byte>(0, 0x7F) + 1);
                    chars += (uint)asciiRun;
                    end -= asciiRun;
                }
                else
                {
                    // A lone ASCII byte, such as a space between words
                    chars++;
                    end--;
                }
                continue;
            }

            if (Rune.DecodeLastFromUtf8(input[..end], out _, out int consumed) != OperationStatus.Done)
                break;
            chars++;
            end -= consumed;
        }
        return input.Length - end;
    }

    // Returns index of the first character that isn't whitespace
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int SkipWhiteSpaceForward(ReadOnlySpan<byte> input)
    {
        int start = 0;
        while (start < input.Length)
        {
            byte b = input[start];
            if (b < 0x80)
            {
                if (!IsAsciiWhiteSpace(b))
                    break;
                start++;
            }
            else if (Rune.DecodeFromUtf8(input[start..], out Rune rune, out int consumed) == OperationStatus.Done && Rune.IsWhiteSpace(rune))
                start += consumed;
            else
                break;
        }
        return start;
    }

    // Returns where input ends once trailing whitespace is removed
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int SkipWhiteSpaceBackward(ReadOnlySpan<byte> input, int start)
    {
        int end = input.Length;
        while (end > start)
        {
            byte b = input[end - 1];
            if (b < 0x80)
            {
                if (!IsAsciiWhiteSpace(b))
                    break;
                end--;
            }
            else if (Rune.DecodeLastFromUtf8(input[..end], out Rune rune, out int consumed) == OperationStatus.Done && Rune.IsWhiteSpace(rune))
                end -= consumed;
            else
                break;
        }
        return end;
    }

    private static bool IsAsciiWhiteSpace(byte b) => b == (byte)' ' || (uint)(b - '\t') <= '\r' - '\t';
}