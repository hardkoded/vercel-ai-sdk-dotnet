// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Mcp;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.Mcp.McpStdioTransport;

public sealed class DeserializeMessageTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/mcp-stdio-transport.test.ts::StdioMCPTransport > deserializeMessage::should reject payloads containing __proto__ (prototype pollution)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ShouldRejectPayloadsContainingProtoPrototypePollution()
    {
        var text = "{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"__proto__\":{\"polluted\":true}}}";
        var error = Assert.Throws<JsonParseException>(() => JsonRpcMessages.Parse(text));
        Assert.Contains(text, error.Message);
        Assert.Contains("Object contains forbidden prototype property", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/mcp-stdio-transport.test.ts::StdioMCPTransport > deserializeMessage::should reject payloads containing constructor.prototype",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ShouldRejectPayloadsContainingConstructorPrototype()
    {
        var text =
            "{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"constructor\":{\"prototype\":{\"polluted\":true}}}}";
        var error = Assert.Throws<JsonParseException>(() => JsonRpcMessages.Parse(text));
        Assert.Contains("Object contains forbidden prototype property", error.Message);
    }
}
