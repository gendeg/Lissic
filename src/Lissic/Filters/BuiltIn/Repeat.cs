using System.Buffers;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// Repeats the input the specified number of times.
/// </summary>
[FilterName("repeat")]
public class RepeatFilter : IFilterFactory
{
    private readonly int _count;

    public RepeatFilter(string count)
    {
        if (int.TryParse(count, out _count))
        {
            if (_count < 0) _count = 0;
        }
        else
            _count = 0;
    }

    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new RepeatFilter(args[0]);

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        long total = (long)input.Length * _count;
        if (total == 0)
            return 0;

        ulong threshold = LissicConfig.OutputSizeThreshold;
        if (threshold > 0 && (ulong)total > threshold)  // 0 means no limit
            throw new TemplateRenderException($"Repeat filter will exceed the threshold of {threshold} bytes.");
        if (total > int.MaxValue)
            throw new TemplateRenderException($"Repeat filter output of {total} bytes is too large for a buffer.");

        Span<byte> outSpan = output.GetSpan((int)total);
        input.CopyTo(outSpan);
        int filled = input.Length;
        while (filled < total)
        {
            int chunk = (int)Math.Min(filled, total - filled);
            outSpan[..chunk].CopyTo(outSpan[filled..]);
            filled += chunk;
        }

        output.Advance((int)total);
        return (int)total;
    }
}