// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.ProviderUtils;

/// <summary>
/// Reads from a response body and stops waiting when the caller cancels.
/// <c>netstandard2.0</c> readers take no token, so the wait is abandoned and the caller disposes the stream.
/// </summary>
internal static class CancellableReads
{
    internal static Task<string?> ReadLineAsync(
        StreamReader reader,
        CancellationToken cancellationToken
    )
    {
#if NET
        return reader.ReadLineAsync(cancellationToken).AsTask();
#else
        return WaitAsync(reader.ReadLineAsync(), cancellationToken);
#endif
    }

    internal static Task<int> ReadAsync(
        StreamReader reader,
        char[] buffer,
        CancellationToken cancellationToken
    )
    {
#if NET
        return reader.ReadAsync(buffer.AsMemory(), cancellationToken).AsTask();
#else
        return WaitAsync(reader.ReadAsync(buffer, 0, buffer.Length), cancellationToken);
#endif
    }

    internal static Task<int> ReadAsync(
        Stream stream,
        byte[] buffer,
        CancellationToken cancellationToken
    )
    {
#if NET
        return stream.ReadAsync(buffer.AsMemory(), cancellationToken).AsTask();
#else
        return WaitAsync(
            stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken),
            cancellationToken
        );
#endif
    }

    internal static async Task<string> ReadAsStringAsync(
        HttpContent content,
        CancellationToken cancellationToken
    )
    {
        try
        {
#if NET
            return await content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#else
            return await WaitAsync(content.ReadAsStringAsync(), cancellationToken)
                .ConfigureAwait(false);
#endif
        }
        catch (OperationCanceledException exception)
            when (cancellationToken.IsCancellationRequested
                && exception is not ApiUserAbortException
            )
        {
            throw new ApiUserAbortException(exception, cancellationToken);
        }
    }

    /// <summary>Buffers <paramref name="content"/>. More than <paramref name="maxBytes"/> throws <see cref="HttpRequestException"/>.</summary>
    internal static async Task LoadIntoBufferAsync(
        HttpContent content,
        long maxBytes,
        CancellationToken cancellationToken
    )
    {
#if NET
        await content.LoadIntoBufferAsync(maxBytes, cancellationToken).ConfigureAwait(false);
#else
        await WaitAsync(Buffered(content.LoadIntoBufferAsync(maxBytes)), cancellationToken)
            .ConfigureAwait(false);

        static async Task<bool> Buffered(Task load)
        {
            await load.ConfigureAwait(false);
            return true;
        }
#endif
    }

    /// <summary>
    /// Opens <paramref name="content"/>. A task opened earlier is cached and takes no token, so the wait does.
    /// A stream that opens after the caller cancels is disposed.
    /// </summary>
    internal static async Task<Stream> ReadAsStreamAsync(
        HttpContent content,
        CancellationToken cancellationToken
    )
    {
#if NET
        var open = content.ReadAsStreamAsync(cancellationToken);
#else
        var open = content.ReadAsStreamAsync();
#endif
        try
        {
#if NET
            return await open.WaitAsync(cancellationToken).ConfigureAwait(false);
#else
            return await WaitAsync(open, cancellationToken).ConfigureAwait(false);
#endif
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Also runs at once when the open finished while the wait was being cancelled.
            _ = open.ContinueWith(
                static t =>
                {
                    if (t.Status == TaskStatus.RanToCompletion)
                    {
                        t.Result.Dispose();
                    }
                    else
                    {
                        _ = t.Exception;
                    }
                },
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default
            );
            throw;
        }
    }

    internal static async Task<byte[]> ReadAsByteArrayAsync(
        HttpContent content,
        CancellationToken cancellationToken
    )
    {
        try
        {
#if NET
            return await content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
#else
            return await WaitAsync(content.ReadAsByteArrayAsync(), cancellationToken)
                .ConfigureAwait(false);
#endif
        }
        catch (OperationCanceledException exception)
            when (cancellationToken.IsCancellationRequested
                && exception is not ApiUserAbortException
            )
        {
            throw new ApiUserAbortException(exception, cancellationToken);
        }
    }

#if !NET
    private static async Task<T> WaitAsync<T>(Task<T> task, CancellationToken cancellationToken)
    {
        if (!cancellationToken.CanBeCanceled || task.IsCompleted)
        {
            return await task.ConfigureAwait(false);
        }

        var cancelled = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        using (cancellationToken.Register(() => cancelled.TrySetResult(true)))
        {
            if (task != await Task.WhenAny(task, cancelled.Task).ConfigureAwait(false))
            {
                // Observe the abandoned read so a later fault is not unobserved.
                _ = task.ContinueWith(
                    static t => _ = t.Exception,
                    TaskContinuationOptions.OnlyOnFaulted
                );
                throw new OperationCanceledException(cancellationToken);
            }
        }

        return await task.ConfigureAwait(false);
    }
#endif
}
