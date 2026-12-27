// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Tests.Upstream.RealtimeFixtures;

/// <summary>
/// The microtask queue of JavaScript: a continuation that yields inside <see cref="Hold"/> waits for
/// <see cref="Release"/>. Without it, a continuation can run on another thread before the test reads the state that
/// upstream reads in the same synchronous turn.
/// </summary>
internal sealed class Microtasks : SynchronizationContext
{
    private readonly Queue<(SendOrPostCallback Callback, object? State)> _queued = new();
    private bool _released;

    public static Microtasks Hold(Action action)
    {
        var microtasks = new Microtasks();
        var previous = Current;
        SetSynchronizationContext(microtasks);
        try
        {
            action();
        }
        finally
        {
            SetSynchronizationContext(previous);
        }

        return microtasks;
    }

    public override void Post(SendOrPostCallback d, object? state)
    {
        lock (_queued)
        {
            if (!_released)
            {
                _queued.Enqueue((d, state));
                return;
            }
        }

        base.Post(d, state);
    }

    public void Release()
    {
        lock (_queued)
        {
            _released = true;
            while (_queued.TryDequeue(out var queued))
            {
                base.Post(queued.Callback, queued.State);
            }
        }
    }
}
