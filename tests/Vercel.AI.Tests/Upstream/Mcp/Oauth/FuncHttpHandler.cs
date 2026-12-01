// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

/// <summary>An <see cref="HttpMessageHandler"/> that answers from a function, like the custom <c>fetch</c> of upstream's transport tests.</summary>
internal sealed class FuncHttpHandler(
    Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler
) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    ) => handler(request, cancellationToken);
}
