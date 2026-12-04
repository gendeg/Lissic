using System.Buffers;
using System.Buffers.Text;
using System.Globalization;
using System.Text;

namespace Lissic.Tests.TemplateValues;


// VariableValue.WriteTo writes whole floating-point numbers through the integer formatter and most decimals by hand,
// because both are much faster than the general formatters.  These tests hold WriteTo to exactly what the general
// formatters write with the invariant culture, so a fast path can never change the output.  Every write goes through
// ExactSizeBufferWriter, which also catches a GetSpan size hint that is too small for the longest output.
public class NumberFormattingTests
{
    /* float: whole numbers below 1e7 take the integer path */

    [Theory]
    [InlineData(0f, "0")]
    [InlineData(1f, "1")]
    [InlineData(-1f, "-1")]
    [InlineData(9999999f, "9999999")]                    // the largest whole numbers on the integer path
    [InlineData(-9999999f, "-9999999")]
    [InlineData(10000000f, "10000000")]                  // the general formatter from here on
    [InlineData(-10000000f, "-10000000")]
    [InlineData(33554448f, "33554450")]                  // the first whole float that doesn't print as its integer
    [InlineData(1e9f, "1E+09")]                          // the first exponent form
    [InlineData(2147483648f, "2.1474836E+09")]           // 2^31: a cast to int without a range check saturates on .NET 9+
    [InlineData(-2147483648f, "-2.1474836E+09")]         // int.MinValue exactly
    [InlineData(8388607.5f, "8388607.5")]                // a fraction inside the integer path's range
    [InlineData(-0.25f, "-0.25")]
    [InlineData(0.1f, "0.1")]
    [InlineData(float.Epsilon, "1E-45")]
    [InlineData(-1.17549435E-38f, "-1.1754944E-38")]
    [InlineData(float.MaxValue, "3.4028235E+38")]
    [InlineData(float.MinValue, "-3.4028235E+38")]
    [InlineData(float.NaN, "NaN")]
    [InlineData(float.PositiveInfinity, "Infinity")]
    [InlineData(float.NegativeInfinity, "-Infinity")]
    public void Float_WriteTo_WritesShortestRoundTripText(float input, string expected)
    {
        Assert.Equal(expected, Write(input));
    }

    [Fact]
    public void Float_WriteTo_MatchesGeneralFormatter()
    {
        List<float> values = [];
        for (int i = 9_998_000; i <= 10_002_000; i++)
        {
            values.Add(i);
            values.Add(-i);
        }
        for (float f = 33_554_000f; f <= 33_556_000f; f = MathF.BitIncrement(f))
            values.Add(f);

        Random random = new(1234);
        for (int i = 0; i < 100_000; i++)
        {
            values.Add(random.Next(-10_000_000, 10_000_001));                       // whole numbers in the integer path's range
            values.Add(MathF.Round((random.NextSingle() * 2 - 1) * MathF.Pow(10, random.Next(0, 12))));   // and beyond it
            values.Add(BitConverter.Int32BitsToSingle(random.Next(int.MinValue, int.MaxValue)));          // anything at all
        }

        AssertAllMatch(values, f => new VariableValue(f), (f, span) =>
        {
            Utf8Formatter.TryFormat(f, span, out int written);
            return written;
        });
    }


    /* double: whole numbers below 1e15 take the integer path */

