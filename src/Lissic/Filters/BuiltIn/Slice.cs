using System.Buffers;
using Lissic.Tools;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Slices the input starting from the specified start index and for the specified length.  Negative start indices count from the end of the input.
/// </summary>
[FilterName("slice")]
public class SliceFilter : IFilterFactory
{
    private readonly int _start;
    private readonly int _length;

    public SliceFilter(string start, string length)
    {
        int.TryParse(start, out _start);
        int.TryParse(length, out _length);
    }

    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new SliceFilter(args[0], args[1]);

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        // (uint)-(long) gives the magnitude of a negative start, including int.MinValue
        int start = _start >= 0
            ? Utf8Scan.SkipForward(input, _start)
            : input.Length - Utf8Scan.SkipBackward(input, (uint)-(long)_start);
        int length = Utf8Scan.SkipForward(input[start..], Math.Max(0, _length));

        output.Write(input.Slice(start, length));
        return length;
    }
}