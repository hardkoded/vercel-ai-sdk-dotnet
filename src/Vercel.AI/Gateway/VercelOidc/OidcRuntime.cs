// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Gateway.VercelOidc;

/// <summary>
/// The clock, randomness and timers that <c>@vercel/oidc</c> takes from JavaScript globals (<c>Date.now</c>,
/// <c>Math.random</c>, <c>setTimeout</c>, <c>AbortSignal.timeout</c>). Each has a test seam, as upstream's tests replace them.
/// </summary>
internal static class OidcRuntime
{
    private static readonly AsyncLocal<Func<long>?> s_now = new();
    private static readonly AsyncLocal<Func<double>?> s_random = new();
    private static readonly AsyncLocal<Func<TimeSpan, CancellationToken, Task>?> s_delay = new();
    private static readonly AsyncLocal<Func<TimeSpan, CancellationTokenSource>?> s_timeout = new();
    private static readonly Random s_sharedRandom = new();

    internal static Func<long>? NowOverride
    {
        get => s_now.Value;
        set => s_now.Value = value;
    }

    internal static Func<double>? RandomOverride
    {
        get => s_random.Value;
        set => s_random.Value = value;
    }

    internal static Func<TimeSpan, CancellationToken, Task>? DelayOverride
    {
        get => s_delay.Value;
        set => s_delay.Value = value;
    }

    internal static Func<TimeSpan, CancellationTokenSource>? TimeoutOverride
    {
        get => s_timeout.Value;
        set => s_timeout.Value = value;
    }

    /// <summary>Epoch milliseconds.</summary>
    public static long Now() =>
        NowOverride?.Invoke() ?? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    /// <summary>A number from 0 up to, but not including, 1.</summary>
    public static double NextRandom()
    {
        if (RandomOverride is { } random)
        {
            return random();
        }

        lock (s_sharedRandom)
        {
            return s_sharedRandom.NextDouble();
        }
    }

    public static Task Delay(TimeSpan delay, CancellationToken cancellationToken) =>
        DelayOverride?.Invoke(delay, cancellationToken) ?? Task.Delay(delay, cancellationToken);

    /// <summary>A source that cancels after <paramref name="timeout"/>. The caller disposes it.</summary>
    public static CancellationTokenSource Timeout(TimeSpan timeout) =>
        TimeoutOverride?.Invoke(timeout) ?? new CancellationTokenSource(timeout);
}
