using System.Buffers;
using System.Buffers.Text;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lissic;

public readonly partial struct VariableValue
{
    public VariableValue(bool value)
    {
        type = VariableValueType.Bool;
        rawUnmanagedValue = new UnmanagedStore { Bool = value };
    }
    public static implicit operator VariableValue(bool value) => new(value);

    public VariableValue(byte value)
    {
        type = VariableValueType.Byte;
        rawUnmanagedValue = new UnmanagedStore { Byte = value };
    }
    public static implicit operator VariableValue(byte value) => new(value);

    public VariableValue(sbyte value)
    {
        type = VariableValueType.SByte;
        rawUnmanagedValue = new UnmanagedStore { SByte = value };
    }
    public static implicit operator VariableValue(sbyte value) => new(value);

    public VariableValue(DateTimeOffset value)
    {
        type = VariableValueType.DateTimeOffset;
        rawUnmanagedValue = new UnmanagedStore { DateTimeOffset = value };
    }
    public static implicit operator VariableValue(DateTimeOffset value) => new(value);

    public VariableValue(decimal value)
    {
        type = VariableValueType.Decimal;
        rawUnmanagedValue = new UnmanagedStore { Decimal = value };
    }
    public static implicit operator VariableValue(decimal value) => new(value);

    public VariableValue(double value)
    {
        type = VariableValueType.Double;
        rawUnmanagedValue = new UnmanagedStore { Double = value };
    }
    public static implicit operator VariableValue(double value) => new(value);

    public VariableValue(float value)
    {
        type = VariableValueType.Float;
        rawUnmanagedValue = new UnmanagedStore { Float = value };
    }
    public static implicit operator VariableValue(float value) => new(value);

    public VariableValue(Half value)
    {
        type = VariableValueType.Half;
        rawUnmanagedValue = new UnmanagedStore { Half = value };
    }
    public static implicit operator VariableValue(Half value) => new(value);

    public VariableValue(int value)
    {
        type = VariableValueType.Int;
        rawUnmanagedValue = new UnmanagedStore { Int = value };
    }
    public static implicit operator VariableValue(int value) => new(value);

    public VariableValue(uint value)
    {
        type = VariableValueType.UInt;
        rawUnmanagedValue = new UnmanagedStore { UInt = value };
    }
    public static implicit operator VariableValue(uint value) => new(value);

    public VariableValue(Int128 value)
    {
        type = VariableValueType.Int128;
        rawUnmanagedValue = new UnmanagedStore { Int128 = value };
    }
    public static implicit operator VariableValue(Int128 value) => new(value);

    public VariableValue(UInt128 value)
    {
        type = VariableValueType.UInt128;
        rawUnmanagedValue = new UnmanagedStore { UInt128 = value };
    }
    public static implicit operator VariableValue(UInt128 value) => new(value);

    public VariableValue(long value)
    {
        type = VariableValueType.Long;
        rawUnmanagedValue = new UnmanagedStore { Long = value };
    }
    public static implicit operator VariableValue(long value) => new(value);

    public VariableValue(ulong value)
    {
        type = VariableValueType.ULong;
        rawUnmanagedValue = new UnmanagedStore { ULong = value };
    }
    public static implicit operator VariableValue(ulong value) => new(value);

    public VariableValue(nint value)
    {
        type = VariableValueType.NInt;
        rawUnmanagedValue = new UnmanagedStore { NInt = value };
    }
    public static implicit operator VariableValue(nint value) => new(value);

    public VariableValue(nuint value)
    {
        type = VariableValueType.NUInt;
        rawUnmanagedValue = new UnmanagedStore { NUInt = value };
    }
    public static implicit operator VariableValue(nuint value) => new(value);

    public VariableValue(short value)
    {
        type = VariableValueType.Short;
        rawUnmanagedValue = new UnmanagedStore { Short = value };
    }
    public static implicit operator VariableValue(short value) => new(value);

    public VariableValue(ushort value)
    {
        type = VariableValueType.UShort;
        rawUnmanagedValue = new UnmanagedStore { UShort = value };
    }
    public static implicit operator VariableValue(ushort value) => new(value);

    public VariableValue(char value)
    {
        type = VariableValueType.Utf8Text;
        rawTextValue = new ReadOnlyMemory<byte>(Encoding.UTF8.GetBytes([value]));
    }
    public static implicit operator VariableValue(char value) => new(value);

    public VariableValue(ReadOnlyMemory<byte> utf8Bytes)
    {
        type = VariableValueType.Utf8Text;
        rawTextValue = utf8Bytes;
    }
    public static implicit operator VariableValue(ReadOnlyMemory<byte> utf8Bytes) => new(utf8Bytes);

    public VariableValue(byte[] utf8Bytes)
    {
        type = VariableValueType.Utf8Text;
        rawTextValue = new ReadOnlyMemory<byte>(utf8Bytes);
    }
    public static implicit operator VariableValue(byte[] utf8Bytes) => new(utf8Bytes);

    public VariableValue(string value)
    {
        type = VariableValueType.Utf8Text;
        rawTextValue = new ReadOnlyMemory<byte>(Encoding.UTF8.GetBytes(value));
    }
    public static implicit operator VariableValue(string value) => new(value);

    public bool AsBool() => type == VariableValueType.Bool ? rawUnmanagedValue.Bool : throw CreateKindMismatch(VariableValueType.Bool);
    public byte AsByte() => type == VariableValueType.Byte ? rawUnmanagedValue.Byte : throw CreateKindMismatch(VariableValueType.Byte);
    public sbyte AsSByte() => type == VariableValueType.SByte ? rawUnmanagedValue.SByte : throw CreateKindMismatch(VariableValueType.SByte);
    public DateTimeOffset AsDateTimeOffset() => type == VariableValueType.DateTimeOffset ? rawUnmanagedValue.DateTimeOffset : throw CreateKindMismatch(VariableValueType.DateTimeOffset);
    public decimal AsDecimal() => type == VariableValueType.Decimal ? rawUnmanagedValue.Decimal : throw CreateKindMismatch(VariableValueType.Decimal);
    public double AsDouble() => type == VariableValueType.Double ? rawUnmanagedValue.Double : throw CreateKindMismatch(VariableValueType.Double);
    public float AsFloat() => type == VariableValueType.Float ? rawUnmanagedValue.Float : throw CreateKindMismatch(VariableValueType.Float);
    public Half AsHalf() => type == VariableValueType.Half ? rawUnmanagedValue.Half : throw CreateKindMismatch(VariableValueType.Half);
    public int AsInt() => type == VariableValueType.Int ? rawUnmanagedValue.Int : throw CreateKindMismatch(VariableValueType.Int);
    public uint AsUInt() => type == VariableValueType.UInt ? rawUnmanagedValue.UInt : throw CreateKindMismatch(VariableValueType.UInt);
    public Int128 AsInt128() => type == VariableValueType.Int128 ? rawUnmanagedValue.Int128 : throw CreateKindMismatch(VariableValueType.Int128);
    public UInt128 AsUInt128() => type == VariableValueType.UInt128 ? rawUnmanagedValue.UInt128 : throw CreateKindMismatch(VariableValueType.UInt128);
    public long AsLong() => type == VariableValueType.Long ? rawUnmanagedValue.Long : throw CreateKindMismatch(VariableValueType.Long);
    public ulong AsULong() => type == VariableValueType.ULong ? rawUnmanagedValue.ULong : throw CreateKindMismatch(VariableValueType.ULong);
    public nint AsNInt() => type == VariableValueType.NInt ? rawUnmanagedValue.NInt : throw CreateKindMismatch(VariableValueType.NInt);
    public nuint AsNUInt() => type == VariableValueType.NUInt ? rawUnmanagedValue.NUInt : throw CreateKindMismatch(VariableValueType.NUInt);
    public short AsShort() => type == VariableValueType.Short ? rawUnmanagedValue.Short : throw CreateKindMismatch(VariableValueType.Short);
    public ushort AsUShort() => type == VariableValueType.UShort ? rawUnmanagedValue.UShort : throw CreateKindMismatch(VariableValueType.UShort);
    public ReadOnlySpan<byte> AsUtf8Text() => type == VariableValueType.Utf8Text ? rawTextValue.Span : throw CreateKindMismatch(VariableValueType.Utf8Text);

    public override string ToString()
    {
        return type switch
        {
            VariableValueType.Empty => string.Empty,
            VariableValueType.Bool => rawUnmanagedValue.Bool.ToString(),
            VariableValueType.Byte => rawUnmanagedValue.Byte.ToString(),
            VariableValueType.SByte => rawUnmanagedValue.SByte.ToString(),
            VariableValueType.DateTimeOffset => rawUnmanagedValue.DateTimeOffset.ToString("O", CultureInfo.InvariantCulture),
            VariableValueType.Decimal => rawUnmanagedValue.Decimal.ToString(),
            VariableValueType.Double => rawUnmanagedValue.Double.ToString(),
            VariableValueType.Float => rawUnmanagedValue.Float.ToString(),
            VariableValueType.Half => rawUnmanagedValue.Half.ToString(),
            VariableValueType.Int => rawUnmanagedValue.Int.ToString(),
            VariableValueType.UInt => rawUnmanagedValue.UInt.ToString(),
            VariableValueType.Int128 => rawUnmanagedValue.Int128.ToString(),
            VariableValueType.UInt128 => rawUnmanagedValue.UInt128.ToString(),
            VariableValueType.Long => rawUnmanagedValue.Long.ToString(),
            VariableValueType.ULong => rawUnmanagedValue.ULong.ToString(),
            VariableValueType.NInt => rawUnmanagedValue.NInt.ToString(),
            VariableValueType.NUInt => rawUnmanagedValue.NUInt.ToString(),
            VariableValueType.Short => rawUnmanagedValue.Short.ToString(),
            VariableValueType.UShort => rawUnmanagedValue.UShort.ToString(),
            VariableValueType.Utf8Text => Encoding.UTF8.GetString(rawTextValue.Span),
            _ => throw new InvalidOperationException($"Unknown value type: {type}.  This should not happen.  Unless you have modified the template system, please report this issue to the Lissic maintainers.")
        };
    }

    public int WriteTo(IBufferWriter<byte> writer)
    {
        switch (type)
        {
            case VariableValueType.Empty: return 0;
            case VariableValueType.Bool: return WriteBool(writer);
            case VariableValueType.Byte: return WriteByte(writer);
            case VariableValueType.SByte: return WriteSByte(writer);
            case VariableValueType.DateTimeOffset: return WriteDateTimeOffset(writer);
            case VariableValueType.Decimal: return WriteDecimalValue(writer);
            case VariableValueType.Double: return WriteDouble(writer);
            case VariableValueType.Float: return WriteFloat(writer);
            case VariableValueType.Half: return WriteHalf(writer);
            case VariableValueType.Int: return WriteInt(writer);
            case VariableValueType.UInt: return WriteUInt(writer);
            case VariableValueType.Int128: return WriteInt128(writer);
            case VariableValueType.UInt128: return WriteUInt128(writer);
            case VariableValueType.Long: return WriteLong(writer);
            case VariableValueType.ULong: return WriteULong(writer);
            case VariableValueType.NInt: return WriteNInt(writer);
            case VariableValueType.NUInt: return WriteNUInt(writer);
            case VariableValueType.Short: return WriteShort(writer);
            case VariableValueType.UShort: return WriteUShort(writer);
            case VariableValueType.Utf8Text:
                Span<byte> outSpan = writer.GetSpan();
                if (rawTextValue.Span.Length <= outSpan.Length)
                {
                    rawTextValue.Span.CopyTo(outSpan);
                    writer.Advance(rawTextValue.Span.Length);
                    return rawTextValue.Length;
                }
                return WriteUtf8TextLarge(writer);
        }
        return 0;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteUtf8TextLarge(IBufferWriter<byte> writer)
    {
        writer.Write(rawTextValue.Span);
        return rawTextValue.Length;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteBool(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(5);
        if (Utf8Formatter.TryFormat(rawUnmanagedValue.Bool, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteByte(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(4);
        if (Utf8Formatter.TryFormat(rawUnmanagedValue.Byte, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteSByte(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(4);
        if (Utf8Formatter.TryFormat(rawUnmanagedValue.SByte, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteDateTimeOffset(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(40);
        StandardFormat format = StandardFormat.Parse("O");
        if (Utf8Formatter.TryFormat(rawUnmanagedValue.DateTimeOffset, span, out int bytesWritten, format))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteDecimalValue(IBufferWriter<byte> writer) => WriteDecimal(rawUnmanagedValue.Decimal, writer);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteDouble(IBufferWriter<byte> writer)
    {
        double d = rawUnmanagedValue.Double;
        // Whole number fast path; whole numbers below 1e15 print the same as the equivalent integer
        if (d > -1e15d && d < 1e15d && (long)d == d && (d != 0 || !double.IsNegative(d)))
        {
            Span<byte> span = writer.GetSpan(20);
            Utf8Formatter.TryFormat((long)d, span, out int bytesWritten);
            writer.Advance(bytesWritten);
            return bytesWritten;
        }
        return WriteDoubleFormatted(d, writer);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int WriteDoubleFormatted(double d, IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(32);
        if (Utf8Formatter.TryFormat(d, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteFloat(IBufferWriter<byte> writer)
    {
        float f = rawUnmanagedValue.Float;
        // Whole number fast path; whole numbers below 1e7 print the same as the equivalent integer
        if (f > -1e7f && f < 1e7f && (int)f == f && (f != 0 || !float.IsNegative(f)))
        {
            Span<byte> span = writer.GetSpan(11);
            Utf8Formatter.TryFormat((int)f, span, out int bytesWritten);
            writer.Advance(bytesWritten);
            return bytesWritten;
        }
        return WriteFloatFormatted(f, writer);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int WriteFloatFormatted(float f, IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(32);
        if (Utf8Formatter.TryFormat(f, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteHalf(IBufferWriter<byte> writer)
    {
        float h = (float)rawUnmanagedValue.Half;
        // Whole number fast path; whole numbers below 4096 print the same as the equivalent integer
        if (h > -4096f && h < 4096f && (int)h == h && (h != 0 || !float.IsNegative(h)))
        {
            Span<byte> span = writer.GetSpan(11);
            Utf8Formatter.TryFormat((int)h, span, out int bytesWritten);
            writer.Advance(bytesWritten);
            return bytesWritten;
        }
        return WriteHalfFormatted(writer);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteHalfFormatted(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(32);
        if (rawUnmanagedValue.Half.TryFormat(span, out int bytesWritten, default, CultureInfo.InvariantCulture))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteInt(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(11);
        if (Utf8Formatter.TryFormat(rawUnmanagedValue.Int, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteUInt(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(11);
        if (Utf8Formatter.TryFormat(rawUnmanagedValue.UInt, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteInt128(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(40);
        if (rawUnmanagedValue.Int128.TryFormat(span, out int bytesWritten, default, CultureInfo.InvariantCulture))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteUInt128(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(40);
        if (rawUnmanagedValue.UInt128.TryFormat(span, out int bytesWritten, default, CultureInfo.InvariantCulture))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteLong(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(20);
        if (Utf8Formatter.TryFormat(rawUnmanagedValue.Long, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteULong(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(20);
        if (Utf8Formatter.TryFormat(rawUnmanagedValue.ULong, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteNInt(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(20);
        if (Utf8Formatter.TryFormat(rawUnmanagedValue.NInt, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteNUInt(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(20);
        if (Utf8Formatter.TryFormat(rawUnmanagedValue.NUInt, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteShort(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(6);
        if (Utf8Formatter.TryFormat(rawUnmanagedValue.Short, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int WriteUShort(IBufferWriter<byte> writer)
    {
        Span<byte> span = writer.GetSpan(6);
        if (Utf8Formatter.TryFormat(rawUnmanagedValue.UShort, span, out int bytesWritten))
            writer.Advance(bytesWritten);
        return bytesWritten;
    }

    private KindMismatchException CreateKindMismatch(VariableValueType requested)
        => new($"Cannot read a {type} property value as {requested}.");
}


public readonly partial struct VariableValue
{
    // Manually formats decimal and writes as UTF-8 bytes when value fits in 64-bits
    // Falls back to Utf8Formatter when too large
    private static int WriteDecimal(decimal d, IBufferWriter<byte> writer)
    {
        DecBits bits = default;
        decimal.GetBits(d, bits);

        // bits[0] through bits[2] are the 96-bit integer part of decimal, so bits[2] == 0 means the integer can fit in a 64-bit ulong
        if (bits[2] == 0)
        {
            ulong digitsValue = (uint)bits[0] | ((ulong)(uint)bits[1] << 32);
            int scale = (bits[3] >> 16) & 0xFF;
            Span<byte> span = writer.GetSpan(32);
            int pos = 0;

            // add sign if negative
            if (bits[3] < 0 && digitsValue != 0)
                span[pos++] = (byte)'-';
            
            // write digits
            Utf8Formatter.TryFormat(digitsValue, span[pos..], out int digits);
            int length = pos + digits;

            // add decimal point, if needed
            if (scale > 0)
            {
                if (digits > scale)
                {
                    int point = length - scale;
                    span.Slice(point, scale).CopyTo(span[(point + 1)..]);
                    span[point] = (byte)'.';
                    length++;
                }
                else  // requires padding result with additional zeros
                {
                    int zeros = scale - digits;
                    span.Slice(pos, digits).CopyTo(span[(pos + 2 + zeros)..]);
                    span[pos] = (byte)'0';
                    span[pos + 1] = (byte)'.';
                    span.Slice(pos + 2, zeros).Fill((byte)'0');
                    length = pos + 2 + scale;
                }
            }
            writer.Advance(length);
            return length;
        }

        // fallback for large decimals
        Span<byte> fallback = writer.GetSpan(32);
        if (Utf8Formatter.TryFormat(d, fallback, out int n)) writer.Advance(n);
        return n;
    }

    [InlineArray(4)]
    struct DecBits { private int element; }
}


public class DateFormatter : IVariableFormatter
{
    const int MaxDateBufferSize = 1024;

    public static int Format(in VariableValue value, IBufferWriter<byte> output, ReadOnlySpan<string> args)
    {
        if (value.Kind != VariableValueType.DateTimeOffset)
        {
            if (LissicConfig.UnknownTagDebugMode != UnknownTagDebugMode.Skip)
                UnknownTagDebug.Handle(output, "VariableValue passed to DateFormatter is not a DateTimeOffset");
            return 0;
        }

        int size = 64;
        while (true)
        {
            Span<byte> span = output.GetSpan(size);
            if (value.AsDateTimeOffset().TryFormat(span, out int bytesWritten, args[0], CultureInfo.InvariantCulture))
            {
                output.Advance(bytesWritten);
                return bytesWritten;
            }

            size += 64;

            if (size >= MaxDateBufferSize)
                throw new InvalidOperationException(
                    $"Buffer size exceeded {MaxDateBufferSize} bytes while formatting DateTimeOffset.");
        }
    }
}

public class KindMismatchException : Exception
{
    public KindMismatchException() : base() { }
    public KindMismatchException(string message) : base(message) { }
    public KindMismatchException(string message, Exception inner) : base(message, inner) { }
}
