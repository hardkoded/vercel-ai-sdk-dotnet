// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.Upstream.Mcp.McpApps;

/// <summary>Port of <c>mcp-apps.test.ts</c> &gt; <c>MCP Apps helpers</c>.</summary>
public sealed class McpAppsHelpersTests
{
    private const string Prefix = "packages/mcp/src/tool/mcp-apps.test.ts::MCP Apps helpers::";

    private static McpTool UiTool =>
        new("showDashboard")
        {
            Description = "Show dashboard",
            Meta = Meta(
                "{\"ui\":{\"resourceUri\":\"ui://ai-sdk-e2e/dashboard\",\"visibility\":[\"model\",\"app\"]}}"
            ),
        };

    private static McpTool AppOnlyTool =>
        new("refreshDashboardData")
        {
            Description = "Refresh dashboard data",
            Meta = Meta(
                "{\"ui\":{\"resourceUri\":\"ui://ai-sdk-e2e/dashboard\",\"visibility\":[\"app\"]}}"
            ),
        };

    private static McpTool PlainTool => new("plainTool") { Description = "Plain tool" };

    [Fact]
    [UpstreamTest(Prefix + "exports MCP Apps client capabilities", Coverage = UpstreamCoverage.Covered)]
    public void ExportsMcpAppsClientCapabilities()
    {
        var extensions = Assert.IsAssignableFrom<IReadOnlyDictionary<string, JsonElement>>(
            Vercel.AI.Mcp.McpApps.ClientCapabilities.Extensions
        );
        var extension = Assert.Single(extensions);
        Assert.Equal("io.modelcontextprotocol/ui", extension.Key);
        Assert.Equal(
            "{\"mimeTypes\":[\"text/html;profile=mcp-app\"]}",
            extension.Value.GetRawText()
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "reads normalized tool metadata", Coverage = UpstreamCoverage.Covered)]
    public void ReadsNormalizedToolMetadata()
    {
        var meta = Vercel.AI.Mcp.McpApps.GetMcpAppToolMeta(UiTool)!;

        Assert.Equal("ui://ai-sdk-e2e/dashboard", meta.ResourceUri);
        Assert.Equal(
            [McpAppToolVisibility.Model, McpAppToolVisibility.App],
            meta.Visibility
        );
        Assert.Empty(meta.AdditionalProperties!);
        Assert.Equal(
            "ui://ai-sdk-e2e/dashboard",
            Vercel.AI.Mcp.McpApps.GetMcpAppResourceUri(UiTool)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "supports the legacy flat resource URI metadata key",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SupportsTheLegacyFlatResourceUriMetadataKey()
    {
        var tool = new McpTool("legacy") { Meta = Meta("{\"ui/resourceUri\":\"ui://legacy/app\"}") };

        Assert.Equal("ui://legacy/app", Vercel.AI.Mcp.McpApps.GetMcpAppResourceUri(tool));
    }

    [Fact]
    [UpstreamTest(Prefix + "rejects invalid app resource URIs", Coverage = UpstreamCoverage.Covered)]
    public void RejectsInvalidAppResourceUris()
    {
        var tool = new McpTool("invalid")
        {
            Meta = Meta("{\"ui\":{\"resourceUri\":\"https://example.com/app.html\"}}"),
        };

        var error = Assert.Throws<MCPClientError>(() =>
            Vercel.AI.Mcp.McpApps.GetMcpAppResourceUri(tool)
        );
        Assert.Contains("Invalid MCP App resource URI", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "splits model-visible and app-visible tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SplitsModelVisibleAndAppVisibleTools()
    {
        var definitions = new McpListToolsResult([PlainTool, UiTool, AppOnlyTool], "next");

        var split = Vercel.AI.Mcp.McpApps.SplitMcpAppTools(definitions);

        Assert.Equal(["plainTool", "showDashboard"], split.ModelVisible.Tools.Select(t => t.Name));
        Assert.Equal(
            ["showDashboard", "refreshDashboardData"],
            split.AppVisible.Tools.Select(t => t.Name)
        );
        Assert.Equal("next", split.ModelVisible.NextCursor);
    }

    [Fact]
    [UpstreamTest(Prefix + "deduplicates app resource URIs", Coverage = UpstreamCoverage.Covered)]
    public void DeduplicatesAppResourceUris()
    {
        Assert.Equal(
            ["ui://ai-sdk-e2e/dashboard"],
            Vercel.AI.Mcp.McpApps.GetMcpAppResourceUris(
                new McpListToolsResult([PlainTool, UiTool, AppOnlyTool])
            )
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "reads text MCP App resources", Coverage = UpstreamCoverage.Covered)]
    public async Task ReadsTextMcpAppResources()
    {
        var transport = new McpAppsTransport
        {
            ResourceContents =
                "[{\"uri\":\"ui://ai-sdk-e2e/dashboard\",\"mimeType\":\"text/html;profile=mcp-app\",\"text\":\"<!doctype html><html></html>\",\"_meta\":{\"ui\":{\"prefersBorder\":true}}}]",
        };
        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions { Capabilities = Vercel.AI.Mcp.McpApps.ClientCapabilities }
        );

        var resource = await Vercel.AI.Mcp.McpApps.ReadMcpAppResourceAsync(
            client,
            "ui://ai-sdk-e2e/dashboard"
        );

        Assert.Equal("<!doctype html><html></html>", resource.Html);
        Assert.True(resource.Meta!.PrefersBorder);
        Assert.Null(resource.Meta.Csp);
        Assert.Null(resource.Meta.Permissions);
        Assert.Equal("text/html;profile=mcp-app", resource.MimeType);
        Assert.Equal("ui://ai-sdk-e2e/dashboard", resource.Uri);
        Assert.Contains("io.modelcontextprotocol/ui", transport.InitializeParameters);
    }

    [Fact]
    [UpstreamTest(Prefix + "reads blob MCP App resources", Coverage = UpstreamCoverage.Covered)]
    public void ReadsBlobMcpAppResources()
    {
        const string html = "<!doctype html><html>blob</html>";

        var resource = Vercel.AI.Mcp.McpApps.GetMcpAppResourceFromReadResult(
            "ui://ai-sdk-e2e/dashboard",
            new McpReadResourceResult(
                [
                    new McpResourceContents("ui://ai-sdk-e2e/dashboard")
                    {
                        MimeType = "text/html;profile=mcp-app",
                        Blob = Convert.ToBase64String(Encoding.UTF8.GetBytes(html)),
                    },
                ]
            )
        );

        Assert.Equal(html, resource.Html);
        Assert.Null(resource.Meta);
        Assert.Equal("text/html;profile=mcp-app", resource.MimeType);
        Assert.Equal("ui://ai-sdk-e2e/dashboard", resource.Uri);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "drops malformed and non-string _meta.ui fields",
        Coverage = UpstreamCoverage.Covered
    )]
    public void DropsMalformedAndNonStringMetaUiFields()
    {
        var resource = Vercel.AI.Mcp.McpApps.GetMcpAppResourceFromReadResult(
            "ui://ai-sdk-e2e/dashboard",
            new McpReadResourceResult(
                [
                    new McpResourceContents("ui://ai-sdk-e2e/dashboard")
                    {
                        MimeType = "text/html;profile=mcp-app",
                        Text = "<!doctype html>",
                        Meta = Meta(
                            "{\"ui\":{\"prefersBorder\":\"yes\",\"csp\":{\"connectDomains\":[\"https://ok.example\",42,null],\"resourceDomains\":\"not-an-array\",\"baseUriDomains\":[\"https://base.example\",false]},\"permissions\":\"nope\",\"extra\":\"kept\"}}"
                        ),
                    },
                ]
            )
        );

        var meta = resource.Meta!;
        Assert.Null(meta.PrefersBorder);
        Assert.Null(meta.Permissions);
        Assert.Equal("kept", meta.AdditionalProperties!["extra"].GetString());
        Assert.Equal(["https://ok.example"], meta.Csp!.ConnectDomains);
        Assert.Null(meta.Csp.ResourceDomains);
        Assert.Equal(["https://base.example"], meta.Csp.BaseUriDomains);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "calls app-visible tools through the MCP client",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task CallsAppVisibleToolsThroughTheMcpClient()
    {
        var transport = new McpAppsTransport
        {
            ToolsJson =
                "[{\"name\":\"refreshDashboardData\",\"description\":\"Refresh dashboard data\",\"inputSchema\":{\"type\":\"object\"},\"_meta\":{\"ui\":{\"resourceUri\":\"ui://ai-sdk-e2e/dashboard\",\"visibility\":[\"app\"]}}}]",
            ToolCallResult =
                "{\"content\":[{\"type\":\"text\",\"text\":\"Refreshed\"}],\"structuredContent\":{\"ok\":true}}",
        };
        var client = await Client.CreateAsync(transport);
        using var arguments = JsonDocument.Parse("{\"reason\":\"test\"}");

        var result = await client.CallToolAsync("refreshDashboardData", arguments.RootElement);

        Assert.Equal(
            "{\"content\":[{\"type\":\"text\",\"text\":\"Refreshed\"}],\"structuredContent\":{\"ok\":true},\"isError\":false}",
            result.GetRawText()
        );
    }

    private static Dictionary<string, JsonElement> Meta(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document
            .RootElement.EnumerateObject()
            .ToDictionary(p => p.Name, p => p.Value.Clone());
    }
}
