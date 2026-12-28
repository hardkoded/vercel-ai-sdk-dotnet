// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.ProviderUtils;

/// <summary>
/// A successful response body that reports a read failure as an <see cref="ApiException"/>.
/// Maps to the stream <c>wrapResponseBodyStream</c> returns.
/// </summary>
internal sealed class ResponseBodyStream(
    Stream inner,
    Func<Exception, ApiException> readFailure,
    CancellationToken callToken
) : Stream
{
    public override bool CanRead => inner.CanRead;

    public override bool CanSeek => inner.CanSeek;

    public override bool CanWrite => false;

    public override long Length => inner.Length;

    public override long Position
    {
        get => inner.Position;
        set => inner.Position = value;
    }

    public override void Flush() { }

    public override int Read(byte[] buffer, int offset, int count)
    {
        try
        {
            return inner.Read(buffer, offset, count);
        }
        catch (Exception error) when (IsReadFailure(error, CancellationToken.None))
        {
            throw readFailure(error);
        }
    }

    public override async Task<int> ReadAsync(
        byte[] buffer,
        int offset,
        int count,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await inner
                .ReadAsync(buffer, offset, count, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception error) when (IsReadFailure(error, cancellationToken))
        {
            throw readFailure(error);
        }
    }

#if NET
    public override async ValueTask<int> ReadAsync(
        Memory<byte> buffer,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            return await inner.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception error) when (IsReadFailure(error, cancellationToken))
        {
            throw readFailure(error);
        }
    }
#endif

    public override long Seek(long offset, SeekOrigin origin) => inner.Seek(offset, origin);

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            inner.Dispose();
        }

        base.Dispose(disposing);
    }

#if NET
    public override async ValueTask DisposeAsync()
    {
        await inner.DisposeAsync().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }
#endif

    // A cancelled read stays as it is, as upstream passes an abort error through.
    private bool IsReadFailure(Exception error, CancellationToken cancellationToken) =>
        ResponseHandlers.IsReadFailure(error)
        && !callToken.IsCancellationRequested
        && !cancellationToken.IsCancellationRequested;
}
