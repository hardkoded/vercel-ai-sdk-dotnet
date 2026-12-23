// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Util;

// Disposing a C# iterator that never started runs none of its code, while cancelling a JavaScript stream that was never
// read reaches its source. This runs onCancel when no enumerator of the source was ever moved.
internal sealed class CancelUnreadEnumerable<T>(IAsyncEnumerable<T> source, Action onCancel)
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
        Action onCancel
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
                onCancel();
            }

            await inner.DisposeAsync().ConfigureAwait(false);
        }
    }
}
