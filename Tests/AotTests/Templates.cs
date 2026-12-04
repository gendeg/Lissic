using System.Buffers;
using System.Buffers.Text;

namespace Lissic.AotTests;

// Every supported VariableValue kind that has an implicit conversion used below
[TemplateText("{{ text }}|{{ number }}|{{ big }}|{{ ratio }}|{{ price }}|{{ flag }}|{{ letter }}|{{ utf8 }}")]
public partial class ValueKinds {}

// Numbers that WriteTo formats through its fast paths, and values just past them
[TemplateText("{{ wholeFloat }}|{{ fractionFloat }}|{{ wholeDouble }}|{{ bigDouble }}|{{ negativeZero }}|{{ money }}|{{ tiny }}|{{ wholeHalf }}|{{ roundedHalf }}|{{ huge }}")]
public partial class NumberKinds {}

[TemplateText("Hello, {{ name }}!{{ title? }}")]
public partial class OptionalVariable {}

[TemplatePath("greeting.html")]
public partial class PathGreeting {}

[TemplateText("<p>{{ part.body }}</p>")]
public partial class PartHost {}

[TemplateText("Items:{{ loop.items }}")]
public partial class LoopHost {}

[TemplateText(" [{{ value }}]")]
public partial class LoopItem {}

[TemplateText("""{{ branch.tier [gold => "Gold member", silver => part.perk, _ => (name | upper)] }}""")]
public partial class BranchHost {}

[TemplateText("""{{ text | trim | upper | truncate(5) | append("!") }}|{{ html | htmlTextSafe }}|{{ text | replace("a", "o") }}""")]
public partial class BuiltInFilters {}

[TemplateText("{{ word | reverse }}")]
public partial class CustomFilterHost {}

[FormattedVariable<DateFormatter>("date", ["yyyy-MM-dd"])]
[FormattedVariable<HexFormatter>("code", ["X4"])]
[TemplateText("{{ date }} #{{ code }}")]
public partial class Formatters {}

[TemplateText("[{{ missing }}]")]
public partial class MissingVariable {}

[TemplateText("{{ part.self }}")]
public partial class SelfCycle {}


// Custom filter: exercises the generated filter registration and the static abstract Create factory
[FilterName("reverse")]
public sealed class ReverseFilter : IFilterFactory
{
    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new ReverseFilter();

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output)
    {
        Span<byte> span = output.GetSpan(input.Length);
        input.CopyTo(span);
        span[..input.Length].Reverse();
        output.Advance(input.Length);
        return input.Length;
    }
}


// Custom formatter: exercises the static abstract Format call made from generated code
public sealed class HexFormatter : IVariableFormatter
{
    public static int Format(in VariableValue value, IBufferWriter<byte> output, ReadOnlySpan<string> args)
    {
        if (value.Kind != VariableValueType.Int)
            return 0;

        Span<byte> span = output.GetSpan(16);
        if (!Utf8Formatter.TryFormat(value.AsInt(), span, out int written, new StandardFormat('X', byte.Parse(args[0][1..]))))
            return 0;

        output.Advance(written);
        return written;
    }
}