    [Theory]
    [InlineData(0d, "0")]
    [InlineData(1d, "1")]
    [InlineData(-1d, "-1")]
    [InlineData(999999999999999d, "999999999999999")]                     // the largest whole numbers on the integer path
    [InlineData(-999999999999999d, "-999999999999999")]
    [InlineData(1e15, "1000000000000000")]                                 // the general formatter from here on
    [InlineData(-1e15, "-1000000000000000")]
    [InlineData(999999999999999.9, "999999999999999.9")]                   // the largest double below 1e15
    [InlineData(9007199254740992d, "9007199254740992")]                    // 2^53
    [InlineData(18014398509481992d, "18014398509481990")]                  // the first whole double that doesn't print as its integer
    [InlineData(1e17, "1E+17")]                                            // the first exponent form
    [InlineData(9223372036854775808d, "9.223372036854776E+18")]            // 2^63: a cast to long without a range check saturates on .NET 9+
    [InlineData(-9223372036854775808d, "-9.223372036854776E+18")]          // long.MinValue exactly
    [InlineData(123456789012345.6, "123456789012345.6")]
    [InlineData(0.1, "0.1")]
    [InlineData(1e-7, "1E-07")]
    [InlineData(double.Epsilon, "5E-324")]
    [InlineData(-2.2250738585072014E-308, "-2.2250738585072014E-308")]
    [InlineData(double.MaxValue, "1.7976931348623157E+308")]
    [InlineData(double.MinValue, "-1.7976931348623157E+308")]
    [InlineData(double.NaN, "NaN")]
    [InlineData(double.PositiveInfinity, "Infinity")]
    [InlineData(double.NegativeInfinity, "-Infinity")]
    public void Double_WriteTo_WritesShortestRoundTripText(double input, string expected)
    {
        Assert.Equal(expected, Write(input));
    }

    [Fact]
    public void Double_WriteTo_MatchesGeneralFormatter()
    {
        List<double> values = [];
        foreach (double limit in new[] { 1e15, 9007199254740992d, 9223372036854775808d })
        {
            double below = limit, above = limit;
            for (int i = 0; i < 2000; i++)
            {
                values.Add(below);
                values.Add(-below);
                values.Add(above);
                values.Add(-above);
                below = Math.BitDecrement(below);
                above = Math.BitIncrement(above);
            }
        }

        Random random = new(1234);
        for (int i = 0; i < 100_000; i++)
        {
            double whole = Math.Round((random.NextDouble() * 2 - 1) * Math.Pow(10, random.Next(0, 20)));   // every length, both sides of the limit
            values.Add(whole);
            values.Add(whole + 0.5);
            values.Add(BitConverter.Int64BitsToDouble(random.NextInt64(long.MinValue, long.MaxValue)));     // anything at all
        }

        AssertAllMatch(values, d => new VariableValue(d), (d, span) =>
        {
            Utf8Formatter.TryFormat(d, span, out int written);
            return written;
        });
    }


    /* Half: whole numbers below 4096 take the integer path.  From 4112 up, Half prints its shortest round-trip digits
       instead of the integer's, because its whole numbers are too far apart for every digit to be needed */

    [Theory]
    [InlineData(0f, "0")]
    [InlineData(1f, "1")]
    [InlineData(-1f, "-1")]
    [InlineData(4094f, "4094")]                // the largest whole numbers on the integer path (from 2048 to 4096, Half holds even numbers only)
    [InlineData(-4094f, "-4094")]
    [InlineData(4096f, "4096")]                // the general formatter from here on
    [InlineData(4108f, "4108")]
    [InlineData(4112f, "4110")]                // the first whole Half that doesn't print as its integer
    [InlineData(-4112f, "-4110")]
    [InlineData(8208f, "8210")]
    [InlineData(65504f, "65500")]              // Half.MaxValue
    [InlineData(-65504f, "-65500")]
    [InlineData(1.5f, "1.5")]
    [InlineData(-1.5f, "-1.5")]
    [InlineData(1023.5f, "1023.5")]
    [InlineData(0.1f, "0.1")]                  // stored as 0.099975586, printed with Half's shortest digits
    [InlineData(5.9604645E-08f, "6E-08")]      // Half.Epsilon
    [InlineData(float.NaN, "NaN")]
    [InlineData(float.PositiveInfinity, "Infinity")]
    [InlineData(float.NegativeInfinity, "-Infinity")]
    public void Half_WriteTo_WritesShortestRoundTripText(float input, string expected)
    {
        Assert.Equal(expected, Write((Half)input));
    }

