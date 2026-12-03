using System.Buffers;
using Lissic.Tools;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Trims whitespace from the end of the input.
/// </summary>
[FilterName("trimEnd")]
public class TrimEndFilter : IFilterFactory
{
    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new TrimEndFilter();

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        int end = Utf8Scan.SkipWhiteSpaceBackward(input, 0);

        output.Write(input[..end]);
        return end;
    }
}