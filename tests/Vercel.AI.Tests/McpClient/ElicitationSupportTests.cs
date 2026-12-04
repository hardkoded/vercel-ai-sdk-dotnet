// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.McpClient;

public sealed class ElicitationSupportTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient > elicitation support::should handle elicitation requests from the server",
        Note = "Uses an in-memory transport instead of the mocked SSE transport. OnElicitationRequest takes no schema argument."
    )]
    public async Task Should_handle_elicitation_requests_from_the_server()
    {
        var transport = new McpClientTests.ScriptedTransport();
        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions
            {
                Capabilities = new McpClientCapabilities
                {
                    Elicitation = new McpElicitationCapability(),
                },
            }
        );
        McpElicitationRequest? received = null;
        client.OnElicitationRequest(request =>
        {
            received = request;
            return Task.FromResult(
                new McpElicitResult("accept")
                {
                    Content = new Dictionary<string, JsonElement>
                    {
                        ["name"] = JsonDocument.Parse("\"octocat\"").RootElement,
                    },
                }
            );
        });
        var requestedSchema =
            "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"}},\"required\":[\"name\"]}";

        transport.Receive(
            "{\"jsonrpc\":\"2.0\",\"id\":42,\"method\":\"elicitation/create\",\"params\":{\"message\":\"Please provide your GitHub username\",\"requestedSchema\":"
                + requestedSchema
                + "}}"
        );
        var response = await transport.NextSent();

        Assert.Equal("Please provide your GitHub username", received!.Message);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(requestedSchema),
                JsonNode.Parse(received.RequestedSchema.GetRawText())
            )
        );
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "{\"jsonrpc\":\"2.0\",\"id\":42,\"result\":{\"action\":\"accept\",\"content\":{\"name\":\"octocat\"}}}"
                ),
                JsonNode.Parse(response.GetRawText())
            )
        );
    }
}
