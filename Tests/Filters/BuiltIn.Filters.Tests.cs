using System.Buffers;
using System.Text;
using Lissic.Filters.BuiltIn;

namespace Lissic.Tests.Filters;

public class BuiltInFiltersTests
{
	[Theory]
	[InlineData("hello", "!", "hello!")]
	[InlineData("", "tail", "tail")]
	[InlineData("世界", "!", "世界!")]
	[InlineData("hello", "", "hello")]
	public void Append_AddsTextAfterInput(string input, string text, string expected) =>
		AssertApply(input, new AppendFilter(text), expected);

	[Theory]
	[InlineData("hello", "pre-", "pre-hello")]
	[InlineData("", "head", "head")]
	[InlineData("世界", "前", "前世界")]
	[InlineData("hello", "", "hello")]
	public void Prepend_AddsTextBeforeInput(string input, string text, string expected) =>
		AssertApply(input, new PrependFilter(text), expected);

	[Theory]
	[InlineData("hello world", "Hello world")]
	[InlineData("...hello", "...Hello")]
	[InlineData("Already Upper", "Already Upper")]
	[InlineData("123", "123")]
	[InlineData("éCOLE", "ÉCOLE")]
	[InlineData(" hello", " Hello")]
	[InlineData("123abc", "123Abc")]
	[InlineData("a", "A")]
	[InlineData("z", "Z")]
	[InlineData("...école", "...École")]
	[InlineData("12中a", "12中a")]
	[InlineData("ſabc", "Sabc")]
	[InlineData("`abc", "`Abc")]
	[InlineData("{abc", "{Abc")]
	[InlineData("@abc", "@Abc")]
	[InlineData("[abc", "[Abc")]
	[InlineData("", "")]
	public void Capitalize_UppercasesFirstLetter(string input, string expected) =>
		AssertApply(input, new CapitalizeFilter(), expected);

	[Fact]
	public void Capitalize_StopsAtInvalidUtf8()
	{
		byte[] input = [0xFF, (byte)'a'];
		ArrayBufferWriter<byte> output = new();
		int bytesWritten = new CapitalizeFilter().Apply(input, output);
		Assert.Equal(input.Length, bytesWritten);
		Assert.Equal(input, output.WrittenSpan.ToArray());
	}

	[Theory]
	[InlineData("HELLO World", "hello world")]
	[InlineData("Already lower", "already lower")]
	[InlineData("123ABC", "123abc")]
	[InlineData("ÉCOLE", "école")]
	[InlineData("", "")]
	[InlineData("ABCÉ", "abcé")]
	[InlineData("ABC É DEF", "abc é def")]
	[InlineData("Ⱥabc", "ⱥabc")]
	[InlineData("ONE TWO THREE FOUR FIVE SIX SEVEN EIGHT NINE TEN ELEVEN TWELVE THIRTEEN FOURTEEN FIFTEEN", "one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen")]
	public void Lower_ConvertsTextToLowercase(string input, string expected) =>
		AssertApply(input, new LowerFilter(), expected);

	[Theory]
	[InlineData("hello WORLD", "HELLO WORLD")]
	[InlineData("Already Upper", "ALREADY UPPER")]
	[InlineData("123abc", "123ABC")]
	[InlineData("école", "ÉCOLE")]
	[InlineData("", "")]
	[InlineData("abcé", "ABCÉ")]
	[InlineData("abc é def", "ABC É DEF")]
	[InlineData("ſabc", "SABC")]
	[InlineData("one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen", "ONE TWO THREE FOUR FIVE SIX SEVEN EIGHT NINE TEN ELEVEN TWELVE THIRTEEN FOURTEEN FIFTEEN")]
	public void Upper_ConvertsTextToUppercase(string input, string expected) =>
		AssertApply(input, new UpperFilter(), expected);

	[Theory]
	[InlineData("one two two", "two", "one  ")]
	[InlineData("aaaa", "aa", "")]
	[InlineData("hello", "x", "hello")]
	[InlineData("世界世界", "世界", "")]
	[InlineData("", "x", "")]
	[InlineData("-a-b-", "-", "ab")]
	[InlineData("a--b", "-", "ab")]
	[InlineData("aaa", "aa", "a")]
	[InlineData("世界世", "界", "世世")]
	[InlineData("café", "é", "caf")]
	[InlineData("x", "x", "")]
	public void Remove_RemovesEveryOccurrence(string input, string needle, string expected) =>
		AssertApply(input, new RemoveFilter(needle), expected);

