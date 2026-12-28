// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Util;

/// <summary>A stream that reads inner streams one at a time.</summary>
public sealed class StitchableStream<T>
{
    private readonly object _gate = new object();
    private readonly List<Inner> _inners = new List<Inner>();
    private readonly ReadableStream<T> _stream;
    private TaskCompletionSource<bool> _wait = NewWait();

    // The chunk that was read ahead, or the end of the outer stream.
    private Task<StreamRead<T>> _ahead;
    private bool _closed;
    private bool _cancelled;
    private bool _terminated;

    /// <summary>Creates an empty stitchable stream.</summary>
    public StitchableStream()
    {
        // Upstream's stream has a high-water mark of 1. The port holds the chunk that it reads ahead instead of queueing
        // it, so a terminate drops it. Upstream queues it a microtask later, and .NET has no such order.
        ReadableStreamController<T> controller = null!;
        _stream = ReadableStream<T>.PulledOnRead(
            start: c => controller = c,
            pull: PullAsync,
            // upstream cancels the inner streams without the reason of the outer cancel
            cancel: _ => CancelAsync()
        );
        _ahead = ReadAheadAsync(controller);
    }

    /// <summary>
    /// Outer stream. It reads one chunk ahead of its reader. <see cref="Terminate"/> drops that chunk.
    /// </summary>
    public ReadableStream<T> Stream
    {
        get { return _stream; }
    }

    /// <summary>Queues <paramref name="inner"/> to be read after the streams already added.</summary>
    public void AddStream(
        ReadableStream<T>? inner,
        Action<object>? onError = null,
        Action? onCancel = null
    )
    {
        if (inner == null)
        {
            throw new ArgumentNullException(nameof(inner));
        }

        lock (_gate)
        {
            if (_cancelled)
            {
                if (onCancel != null)
                {
                    onCancel();
                }
            }
            else if (_closed)
            {
                throw new InvalidOperationException(
                    "Cannot add inner stream: outer stream is closed"
                );
            }
            else
            {
                _inners.Add(new Inner(inner.GetReader(), onError, onCancel));
                _wait.TrySetResult(true);
                return;
            }
        }

        inner.CancelAsync().Observe();
    }

    /// <summary>Lets current inner streams finish, then closes the outer stream.</summary>
    public void Close()
    {
        lock (_gate)
        {
            if (_cancelled)
            {
                return;
            }

            _closed = true;
            _wait.TrySetResult(true);
            if (_inners.Count == 0)
            {
                _stream.Close();
            }
        }
    }

    /// <summary>Cancels every inner stream and closes the outer stream.</summary>
    public void Terminate()
    {
        List<Inner> inners;
        lock (_gate)
        {
            if (_cancelled)
            {
                return;
            }

            _closed = true;
            _terminated = true;
            _wait.TrySetResult(true);
            inners = new List<Inner>(_inners);
            _inners.Clear();
        }

        for (var i = 0; i < inners.Count; i++)
        {
            var onCancel = inners[i].OnCancel;
            if (onCancel != null)
            {
                onCancel();
            }

            inners[i].Reader.CancelAsync().Observe();
        }

        _stream.Close();
    }

    private async Task PullAsync(ReadableStreamController<T> controller)
    {
        var read = await _ahead.ConfigureAwait(false);
        if (!read.HasValue)
        {
            return;
        }

        // A read from an onCancel callback comes before Terminate closes the stream. The held chunk is dropped already.
        bool terminated;
        lock (_gate)
        {
            terminated = _terminated;
        }

        if (terminated)
        {
            controller.Close();
            return;
        }

        controller.Enqueue(read.Value);
        _ahead = ReadAheadAsync(controller);
    }

    // Upstream's processPull. It closes or fails the outer stream without a read, and returns a chunk to be held.
    private async Task<StreamRead<T>> ReadAheadAsync(ReadableStreamController<T> controller)
    {
        try
        {
            return await ProcessPullAsync(controller).ConfigureAwait(false);
        }
        catch (Exception error)
        {
            controller.Error(error);
            return StreamRead<T>.Complete();
        }
    }

