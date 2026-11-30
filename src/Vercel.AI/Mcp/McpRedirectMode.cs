// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Mcp;

/// <summary>How <see cref="SseMcpTransport"/> treats an HTTP redirect (upstream's <c>redirect: 'follow' | 'error'</c>).</summary>
public enum McpRedirectMode
{
    /// <summary>Reject a redirect with an <see cref="MCPClientError"/>. This is the default, like upstream.</summary>
    Error,

    /// <summary>Accept whatever the <see cref="HttpClient"/> does with a redirect.</summary>
    Follow,
}
