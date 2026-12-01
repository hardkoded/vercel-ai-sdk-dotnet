// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Mcp;

/// <summary>An error occurred with the MCP client within the OAuth flow. Maps to <c>MCPClientOAuthError</c>.</summary>
public class MCPClientOAuthError : AiSdkException
{
    /// <summary>Creates the error.</summary>
    /// <param name="message">Error message.</param>
    /// <param name="cause">The cause. An <see cref="Exception"/> becomes the inner exception. An OAuth <c>error_uri</c> is kept as text.</param>
    /// <param name="name">Error name. Defaults to <c>MCPClientOAuthError</c>.</param>
    public MCPClientOAuthError(
        string message,
        object? cause = null,
        string name = "MCPClientOAuthError"
    )
        : base(message, cause as Exception ?? null!)
    {
        Name = name;
        Cause = cause;
    }

    /// <summary>Error name.</summary>
    public string Name { get; }

    /// <summary>The cause as given, such as an inner exception or an OAuth <c>error_uri</c>.</summary>
    public object? Cause { get; }

    /// <summary>Returns whether <paramref name="error"/> is an <see cref="MCPClientOAuthError"/>.</summary>
    public static bool IsInstance(Exception? error) => error is MCPClientOAuthError;
}

/// <summary>OAuth <c>server_error</c>.</summary>
public class ServerError : MCPClientOAuthError
{
    /// <summary>OAuth error code.</summary>
    public const string ErrorCode = "server_error";

    /// <summary>Creates the error.</summary>
    public ServerError(string message, object? cause = null)
        : base(message, cause, "ServerError") { }
}

/// <summary>OAuth <c>invalid_client</c>.</summary>
public class InvalidClientError : MCPClientOAuthError
{
    /// <summary>OAuth error code.</summary>
    public const string ErrorCode = "invalid_client";

    /// <summary>Creates the error.</summary>
    public InvalidClientError(string message, object? cause = null)
        : base(message, cause, "InvalidClientError") { }
}

/// <summary>OAuth <c>invalid_grant</c>.</summary>
public class InvalidGrantError : MCPClientOAuthError
{
    /// <summary>OAuth error code.</summary>
    public const string ErrorCode = "invalid_grant";

    /// <summary>Creates the error.</summary>
    public InvalidGrantError(string message, object? cause = null)
        : base(message, cause, "InvalidGrantError") { }
}

/// <summary>OAuth <c>unauthorized_client</c>.</summary>
public class UnauthorizedClientError : MCPClientOAuthError
{
    /// <summary>OAuth error code.</summary>
    public const string ErrorCode = "unauthorized_client";

    /// <summary>Creates the error.</summary>
    public UnauthorizedClientError(string message, object? cause = null)
        : base(message, cause, "UnauthorizedClientError") { }
}

/// <summary>The authorization server does not match the one that issued the stored credentials.</summary>
public sealed class AuthorizationServerMismatchError : MCPClientOAuthError
{
    /// <summary>Error code.</summary>
    public const string ErrorCode = "authorization_server_mismatch";

    /// <summary>Creates the error.</summary>
    public AuthorizationServerMismatchError(string message, object? cause = null)
        : base(message, cause, "AuthorizationServerMismatchError") { }

    /// <summary>Returns whether <paramref name="error"/> is an <see cref="AuthorizationServerMismatchError"/>.</summary>
    public static new bool IsInstance(Exception? error) =>
        error is AuthorizationServerMismatchError;
}

/// <summary>Maps an OAuth <c>error</c> code to its error type. Maps to <c>OAUTH_ERRORS</c>.</summary>
public static class OAuthErrors
{
    /// <summary>Creates the error for <paramref name="code"/>, or a <see cref="ServerError"/> for an unknown code.</summary>
    public static MCPClientOAuthError Create(string code, string message, object? cause)
    {
        switch (code)
        {
            case InvalidClientError.ErrorCode:
                return new InvalidClientError(message, cause);
            case InvalidGrantError.ErrorCode:
                return new InvalidGrantError(message, cause);
            case UnauthorizedClientError.ErrorCode:
                return new UnauthorizedClientError(message, cause);
            default:
                return new ServerError(message, cause);
        }
    }
}
