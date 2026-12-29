// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Gateway.VercelCliExec;

/// <summary>Maps to <c>VercelCliError</c> in <c>@vercel/cli-exec</c> <c>errors.ts</c>.</summary>
internal sealed class VercelCliError : AiSdkException
{
    public VercelCliError(
        string code,
        string message,
        string? stderr = null,
        Exception? cause = null,
        int? exitCode = null
    )
        : base(message, cause!)
    {
        Code = code;
        Stderr = stderr;
        ExitCode = exitCode;
    }

    /// <summary>Stable machine-readable error code.</summary>
    public string Code { get; }

    /// <summary>Process exit code for non-zero exits, when available.</summary>
    public int? ExitCode { get; }

    /// <summary>Captured standard error of the failed process, when available.</summary>
    public string? Stderr { get; }
}