	[Fact]
	public void Remove_EmptyNeedleReturnsNoOutput_NoInfiniteLoop() =>
		AssertApply("unchanged", new RemoveFilter(""), "");

	[Theory]
	[InlineData("one two two", "two", "one  two")]
	[InlineData("aaaa", "aa", "aa")]
	[InlineData("hello", "x", "hello")]
	[InlineData("same", "same", "")]
	[InlineData("", "x", "")]
	[InlineData("-a-b-", "-", "a-b-")]
	[InlineData("世界世", "世", "界世")]
	[InlineData("abc", "", "abc")]  // empty needle: input unchanged (current behavior)
	public void RemoveFirst_RemovesOnlyTheFirstOccurrence(string input, string needle, string expected) =>
		AssertApply(input, new RemoveFirstFilter(needle), expected);

	[Theory]
	[InlineData("one two two", "two", "one two ")]
	[InlineData("aaaa", "aa", "aa")]
	[InlineData("hello", "x", "hello")]
	[InlineData("same", "same", "")]
	[InlineData("", "x", "")]
	[InlineData("-a-b-", "-", "-a-b")]
	[InlineData("世界世", "世", "世界")]
	[InlineData("abc", "", "abc")]  // empty needle: input unchanged (current behavior)
	public void RemoveLast_RemovesOnlyTheLastOccurrence(string input, string needle, string expected) =>
		AssertApply(input, new RemoveLastFilter(needle), expected);

	[Theory]
	[InlineData("one two two", "two", "X", "one X X")]
	[InlineData("aaaa", "aa", "b", "bb")]
	[InlineData("hello", "x", "!", "hello")]
	[InlineData("abc", "b", "", "ac")]
	[InlineData("", "x", "!", "")]
	[InlineData("a-b-c", "-", " ", "a b c")]        // one byte for one byte
	[InlineData("-a-", "-", "_", "_a_")]
	[InlineData("a--b", "--", "-", "a-b")]          // shorter replacement
	[InlineData("aaa", "aa", "b", "ba")]            // matches don't overlap
	[InlineData("世界世", "世", "x", "x界x")]
	[InlineData("a-b-c", "-", " - ", "a - b - c")]  // longer replacement
	[InlineData("a-b", "-", "—", "a—b")]            // one byte for three
	[InlineData("-", "-", "", "")]
	public void Replace_ReplacesEveryOccurrence(string input, string needle, string replacement, string expected) =>
		AssertApply(input, new ReplaceFilter(needle, replacement), expected);

	[Fact]
	public void Replace_EmptyNeedleReturnsNoOutput_NoInfiniteLoop() =>
		AssertApply("unchanged", new ReplaceFilter("", "replacement"), "");

	[Theory]
	[InlineData("one two two", "two", "X", "one X two")]
	[InlineData("aaaa", "aa", "b", "baa")]
	[InlineData("hello", "x", "!", "hello")]
	[InlineData("abc", "b", "", "ac")]
	[InlineData("", "x", "!", "")]
	[InlineData("-a-", "-", "__", "__a-")]
	[InlineData("世界世", "世", "x", "x界世")]
	[InlineData("abc", "abc", "", "")]
	[InlineData("abc", "", "X", "Xabc")]  // empty needle: replacement goes first (current behavior)
	public void ReplaceFirst_ReplacesOnlyTheFirstOccurrence(string input, string needle, string replacement, string expected) =>
		AssertApply(input, new ReplaceFirstFilter(needle, replacement), expected);

	[Theory]
	[InlineData("one two two", "two", "X", "one two X")]
	[InlineData("aaaa", "aa", "b", "aab")]
	[InlineData("hello", "x", "!", "hello")]
	[InlineData("abc", "b", "", "ac")]
	[InlineData("", "x", "!", "")]
	[InlineData("-a-", "-", "__", "-a__")]
	[InlineData("世界世", "世", "x", "世界x")]
	[InlineData("abc", "abc", "", "")]
	[InlineData("abc", "", "X", "abcX")]  // empty needle: replacement goes last (current behavior)
	public void ReplaceLast_ReplacesOnlyTheLastOccurrence(string input, string needle, string replacement, string expected) =>
		AssertApply(input, new ReplaceLastFilter(needle, replacement), expected);

