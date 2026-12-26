// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Util;

// Disposing a C# iterator that never started runs none of its code, while cancelling a JavaScript stream that was never
// read reaches its source. This runs onCancel when no enumerator of the source was ever moved.
internal sealed class CancelUnreadEnumerable<T>(IAsyncEnumerable<T> source, Func<Task> onCancel)
    : IAsyncEnumerable<T>
{
    private int _read;

    public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
    {
        return new Enumerator(this, source.GetAsyncEnumerator(cancellationToken), onCancel);
    }

    private sealed class Enumerator(
        CancelUnreadEnumerable<T> owner,
        IAsyncEnumerator<T> inner,
        Func<Task> onCancel
    ) : IAsyncEnumerator<T>
    {
        public T Current => inner.Current;

        public ValueTask<bool> MoveNextAsync()
        {
            Volatile.Write(ref owner._read, 1);
            return inner.MoveNextAsync();
        }

        public async ValueTask DisposeAsync()
        {
            // Setting the flag also makes a second disposal do nothing.
            if (Interlocked.Exchange(ref owner._read, 1) == 0)
            {
                try
                {
                    await onCancel().ConfigureAwait(false);
                }
                finally
                {
                    await inner.DisposeAsync().ConfigureAwait(false);
                }

                return;
            }

            await inner.DisposeAsync().ConfigureAwait(false);
        }
    }
}

internal static class CancelUnreadEnumerable
{
    // Cancels a source that was never read, as cancelling a JavaScript stream cancels the stream it reads. A source that
    // is locked is left to its reader. A failure is ignored, so it does not replace the error that stopped the read.
    public static async Task CancelSourceAsync<T>(IAsyncEnumerable<T> source)
    {
        try
        {
            if (source is AsyncIterableStream<T> stream)
            {
                await stream.CancelFromWrapper(null).ConfigureAwait(false);
                return;
            }

            await source.GetAsyncEnumerator().DisposeAsync().ConfigureAwait(false);
        }
        catch (Exception) { }
    }
}
