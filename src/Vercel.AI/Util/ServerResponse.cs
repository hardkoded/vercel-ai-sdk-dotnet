// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;

namespace Vercel.AI.Util;

/// <summary>
/// Byte sink with status, headers, and optional write backpressure.
/// Mirrors the subset of Node <c>ServerResponse</c> used by the text-stream helpers.
/// Call <see cref="Destroy"/> when the client disconnects.
/// </summary>
public sealed class ServerResponse
{
    private readonly object _gate = new object();
    private TaskCompletionSource<bool>? _drain;
    private TaskCompletionSource<bool> _ended = new TaskCompletionSource<bool>(
        TaskCreationOptions.RunContinuationsAsynchronously
    );
    private bool _hold;
    private bool _destroyed;

    /// <summary>Creates an empty response.</summary>
    public ServerResponse()
    {
        Headers = new Dictionary<string, object>(StringComparer.Ordinal);
        WrittenChunks = new List<byte[]>();
    }

    /// <summary>Status code passed to <see cref="WriteHead"/>.</summary>
    public int StatusCode { get; private set; }

    /// <summary>Status text passed to <see cref="WriteHead"/>.</summary>
    public string StatusMessage { get; private set; } = string.Empty;

    /// <summary>Lowercased headers. Repeated names become a string array.</summary>
    public Dictionary<string, object> Headers { get; }

    /// <summary>Chunks accepted by <see cref="Write"/>.</summary>
    public List<byte[]> WrittenChunks { get; }

    /// <summary>How many times <see cref="Write"/> was called.</summary>
    public int WriteCallCount { get; private set; }

    /// <summary>Whether <see cref="End"/> has run.</summary>
    public bool Ended { get; private set; }

    /// <summary>Whether <see cref="Destroy"/> has run. Maps to Node <c>destroyed</c>.</summary>
    public bool Destroyed
    {
        get
        {
            lock (_gate)
            {
                return _destroyed;
            }
        }
    }

    /// <summary>Raised once, when <see cref="Destroy"/> runs. Maps to the Node <c>close</c> event of a destroyed response.</summary>
    public event EventHandler? Closed;

    // The writer's own close listener. Apart from Closed, so a subscriber that throws cannot skip it.
    internal event Action? Disconnected;

    /// <summary>How many times <see cref="SimulateDrain"/> ran.</summary>
    public int DrainCount { get; private set; }

    /// <summary>When true, the first write succeeds and later writes return false until <see cref="SimulateDrain"/>.</summary>
    public bool EnableBackpressure { get; set; }

    /// <summary>Called after each successful <see cref="Write"/> with this response.</summary>
    public Action<ServerResponse>? Flush { get; set; }

    /// <summary>Stores headers, lowercasing names and grouping duplicates.</summary>
    public void SetHeaders(HeaderCollection? headers)
    {
        Headers.Clear();
        if (headers == null)
        {
            return;
        }

        var entries = headers.Entries();
        for (var i = 0; i < entries.Count; i++)
        {
            var key = entries[i].Key.ToLowerInvariant();
            object? existing;
            if (!Headers.TryGetValue(key, out existing) || existing == null)
            {
                Headers[key] = entries[i].Value;
                continue;
            }

            var list = existing as List<string>;
            if (list == null)
            {
                list = new List<string> { (string)existing };
                Headers[key] = list;
            }

            list.Add(entries[i].Value);
        }
    }

    /// <summary>Sets the status code and, when provided, the status text.</summary>
    public void WriteHead(int statusCode, string? statusText = null)
    {
        StatusCode = statusCode;
        if (statusText != null)
        {
            StatusMessage = statusText;
        }
    }

    /// <summary>
    /// Appends <paramref name="chunk"/>. Returns false when the caller should wait for drain.
    /// A <see cref="Destroyed"/> response drops the chunk and returns false.
    /// </summary>
    public bool Write(byte[] chunk)
    {
        lock (_gate)
        {
            if (_destroyed)
            {
                return false;
            }

            WrittenChunks.Add(chunk);
            WriteCallCount++;
            if (!EnableBackpressure)
            {
                return true;
            }

            if (WriteCallCount == 1)
            {
                _hold = true;
                return true;
            }

            if (_hold)
            {
                return false;
            }

            _hold = true;
            return true;
        }
    }

    /// <summary>Releases a write that returned false.</summary>
    public void SimulateDrain()
    {
        TaskCompletionSource<bool>? drain;
        lock (_gate)
        {
            _hold = false;
            DrainCount++;
            drain = _drain;
            _drain = null;
        }

        if (drain != null)
        {
            drain.TrySetResult(true);
        }
    }

    /// <summary>Completes when <see cref="SimulateDrain"/> runs, or at once when it already ran after the last held write.</summary>
    public Task WaitForDrainAsync(CancellationToken cancellationToken = default)
    {
        var drain = WaitForDrainCore();
        return cancellationToken.CanBeCanceled && !drain.IsCompleted
            ? WaitWithCancellationAsync(drain, cancellationToken)
            : drain;
    }