	[Theory]
	[InlineData("abc", "1", "abc")]
	[InlineData("x", "3", "xxx")]
	[InlineData("abc", "0", "")]
	[InlineData("abc", "-2", "")]
	[InlineData("", "3", "")]
	[InlineData("ab", "3", "ababab")]
	[InlineData("世", "2", "世世")]
	public void Repeat_RepeatsInputTheRequestedNumberOfTimes(string input, string count, string expected) =>
		AssertApply(input, new RepeatFilter(count), expected);

	[Theory]
	[InlineData("abcdef", "2", "3", "cde")]
	[InlineData("abcdef", "3", "3", "def")]
	[InlineData("abcdef", "6", "2", "")]
    [InlineData("abcdef", "8", "1", "")]
	[InlineData("abcdef", "2", "0", "")]
	[InlineData("abcdef", "-2", "4", "ef")]
    [InlineData("abcdef", "-5", "4", "bcde")]
    [InlineData("abcdef", "-10", "4", "abcd")]
    [InlineData("世界🙂世界", "1", "3", "界🙂世")]
    [InlineData("世界🙂世界", "-4", "1", "界")]
	[InlineData("", "0", "0", "")]
	[InlineData("ab世界", "1", "2", "b世")]            // length runs from ASCII into non-ASCII
	[InlineData("世界ab", "1", "2", "界a")]            // start skips non-ASCII, length runs into ASCII
	[InlineData("abc世界", "0", "4", "abc世")]
	[InlineData("ab世界cd", "-3", "2", "界c")]         // negative start crosses from ASCII into  non-ASCII
	[InlineData("世界abc", "-2", "5", "bc")]           // negative start inside the trailing ASCII run
	[InlineData("abc", "2147483647", "1", "")]
	[InlineData("abc", "-2147483648", "2", "ab")]
	[InlineData("abc", "-1000000000", "1", "a")]
	[InlineData("abc", "1", "2147483647", "bc")]
	[InlineData("abc", "1", "-5", "")]
	public void Slice_ReturnsTheRequestedByteRange(string input, string start, string length, string expected) =>
		AssertApply(input, new SliceFilter(start, length), expected);

	[Theory]
	[InlineData(new byte[] { 0x61, 0xFF, 0x62 }, "0", "3", new byte[] { 0x61 })]               // length count stops at invalid UTF-8
	[InlineData(new byte[] { 0x61, 0xFF, 0x62 }, "2", "1", new byte[] { })]                    // start skip stops at invalid UTF-8
	[InlineData(new byte[] { 0x61, 0x62, 0xF0, 0x9F, 0x98 }, "-1", "5", new byte[] { })]       // negative start stops at an incomplete character
	[InlineData(new byte[] { 0x61, 0xFF, 0x62, 0x63 }, "-3", "3", new byte[] { 0x62, 0x63 })] // negative start stops at invalid UTF-8
	public void Slice_StopsAtInvalidUtf8(byte[] input, string start, string length, byte[] expected) =>
		AssertApplyBytes(input, new SliceFilter(start, length), expected);

	[Theory]
	[InlineData("  hello \t", "hello")]
	[InlineData("\n\t", "")]
	[InlineData(" hello", "hello")]
	[InlineData("hello ", "hello")]
	[InlineData("hello", "hello")]
	[InlineData("　hello ", "hello")]
	[InlineData("", "")]
	[InlineData("\u00A0\u0085 x \u2028\u3000", "x")]  // non-ASCII whitespace mixed with ASCII spaces
	[InlineData(" 世 界 ", "世 界")]
	public void Trim_RemovesWhitespaceFromBothEnds(string input, string expected) =>
		AssertApply(input, new TrimFilter(), expected);

	[Fact]
	public void TrimFilters_MatchRuneIsWhiteSpaceForEveryAsciiCharacter()
	{
		for (int value = 0; value < 0x80; value++)
		{
			byte b = (byte)value;
			bool isWhiteSpace = Rune.IsWhiteSpace(new Rune(value));
			byte[] input = [b, (byte)'x', b];
			AssertApplyBytes(input, new TrimFilter(), isWhiteSpace ? [(byte)'x'] : input);
			AssertApplyBytes(input, new TrimStartFilter(), isWhiteSpace ? [(byte)'x', b] : input);
			AssertApplyBytes(input, new TrimEndFilter(), isWhiteSpace ? [b, (byte)'x'] : input);
		}
	}

