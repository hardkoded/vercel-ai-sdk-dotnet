// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Util;

/// <summary>One read from a <see cref="ReadableStream{T}"/>.</summary>
public struct StreamRead<T>
{
    /// <summary>The stream is exhausted.</summary>
    public bool Done { get; set; }

    /// <summary>Whether <see cref="Value"/> was produced.</summary>
    public bool HasValue { get; set; }

    /// <summary>Chunk, when <see cref="HasValue"/> is true.</summary>
    public T Value { get; set; }

    /// <summary>The stream failed.</summary>
    public bool Rejected { get; set; }

    /// <summary>Failure reason. <c>null</c> is the JavaScript <c>undefined</c> error.</summary>
    public object? Reason { get; set; }

    /// <summary>A successful chunk.</summary>
    public static StreamRead<T> Chunk(T value)
    {
        return new StreamRead<T> { HasValue = true, Value = value };
    }

    /// <summary>A completed read.</summary>
    public static StreamRead<T> Complete()
    {
        return new StreamRead<T> { Done = true };
    }

    /// <summary>A failed read.</summary>
    public static StreamRead<T> Fail(object? reason)
    {
        return new StreamRead<T> { Rejected = true, Reason = reason };
    }
}

/// <summary>Rejection whose reason is JavaScript <c>undefined</c>.</summary>
public sealed class UndefinedStreamError : Exception
{
    /// <summary>Creates the error.</summary>
    public UndefinedStreamError()
        : base("undefined") { }

    /// <summary>Always <c>null</c>, matching a missing rejection reason.</summary>
    public object? Reason
    {
        get { return null; }
    }
}

/// <summary>Result of one async-iterator step.</summary>
public struct IteratorResult<T>
{
    /// <summary>Whether iteration is finished.</summary>
    public bool Done { get; set; }

    /// <summary>Whether <see cref="Value"/> is present.</summary>
    public bool HasValue { get; set; }

    /// <summary>Yielded value.</summary>
    public T Value { get; set; }

    /// <summary>A finished step.</summary>
    public static IteratorResult<T> Complete()
    {
        return new IteratorResult<T> { Done = true };
    }

    /// <summary>A value step.</summary>
    public static IteratorResult<T> Of(T value)
    {
        return new IteratorResult<T> { HasValue = true, Value = value };
    }
}

/// <summary>Enqueues chunks into a <see cref="ReadableStream{T}"/>.</summary>
public sealed class ReadableStreamController<T>
{
    private readonly ReadableStream<T> _stream;

    internal ReadableStreamController(ReadableStream<T> stream)
    {
        _stream = stream;
    }

    internal bool HasQueuedChunks => _stream.HasQueuedChunks;

    /// <summary>Queues <paramref name="chunk"/> for the next reader.</summary>
    public void Enqueue(T chunk)
    {
        _stream.Enqueue(chunk);
    }

    /// <summary>Closes the stream.</summary>
    public void Close()
    {
        _stream.Close();
    }

    /// <summary>
    /// Fails the stream and discards the chunks that are still queued. <paramref name="reason"/> may be <c>null</c>.
    /// </summary>
    public void Error(object? reason)
    {
        _stream.Fail(reason);
    }
}

/// <summary>Default reader for a <see cref="ReadableStream{T}"/>.</summary>
public sealed class ReadableStreamReader<T>
{
    private readonly ReadableStream<T> _stream;

    internal ReadableStreamReader(ReadableStream<T> stream)
    {
        _stream = stream;
    }

    /// <summary>Reads the next chunk, a completion, or a failure.</summary>
    public Task<StreamRead<T>> ReadAsync()
    {
        return _stream.ReadAsync();
    }

    /// <summary>
    /// Cancels the stream and releases this reader. <paramref name="reason"/> is passed to the source's cancel callback.
    /// The task of an errored stream fails with the error of the stream.
    /// </summary>
    public Task CancelAsync(object? reason = null)
    {
        return _stream.CancelFromReaderAsync(this, reason);
    }

    // For a stage that stands for upstream's pipeThrough: the pipe cancels its source and drops the error. The cancel of
    // the stage does not wait for a tee branch, whose own cancel ends only when the other branch is cancelled too.
    internal Task CancelFromPipeAsync(object? reason)
    {
        var teeBranch = _stream.IsTeeBranch;
        var cancel = DropErrorAsync(CancelAsync(reason));
        return teeBranch ? Task.CompletedTask : cancel;

        static async Task DropErrorAsync(Task cancel)
        {
            try
            {
                await cancel.ConfigureAwait(false);
            }
            catch (Exception) { }
        }
    }

