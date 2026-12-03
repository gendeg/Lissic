using System.Buffers;
using Lissic.Tools;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Trims whitespace from the start of the input.
/// </summary>
[FilterName("trimStart")]
public class TrimStartFilter : IFilterFactory
{
    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new TrimStartFilter();

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        int start = Utf8Scan.SkipWhiteSpaceForward(input);

        output.Write(input[start..]);
        return input.Length - start;
    }
}