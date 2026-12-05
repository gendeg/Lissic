using System.Buffers;
using System.Text;

namespace Lissic.Tests;


// A writer that only ever has a few bytes free, like a writer that works in fixed-size blocks: GetSpan() without a size
// returns chunkSize bytes, and a larger request returns exactly what was asked for.  Records the largest size requested,
// so tests can check that Lissic asks for the writer's free space rather than for the whole output
internal sealed class ChunkedBufferWriter(int chunkSize) : IBufferWriter<byte>
{
    private readonly ArrayBufferWriter<byte> written = new();
    private byte[] granted = [];

    public int LargestSizeHint { get; private set; }
    public int WrittenCount => written.WrittenCount;
    public string Text => Encoding.UTF8.GetString(written.WrittenSpan);

    public Span<byte> GetSpan(int sizeHint = 0) => Grant(sizeHint);
    public Memory<byte> GetMemory(int sizeHint = 0) => Grant(sizeHint);

    public void Advance(int count)
    {
        if (count > granted.Length)
            throw new InvalidOperationException($"Advanced {count} bytes past a {granted.Length}-byte span.");

        written.Write(granted.AsSpan(0, count));
        granted = [];
    }

    private byte[] Grant(int sizeHint)
    {
        LargestSizeHint = Math.Max(LargestSizeHint, sizeHint);
        granted = new byte[Math.Max(sizeHint, chunkSize)];
        return granted;
    }
}
