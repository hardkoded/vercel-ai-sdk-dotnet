// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.McpIndex;

/// <summary>Port of <c>index.test.ts</c> &gt; <c>MCPClientError export</c>.</summary>
public sealed class McpClientErrorExportTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/index.test.ts::MCPClientError export::should expose HTTP error metadata through the package entry point",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ShouldExposeHttpErrorMetadataThroughThePackageEntryPoint()
    {
        var error = new MCPClientError(
            message: "MCP request failed",
            code: -32000,
            statusCode: 503,
            url: "https://example.com/mcp",
            responseBody: "Service Unavailable"
        );

        Assert.True(MCPClientError.IsInstance(error));
        Assert.Equal(-32000, error.Code);
        Assert.Equal(503, error.StatusCode);
        Assert.Equal("https://example.com/mcp", error.Url);
        Assert.Equal("Service Unavailable", error.ResponseBody);
    }
}