    /// <summary>Releases the lock without cancelling.</summary>
    public void ReleaseLock()
    {
        _stream.Release(this);
    }
}

/// <summary>
/// Pull-based readable stream. Supports enqueue, close, error, backpressure via pull, and a single reader.
/// </summary>
public class ReadableStream<T>
{
    private readonly object _gate = new object();
    private readonly Queue<T> _queue = new Queue<T>();
    private readonly Queue<TaskCompletionSource<StreamRead<T>>> _waiters =
        new Queue<TaskCompletionSource<StreamRead<T>>>();
    private readonly Func<ReadableStreamController<T>, Task>? _pull;
    private readonly Func<object?, Task>? _onCancel;
    private readonly ReadableStreamController<T> _controller;
    private readonly int _highWaterMark;
    private ReadableStreamReader<T>? _reader;
    private bool _pullWanted;
    private bool _pulling;
    private bool _closed;
    private bool _errored;
    private bool _cancelled;
    private object? _error;
    private Action? _onEnded;

    /// <summary>
    /// Creates a stream. <paramref name="start"/> runs before the constructor returns. As a web stream with a high-water
    /// mark of 1, the stream then calls <paramref name="pull"/> while no chunk is queued, also before the first read. The
    /// first call is made on the thread pool.
    /// </summary>
    public ReadableStream(
        Action<ReadableStreamController<T>>? start = null,
        Func<ReadableStreamController<T>, Task>? pull = null,
        Func<object?, Task>? cancel = null
    )
        : this(highWaterMark: 1, start, pull, cancel)
    {
        StartPulling();
    }

    // A stream that pulls only for a read has a high-water mark of 0, as ReadableStream.from and the readable side of a
    // TransformStream. A caller that passes 1 calls StartPulling.
    private ReadableStream(
        int highWaterMark,
        Action<ReadableStreamController<T>>? start,
        Func<ReadableStreamController<T>, Task>? pull,
        Func<object?, Task>? cancel
    )
    {
        _highWaterMark = highWaterMark;
        _pull = pull;
        _onCancel = cancel;
        _controller = new ReadableStreamController<T>(this);
        if (start != null)
        {
            start(_controller);
        }
    }

    internal static ReadableStream<T> PulledOnRead(
        Action<ReadableStreamController<T>>? start = null,
        Func<ReadableStreamController<T>, Task>? pull = null,
        Func<object?, Task>? cancel = null
    )
    {
        return new ReadableStream<T>(highWaterMark: 0, start, pull, cancel);
    }

    // The first pull of a web stream comes after the code that created it, so it is not made by the constructor.
    private void StartPulling()
    {
        if (_pull is null || _highWaterMark == 0)
        {
            return;
        }

        lock (_gate)
        {
            _pullWanted = true;
        }

        _ = Task.Run(Pump);
    }

    /// <summary>Whether a reader currently holds the lock.</summary>
    public bool Locked
    {
        get
        {
            lock (_gate)
            {
                return _reader != null;
            }
        }
    }

    internal bool IsTeeBranch { get; private set; }

    internal bool HasQueuedChunks
    {
        get
        {
            lock (_gate)
            {
                return _queue.Count > 0;
            }
        }
    }

    internal bool Errored
    {
        get
        {
            lock (_gate)
            {
                return _errored;
            }
        }
    }

    /// <summary>Locks the stream and returns its reader.</summary>
    public ReadableStreamReader<T> GetReader()
    {
        lock (_gate)
        {
            if (_reader != null)
            {
                throw new InvalidOperationException("The stream is locked.");
            }

            _reader = new ReadableStreamReader<T>(this);
            return _reader;
        }
    }

    /// <summary>
    /// Cancels the stream and discards the chunks that are still queued. Throws when a reader holds the lock.
    /// <paramref name="reason"/> is passed to the source's cancel callback.
    /// The task fails with the error of that callback. The stream is cancelled either way.
    /// The task of an errored stream fails with the error of the stream, and the callback does not run.
    /// </summary>
    public Task CancelAsync(object? reason = null)
    {
        lock (_gate)
        {
            if (_reader != null)
            {
                throw new InvalidOperationException("The stream is locked.");
            }
        }

        return CancelCoreAsync(reason);
    }

    // CancelAsync for a caller that leaves a locked stream to its reader. The lock is checked together with the cancel.
    internal Task CancelUnlessLockedAsync(object? reason)
    {
        return CancelCoreAsync(reason, unlessLocked: true);
    }

