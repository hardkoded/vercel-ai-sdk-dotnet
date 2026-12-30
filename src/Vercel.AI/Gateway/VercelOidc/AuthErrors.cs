// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Gateway.VercelOidc;

/// <summary>Maps to <c>AccessTokenMissingError</c> in <c>@vercel/oidc</c> <c>auth-errors.ts</c>.</summary>
internal sealed class AccessTokenMissingError : AiSdkException
{
    public AccessTokenMissingError()
        : base("No authentication found. Please log in with the Vercel CLI (vercel login).") { }
}

/// <summary>Maps to <c>RefreshAccessTokenFailedError</c> in <c>@vercel/oidc</c> <c>auth-errors.ts</c>.</summary>
internal sealed class RefreshAccessTokenFailedError : AiSdkException
{
    public RefreshAccessTokenFailedError(Exception? cause)
        : base("Failed to refresh authentication token.", cause!) { }

    public RefreshAccessTokenFailedError(string cause)
        : this(new InvalidOperationException(cause)) { }
}

/// <summary>Maps to <c>VercelAppTokenError</c> in <c>@vercel/oidc</c> <c>auth-errors.ts</c>.</summary>
internal sealed class VercelAppTokenError : AiSdkException
{
    public VercelAppTokenError(
        string message,
        string? code = null,
        int? status = null,
        double? retryAfterMs = null
    )
        : base(message)
    {
        Code = code;
        Status = status;
        RetryAfterMs = retryAfterMs;
    }

    /// <summary>The <c>error</c> code of the token endpoint, such as <c>invalid_client</c> or <c>rate_limited</c>.</summary>
    public string? Code { get; }

    /// <summary>The HTTP status of the token endpoint response.</summary>
    public int? Status { get; }

    /// <summary>The <c>Retry-After</c> time of the token endpoint response, in milliseconds.</summary>
    public double? RetryAfterMs { get; }
}
