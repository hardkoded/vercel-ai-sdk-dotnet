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
        var entry = (Due: _now + delay, Callback: callback);
        lock (_pending)
        {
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

    public Task AdvanceAsync(TimeSpan by)
    {
        List<(TimeSpan Due, Action Callback)> due;
        lock (_pending)
        {
            _now += by;
            due = _pending.Where(e => e.Due <= _now).ToList();
            _pending.RemoveAll(e => e.Due <= _now);
        }

        foreach (var entry in due)
        {
            entry.Callback();
        }

        return Task.CompletedTask;
    }

    private sealed class Handle(Action dispose) : IDisposable
    {
        public void Dispose() => dispose();
    }
}
