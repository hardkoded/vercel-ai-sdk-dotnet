// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using Vercel.AI.Mcp;
using Vercel.AI.Tests;

namespace Vercel.AI.Tests.Upstream.Mcp.McpStdioTransport;

public sealed class MessageHandlingTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/mcp-stdio-transport.test.ts::StdioMCPTransport > message handling::should handle incoming messages correctly",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleIncomingMessagesCorrectly()
    {
        var input = new MemoryStream();
        var output = new MemoryStream(
            Encoding.UTF8.GetBytes(
                "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/message\",\"params\":{}}\n{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"ok\":true}}\n"
            )
        );
        var received = new List<string>();
        using var transport = new StdioMcpTransport(input, output)
        {
            OnMessage = message => received.Add(message.GetRawText()),
        };
        using var parameters = JsonDocument.Parse("{}");
        var result = await transport.CallAsync(
            "test",
            parameters.RootElement,
            CancellationToken.None
        );
        JsonAssert.Equal(result, "{\"ok\":true}");
        for (var attempt = 0; attempt < 100 && received.Count < 2; attempt++)
        {
            await Task.Delay(20);
        }

        Assert.Equal(
            new[]
            {
                "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/message\",\"params\":{}}",
                "{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"ok\":true}}",
            },
            received
        );
        Assert.Equal(
            "{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"test\",\"params\":{}}\n",
            Encoding.UTF8.GetString(input.ToArray())
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/mcp-stdio-transport.test.ts::StdioMCPTransport > message handling::should handle partial messages correctly",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ShouldHandlePartialMessagesCorrectly()
    {
        var message = "{\"jsonrpc\":\"2.0\",\"id\":\"1\",\"method\":\"test\",\"params\":{}}";
        var buffer = new McpNdjson.Buffer();
        buffer.Append(Encoding.UTF8.GetBytes(message.Substring(0, 10)));
        Assert.Null(buffer.ReadLine());
        buffer.Append(Encoding.UTF8.GetBytes(message.Substring(10) + "\n"));
        Assert.Equal(message, buffer.ReadLine());
    }
}
