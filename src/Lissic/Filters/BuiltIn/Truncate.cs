using Lissic.Tools;
using System.Buffers;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Truncates the input to the specified maximum length.  Negative lengths remove characters from the end.
/// </summary>
[FilterName("truncate")]
public class TruncateFilter : IFilterFactory
{
    private readonly int _maxLength;

    public TruncateFilter(string maxLength)
    {
        int.TryParse(maxLength, out _maxLength);
    }

    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new TruncateFilter(args[0]);

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        int length = _maxLength >= 0
            ? Utf8Scan.SkipForward(input, _maxLength)
            : input.Length - Utf8Scan.SkipBackward(input, (uint)-(long)_maxLength);

        output.Write(input[..length]);
        return length;
    }
}