using System.Buffers;
using Lissic.Tools;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// <para>Makes input safe for HTML attributes by escaping &amp;, &lt;, >, ", ', /, and ` characters.</para>
/// <para>Safe between tags (e.g. "&lt;div>This_Text_Is_Safe&lt;/div>") and in attributes (e.g. "&lt;div attr='Safe'>")</para>
/// <para>Not safe anywhere else (e.g. in scripts, inside tags while outside attributes)</para>
/// </summary>
[FilterName("htmlAttrSafe")]
public class HtmlAttributeSafe() : IFilterFactory
{
    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new HtmlAttributeSafe();

    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output) =>
        HtmlSafeSearch.Escape(input, output, HtmlSafeSearch.Attribute);
}