	[Fact]
	public void TrimFilters_StopAtInvalidUtf8()
	{
		byte[] input = [0x20, 0xFF, 0x20];
		AssertApplyBytes(input, new TrimFilter(), [0xFF]);
		AssertApplyBytes(input, new TrimStartFilter(), [0xFF, 0x20]);
		AssertApplyBytes(input, new TrimEndFilter(), [0x20, 0xFF]);
	}

	[Theory]
	[InlineData("hello \t", "hello")]
	[InlineData(" \n", "")]
	[InlineData(" hello", " hello")]
	[InlineData("hello", "hello")]
	[InlineData("hello ", "hello")]
	[InlineData("", "")]
	public void TrimEnd_RemovesWhitespaceFromTheEndOnly(string input, string expected) =>
		AssertApply(input, new TrimEndFilter(), expected);

	[Theory]
	[InlineData(" \thello", "hello")]
	[InlineData("\n ", "")]
	[InlineData("hello ", "hello ")]
	[InlineData("hello", "hello")]
	[InlineData(" hello", "hello")]
	[InlineData("", "")]
	public void TrimStart_RemovesWhitespaceFromTheStartOnly(string input, string expected) =>
		AssertApply(input, new TrimStartFilter(), expected);

	[Theory]
	[InlineData("abcdef", "3", "abc")]
	[InlineData("abcdef", "6", "abcdef")]
	[InlineData("abcdef", "0", "")]
	[InlineData("abcdef", "10", "abcdef")]
    [InlineData("世界🙂世界", "3", "世界🙂")]
    [InlineData("世界🙂世界", "-3", "世界")]
    [InlineData("abcdef", "-10", "")]
	[InlineData("", "3", "")]
	[InlineData("ab世界", "3", "ab世")]
	[InlineData("abc世界", "2", "ab")]
	[InlineData("世界ab", "-3", "世")]
	[InlineData("世界abc", "-2", "世界a")]
    [InlineData("abc", "2147483647", "abc")]
    [InlineData("abc", "-2147483648", "")]
	[InlineData("abc", "-1000000000", "")]
	public void Truncate_LimitsInputToTheMaximumLength(string input, string maxLength, string expected) =>
		AssertApply(input, new TruncateFilter(maxLength), expected);

	[Fact]
	public void Truncate_NegativeLength_StopsAtInvalidUtf8()
	{
		byte[] input = [0x71, 0xF0, 0x9F, 0x98];   // "q" followed by an incomplete 4-byte sequence
		ArrayBufferWriter<byte> output = new();
		int bytesWritten = new TruncateFilter("-2147483648").Apply(input, output);
		Assert.Equal(input.Length, bytesWritten);
		Assert.Equal(input, output.WrittenSpan.ToArray());
	}

	[Theory]
	[InlineData("plain text", "plain text")]
	[InlineData("&<", "&#x26;&#x3C;")]
	[InlineData("1 & 2 < 3 > 0", "1 &#x26; 2 &#x3C; 3 > 0")]
	[InlineData("<script>alert('x')</script>", "&#x3C;script>alert('x')&#x3C;/script>")]
	[InlineData("世界&🙂<終", "世界&#x26;🙂&#x3C;終")]
	[InlineData("&&<<", "&#x26;&#x26;&#x3C;&#x3C;")]   // adjacent escapes
	[InlineData("<x&", "&#x3C;x&#x26;")]               // escapes at both ends
	public void HtmlTextSafe_EscapesAmpersandAndLessThanOnly(string input, string expected) =>
		AssertApply(input, new HtmlTextSafe(), expected);

	[Theory]
	[InlineData("plain text", "plain text")]
	[InlineData("&<>", "&#x26;&#x3C;&#x3E;")]
	[InlineData("\"' /`", "&#x22;&#x27; &#x2F;&#x60;")]
	[InlineData("<a href=\"/x\">", "&#x3C;a href=&#x22;&#x2F;x&#x22;&#x3E;")]
	[InlineData("世界&🙂<終/`", "世界&#x26;🙂&#x3C;終&#x2F;&#x60;")]
	[InlineData("/a/b/c", "&#x2F;a&#x2F;b&#x2F;c")]
	[InlineData("it's", "it&#x27;s")]
	[InlineData("=+?#;", "=+?#;")]
	public void HtmlAttributeSafe_EscapesDocumentedAttributeCharacters(string input, string expected) =>
		AssertApply(input, new HtmlAttributeSafe(), expected);

