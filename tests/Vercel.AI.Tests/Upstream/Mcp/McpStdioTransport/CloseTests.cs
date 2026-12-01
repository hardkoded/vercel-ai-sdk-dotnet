// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.McpStdioTransport;

public sealed class CloseTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/mcp-stdio-transport.test.ts::StdioMCPTransport > close::should close the transport successfully",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldCloseTheTransportSuccessfully()
    {
        var windows = OperatingSystem.IsWindows();
        var options = new StdioMcpOptions(windows ? "ping" : "sleep")
        {
            Arguments = windows ? new[] { "-n", "60", "127.0.0.1" } : new[] { "60" },
        };
        var closed = 0;
        using var transport = new StdioMcpTransport(options) { OnClose = () => closed++ };
        await transport.StartAsync();
        using var process = Process.GetProcessById(transport.ProcessId);
        Assert.False(process.HasExited);

        await transport.CloseAsync();

        Assert.True(process.WaitForExit(10000));
        Assert.Equal(1, closed);
    }
}
