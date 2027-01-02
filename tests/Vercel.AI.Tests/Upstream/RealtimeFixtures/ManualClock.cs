// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Tests.Upstream.RealtimeFixtures;

/// <summary>The fake timers of <c>vi.useFakeTimers</c>: a scheduled callback runs when the clock advances.</summary>
internal sealed class ManualClock
{
    private readonly List<(TimeSpan Due, Action Callback)> _pending = [];
    private TimeSpan _now;

    public IDisposable Schedule(TimeSpan delay, Action callback)
    {
        (TimeSpan Due, Action Callback) entry;
        lock (_pending)
        {
            entry = (_now + delay, callback);
            _pending.Add(entry);
        }

        return new Handle(() =>
        {
            lock (_pending)
            {
                _pending.Remove(entry);
            }
        });
    }

    /// <summary><c>vi.advanceTimersByTimeAsync</c>: a timer that a callback schedules inside the window runs too.</summary>
    public Task AdvanceAsync(TimeSpan by)
    {
        TimeSpan target;
        lock (_pending)
        {
            target = _now + by;
        }

        while (true)
        {
            (TimeSpan Due, Action Callback) next;
            lock (_pending)
            {
                var due = _pending.Where(e => e.Due <= target).OrderBy(e => e.Due).ToList();
                if (due.Count == 0)
                {
                    _now = target;
                    return Task.CompletedTask;
                }

                next = due[0];
                _pending.Remove(next);
                _now = next.Due;
            }

            next.Callback();
        }
    }

    private sealed class Handle(Action dispose) : IDisposable
    {
        public void Dispose() => dispose();
    }
}