	public static TheoryData<int> AsciiCharacters => [.. Enumerable.Range(0, 0x80)];

	// One row per ASCII character.  The documented escapes are spelled out here; every other character passes through unchanged.
	[Theory]
	[MemberData(nameof(AsciiCharacters))]
	public void HtmlSafeFilters_EscapeEachAsciiCharacterAsDocumented(int value)
	{
		string? attributeEscape = value switch
		{
			'&' => "&#x26;",
			'<' => "&#x3C;",
			'>' => "&#x3E;",
			'"' => "&#x22;",
			'\'' => "&#x27;",
			'/' => "&#x2F;",
			'`' => "&#x60;",
			_ => null
		};
		byte[] input = [(byte)value];
		byte[] attributeExpected = attributeEscape is null ? input : Encoding.ASCII.GetBytes(attributeEscape);
		byte[] textExpected = value is '&' or '<' ? attributeExpected : input;

		AssertApplyBytes(input, new HtmlAttributeSafe(), attributeExpected);
		AssertApplyBytes(input, new HtmlTextSafe(), textExpected);
	}

	[Fact]
	public void BuiltInFilters_DoNotAllocateDuringApply()
	{
		ITemplateFilter[] filters =
		[
			new AppendFilter("!"),
			new CapitalizeFilter(),
			new HtmlAttributeSafe(),
			new HtmlTextSafe(),
			new LowerFilter(),
			new PrependFilter("!"),
			new RemoveFilter("a"),
			new RemoveFirstFilter("a"),
			new RemoveLastFilter("a"),
			new RepeatFilter("3"),
			new ReplaceFilter("a", "b"),
			new ReplaceFirstFilter("a", "b"),
			new ReplaceLastFilter("a", "b"),
			new SliceFilter("0", "8"),
			new TrimFilter(),
			new TrimEndFilter(),
			new TrimStartFilter(),
			new TruncateFilter("8"),
			new UpperFilter()
		];
		byte[] input = Encoding.UTF8.GetBytes(" alPha beta ");
		ArrayBufferWriter<byte>[] outputs = filters.Select(_ => new ArrayBufferWriter<byte>(256)).ToArray();
		const int iterations = 100;

		for (int filterIndex = 0; filterIndex < filters.Length; filterIndex++)
		{
			for (int iteration = 0; iteration < 10; iteration++)
			{
				outputs[filterIndex].Clear();
				filters[filterIndex].Apply(input, outputs[filterIndex]);
			}
		}

		for (int filterIndex = 0; filterIndex < filters.Length; filterIndex++)
		{
			string filterName = filters[filterIndex].GetType().Name;
			long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();

			for (int iteration = 0; iteration < iterations; iteration++)
			{
				outputs[filterIndex].Clear();
				filters[filterIndex].Apply(input, outputs[filterIndex]);
			}

			long allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
			Assert.True(allocated == 0, $"{filterName} allocated {allocated} bytes during Apply.");
		}
	}

	private static void AssertApply(string input, ITemplateFilter filter, string expected)
	{
		ArrayBufferWriter<byte> output = new();
		int bytesWritten = filter.Apply(Encoding.UTF8.GetBytes(input), output);
		int expectedByteCount = Encoding.UTF8.GetByteCount(expected);
		Assert.Equal(expectedByteCount, bytesWritten);
		Assert.Equal(bytesWritten, output.WrittenCount);
		Assert.Equal(expected, Encoding.UTF8.GetString(output.WrittenSpan));
	}

	// For inputs a string can't hold, such as invalid UTF-8
	private static void AssertApplyBytes(byte[] input, ITemplateFilter filter, byte[] expected)
	{
		ArrayBufferWriter<byte> output = new();
		int bytesWritten = filter.Apply(input, output);
		Assert.Equal(expected.Length, bytesWritten);
		Assert.Equal(bytesWritten, output.WrittenCount);
		Assert.Equal(expected, output.WrittenSpan.ToArray());
	}
}