    /// <summary>Reads every chunk into a list.</summary>
    public async Task<List<T>> ToArrayAsync()
    {
        var reader = GetReader();
        var values = new List<T>();
        while (true)
        {
            var read = await reader.ReadAsync().ConfigureAwait(false);
            if (read.Rejected)
            {
                reader.ReleaseLock();
                var error = read.Reason as Exception;
                if (error != null)
                {
                    throw error;
                }

                throw new UndefinedStreamError();
            }

            if (read.Done)
            {
                reader.ReleaseLock();
                return values;
            }

            values.Add(read.Value);
        }
    }

    // pipeThrough with a TransformStream. transform writes the chunks of one source chunk, and flush those of the end. As in
    // the web standard, the pipe reads one chunk ahead and holds it until the result is read. A source that fails or ends
    // while the pipe holds no chunk fails or ends the result without a read, and otherwise after that chunk. cancel
    // replaces the cancel of the source, whose error the pipe drops.
    internal ReadableStream<TOut> PipeThrough<TOut>(
        Action<T, Action<TOut>> transform,
        Action<Action<TOut>>? flush = null,
        Func<ReadableStreamReader<T>, object?, Task>? cancel = null
    )
    {
        return PipeThroughAsync<TOut>(
            (chunk, write) =>
            {
                transform(chunk, write);
                return Task.CompletedTask;
            },
            flush is null
                ? null
                : write =>
                {
                    flush(write);
                    return Task.CompletedTask;
                },
            cancel
        );
    }

