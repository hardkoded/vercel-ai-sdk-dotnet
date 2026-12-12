// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Util;

/// <summary>The provider generated no content. Maps to <c>NoContentGeneratedError</c>.</summary>
public sealed class NoContentGeneratedError : AiSdkError
{
    /// <summary>Marker for <see cref="IsInstance(object)"/>.</summary>
    public const string ErrorMarker = "vercel.ai.error.AI_NoContentGeneratedError";

    /// <summary>Creates the error. The message defaults to <c>No content generated.</c>.</summary>
    public NoContentGeneratedError(string? message = null)
        : base("AI_NoContentGeneratedError", message ?? "No content generated.")
    {
        SetMarker(ErrorMarker, true);
    }

    /// <summary>Returns whether <paramref name="error"/> carries this error's marker.</summary>
    public static new bool IsInstance(object? error)
    {
        return HasMarker(error, ErrorMarker);
    }
}
