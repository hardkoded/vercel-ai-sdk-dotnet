// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.McpHttpTransport;

/// <summary>Upstream's <c>redirect: 'error'</c> shows up as an <see cref="MCPClientError"/> on a redirect response.</summary>
public sealed class HttpMcpTransportRedirectOptionTests
{
    private const string Prefix =
        "packages/mcp/src/tool/mcp-http-transport.test.ts::HttpMCPTransport > redirect option::";

    private const string NoFollowNote =
        "Upstream asserts that fetch receives redirect: error. The transport cannot configure the HttpClient handler, so the test checks that a redirect response is rejected, not that the sender refuses to follow it.";

    private static HttpResponseMessage Redirect() =>
        new(HttpStatusCode.Found)
        {
            Headers = { Location = new Uri("http://localhost:4000/other") },
        };

    [Fact]
    [UpstreamTest(
        Prefix + "should pass redirect: error to POST fetch on send()",
        Coverage = UpstreamCoverage.Partial,
        Note = NoFollowNote
    )]
    public async Task Should_pass_redirect_error_to_POST_fetch_on_send()
    {
        var server = new HttpTestServer();
        server.Respond(callNumber =>
            callNumber == 0
                ? HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty)
                : Redirect()
        );
        using var transport = new HttpMcpTransport(
            new HttpClient(server),
            new Uri(HttpTestServer.Url),
            redirect: McpRedirectMode.Error
        );

        await transport.StartAsync();
        using var document = JsonDocument.Parse(
            "{\"jsonrpc\":\"2.0\",\"method\":\"initialize\",\"id\":1,\"params\":{}}"
        );

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            transport.SendAsync(document.RootElement)
        );
        Assert.Contains("Redirect not allowed", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass redirect: error to GET fetch on start()",
        Coverage = UpstreamCoverage.Partial,
        Note = NoFollowNote
    )]
    public async Task Should_pass_redirect_error_to_GET_fetch_on_start()
    {
        var server = new HttpTestServer();
        server.Respond(_ => Redirect());
        using var transport = new HttpMcpTransport(
            new HttpClient(server),
            new Uri(HttpTestServer.Url),
            redirect: McpRedirectMode.Error
        );
        MCPClientError? captured = null;
        transport.OnError = error => captured = error as MCPClientError;

        await transport.StartAsync();
        for (var attempt = 0; attempt < 500 && captured == null; attempt++)
        {
            await Task.Delay(10);
        }

        Assert.Equal("GET", server.Calls[0].Method);
        Assert.Contains("Redirect not allowed", captured!.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should default redirect to error",
        Coverage = UpstreamCoverage.Partial,
        Note = NoFollowNote
    )]
    public async Task Should_default_redirect_to_error()
    {
        var server = new HttpTestServer();
        server.Respond(_ => Redirect());
        using var transport = new HttpMcpTransport(
            new HttpClient(server),
            new Uri(HttpTestServer.Url)
        );
        MCPClientError? captured = null;
        transport.OnError = error => captured = error as MCPClientError;

        await transport.StartAsync();
        for (var attempt = 0; attempt < 500 && captured == null; attempt++)
        {
            await Task.Delay(10);
        }

        Assert.Equal("GET", server.Calls[0].Method);
        Assert.Contains("Redirect not allowed", captured!.Message);
    }
}
