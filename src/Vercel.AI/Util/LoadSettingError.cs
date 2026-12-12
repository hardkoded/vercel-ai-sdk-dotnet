// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Util;

/// <summary>A setting could not be loaded. Maps to <c>LoadSettingError</c>.</summary>
public sealed class LoadSettingError : AiSdkError
{
    /// <summary>Marker for <see cref="IsInstance(object)"/>.</summary>
    public const string ErrorMarker = "vercel.ai.error.AI_LoadSettingError";

    /// <summary>Creates the error with the given message.</summary>
    public LoadSettingError(string message)
        : base("AI_LoadSettingError", message)
    {
        SetMarker(ErrorMarker, true);
    }

    /// <summary>Returns whether <paramref name="error"/> carries this error's marker.</summary>
    public static new bool IsInstance(object? error)
    {
        return HasMarker(error, ErrorMarker);
    }
}
