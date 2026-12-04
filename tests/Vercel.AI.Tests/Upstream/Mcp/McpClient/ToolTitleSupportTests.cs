// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.Upstream.Mcp.McpClient;

/// <summary>Port of <c>mcp-client.test.ts</c> &gt; <c>MCPClient</c> &gt; <c>tool title support</c>.</summary>
public sealed class ToolTitleSupportTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient > tool title support::should use top-level title when provided (MCP spec-compliant)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseTopLevelTitleWhenProvidedMcpSpecCompliant()
    {
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport
            {
                ToolsJson =
                    "[{\"name\":\"titled-tool\",\"title\":\"My Tool Title\",\"description\":\"d\",\"inputSchema\":{\"type\":\"object\",\"properties\":{}}}]",
            }
        );

        var tool = Assert.Single(await client.ListToolsAsync());
        Assert.Equal("My Tool Title", tool.Title);
        var metadata = tool.Metadata!;
        Assert.Equal(3, metadata.Count);
        Assert.Equal("ai-sdk-mcp-client", metadata["clientName"].GetString());
        Assert.Equal("titled-tool", metadata["toolName"].GetString());
        Assert.Equal("My Tool Title", metadata["title"].GetString());
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient > tool title support::should fallback to annotations.title for backward compatibility",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldFallbackToAnnotationsTitleForBackwardCompatibility()
    {
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport
            {
                ToolsJson =
                    "[{\"name\":\"annotated-tool\",\"description\":\"d\",\"inputSchema\":{\"type\":\"object\",\"properties\":{}},\"annotations\":{\"title\":\"Annotation Title\"}}]",
            }
        );

        var tool = Assert.Single(await client.ListToolsAsync());
        Assert.Equal("Annotation Title", tool.Title);
        var metadata = tool.Metadata!;
        Assert.Equal("Annotation Title", metadata["title"].GetString());
        Assert.Equal("annotated-tool", metadata["toolName"].GetString());
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient > tool title support::should prefer top-level title over annotations.title when both present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreferTopLevelTitleOverAnnotationsTitleWhenBothPresent()
    {
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport
            {
                ToolsJson =
                    "[{\"name\":\"dual-title-tool\",\"title\":\"Top Level Title\",\"description\":\"d\",\"inputSchema\":{\"type\":\"object\",\"properties\":{}},\"annotations\":{\"title\":\"Annotation Title\"}}]",
            }
        );

        var tool = Assert.Single(await client.ListToolsAsync());
        Assert.Equal("Top Level Title", tool.Title);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient > tool title support::should have undefined title when neither top-level nor annotations.title provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHaveUndefinedTitleWhenNeitherTopLevelNorAnnotationsTitleProvided()
    {
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport
            {
                ToolsJson =
                    "[{\"name\":\"no-title-tool\",\"description\":\"d\",\"inputSchema\":{\"type\":\"object\",\"properties\":{}}}]",
            }
        );

        var tool = Assert.Single(await client.ListToolsAsync());
        Assert.Null(tool.Title);
        var metadata = tool.Metadata!;
        Assert.Equal(2, metadata.Count);
        Assert.Equal("ai-sdk-mcp-client", metadata["clientName"].GetString());
        Assert.Equal("no-title-tool", metadata["toolName"].GetString());
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient > tool title support::should pass title through to typed tools with schemas",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPassTitleThroughToTypedToolsWithSchemas()
    {
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport
            {
                ToolsJson =
                    "[{\"name\":\"typed-titled-tool\",\"title\":\"Typed Tool Title\",\"description\":\"d\",\"inputSchema\":{\"type\":\"object\",\"properties\":{\"input\":{\"type\":\"string\"}}}}]",
            }
        );

        var tool = Assert.Single(
            await client.ListToolsAsync(
                new Dictionary<string, McpToolSchema>
                {
                    ["typed-titled-tool"] = new(
                        "{\"type\":\"object\",\"properties\":{\"input\":{\"type\":\"string\"}},\"required\":[\"input\"]}"
                    ),
                }
            )
        );
        Assert.Equal("Typed Tool Title", tool.Title);
        var metadata = tool.Metadata!;
        Assert.Equal(3, metadata.Count);
        Assert.Equal("ai-sdk-mcp-client", metadata["clientName"].GetString());
        Assert.Equal("typed-titled-tool", metadata["toolName"].GetString());
        Assert.Equal("Typed Tool Title", metadata["title"].GetString());
    }
}
