// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;

namespace Vercel.AI.Tests.Upstream.ProviderUtils;

/// <summary>
/// Port of the <c>createRepeatingStream</c> helper of the upstream tests: a body that sends the first chunk,
/// the repeated chunk <c>repeatCount</c> times, and then the last chunk. It generates the chunks on demand,
/// so a 65 MiB body is never in memory, and it records how much was read and whether the stream was released.
/// </summary>
internal sealed class RepeatingContent : HttpContent
{
    private readonly byte[] _first;
    private readonly byte[] _repeated;
    private readonly int _repeatCount;
    private readonly byte[]? _last;

    public RepeatingContent(string first, string repeated, int repeatCount, string? last = null)
    {
        _first = Encoding.UTF8.GetBytes(first);
        _repeated = Encoding.UTF8.GetBytes(repeated);
        _repeatCount = repeatCount;
        _last = last == null ? null : Encoding.UTF8.GetBytes(last);
        Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/event-stream");
    }

    public long SentBytes { get; private set; }

    public bool Cancelled { get; private set; }

    public static HttpResponseMessage Response(RepeatingContent content) =>
        new(HttpStatusCode.OK) { Content = content };

    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
        throw new NotSupportedException();

    protected override Task<Stream> CreateContentReadStreamAsync() =>
        Task.FromResult<Stream>(new ChunkStream(this));

    protected override bool TryComputeLength(out long length)
    {
        length = -1;
        return false;
    }

    private sealed class ChunkStream(RepeatingContent owner) : Stream
    {
        private int _index;
        private int _offset;

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            while (true)
            {
                var chunk = Current();
                if (chunk == null)
                {
                    return 0;
                }

                if (_offset >= chunk.Length)
                {
                    _index++;
                    _offset = 0;
                    continue;
                }

                var length = Math.Min(count, chunk.Length - _offset);
                Array.Copy(chunk, _offset, buffer, offset, length);
                _offset += length;
                owner.SentBytes += length;
                return length;
            }
        }

        public override Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        ) => Task.FromResult(Read(buffer, offset, count));

        public override ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default
        )
        {
            var temp = new byte[buffer.Length];
            var read = Read(temp, 0, temp.Length);
            temp.AsMemory(0, read).CopyTo(buffer);
            return new ValueTask<int>(read);
        }

        public override void Flush() { }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            if (_index <= owner._repeatCount + (owner._last == null ? 0 : 1))
            {
                owner.Cancelled = true;
            }

            base.Dispose(disposing);
        }

        private byte[]? Current()
        {
            if (_index == 0)
            {
                return owner._first;
            }

            if (_index <= owner._repeatCount)
            {
                return owner._repeated;
            }

            if (_index == owner._repeatCount + 1 && owner._last != null)
            {
                return owner._last;
            }

            return null;
        }
    }
}
