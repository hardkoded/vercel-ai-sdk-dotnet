// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Util;

/// <summary>A response had no body. Maps to <c>EmptyResponseBodyError</c>.</summary>
public sealed class EmptyResponseBodyError : AiSdkError
{
    /// <summary>Marker for <see cref="IsInstance(object)"/>.</summary>
    public const string ErrorMarker = "vercel.ai.error.AI_EmptyResponseBodyError";

    /// <summary>Creates the error.</summary>
    /// <param name="message">The error message.</param>
    public EmptyResponseBodyError(string message = "Empty response body")
        : base("AI_EmptyResponseBodyError", message)
    {
        SetMarker(ErrorMarker, true);
    }

    /// <summary>Returns whether <paramref name="error"/> carries this error's marker.</summary>
    public static new bool IsInstance(object? error)
    {
        return HasMarker(error, ErrorMarker);
    }
}
