// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Util;

/// <summary>Why <see cref="RetryError"/> stopped retrying.</summary>
public enum RetryErrorReason
{
    /// <summary>The retry budget was spent.</summary>
    MaxRetriesExceeded,

    /// <summary>A later attempt failed with an error that must not be retried.</summary>
    ErrorNotRetryable,

    /// <summary>The call was aborted.</summary>
    Abort,
}

/// <summary>Retries were exhausted or stopped.</summary>
public sealed class RetryError : AiSdkError
{
    /// <summary>Marker for <see cref="IsInstance(object)"/>.</summary>
    public const string ErrorMarker = "vercel.ai.error.AI_RetryError";

    /// <summary>Creates the error.</summary>
    public RetryError(string message, RetryErrorReason reason, IReadOnlyList<object> errors)
        : base("AI_RetryError", message)
    {
        Reason = reason;
        Errors = errors ?? Array.Empty<object>();
        LastError = Errors.Count == 0 ? null : Errors[Errors.Count - 1];
        SetMarker(ErrorMarker, true);
    }

    /// <summary>Why retrying stopped.</summary>
    public RetryErrorReason Reason { get; }

    /// <summary>Errors from each attempt, in order.</summary>
    public IReadOnlyList<object> Errors { get; }

    /// <summary>Last attempt's error.</summary>
    public object? LastError { get; }

    /// <summary>Returns whether <paramref name="error"/> carries this error's marker.</summary>
    public static new bool IsInstance(object? error)
    {
        return HasMarker(error, ErrorMarker);
    }
}
