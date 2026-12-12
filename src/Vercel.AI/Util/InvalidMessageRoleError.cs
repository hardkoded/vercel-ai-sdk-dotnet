// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Util;

/// <summary>A message has a role outside <c>system</c>, <c>user</c>, <c>assistant</c>, and <c>tool</c>. Maps to <c>InvalidMessageRoleError</c>.</summary>
public sealed class InvalidMessageRoleError : AiSdkError
{
    /// <summary>Marker for <see cref="IsInstance(object)"/>.</summary>
    public const string ErrorMarker = "vercel.ai.error.AI_InvalidMessageRoleError";

    /// <summary>Creates the error for an invalid <paramref name="role"/>. The message defaults to the upstream text.</summary>
    public InvalidMessageRoleError(string role, string? message = null)
        : base(
            "AI_InvalidMessageRoleError",
            message
                ?? "Invalid message role: '"
                    + role
                    + "'. Must be one of: \"system\", \"user\", \"assistant\", \"tool\"."
        )
    {
        Role = role;
        SetMarker(ErrorMarker, true);
    }

    /// <summary>The invalid role.</summary>
    public string Role { get; }

    /// <summary>Returns whether <paramref name="error"/> carries this error's marker.</summary>
    public static new bool IsInstance(object? error)
    {
        return HasMarker(error, ErrorMarker);
    }
}
