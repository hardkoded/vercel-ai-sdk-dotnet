// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.McpClient;

public sealed class PingSupportTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient > ping support::should respond to ping requests with an empty result per MCP spec",
        Note = "Uses an in-memory transport instead of the mocked SSE transport."
    )]
    public async Task Should_respond_to_ping_requests_with_an_empty_result_per_MCP_spec()
    {
        var transport = new McpClientTests.ScriptedTransport();
        await Client.CreateAsync(transport, new McpClientOptions());

        transport.Receive("{\"jsonrpc\":\"2.0\",\"id\":99,\"method\":\"ping\"}");
        var response = await transport.NextSent();

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse("{\"jsonrpc\":\"2.0\",\"id\":99,\"result\":{}}"),
                JsonNode.Parse(response.GetRawText())
            )
        );
    }
}
