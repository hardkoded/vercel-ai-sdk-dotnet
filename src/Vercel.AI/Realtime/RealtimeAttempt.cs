// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI;

/// <summary>Cancellation and settlement belong to one connection attempt. Maps to <c>RealtimeAttempt</c>.</summary>
internal sealed class RealtimeAttempt(Func<TimeSpan, Action, IDisposable>? scheduleTimeout = null)
{
    private readonly object _gate = new();
    private readonly Dictionary<string, CancellationTokenSource> _timers = [];
    private readonly CancellationTokenSource _abort = new();
    private TaskCompletionSource<bool>? _settleClose;
    private TaskCompletionSource<bool>? _deferredSettle;
    private readonly HashSet<Exception> _reportedTransportErrors = [];

    /// <summary>Cancelled when the attempt retires. Maps to <c>abort.signal</c>.</summary>
    public CancellationToken AbortSignal => _abort.Token;

    /// <summary>Errors a transport already reported. Maps to <c>reportedTransportErrors</c>.</summary>
    public HashSet<Exception> ReportedTransportErrors => _reportedTransportErrors;

    /// <summary>The pending close, once begun. Maps to <c>closePromise</c>.</summary>
    public Task? ClosePromise { get; private set; }

    /// <summary>Whether the attempt is live. Maps to <c>active</c>.</summary>
    public bool Active { get; private set; } = true;

    /// <summary>Whether the provider reported readiness. Maps to <c>ready</c>.</summary>
    public bool Ready { get; set; }

    /// <summary>Whether a close began. Maps to <c>closing</c>.</summary>
    public bool Closing { get; private set; }

    /// <summary>Whether the transport began closing. Maps to <c>transportClosing</c>.</summary>
    public bool TransportClosing { get; set; }

    /// <summary>The error that ended the attempt. Maps to <c>cause</c>.</summary>
    public Exception? Cause { get; set; }

    /// <summary>Starts a named timer, replacing a running one. Maps to <c>timer</c>.</summary>
    public void Timer(string name, int durationMs, Action callback)
    {
        ClearTimer(name);
        var cts = new CancellationTokenSource();
        lock (_gate)
        {
            _timers[name] = cts;
        }

        void Elapsed()
        {
            lock (_gate)
            {
                if (_timers.TryGetValue(name, out var current) && current == cts)
                {
                    _timers.Remove(name);
                }
            }

            cts.Dispose();
            if (Active)
            {
                callback();
            }
        }

        if (scheduleTimeout != null)
        {
            var handle = scheduleTimeout(TimeSpan.FromMilliseconds(durationMs), Elapsed);
            cts.Token.Register(handle.Dispose);
            return;
        }

        _ = Task.Delay(durationMs, cts.Token)
            .ContinueWith(
                _ => Elapsed(),
                CancellationToken.None,
                TaskContinuationOptions.OnlyOnRanToCompletion,
                TaskScheduler.Default
            );
    }

    /// <summary>Stops a named timer. Maps to <c>clearTimer</c>.</summary>
    public void ClearTimer(string name)
    {
        CancellationTokenSource? cts;
        lock (_gate)
        {
            if (!_timers.TryGetValue(name, out cts))
            {
                return;
            }

            _timers.Remove(name);
        }

        cts.Cancel();
    }

    /// <summary>Marks the attempt as closing and returns the close promise. Maps to <c>beginClose</c>.</summary>
    public Task BeginClose()
    {
        Closing = true;
        lock (_gate)
        {
            if (ClosePromise == null)
            {
                _settleClose = new TaskCompletionSource<bool>(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                ClosePromise = _settleClose.Task;
            }

            return ClosePromise;
        }
    }

    /// <summary>
    /// Ends the attempt. Maps to <c>retire</c>. A caller that publishes state right after passes
    /// <paramref name="settleClose"/> false and calls <see cref="SettleClose"/> once it did: a JavaScript promise
    /// continuation never runs before the settling function returns, but a .NET one may.
    /// </summary>
    public void Retire(bool settleClose = true)
    {
        if (!Active)
        {
            return;
        }

        Active = false;
        try
        {
            _abort.Cancel();
        }
        catch (AggregateException) { }

        List<CancellationTokenSource> timers;
        TaskCompletionSource<bool>? settle;
        lock (_gate)
        {
            timers = [.. _timers.Values];
            _timers.Clear();
            settle = _settleClose;
            _settleClose = null;
        }

        foreach (var timer in timers)
        {
            timer.Cancel();
        }

        if (settleClose)
        {
            settle?.TrySetResult(true);
        }
        else
        {
            _deferredSettle = settle;
        }
    }

    /// <summary>Settles the close promise a deferred <see cref="Retire"/> held back.</summary>
    public void SettleClose()
    {
        var settle = _deferredSettle;
        _deferredSettle = null;
        settle?.TrySetResult(true);
    }
}