    [Fact]
    public void Half_WriteTo_MatchesHalfFormatting_ForEveryValue()
    {
        IEnumerable<Half> every = Enumerable.Range(0, 1 << 16).Select(bits => BitConverter.UInt16BitsToHalf((ushort)bits));

        AssertAllMatch(every, h => new VariableValue(h), (h, span) => Encoding.UTF8.GetBytes(h.ToString(CultureInfo.InvariantCulture), span));
    }


    /* decimal: values whose digits fit in 64 bits are formatted by hand; a decimal keeps its decimal places */

    [Theory]
    [InlineData("0")]
    [InlineData("0.00")]
    [InlineData("1")]
    [InlineData("1.00")]
    [InlineData("20.00")]
    [InlineData("19.99")]
    [InlineData("-19.99")]
    [InlineData("0.5")]
    [InlineData("-0.05")]
    [InlineData("0.0000001")]
    [InlineData("123456789.123456789")]
    [InlineData("0.0000000000000000000000000001")]                  // the smallest decimal
    [InlineData("-0.0000000000000000000000000001")]
    [InlineData("18446744073709551615")]                            // the largest digits that fit in 64 bits
    [InlineData("-18446744073709551615")]
    [InlineData("1844674407370955161.5")]
    [InlineData("0.0000000018446744073709551615")]                  // ...with all 28 decimal places
    [InlineData("-0.0000000018446744073709551615")]                 // the longest output that's formatted by hand
    [InlineData("18446744073709551616")]                            // 2^64: the general formatter from here on
    [InlineData("79228162514264337593543950335")]                   // decimal.MaxValue
    [InlineData("-79228162514264337593543950335")]
    [InlineData("-7.9228162514264337593543950335")]
    public void Decimal_WriteTo_WritesEveryDecimalPlace(string input)
    {
        decimal value = decimal.Parse(input, CultureInfo.InvariantCulture);

        Assert.Equal(input, Write(value));
    }

    [Fact]
    public void Decimal_WriteTo_MatchesGeneralFormatter()
    {
        List<decimal> values = [];
        (int lo, int mid, int hi)[] limits =
        [
            (0, 0, 0), (1, 0, 0), (9, 0, 0), (10, 0, 0), (-1, 0, 0),    // 0, 1, 9, 10, 2^32 - 1
            (-1, -1, 0), (0, 0, 1), (-1, -1, -1)                        // 2^64 - 1, 2^64, 2^96 - 1
        ];
        for (byte scale = 0; scale <= 28; scale++)
        {
            foreach ((int lo, int mid, int hi) in limits)
            {
                values.Add(new decimal(lo, mid, hi, false, scale));
                values.Add(new decimal(lo, mid, hi, true, scale));
            }
        }

        Random random = new(1234);
        int RandomInt() => (int)random.NextInt64(int.MinValue, (long)int.MaxValue + 1);
        for (int i = 0; i < 100_000; i++)
        {
            int lo = random.Next(3) switch { 0 => random.Next(0, 1000), 1 => random.Next(0, 100_000_000), _ => RandomInt() };
            int mid = random.Next(3) == 0 ? 0 : RandomInt();
            int hi = random.Next(4) == 0 ? RandomInt() : 0;
            values.Add(new decimal(lo, mid, hi, random.Next(2) == 0, (byte)random.Next(0, 29)));
        }

        AssertAllMatch(values, m => new VariableValue(m), (m, span) =>
        {
            Utf8Formatter.TryFormat(m, span, out int written);
            return written;
        });
    }


    /* Signs and culture */

    [Fact]
    public void NegativeZero_WriteTo_KeepsItsSign_ExceptForDecimal()
    {
        Assert.Equal("-0", Write(-0f));
        Assert.Equal("-0", Write(-0d));
        Assert.Equal("-0", Write(-(Half)0));

        // decimal never prints a sign on zero
        Assert.Equal("0", Write(new decimal(0, 0, 0, true, 0)));
        Assert.Equal("0.00", Write(new decimal(0, 0, 0, true, 2)));
    }