    // PipeThrough with an asynchronous transform and flush. abort runs when the source or the transform fails, before the
    // result does.
    internal ReadableStream<TOut> PipeThroughAsync<TOut>(
        Func<T, Action<TOut>, Task> transform,
        Func<Action<TOut>, Task>? flush = null,
        Func<ReadableStreamReader<T>, object?, Task>? cancel = null,
        Func<Task>? abort = null
    )
    {
        var reader = GetReader();
        var gate = new object();
        ReadableStreamController<TOut> destination = null!;
        Task<StreamRead<T>> ahead = null!;
        Task? ending = null;

        void Write(TOut chunk)
        {
            destination.Enqueue(chunk);
        }

        async Task EndAsync(StreamRead<T> read, TaskCompletionSource<bool> ended)
        {
            try
            {
                if (read.Rejected)
                {
                    if (abort is not null)
                    {
                        await abort().ConfigureAwait(false);
                    }

                    destination.Error(read.Reason);
                }
                else
                {
                    if (flush is not null)
                    {
                        await flush(Write).ConfigureAwait(false);
                    }

                    destination.Close();
                }
            }
            catch (Exception error)
            {
                destination.Error(error);
            }
            finally
            {
                ended.TrySetResult(true);
            }
        }

        // Ends the result when the chunk that was read ahead is the end of the source.
        Task Settle()
        {
            StreamRead<T> read;
            TaskCompletionSource<bool> ended;
            lock (gate)
            {
                if (ending is not null || !ahead.IsCompleted)
                {
                    return ending ?? Task.CompletedTask;
                }

                read = ahead.Result;
                if (!read.Rejected && !read.Done)
                {
                    return Task.CompletedTask;
                }

                ended = new TaskCompletionSource<bool>(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                ending = ended.Task;
            }

            _ = EndAsync(read, ended);
            return ended.Task;
        }

        var result = ReadableStream<TOut>.PulledOnRead(
            start: controller => destination = controller,
            pull: async unused =>
            {
                while (true)
                {
                    var read = await ahead.ConfigureAwait(false);
                    if (read.Rejected || read.Done)
                    {
                        await Settle().ConfigureAwait(false);
                        return;
                    }

                    var written = false;
                    try
                    {
                        await transform(read.Value, chunk =>
                            {
                                written = true;
                                Write(chunk);
                            })
                            .ConfigureAwait(false);
                    }
                    catch (Exception error)
                    {
                        // The pipe cancels its source with the error of the transform, at once: it does not wait for abort.
                        var cancelled = reader.CancelFromPipeAsync(error);
                        try
                        {
                            if (abort is not null)
                            {
                                await abort().ConfigureAwait(false);
                            }

                            destination.Error(error);
                        }
                        catch (Exception abortError)
                        {
                            destination.Error(abortError);
                        }

                        await cancelled.ConfigureAwait(false);
                        return;
                    }

                    var next = reader.ReadAsync();
                    lock (gate)
                    {
                        ahead = next;
                    }

                    _ = Settle();
                    if (written)
                    {
                        return;
                    }
                }
            },
            cancel: reason =>
                cancel is null ? reader.CancelFromPipeAsync(reason) : cancel(reader, reason)
        );

        // The first read is made before anything reads the result.
        var first = reader.ReadAsync();
        lock (gate)
        {
            ahead = first;
        }

        WhenEnded(() => _ = Settle());
        return result;
    }

    /// <summary>
    /// Splits this stream into two branches that receive every chunk. The stream is locked, and cancelled once both branches
    /// are cancelled, with an array of the two reasons. The cancel of a branch ends when that source cancel ends, or when this
    /// stream fails or is read to its end first, so the first cancel waits for the other branch.
    /// Mirrors <c>ReadableStream.tee()</c>.
    /// </summary>
    public (ReadableStream<T> First, ReadableStream<T> Second) Tee()
    {
        var reader = GetReader();
        ReadableStreamController<T>? first = null;
        ReadableStreamController<T>? second = null;
        var gate = new SemaphoreSlim(1, 1);
        var reasons = new object?[2];
        var cancelled = 0;
        var cancelResult = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        cancelResult.Task.Observe();
        var finished = false;

        void SettleUnlessBothCancelled()
        {
            if (Volatile.Read(ref cancelled) < 2)
            {
                cancelResult.TrySetResult(true);
            }
        }

        void Close()
        {
            finished = true;
            first!.Close();
            second!.Close();
        }

        void Fail(object? reason)
        {
            finished = true;
            first!.Error(reason);
            second!.Error(reason);
        }

        async Task PullAsync(ReadableStreamController<T> own)
        {
            await gate.WaitAsync().ConfigureAwait(false);
            try
            {
                // As tee(), one read serves the pulls of both branches: a chunk queued meanwhile answers this one.
                if (finished || own.HasQueuedChunks)
                {
                    return;
                }

                var read = await reader.ReadAsync().ConfigureAwait(false);
                if (read.Rejected)
                {
                    Fail(read.Reason);
                    SettleUnlessBothCancelled();
                }
                else if (read.Done)
                {
                    Close();
                    SettleUnlessBothCancelled();
                }
                else
                {
                    first!.Enqueue(read.Value);
                    second!.Enqueue(read.Value);
                }
            }
            finally
            {
                gate.Release();
            }
        }

        async Task CancelSourceAsync()
        {
            try
            {
                await reader.CancelAsync(reasons).ConfigureAwait(false);
                cancelResult.TrySetResult(true);
            }
            catch (Exception error)
            {
                cancelResult.TrySetException(error);
            }
        }

        Task CancelBranchAsync(int branch, object? reason)
        {
            reasons[branch] = reason;
            if (Interlocked.Increment(ref cancelled) == 2)
            {
                _ = CancelSourceAsync();
            }

            return cancelResult.Task;
        }

        var firstStream = new ReadableStream<T>(
            highWaterMark: 1,
            start: c => first = c,
            pull: PullAsync,
            cancel: reason => CancelBranchAsync(0, reason)
        );
        var secondStream = new ReadableStream<T>(
            highWaterMark: 1,
            start: c => second = c,
            pull: PullAsync,
            cancel: reason => CancelBranchAsync(1, reason)
        );

        async Task EndBranchesAsync()
        {
            // After a pull in flight, which may have been handed a chunk just before the source ended.
            await gate.WaitAsync().ConfigureAwait(false);
            try
            {
                bool errored;
                object? error;
                lock (_gate)
                {
                    // Chunks still queued here are read first. The pull that follows them sees the end.
                    if (finished || _queue.Count > 0)
                    {
                        return;
                    }

                    errored = _errored;
                    error = _error;
                }

                if (errored)
                {
                    Fail(error);
                }
                else
                {
                    Close();
                }
            }
            finally
            {
                gate.Release();
            }
        }

        firstStream.IsTeeBranch = true;
        secondStream.IsTeeBranch = true;

        // tee() pulls its branches at once and watches reader.closed, so an end of this stream reaches them without a read.
        WhenEnded(() =>
        {
            SettleUnlessBothCancelled();
            _ = EndBranchesAsync();
        });

        // Both branches exist before either of them pulls.
        firstStream.StartPulling();
        secondStream.StartPulling();
        return (firstStream, secondStream);
    }

    /// <summary>
    /// Creates a stream that reads <paramref name="source"/>. Cancelling the stream cancels the enumerator's token and disposes it.
    /// An enumerator with a read in flight is disposed when that read ends.
    /// Mirrors <c>ReadableStream.from</c>.
    /// </summary>
    public static ReadableStream<T> From(IAsyncEnumerable<T> source)
    {
        return From(source, null);
    }

    // onCancel receives the cancel reason before the enumerator is stopped, so a source stream wrapped by the enumerator can forward it.
    // The cancel fails with the error of the task it returns.
    internal static ReadableStream<T> From(
        IAsyncEnumerable<T> source,
        Func<object?, Task>? onCancel
    )
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        var cancellation = new CancellationTokenSource();
        IAsyncEnumerator<T> enumerator;
        try
        {
            enumerator = source.GetAsyncEnumerator(cancellation.Token);
        }
        catch
        {
            cancellation.Dispose();
            throw;
        }

        var gate = new object();
        var cancelled = false;
        // The token source is disposed after the enumerator, by whichever of the disposal and a running cancel ends last.
        var disposed = false;
        var cancelling = false;
        TaskCompletionSource<bool>? reading = null;

        // One disposal that every caller waits for.
        var disposal = new Lazy<Task>(async () =>
        {
            try
            {
                await enumerator.DisposeAsync().ConfigureAwait(false);
            }
            finally
            {
                bool release;
                lock (gate)
                {
                    disposed = true;
                    release = !cancelling;
                }

                if (release)
                {
                    cancellation.Dispose();
                }
            }
        });

        // Moves once and hands the result to the controller.
        async Task MoveAsync(ReadableStreamController<T> controller)
        {
            try
            {
                if (await enumerator.MoveNextAsync().ConfigureAwait(false))
                {
                    controller.Enqueue(enumerator.Current);
                    return;
                }
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                // The consumer cancelled the stream. The enumerator is disposed by the cancel.
                return;
            }
            catch (Exception error)
            {
                await disposal.Value.ConfigureAwait(false);
                controller.Error(error);
                return;
            }

            await disposal.Value.ConfigureAwait(false);
            controller.Close();
        }

        return PulledOnRead(
            pull: async controller =>
            {
                var read = new TaskCompletionSource<bool>(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                lock (gate)
                {
                    if (cancelled)
                    {
                        return;
                    }

                    reading = read;
                }

                try
                {
                    await MoveAsync(controller).ConfigureAwait(false);
                }
                finally
                {
                    bool stop;
                    lock (gate)
                    {
                        reading = null;
                        stop = cancelled;
                    }

                    read.TrySetResult(true);

                    // A cancel that arrived during the read leaves the disposal to the read, however late it ends.
                    if (stop)
                    {
                        await disposal.Value.ConfigureAwait(false);
                    }
                }
            },
            cancel: async reason =>
            {
                var forwarded = onCancel?.Invoke(reason) ?? Task.CompletedTask;
                Task? pending;
                bool signal;
                lock (gate)
                {
                    cancelled = true;
                    pending = reading?.Task;
                    signal = !disposed;
                    cancelling = signal;
                }

                if (signal)
                {
                    try
                    {
                        cancellation.Cancel();
                    }
                    catch (AggregateException)
                    {
                        // a callback on the token failed: the enumerator is still disposed
                    }
                    finally
                    {
                        bool release;
                        lock (gate)
                        {
                            cancelling = false;
                            release = disposed;
                        }

                        if (release)
                        {
                            cancellation.Dispose();
                        }
                    }
                }

                if (pending != null)
                {
                    // An enumerator cannot be disposed while a read is in flight. A source that ignores its token gets a short grace period.
                    await Task.WhenAny(pending, Task.Delay(TimeSpan.FromSeconds(1)))
                        .ConfigureAwait(false);
                    if (!pending.IsCompleted)
                    {
                        await forwarded.ConfigureAwait(false);
                        return;
                    }
                }

                await Task.WhenAll(forwarded, disposal.Value).ConfigureAwait(false);
            }
        );
    }

    /// <summary>A stream that emits <paramref name="values"/> and then closes.</summary>
    public static ReadableStream<T> FromArray(IReadOnlyList<T>? values)
    {
        return new ReadableStream<T>(
            delegate(ReadableStreamController<T> controller)
            {
                if (values != null)
                {
                    for (var i = 0; i < values.Count; i++)
                    {
                        controller.Enqueue(values[i]);
                    }
                }

                controller.Close();
            }
        );
    }

    internal void Enqueue(T chunk)
    {
        lock (_gate)
        {
            if (_closed || _errored || _cancelled)
            {
                return;
            }

            _pullWanted = true;
            if (_waiters.Count == 0)
            {
                _queue.Enqueue(chunk);
                return;
            }

            _waiters.Dequeue().TrySetResult(StreamRead<T>.Chunk(chunk));
            // A pull in flight pumps again when it ends.
            if (_pulling || _pull is null || _highWaterMark == 0)
            {
                return;
            }
        }

        // The queue is still empty, so the source is pulled. Not from inside this call, which a source may make under a lock.
        _ = Task.Run(Pump);
    }

    internal void Close()
    {
        List<TaskCompletionSource<StreamRead<T>>> waiters;
        Action? onEnded = null;
        lock (_gate)
        {
            if (_closed || _errored || _cancelled)
            {
                return;
            }

            _closed = true;
            waiters = DrainWaiters();
            if (_queue.Count == 0)
            {
                onEnded = _onEnded;
                _onEnded = null;
            }
        }

        Complete(waiters, StreamRead<T>.Complete());
        onEnded?.Invoke();
    }

    internal void Fail(object? reason)
    {
        List<TaskCompletionSource<StreamRead<T>>> waiters;
        Action? onEnded;
        lock (_gate)
        {
            // A closed stream with nothing left to read is done, so a later error does not change it.
            if (_errored || _cancelled || (_closed && _queue.Count == 0))
            {
                return;
            }

            _errored = true;
            _error = reason;
            _queue.Clear();
            waiters = DrainWaiters();
            onEnded = _onEnded;
            _onEnded = null;
        }

        Complete(waiters, StreamRead<T>.Fail(reason));
        onEnded?.Invoke();
    }

    // Runs the callback when the stream fails, or closes with nothing left to read. At once when it already has.
    internal void WhenEnded(Action callback)
    {
        lock (_gate)
        {
            if (!_errored && !(_closed && _queue.Count == 0))
            {
                _onEnded += callback;
                return;
            }
        }

        callback();
    }

    // Not async: the task is complete as soon as the read is settled, which PipeThrough checks.
    internal Task<StreamRead<T>> ReadAsync()
    {
        Task<StreamRead<T>> pending;
        lock (_gate)
        {
            _pullWanted = true;
            StreamRead<T> ready;
            if (TryDequeue(out ready))
            {
                pending = Task.FromResult(ready);
            }
            else
            {
                var source = new TaskCompletionSource<StreamRead<T>>(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                _waiters.Enqueue(source);
                pending = source.Task;
            }
        }

        Pump();
        return pending;
    }

    internal void Release(ReadableStreamReader<T> reader)
    {
        lock (_gate)
        {
            if (_reader == reader)
            {
                _reader = null;
            }
        }
    }

    internal async Task CancelFromReaderAsync(ReadableStreamReader<T> reader, object? reason)
    {
        Release(reader);
        await CancelCoreAsync(reason).ConfigureAwait(false);
    }

    private async Task CancelCoreAsync(object? reason, bool unlessLocked = false)
    {
        Func<object?, Task>? onCancel = null;
        lock (_gate)
        {
            if (_cancelled || (unlessLocked && _reader != null))
            {
                return;
            }

            if (_errored)
            {
                throw _error as Exception ?? new UndefinedStreamError();
            }

            if (_closed && _queue.Count == 0)
            {
                return;
            }

            _cancelled = true;
            _queue.Clear();
            var waiters = DrainWaiters();
            Complete(waiters, StreamRead<T>.Complete());
            onCancel = _onCancel;
        }

        if (onCancel != null)
        {
            await onCancel(reason).ConfigureAwait(false);
        }
    }

    private bool TryDequeue(out StreamRead<T> read)
    {
        if (_queue.Count > 0)
        {
            read = StreamRead<T>.Chunk(_queue.Dequeue());
            return true;
        }

        if (_errored)
        {
            read = StreamRead<T>.Fail(_error);
            return true;
        }

        if (_closed || _cancelled)
        {
            read = StreamRead<T>.Complete();
            return true;
        }

        read = default(StreamRead<T>);
        return false;
    }

    private List<TaskCompletionSource<StreamRead<T>>> DrainWaiters()
    {
        var waiters = new List<TaskCompletionSource<StreamRead<T>>>();
        while (_waiters.Count > 0)
        {
            waiters.Add(_waiters.Dequeue());
        }

        return waiters;
    }

    private static void Complete(
        List<TaskCompletionSource<StreamRead<T>>>? waiters,
        StreamRead<T> read
    )
    {
        if (waiters == null)
        {
            return;
        }

        for (var i = 0; i < waiters.Count; i++)
        {
            waiters[i].TrySetResult(read);
        }
    }

    private void Pump()
    {
        Func<ReadableStreamController<T>, Task> pull;
        lock (_gate)
        {
            var candidate = _pull;
            if (
                _pulling
                || candidate == null
                || _closed
                || _errored
                || _cancelled
                // a pending read, or room below the high-water mark
                || (
                    _waiters.Count == 0 && !(_highWaterMark > 0 && _pullWanted && _queue.Count == 0)
                )
            )
            {
                return;
            }

            pull = candidate;
            _pulling = true;
            _pullWanted = false;
        }

        Task pulled;
        try
        {
            pulled = pull(_controller);
        }
        catch (Exception exception)
        {
            pulled = Task.FromException(exception);
        }

        pulled.ContinueWith(
            delegate(Task task)
            {
                if (task.IsFaulted && task.Exception != null)
                {
                    _controller.Error(task.Exception.GetBaseException());
                }
                else if (task.IsCanceled)
                {
                    // A cancelled pull would be retried in a loop while readers wait, so it fails the stream.
                    _controller.Error(new OperationCanceledException());
                }

                lock (_gate)
                {
                    _pulling = false;
                }

                Pump();
            },
            CancellationToken.None,
            TaskContinuationOptions.None,
            TaskScheduler.Default
        );
    }
}

/// <summary>Async iterator over a <see cref="ReadableStream{T}"/>.</summary>
public sealed class StreamIterator<T>
{
    private readonly ReadableStreamReader<T> _reader;
    private bool _finished;

    private readonly bool _pipes;

    internal StreamIterator(ReadableStream<T> stream, bool pipes = false)
    {
        _reader = stream.GetReader();
        _pipes = pipes;
    }

    /// <summary>Reads the next chunk.</summary>
    public async Task<IteratorResult<T>> NextAsync()
    {
        if (_finished)
        {
            return IteratorResult<T>.Complete();
        }

        var read = await _reader.ReadAsync().ConfigureAwait(false);
        if (read.Rejected)
        {
            await CleanupAsync(false).ConfigureAwait(false);
            var error = read.Reason as Exception;
            if (error != null)
            {
                throw error;
            }

            throw new UndefinedStreamError();
        }

        if (read.Done)
        {
            await CleanupAsync(true).ConfigureAwait(false);
            return IteratorResult<T>.Complete();
        }

        return IteratorResult<T>.Of(read.Value);
    }

    /// <summary>Stops iteration and cancels the stream.</summary>
    public async Task<IteratorResult<T>> ReturnAsync(object? reason = null)
    {
        await CleanupAsync(true, reason).ConfigureAwait(false);
        return IteratorResult<T>.Complete();
    }

    /// <summary>
    /// Stops iteration, cancels the stream, and throws <paramref name="error"/>. When the cancel fails, its error is
    /// thrown instead, as upstream's <c>throw</c> does.
    /// </summary>
    public async Task ThrowAsync(Exception error)
    {
        await CleanupAsync(true).ConfigureAwait(false);
        throw error;
    }

    private async Task CleanupAsync(bool cancelStream, object? reason = null)
    {
        lock (this)
        {
            if (_finished)
            {
                return;
            }

            _finished = true;
        }

        if (cancelStream)
        {
            var cancel = _pipes ? _reader.CancelFromPipeAsync(reason) : _reader.CancelAsync(reason);
            await cancel.ConfigureAwait(false);
            return;
        }

        _reader.ReleaseLock();
    }
}

/// <summary>A readable stream that can also be enumerated with <c>await foreach</c>.</summary>
public sealed class AsyncIterableStream<T> : IAsyncEnumerable<T>
{
    /// <summary>Creates an iterable view of <paramref name="stream"/>.</summary>
    public AsyncIterableStream(ReadableStream<T> stream)
    {
        Stream = stream;
    }

    /// <summary>Underlying stream.</summary>
    public ReadableStream<T> Stream { get; }

    // The reason passed to the stream when an enumerator stops early.
    internal object? CancelReason { get; set; }

    // Set when this view reads for a stage that stands for upstream's pipeThrough.
    internal bool Pipes { get; set; }

    // Set when a wrapper of this stream is cancelled, so the wrapper's cancel reports an error of this stream's cancel.
    private bool _cancelledByWrapper;

    /// <summary>Whether a reader holds the lock.</summary>
    public bool Locked
    {
        get { return Stream.Locked; }
    }

    /// <summary>Locks the stream.</summary>
    public ReadableStreamReader<T> GetReader()
    {
        return Stream.GetReader();
    }

    /// <summary>Cancels the stream. <paramref name="reason"/> is passed to the source's cancel callback.</summary>
    public Task CancelAsync(object? reason = null)
    {
        return Stream.CancelAsync(reason);
    }

    // For a wrapper of this stream that is cancelled. An iterator that never started holds no reader, and disposing it
    // does not reach this stream, so the stream is cancelled directly.
    internal Task CancelFromWrapper(object? reason)
    {
        CancelReason = reason;
        _cancelledByWrapper = true;
        var cancel = Stream.CancelUnlessLockedAsync(reason);
        if (Pipes && Stream.IsTeeBranch)
        {
            cancel.Observe();
            return Task.CompletedTask;
        }

        return cancel;
    }

    /// <summary>Starts an iterator that cancels the stream when exited early.</summary>
    public StreamIterator<T> GetIterator()
    {
        return new StreamIterator<T>(Stream, Pipes);
    }

    /// <inheritdoc />
    public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
    {
        return new Enumerator(this, GetIterator(), cancellationToken);
    }

    /// <summary>Reads every value.</summary>
    public async Task<List<T>> ToArrayAsync()
    {
        var values = new List<T>();
        var enumerator = GetAsyncEnumerator();
        try
        {
            while (await enumerator.MoveNextAsync().ConfigureAwait(false))
            {
                values.Add(enumerator.Current);
            }
        }
        finally
        {
            await enumerator.DisposeAsync().ConfigureAwait(false);
        }

        return values;
    }

    private sealed class Enumerator : IAsyncEnumerator<T>
    {
        private readonly AsyncIterableStream<T> _owner;
        private readonly StreamIterator<T> _iterator;
        private readonly CancellationToken _cancellationToken;
        private readonly CancellationTokenRegistration _registration;
        private T _current = default!;
        private Task? _returned;

        public Enumerator(
            AsyncIterableStream<T> owner,
            StreamIterator<T> iterator,
            CancellationToken cancellationToken
        )
        {
            _owner = owner;
            _iterator = iterator;
            _cancellationToken = cancellationToken;
            if (cancellationToken.CanBeCanceled)
            {
                // Cancelling the stream completes a pending read, so the wait in MoveNextAsync ends.
                _registration = cancellationToken.Register(
                    static state =>
                    {
                        var enumerator = (Enumerator)state!;
                        enumerator._returned = enumerator._iterator.ReturnAsync(
                            enumerator._owner.CancelReason
                        );
                        enumerator._returned.Observe();
                    },
                    this
                );
            }
        }

        public T Current
        {
            get { return _current; }
        }

        public async ValueTask<bool> MoveNextAsync()
        {
            _cancellationToken.ThrowIfCancellationRequested();
            var next = await _iterator.NextAsync().ConfigureAwait(false);
            if (next.Done)
            {
                _cancellationToken.ThrowIfCancellationRequested();
                return false;
            }

            _current = next.Value;
            return true;
        }

        public async ValueTask DisposeAsync()
        {
            _registration.Dispose();
            // A caller's own cancel surfaces as cancellation. A cancelled wrapper reports the error of the source cancel.
            if (_returned is { } returned && _owner._cancelledByWrapper)
            {
                await returned.ConfigureAwait(false);
            }

            try
            {
                await _iterator.ReturnAsync(_owner.CancelReason).ConfigureAwait(false);
            }
            // DisposeAsync cannot tell a break from a throw, and for await keeps the exception of its body.
            catch (Exception) when (!_owner._cancelledByWrapper && _owner.Stream.Errored) { }
        }
    }
}

/// <summary>Wraps readable streams so they can be consumed with async iteration.</summary>
public static class AsyncIterableStreams
{
    /// <summary>Attaches an async iterator to <paramref name="stream"/> without inserting another transform.</summary>
    public static AsyncIterableStream<T> AsAsyncIterableStream<T>(ReadableStream<T> stream)
    {
        return new AsyncIterableStream<T>(stream);
    }

    /// <summary>
    /// Pipes <paramref name="source"/> through an identity transform and returns an async iterable.
    /// Cancelling the result cancels <paramref name="source"/>.
    /// </summary>
    public static AsyncIterableStream<T> CreateAsyncIterableStream<T>(ReadableStream<T> source)
    {
        var outer = source.PipeThrough<T>(static (chunk, write) => write(chunk));
        return new AsyncIterableStream<T>(outer);
    }
}