    private async Task<StreamRead<T>> ProcessPullAsync(ReadableStreamController<T> controller)
    {
        while (true)
        {
            if (IsCancelled())
            {
                return StreamRead<T>.Complete();
            }

            Inner? current = null;
            Task? wait = null;
            var closeNow = false;
            lock (_gate)
            {
                if (_cancelled)
                {
                    return StreamRead<T>.Complete();
                }

                if (_closed && _inners.Count == 0)
                {
                    closeNow = true;
                }
                else if (_inners.Count == 0)
                {
                    _wait = NewWait();
                    wait = _wait.Task;
                }
                else
                {
                    current = _inners[0];
                }
            }

            if (closeNow)
            {
                controller.Close();
                return StreamRead<T>.Complete();
            }

            if (wait != null)
            {
                await wait.ConfigureAwait(false);
                continue;
            }

            if (current == null)
            {
                continue;
            }

            StreamRead<T> read;
            try
            {
                read = await current.Reader.ReadAsync().ConfigureAwait(false);
            }
            catch (Exception error)
            {
                Fail(controller, current, error);
                return StreamRead<T>.Complete();
            }

            if (IsCancelled())
            {
                return StreamRead<T>.Complete();
            }

            if (read.Rejected)
            {
                var error = read.Reason as Exception ?? new UndefinedStreamError();
                Fail(controller, current, error);
                return StreamRead<T>.Complete();
            }

            if (read.Done)
            {
                var close = false;
                lock (_gate)
                {
                    if (_inners.Count > 0 && _inners[0] == current)
                    {
                        _inners.RemoveAt(0);
                    }

                    close = _inners.Count == 0 && _closed;
                }

                if (close)
                {
                    controller.Close();
                    return StreamRead<T>.Complete();
                }

                continue;
            }

            return read;
        }
    }

    private async Task CancelAsync()
    {
        List<Inner> inners;
        lock (_gate)
        {
            _cancelled = true;
            _closed = true;
            _wait.TrySetResult(true);
            inners = new List<Inner>(_inners);
            _inners.Clear();
        }

        for (var i = 0; i < inners.Count; i++)
        {
            var onCancel = inners[i].OnCancel;
            if (onCancel != null)
            {
                onCancel();
            }

            await inners[i].Reader.CancelAsync().ConfigureAwait(false);
        }
    }

    private void Fail(ReadableStreamController<T> controller, Inner current, Exception error)
    {
        if (IsCancelled())
        {
            return;
        }

        var onError = current.OnError;
        if (onError != null)
        {
            onError(error);
        }

        controller.Error(error);
        lock (_gate)
        {
            if (_inners.Count > 0 && _inners[0] == current)
            {
                _inners.RemoveAt(0);
            }
        }

        Terminate();
    }

    private bool IsCancelled()
    {
        lock (_gate)
        {
            return _cancelled;
        }
    }

    private static TaskCompletionSource<bool> NewWait()
    {
        return new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private sealed class Inner
    {
        public Inner(ReadableStreamReader<T> reader, Action<object>? onError, Action? onCancel)
        {
            Reader = reader;
            OnError = onError;
            OnCancel = onCancel;
        }

        public ReadableStreamReader<T> Reader { get; }

        public Action<object>? OnError { get; }

        public Action? OnCancel { get; }
    }
}

/// <summary>Emits scripted chunks, optionally delaying each pull.</summary>
public static class SimulateReadableStream
{
    /// <summary>
    /// Creates a stream of <paramref name="chunks"/>.
    /// A null delay skips the wait. <c>0</c> still invokes the delay with zero.
    /// </summary>
    public static ReadableStream<T> Create<T>(
        IReadOnlyList<T> chunks,
        int? initialDelayInMs = 0,
        int? chunkDelayInMs = 0,
        Func<int?, Task>? delay = null
    )
    {
        var index = 0;
        var wait = delay ?? DefaultDelay;
        return new ReadableStream<T>(
            pull: async delegate(ReadableStreamController<T> controller)
            {
                if (index < chunks.Count)
                {
                    await wait(index == 0 ? initialDelayInMs : chunkDelayInMs)
                        .ConfigureAwait(false);
                    var value = chunks[index];
                    index++;
                    controller.Enqueue(value);
                }
                else
                {
                    controller.Close();
                }
            }
        );
    }

    private static Task DefaultDelay(int? milliseconds)
    {
        if (milliseconds == null || milliseconds.Value <= 0)
        {
            return Task.CompletedTask;
        }

        return Task.Delay(milliseconds.Value);
    }
}
