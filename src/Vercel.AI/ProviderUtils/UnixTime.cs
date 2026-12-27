// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;

namespace Vercel.AI.ProviderUtils;

// Converts a provider's Unix time as a JavaScript Date does: a value out of range never throws while it is read.
internal static class UnixTime
{
    private const double MinMilliseconds = -62135596800000;
    private const double MaxMilliseconds = 253402300799999;

    // The largest time value of a JavaScript Date.
    private const double MaxDateMilliseconds = 8.64e15;

    // The Gregorian calendar repeats every 400 years, which is 146097 days.
    private const long CycleMilliseconds = 146097L * 86400000;

    // Null stands for upstream's Invalid Date, and also for a date outside DateTimeOffset's range.
    public static DateTimeOffset? FromSeconds(double? seconds) =>
        seconds is { } value
        && Math.Truncate(value * 1000) is var milliseconds
        && milliseconds >= MinMilliseconds
        && milliseconds <= MaxMilliseconds
            ? DateTimeOffset.FromUnixTimeMilliseconds((long)milliseconds)
            : null;

    // Date.prototype.toISOString. Null where JavaScript has an Invalid Date.
    public static string? ToIsoString(double milliseconds)
    {
        if (!(Math.Abs(milliseconds) <= MaxDateMilliseconds))
        {
            return null;
        }

        // Move into DateTimeOffset's range by whole cycles, then add their years back.
        var time = (long)Math.Truncate(milliseconds);
        var cycles = 0L;
        if (time < MinMilliseconds || time > MaxMilliseconds)
        {
            cycles = time / CycleMilliseconds;
            time %= CycleMilliseconds;
        }

        var date = DateTimeOffset.FromUnixTimeMilliseconds(time).UtcDateTime;
        var year = date.Year + (cycles * 400);
        var yearText = year is >= 0 and <= 9999
            ? year.ToString("0000", CultureInfo.InvariantCulture)
            : year.ToString("+000000;-000000", CultureInfo.InvariantCulture);
        return yearText + date.ToString("-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
    }
}
