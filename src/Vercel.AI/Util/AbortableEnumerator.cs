// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Util;

// Piping a JavaScript stream with an abort signal cancels it at once, even while the consumer is paused. A C# iterator
// suspended at yield sees no token until it is moved again, so this disposes the source as soon as the token fires.
internal sealed class AbortableEnumerator<T> : IAsyncDisposable
{
    private readonly IAsyncEnumerator<T> _source;
    private readonly CancellationToken _token;
    private readonly CancellationTokenRegistration _registration;
    private readonly object _gate = new();
    private bool _reading;
    private Task? _disposal;

    public AbortableEnumerator(IAsyncEnumerable<T> source, CancellationToken token)
    {
        _token = token;
        _source = source.GetAsyncEnumerator(token);
        _registration = token.Register(() => DisposeIdleAsync().Observe());
    }

    public T Current => _source.Current;

    // Fails once the token has fired, so a released source does not look like one that ended.
    public async ValueTask<bool> MoveNextAsync()
    {
        lock (_gate)
        {
            _token.ThrowIfCancellationRequested();
            _reading = true;
        }

        bool moved;
        try
        {
            moved = await _source.MoveNextAsync().ConfigureAwait(false);
        }
        finally
        {
            lock (_gate)
            {
                _reading = false;
            }

            // The token fired during the read, when the source could not be disposed.
            if (_token.IsCancellationRequested)
            {
                DisposeIdleAsync().Observe();
            }
        }

        _token.ThrowIfCancellationRequested();
        return moved;
    }

    public async ValueTask DisposeAsync()
    {
        _registration.Dispose();
        try
        {
            await DisposeIdleAsync().ConfigureAwait(false);
        }
        // A source that fails to close must not replace the cancellation.
        catch (Exception) when (_token.IsCancellationRequested) { }
    }

    // One disposal for every caller. A source cannot be disposed while it is being read.
    private Task DisposeIdleAsync()
    {
        lock (_gate)
        {
            return _reading ? Task.CompletedTask : _disposal ??= DisposeSourceAsync();
        }
    }

    // Keeps a synchronous throw of the source out of the caller that cancelled the token.
    private async Task DisposeSourceAsync()
    {
        await _source.DisposeAsync().ConfigureAwait(false);
    }
}
