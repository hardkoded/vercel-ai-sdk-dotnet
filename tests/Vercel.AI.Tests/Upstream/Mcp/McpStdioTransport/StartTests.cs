// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.McpStdioTransport;

public sealed class StartTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/mcp-stdio-transport.test.ts::StdioMCPTransport > start::should throw error if already started",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowErrorIfAlreadyStarted()
    {
        var windows = OperatingSystem.IsWindows();
        var options = new StdioMcpOptions(windows ? "ping" : "sleep")
        {
            Arguments = windows ? new[] { "-n", "60", "127.0.0.1" } : new[] { "60" },
        };
        using var transport = new StdioMcpTransport(options);
        await transport.StartAsync();

        await Assert.ThrowsAsync<MCPClientError>(() => transport.StartAsync());
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/mcp-stdio-transport.test.ts::StdioMCPTransport > start::should handle spawn errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleSpawnErrors()
    {
        Exception? reported = null;
        using var transport = new StdioMcpTransport(
            new StdioMcpOptions("definitely-not-a-real-command-xyz")
        )
        {
            OnError = error => reported = error,
        };

        var thrown = await Assert.ThrowsAnyAsync<Exception>(() => transport.StartAsync());

        Assert.NotNull(reported);
        Assert.Same(thrown, reported);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/mcp-stdio-transport.test.ts::StdioMCPTransport > start::should successfully start the transport",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ShouldSuccessfullyStartTheTransport()
    {
        var options = new StdioMcpOptions(HostPath()) { Arguments = new[] { "--version" } };
        var start = StdioMcpTransport.CreateStartInfo(options);
        Assert.True(start.RedirectStandardInput);
        Assert.True(start.RedirectStandardOutput);
        Assert.False(start.UseShellExecute);
        using var transport = StdioMcpTransport.Start(options);
        Assert.True(transport.ProcessId > 0);
    }

    private static string HostPath()
    {
        return System.Environment.ProcessPath!;
    }
}