    private static async Task WaitWithCancellationAsync(
        Task task,
        CancellationToken cancellationToken
    )
    {
        var cancelled = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        using (
            cancellationToken.Register(
                static state => ((TaskCompletionSource<bool>)state!).TrySetResult(true),
                cancelled
            )
        )
        {
            if (await Task.WhenAny(task, cancelled.Task).ConfigureAwait(false) != task)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }
        }

        await task.ConfigureAwait(false);
    }

    private Task WaitForDrainCore()
    {
        lock (_gate)
        {
            if (!_hold || _destroyed)
            {
                return Task.CompletedTask;
            }

            if (_drain == null)
            {
                _drain = new TaskCompletionSource<bool>(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
            }

            return _drain.Task;
        }
    }

    /// <summary>Marks the response finished.</summary>
    public void End()
    {
        Ended = true;
        _ended.TrySetResult(true);
    }

    /// <summary>
    /// Marks the client connection as gone, for example from <c>HttpContext.RequestAborted</c>. A pending
    /// <see cref="WaitForDrainAsync"/> completes, and <see cref="ServerResponseWriter.WriteAsync"/> cancels its stream
    /// and writes no more chunks. Maps to Node <c>destroy</c>.
    /// </summary>
    public void Destroy()
    {
        TaskCompletionSource<bool>? drain;
        lock (_gate)
        {
            if (_destroyed)
            {
                return;
            }

            _destroyed = true;
            drain = _drain;
            _drain = null;
        }

        try
        {
            // Before the drain wait ends, so the writer sees a cancelled stream when it resumes.
            Disconnected?.Invoke();
            Closed?.Invoke(this, EventArgs.Empty);
        }
        finally
        {
            drain?.TrySetResult(true);
        }
    }

    /// <summary>Completes when <see cref="End"/> runs. A writer does not end a <see cref="Destroyed"/> response.</summary>
    public Task WaitForEndAsync()
    {
        return _ended.Task;
    }

    /// <summary>Decodes each written chunk as UTF-8.</summary>
    public List<string> GetDecodedChunks()
    {
        var decoded = new List<string>(WrittenChunks.Count);
        for (var i = 0; i < WrittenChunks.Count; i++)
        {
            decoded.Add(Encoding.UTF8.GetString(WrittenChunks[i]));
        }

        return decoded;
    }
}

/// <summary>Writes a byte stream to a <see cref="ServerResponse"/>.</summary>
public static class ServerResponseWriter
{
    /// <summary>
    /// Sets status and headers, then writes <paramref name="stream"/>.
    /// A false write waits for <see cref="ServerResponse.SimulateDrain"/>.
    /// The response is ended even when reading the stream fails.
    /// When the client disconnects (<see cref="ServerResponse.Destroy"/>) before the stream has been fully written,
    /// the stream is cancelled, no further chunks are written, and the response is not ended.
    /// The stream is also cancelled when writing to the response fails.
    /// </summary>
    public static async Task WriteAsync(
        ServerResponse? response,
        ReadableStream<byte[]> stream,
        int? status = null,
        string? statusText = null,
        HeaderCollection? headers = null,
        CancellationToken cancellationToken = default
    )
    {
        if (response == null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        if (headers != null)
        {
            response.SetHeaders(headers);
        }

        response.WriteHead(status ?? 200, statusText);
        var reader = stream.GetReader();

        // Detect client disconnects. A destroy after End is not one.
        void HandleClose()
        {
            if (response.Ended)
            {
                return;
            }

            // Cancelling the reader completes a pending read with done.
            _ = reader.CancelFromPipeAsync(new IOException("Client disconnected."));
        }

        response.Disconnected += HandleClose;
        try
        {
            // The response may have been destroyed before the handler was added.
            if (response.Destroyed)
            {
                HandleClose();
            }

            while (true)
            {
                var read = await reader.ReadAsync().ConfigureAwait(false);
                if (read.Rejected)
                {
                    var error = read.Reason as Exception;
                    if (error != null)
                    {
                        throw error;
                    }

                    throw new UndefinedStreamError();
                }

                if (read.Done || response.Destroyed)
                {
                    break;
                }

                try
                {
                    var canContinue = response.Write(read.Value);
                    var flush = response.Flush;
                    if (flush != null && !response.Destroyed)
                    {
                        flush(response);
                    }

                    if (!canContinue)
                    {
                        await response.WaitForDrainAsync(cancellationToken).ConfigureAwait(false);
                    }
                }
                catch (Exception exception)
                {
                    // In Node a failed write destroys the response, which cancels the stream. Here the write throws.
                    // Awaited, so the stream has cleaned up when the caller sees the error.
                    await reader.CancelFromPipeAsync(exception).ConfigureAwait(false);
                    throw;
                }
            }
        }
        finally
        {
            response.Disconnected -= HandleClose;
            if (response.Destroyed)
            {
                // Release the stream. A destroyed response cannot be ended.
                _ = reader.CancelFromPipeAsync(null);
            }
            else
            {
                response.End();
            }

            reader.ReleaseLock();
        }
    }
}
