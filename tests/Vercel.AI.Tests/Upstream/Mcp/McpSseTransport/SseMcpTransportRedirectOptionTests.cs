// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.McpSseTransport;

/// <summary>Upstream's <c>redirect: 'error'</c> shows up as an <see cref="MCPClientError"/> on a redirect response.</summary>
public sealed class SseMcpTransportRedirectOptionTests
{
    private const string EndpointEvent =
        "event: endpoint\ndata: http://localhost:3000/messages\n\n";

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-sse-transport.test.ts::SseMCPTransport > redirect option::should pass redirect: error to GET fetch on start()",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPassRedirectErrorToGetFetchOnStart()
    {
        var server = new SseTestServer();
        server.SseResponse = (_, _) => Task.FromResult(Redirect("http://localhost:3000/other"));
        using var client = new HttpClient(server);
        using var transport = new SseMcpTransport(
            client,
            new Uri("http://localhost:3000/sse"),
            redirect: McpRedirectMode.Error
        );

        var error = await Assert.ThrowsAsync<MCPClientError>(() => transport.StartAsync());
        Assert.Contains("Redirect not allowed", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-sse-transport.test.ts::SseMCPTransport > redirect option::should pass redirect: error to POST fetch on send()",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPassRedirectErrorToPostFetchOnSend()
    {
        var server = new SseTestServer();
        var controller = new TestResponseController();
        server.Controlled(controller);
        server.MessagesResponse = (_, _) =>
            Task.FromResult(Redirect("http://localhost:3000/other"));
        using var client = new HttpClient(server);
        using var transport = new SseMcpTransport(
            client,
            new Uri("http://localhost:3000/sse"),
            redirect: McpRedirectMode.Error
        );

        var connectTask = transport.StartAsync();
        controller.Write(EndpointEvent);
        await connectTask;

        using var document = JsonDocument.Parse(
            "{\"jsonrpc\":\"2.0\",\"method\":\"test\",\"params\":{},\"id\":\"1\"}"
        );
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            transport.SendAsync(document.RootElement)
        );
        Assert.Contains("Redirect not allowed", error.Message);

        await transport.CloseAsync();
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-sse-transport.test.ts::SseMCPTransport > redirect option::should default redirect to error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldDefaultRedirectToError()
    {
        var server = new SseTestServer();
        server.SseResponse = (_, _) => Task.FromResult(Redirect("http://localhost:3000/other"));
        using var client = new HttpClient(server);
        using var transport = new SseMcpTransport(client, new Uri("http://localhost:3000/sse"));

        var error = await Assert.ThrowsAsync<MCPClientError>(() => transport.StartAsync());
        Assert.Contains("Redirect not allowed", error.Message);
    }

    private static HttpResponseMessage Redirect(string location)
    {
        var response = new HttpResponseMessage(HttpStatusCode.Found);
        response.Headers.Location = new Uri(location);
        return response;
    }
}
