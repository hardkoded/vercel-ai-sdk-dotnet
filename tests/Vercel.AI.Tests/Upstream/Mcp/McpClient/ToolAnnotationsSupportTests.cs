// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.Upstream.Mcp.McpClient;

/// <summary>Port of <c>mcp-client.test.ts</c> &gt; <c>MCPClient</c> &gt; <c>tool annotations support</c>.</summary>
public sealed class ToolAnnotationsSupportTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient > tool annotations support::should expose MCP tool annotations on dynamic and typed tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldExposeMcpToolAnnotationsOnDynamicAndTypedTools()
    {
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport
            {
                ToolsJson =
                    "[{\"name\":\"annotated-tool\",\"description\":\"A tool with behavioral annotations\",\"inputSchema\":{\"type\":\"object\",\"properties\":{}},\"annotations\":{\"title\":\"Annotated Tool\",\"readOnlyHint\":false,\"destructiveHint\":true,\"idempotentHint\":false,\"openWorldHint\":true}}]",
            }
        );

        var dynamicTools = await client.ListToolsAsync();
        var typedTools = await client.ListToolsAsync(
            new Dictionary<string, McpToolSchema>
            {
                ["annotated-tool"] = new("{\"type\":\"object\",\"properties\":{}}"),
            }
        );

        var metadata = Assert.Single(dynamicTools).Metadata!;
        Assert.Equal(4, metadata.Count);
        Assert.Equal("ai-sdk-mcp-client", metadata["clientName"].GetString());
        Assert.Equal("annotated-tool", metadata["toolName"].GetString());
        Assert.Equal("Annotated Tool", metadata["title"].GetString());
        Assert.Equal(
            "{\"title\":\"Annotated Tool\",\"readOnlyHint\":false,\"destructiveHint\":true,\"idempotentHint\":false,\"openWorldHint\":true}",
            metadata["annotations"].GetRawText()
        );
        Assert.Equal(
            metadata.Select(p => p.Key + p.Value.GetRawText()),
            Assert.Single(typedTools).Metadata!.Select(p => p.Key + p.Value.GetRawText())
        );
    }
}
