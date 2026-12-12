// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Util;

/// <summary>A stream part could not be used. Maps to <c>InvalidStreamPartError</c>.</summary>
public sealed class InvalidStreamPartError : AiSdkError
{
    /// <summary>Marker for <see cref="IsInstance(object)"/>.</summary>
    public const string ErrorMarker = "vercel.ai.error.AI_InvalidStreamPartError";

    /// <summary>Creates the error for the offending stream part.</summary>
    public InvalidStreamPartError(LanguageModelStreamPart chunk, string message)
        : base("AI_InvalidStreamPartError", message)
    {
        Chunk = chunk ?? throw new ArgumentNullException(nameof(chunk));
        SetMarker(ErrorMarker, true);
    }

    /// <summary>The stream part that could not be used.</summary>
    public LanguageModelStreamPart Chunk { get; }

    /// <summary>Returns whether <paramref name="error"/> carries this error's marker.</summary>
    public static new bool IsInstance(object? error)
    {
        return HasMarker(error, ErrorMarker);
    }
}
