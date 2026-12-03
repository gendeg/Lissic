using System.Buffers;
using Lissic.Tools;

namespace Lissic.Filters.BuiltIn;


/// <summary>
/// <para>Makes input safe for HTML text by escaping '&amp;' and '&lt;' characters.</para>
/// <para>Safe between tags (e.g. "&lt;div>This_Text_Is_Safe&lt;/div>")</para>
/// <para>Not safe inside of tags or attributes (e.g. "&lt;div attr='Not_Safe'>")</para>
/// </summary>
[FilterName("htmlTextSafe")]
public class HtmlTextSafe() : IFilterFactory
{
    public static ITemplateFilter Create(ReadOnlySpan<string> args) => new HtmlTextSafe();
    
    public int Apply(ReadOnlySpan<byte> input, IBufferWriter<byte> output) =>
        HtmlSafeSearch.Escape(input, output, HtmlSafeSearch.Text);
}
