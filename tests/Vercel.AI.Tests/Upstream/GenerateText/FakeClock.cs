// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.GenerateText;

/// <summary>
/// A clock whose time moves only when a test advances it. Maps to vitest's <c>vi.useFakeTimers()</c> and
/// <c>vi.advanceTimersByTimeAsync</c>. Pass <see cref="Schedule"/> as <c>ScheduleTimeout</c> and use <see cref="DelayAsync"/>
/// where upstream uses <c>delay</c> or <c>setTimeout</c>. A test class that uses it goes in the <see cref="Collection"/>
/// collection, because <see cref="AdvanceAsync"/> waits for the thread pool to be quiet.
/// </summary>
internal sealed class FakeClock
{
    /// <summary>The xunit collection of the test classes that use this clock. It runs alone.</summary>
    public const string Collection = "FakeClock";

    // How long the thread pool must be quiet.
    private const int QuietMs = 60;

    // Bounds the wait when something that is not part of the test keeps the pool busy.
    private static readonly TimeSpan MaxSettle = TimeSpan.FromSeconds(2);

    private readonly object _gate = new();
    private readonly List<Entry> _entries = [];
    private long _sequence;

    /// <summary>The fake time in milliseconds.</summary>
    public long Now { get; private set; }

    /// <summary>Runs <paramref name="fire"/> when the fake time reaches now plus <paramref name="milliseconds"/>.</summary>
    public void Schedule(Action fire, int milliseconds)
    {
        lock (_gate)
        {
            _entries.Add(new Entry(Now + milliseconds, _sequence++, fire));
        }
    }

    /// <summary>Completes after <paramref name="milliseconds"/> of fake time. Cancels when the signal or the token aborts.</summary>
    public Task DelayAsync(
        int milliseconds,
        AbortSignal? signal = null,
        CancellationToken token = default
    )
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        signal?.AddAbortHandler(() => done.TrySetCanceled());
        token.Register(() => done.TrySetCanceled(token));
        Schedule(() => done.TrySetResult(), milliseconds);
        return done.Task;
    }

    /// <summary>
    /// Moves the fake time forward and runs every timer that falls due, in order, with a pause after each so the code under test
    /// can run and start its next timer. Maps to <c>vi.advanceTimersByTimeAsync</c>.
    /// </summary>
    public async Task AdvanceAsync(int milliseconds)
    {
        var target = Now + milliseconds;
        await SettleAsync();
        while (true)
        {
            Entry? next = null;
            lock (_gate)
            {
                foreach (var entry in _entries)
                {
                    if (
                        entry.At <= target
                        && (
                            next == null
                            || entry.At < next.At
                            || (entry.At == next.At && entry.Sequence < next.Sequence)
                        )
                    )
                    {
                        next = entry;
                    }
                }

                if (next == null)
                {
                    break;
                }

                _entries.Remove(next);
                Now = Math.Max(Now, next.At);
            }

            next.Fire();
            await SettleAsync();
        }

        Now = target;
        await SettleAsync();
    }

    /// <summary>
    /// Keeps advancing the fake time until <paramref name="task"/> completes, for code that can start a timer late on a
    /// busy machine. Stops after <paramref name="timeout"/> of real time.
    /// </summary>
    public async Task AdvanceUntilAsync(Task task, TimeSpan timeout)
    {
        var watch = Stopwatch.StartNew();
        while (!task.IsCompleted && watch.Elapsed < timeout)
        {
            await AdvanceAsync(100);
        }
    }

    // Lets the continuations that the last timer started run, like the microtask flush of advanceTimersByTimeAsync.
    // The code under test runs on the thread pool, so the clock waits until the pool has been quiet for a while: nothing is
    // queued and no work item ends. So a slow chain of continuations makes the wait longer instead of moving the clock too early.
    private static Task SettleAsync()
    {
        // Sleep, not Task.Delay, so the wait itself adds no work item.
        return Task.Factory.StartNew(
            () =>
            {
                var quiet = Stopwatch.StartNew();
                var total = Stopwatch.StartNew();
                var completed = ThreadPool.CompletedWorkItemCount;
                while (quiet.ElapsedMilliseconds < QuietMs && total.Elapsed < MaxSettle)
                {
                    Thread.Sleep(1);
                    var now = ThreadPool.CompletedWorkItemCount;
                    if (now != completed || ThreadPool.PendingWorkItemCount > 0)
                    {
                        completed = now;
                        quiet.Restart();
                    }
                }
            },
            CancellationToken.None,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default
        );
    }

    private sealed record Entry(long At, long Sequence, Action Fire);
}

/// <summary>Keeps other tests off the thread pool while a <see cref="FakeClock"/> waits for it to be quiet.</summary>
[CollectionDefinition(FakeClock.Collection, DisableParallelization = true)]
public sealed class FakeClockCollection;