    // Numbers are written the same way on every machine.  0.3.1 wrote Half and Int128 with the current culture
    // (Half 1.5 as "1,5" in German, Int128 -5 with a U+2212 minus sign in Swedish)
    [Theory]
    [InlineData("de-DE")]
    [InlineData("sv-SE")]
    [InlineData("fa-IR")]
    public void WriteTo_IgnoresCurrentCulture(string cultureName)
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(cultureName);
        try
        {
            // Make sure the culture really differs, or this test would prove nothing
            Assert.NotEqual(".", CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);

            Assert.Equal("-1234.5", Write(-1234.5f));
            Assert.Equal("-5", Write(-5f));
            Assert.Equal("-1234.5", Write(-1234.5));
            Assert.Equal("-5", Write(-5d));
            Assert.Equal("1E+17", Write(1e17));
            Assert.Equal("1E-07", Write(1e-7));
            Assert.Equal("NaN", Write(double.NaN));
            Assert.Equal("-Infinity", Write(double.NegativeInfinity));
            Assert.Equal("-1234.50", Write(-1234.50m));
            Assert.Equal("-1.5", Write((Half)(-1.5f)));
            Assert.Equal("-5", Write((Half)(-5f)));
            Assert.Equal("-Infinity", Write(Half.NegativeInfinity));
            Assert.Equal("-5", Write((Int128)(-5)));
            Assert.Equal("-170141183460469231731687303715884105728", Write(Int128.MinValue));
            Assert.Equal("340282366920938463463374607431768211455", Write(UInt128.MaxValue));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }


    /* Helpers */

    // Writes the value and checks that WriteTo returned the number of bytes it wrote
    private static string Write(VariableValue value)
    {
        ExactSizeBufferWriter writer = new();

        int returned = value.WriteTo(writer);

        Assert.Equal(writer.WrittenCount, returned);
        return writer.Text;
    }

    // Compares WriteTo with the reference formatter for every value, and reports the first mismatches together
    private static void AssertAllMatch<T>(IEnumerable<T> values, Func<T, VariableValue> toValue, ReferenceFormatter<T> reference)
    {
        List<string> mismatches = [];
        byte[] buffer = new byte[64];
        foreach (T value in values)
        {
            string expected = Encoding.UTF8.GetString(buffer, 0, reference(value, buffer));
            string actual;
            try
            {
                actual = Write(toValue(value));
            }
            catch (Exception ex)
            {
                actual = $"{ex.GetType().Name}: {ex.Message}";
            }

            if (actual != expected && mismatches.Count < 20)
                mismatches.Add($"{value}: expected \"{expected}\", wrote \"{actual}\"");
        }

        Assert.Empty(mismatches);
    }

    private delegate int ReferenceFormatter<T>(T value, Span<byte> destination);

    // Hands out exactly the number of bytes asked for, so a size hint that is too small fails the test instead of
    // being hidden by a larger buffer
    private sealed class ExactSizeBufferWriter : IBufferWriter<byte>
    {
        private readonly ArrayBufferWriter<byte> written = new();
        private byte[] granted = [];

        public int WrittenCount => written.WrittenCount;
        public string Text => Encoding.UTF8.GetString(written.WrittenSpan);

        public Span<byte> GetSpan(int sizeHint = 0) => granted = new byte[Math.Max(sizeHint, 1)];
        public Memory<byte> GetMemory(int sizeHint = 0) => granted = new byte[Math.Max(sizeHint, 1)];

        public void Advance(int count)
        {
            if (count > granted.Length)
                throw new InvalidOperationException($"Advanced {count} bytes past a {granted.Length}-byte span.");

            written.Write(granted.AsSpan(0, count));
            granted = [];
        }
    }
}
