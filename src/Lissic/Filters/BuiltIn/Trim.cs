using System.Buffers;
using Lissic.Tools;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Trims whitespace from the start and end of the input.
/// </summary>
[FilterName("trim")]
public class TrimFilter : IFilterFactory
{
    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new TrimFilter();

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        int start = Utf8Scan.SkipWhiteSpaceForward(input);
        int end = Utf8Scan.SkipWhiteSpaceBackward(input, start);

        output.Write(input[start..end]);
        return end - start;
    }
}