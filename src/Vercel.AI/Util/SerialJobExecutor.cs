// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Util;

/// <summary>Runs async jobs one at a time, in submission order.</summary>
public sealed class SerialJobExecutor
{
    private readonly object _gate = new object();
    private readonly Queue<Func<Task>> _queue = new Queue<Func<Task>>();
    private readonly List<TaskCompletionSource<bool>> _idleWaiters =
        new List<TaskCompletionSource<bool>>();
    private bool _processing;

    /// <summary>Queues <paramref name="job"/> and runs it after earlier jobs finish.</summary>
    public Task RunAsync(Func<Task> job)
    {
        if (job == null)
        {
            throw new ArgumentNullException(nameof(job));
        }

        // continuations of a job run before the idle waiters, as promise reactions do upstream
        var completion = new TaskCompletionSource<bool>();
        lock (_gate)
        {
            _queue.Enqueue(
                delegate
                {
                    return RunJobAsync(job, completion);
                }
            );
            if (_processing)
            {
                return completion.Task;
            }

            _processing = true;
        }

        ProcessQueue();
        return completion.Task;
    }

    /// <summary>Completes when no job is queued or running. Maps to <c>waitForIdle</c>.</summary>
    public Task WaitForIdleAsync()
    {
        lock (_gate)
        {
            if (!_processing && _queue.Count == 0)
            {
                return Task.CompletedTask;
            }

            var waiter = new TaskCompletionSource<bool>(
                TaskCreationOptions.RunContinuationsAsynchronously
            );
            _idleWaiters.Add(waiter);
            return waiter.Task;
        }
    }

    private void ProcessQueue()
    {
        Func<Task> next;
        List<TaskCompletionSource<bool>>? waiters = null;
        lock (_gate)
        {
            if (_queue.Count == 0)
            {
                _processing = false;
                if (_idleWaiters.Count > 0)
                {
                    waiters = new List<TaskCompletionSource<bool>>(_idleWaiters);
                    _idleWaiters.Clear();
                }

                next = null!;
            }
            else
            {
                next = _queue.Dequeue();
            }
        }

        if (waiters != null)
        {
            foreach (var waiter in waiters)
            {
                waiter.TrySetResult(true);
            }
        }

        if (next == null)
        {
            return;
        }

        next()
            .ContinueWith(
                delegate
                {
                    ProcessQueue();
                },
                CancellationToken.None,
                TaskContinuationOptions.None,
                TaskScheduler.Default
            );
    }

    private static async Task RunJobAsync(Func<Task> job, TaskCompletionSource<bool> completion)
    {
        try
        {
            await job().ConfigureAwait(false);
            completion.TrySetResult(true);
        }
        catch (Exception error)
        {
            completion.TrySetException(error);
        }
    }
}
