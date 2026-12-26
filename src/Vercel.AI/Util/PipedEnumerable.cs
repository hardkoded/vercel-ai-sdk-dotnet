// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;

namespace Vercel.AI.Util;

// The IAsyncEnumerable form of upstream's pipeThrough. Cancelling a piped JavaScript stream cancels its source and
// drops the error of that cancel. Here the cancel is the disposal of the source enumerator.
internal static class PipedEnumerable
{
    public static async IAsyncEnumerable<T> PipeThrough<T>(
        IAsyncEnumerable<T> source,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        var enumerator = source.GetAsyncEnumerator(cancellationToken);
        var ended = false;
        try
        {
            while (await enumerator.MoveNextAsync().ConfigureAwait(false))
            {
                yield return enumerator.Current;
            }

            ended = true;
        }
        finally
        {
            if (ended)
            {
                await enumerator.DisposeAsync().ConfigureAwait(false);
            }
            else
            {
                await CancelAsync(enumerator).ConfigureAwait(false);
            }
        }
    }

    public static async Task CancelAsync<T>(IAsyncEnumerator<T> source)
    {
        try
        {
            await source.DisposeAsync().ConfigureAwait(false);
        }
        catch (Exception) { }
    }

    // A cancel nobody awaits must not leave a faulted task unobserved.
    public static void Observe(this Task cancel)
    {
        _ = cancel.ContinueWith(
            static task => _ = task.Exception,
            CancellationToken.None,
            TaskContinuationOptions.OnlyOnFaulted,
            TaskScheduler.Default
        );
    }
}
