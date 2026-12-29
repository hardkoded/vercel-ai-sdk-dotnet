// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.McpIndex;

// C# has no test-d.ts. The method compiles the typed property use that the upstream type test checks.
// The catalog lists only *.test.ts files, so it carries no UpstreamTest attribute.
public sealed class McpIndexTests
{
    // index.test-d.ts > narrows unknown errors and exposes optional MCP error metadata
    [Fact]
    public void Narrows_unknown_errors_and_exposes_optional_MCP_error_metadata()
    {
        object error = new MCPClientError("MCP request failed");

        Assert.True(MCPClientError.IsInstance(error as Exception));
        var mcpError = Assert.IsType<MCPClientError>(error);
        int? code = mcpError.Code;
        int? statusCode = mcpError.StatusCode;
        string? url = mcpError.Url;
        string? responseBody = mcpError.ResponseBody;
        Assert.Null(code);
        Assert.Null(statusCode);
        Assert.Null(url);
        Assert.Null(responseBody);
    }
}
