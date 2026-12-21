// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Mcp;
using Vercel.AI.Prompt;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.Upstream.Mcp.McpClient;

/// <summary>Port of <c>mcp-client.test.ts</c> &gt; <c>MCPClient</c>.</summary>
public sealed class McpClientTests
{
    private const string ImageData =
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8DwHwAFBQIAX8jx0gAAAABJRU5ErkJggg==";

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should convert MCP image content to AI SDK format via toModelOutput",
        Coverage = UpstreamCoverage.Covered,
        Note = "Tool.Execute returns the MCP result as JSON text; ToModelOutput parses that representation before applying the upstream conversion."
    )]
    public async Task ShouldConvertMcpImageContentToAiSdkFormatViaToModelOutput()
    {
        var output =
            $"{{\"content\":[{{\"type\":\"image\",\"data\":\"{ImageData}\",\"mimeType\":\"image/png\"}}],\"isError\":false}}";
        var tools = await Client.ListToolsAsync(
            new MockMcpTransport("get-image", "Returns an image", output)
        );
        var tool = Assert.Single(tools);
        using var input = JsonDocument.Parse("{}");

        Assert.Equal(output, await tool.Execute!(input.RootElement, CancellationToken.None));

        var result = Assert.IsType<ContentToolModelOutput>(
            tool.ToModelOutput!(new ToolModelOutputCall("1", input.RootElement, output))
        );
        var file = Assert.IsType<FileToolModelContentPart>(Assert.Single(result.Value));
        Assert.Equal("file", file.Type);
        Assert.Equal("image/png", file.MediaType);
        Assert.Equal("data", file.Data.Type);
        Assert.Equal(ImageData, file.Data.TextData);
        Assert.Null(file.FileName);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should convert MCP text content to AI SDK format via toModelOutput",
        Coverage = UpstreamCoverage.Covered,
        Note = "Tool.Execute returns the MCP result as JSON text; ToModelOutput parses that representation before applying the upstream conversion."
    )]
    public async Task ShouldConvertMcpTextContentToAiSdkFormatViaToModelOutput()
    {
        const string output =
            "{\"content\":[{\"type\":\"text\",\"text\":\"Hello world\"}],\"isError\":false}";
        var tools = await Client.ListToolsAsync(
            new MockMcpTransport("get-text", "Returns text", output)
        );
        var tool = Assert.Single(tools);
        using var input = JsonDocument.Parse("{}");

        Assert.Equal(output, await tool.Execute!(input.RootElement, CancellationToken.None));

        var result = Assert.IsType<ContentToolModelOutput>(
            tool.ToModelOutput!(new ToolModelOutputCall("1", input.RootElement, output))
        );
        var text = Assert.Single(result.Value);
        Assert.Equal("text", text.Type);
        Assert.Equal("Hello world", text.Text);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should convert mixed MCP content to AI SDK format via toModelOutput",
        Coverage = UpstreamCoverage.Covered,
        Note = "Tool.Execute returns the MCP result as JSON text; ToModelOutput parses that representation before applying the upstream conversion."
    )]
    public async Task ShouldConvertMixedMcpContentToAiSdkFormatViaToModelOutput()
    {
        const string output =
            "{\"content\":[{\"type\":\"text\",\"text\":\"Here is an image:\"},{\"type\":\"image\",\"data\":\"aGVsbG8=\",\"mimeType\":\"image/png\"}],\"isError\":false}";
        var tools = await Client.ListToolsAsync(
            new MockMcpTransport("get-mixed", "Returns mixed content", output)
        );
        var tool = Assert.Single(tools);
        using var input = JsonDocument.Parse("{}");

        Assert.Equal(output, await tool.Execute!(input.RootElement, CancellationToken.None));

        var result = Assert.IsType<ContentToolModelOutput>(
            tool.ToModelOutput!(new ToolModelOutputCall("1", input.RootElement, output))
        );
        Assert.Collection(
            result.Value,
            text =>
            {
                Assert.Equal("text", text.Type);
                Assert.Equal("Here is an image:", text.Text);
            },
            part =>
            {
                var file = Assert.IsType<FileToolModelContentPart>(part);
                Assert.Equal("file", file.Type);
                Assert.Equal("image/png", file.MediaType);
                Assert.Equal("data", file.Data.Type);
                Assert.Equal("aGVsbG8=", file.Data.TextData);
                Assert.Null(file.FileName);
            }
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should fallback to JSON for unknown content types via toModelOutput",
        Coverage = UpstreamCoverage.Covered,
        Note = "Tool.Execute returns the MCP result as JSON text; ToModelOutput parses that representation before applying the upstream conversion."
    )]
    public async Task ShouldFallbackToJsonForUnknownContentTypesViaToModelOutput()
    {
        const string output =
            "{\"content\":[{\"type\":\"custom\",\"data\":{\"foo\":\"bar\"}}],\"isError\":false}";
        var tools = await Client.ListToolsAsync(
            new MockMcpTransport("get-unknown", "Returns unknown content", output)
        );
        var tool = Assert.Single(tools);
        using var input = JsonDocument.Parse("{}");

        Assert.Equal(output, await tool.Execute!(input.RootElement, CancellationToken.None));

        var result = Assert.IsType<ContentToolModelOutput>(
            tool.ToModelOutput!(new ToolModelOutputCall("1", input.RootElement, output))
        );
        var text = Assert.Single(result.Value);
        Assert.Equal("text", text.Type);
        Assert.Equal("{\"type\":\"custom\",\"data\":{\"foo\":\"bar\"}}", text.Text);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should fallback to JSON when result has no content array via toModelOutput",
        Coverage = UpstreamCoverage.Covered,
        Note = "Tool.Execute returns the MCP result as JSON text; ToModelOutput parses that representation before applying the upstream conversion."
    )]
    public async Task ShouldFallbackToJsonWhenResultHasNoContentArrayViaToModelOutput()
    {
        const string output = "{\"toolResult\":{\"value\":42},\"isError\":false}";
        var tools = await Client.ListToolsAsync(
            new MockMcpTransport("get-raw", "Returns raw result", output)
        );
        var tool = Assert.Single(tools);
        using var input = JsonDocument.Parse("{}");

        Assert.Equal(output, await tool.Execute!(input.RootElement, CancellationToken.None));

        var result = Assert.IsType<JsonToolModelOutput>(
            tool.ToModelOutput!(new ToolModelOutputCall("1", input.RootElement, output))
        );
        Assert.Equal(output, result.Value.GetRawText());
    }

    [Theory]
    [InlineData("\"Hello world\"", "text", "Hello world")]
    [InlineData("\"\"", "text", "")]
    [InlineData("7", "json", "7")]
    [InlineData("0", "json", "0")]
    [InlineData("true", "json", "true")]
    [InlineData("false", "json", "false")]
    [InlineData("null", "json", "null")]
    [InlineData(null, "json", "null")]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should convert non-object output $output via toModelOutput",
        Coverage = UpstreamCoverage.Covered,
        Note = "The output is the JSON text of the value, because Tool.Execute returns a JSON string. A null output stands for undefined."
    )]
    public async Task ShouldConvertNonObjectOutputViaToModelOutput(
        string? output,
        string expectedType,
        string expectedValue
    )
    {
        var tools = await Client.ListToolsAsync(new MockMcpTransport());
        var tool = Assert.Single(tools);

        var result = tool.ToModelOutput!(
            new ToolModelOutputCall("1", JsonDocument.Parse("{}").RootElement, output)
        );

        Assert.Equal(expectedType, result.Type);
        if (result is TextToolModelOutput text)
        {
            Assert.Equal(expectedValue, text.Value);
        }
        else
        {
            Assert.Equal(expectedValue, ((JsonToolModelOutput)result).Value.GetRawText());
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should convert a string returned by a wrapped MCP execute function",
        Coverage = UpstreamCoverage.Covered,
        Note = "The wrapper returns the JSON text of a string, as Tool.Execute returns JSON text, so the string is the original output."
    )]
    public async Task ShouldConvertAStringReturnedByAWrappedMcpExecuteFunction()
    {
        var tools = await Client.ListToolsAsync(new MockMcpTransport());
        var originalTool = Assert.Single(tools);
        using var input = JsonDocument.Parse("{}");
        var original = await originalTool.Execute!(input.RootElement, CancellationToken.None);

        // JSON.stringify(await originalTool.execute(...)) is a string that holds the JSON of the result.
        var wrappedOutput = JsonSerializer.Serialize(original);

        Assert.Equal(
            "{\"content\":[{\"type\":\"text\",\"text\":\"Mock tool call result\"}],\"isError\":false}",
            original
        );
        var result = originalTool.ToModelOutput!(
            new ToolModelOutputCall("1", input.RootElement, wrappedOutput)
        );
        Assert.Equal(original, Assert.IsType<TextToolModelOutput>(result).Value);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should not retry tool calls by default",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotRetryToolCallsByDefault()
    {
        var transport = new FailsFirstToolCallTransport(
            "transient-http",
            "{\"readOnlyHint\":true}"
        );
        var tools = await Client.ConnectAsync(transport);
        using var input = JsonDocument.Parse("{\"value\":\"test\"}");

        await Assert.ThrowsAsync<MCPClientError>(() =>
            tools[0].Execute!(input.RootElement, CancellationToken.None)
        );
        Assert.Equal(1, transport.ToolCallAttempts);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should retry transient HTTP tool call failures when maxRetries is configured",
        Coverage = UpstreamCoverage.Covered,
        Note = "Waits the real 2000 ms backoff instead of advancing fake timers. Tool.Execute returns the result as JSON text."
    )]
    public async Task ShouldRetryTransientHttpToolCallFailuresWhenMaxRetriesIsConfigured()
    {
        var transport = new FailsFirstToolCallTransport(
            "transient-http",
            "{\"readOnlyHint\":true}"
        );
        var tools = await Client.ConnectAsync(transport, new McpClientOptions { MaxRetries = 1 });
        using var input = JsonDocument.Parse("{\"value\":\"test\"}");

        var result = await tools[0].Execute!(input.RootElement, CancellationToken.None);

        Assert.Equal(
            "{\"content\":[{\"type\":\"text\",\"text\":\"retried successfully\"}],\"isError\":false}",
            result
        );
        Assert.Equal(2, transport.ToolCallAttempts);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should retry network-style tool call failures when maxRetries is configured",
        Coverage = UpstreamCoverage.Covered,
        Note = "A SocketException with ConnectionReset stands for the ECONNRESET code. Waits the real 2000 ms backoff."
    )]
    public async Task ShouldRetryNetworkStyleToolCallFailuresWhenMaxRetriesIsConfigured()
    {
        var transport = new FailsFirstToolCallTransport("network", "{\"idempotentHint\":true}");
        var tools = await Client.ConnectAsync(transport, new McpClientOptions { MaxRetries = 1 });
        using var input = JsonDocument.Parse("{\"value\":\"test\"}");

        var result = await tools[0].Execute!(input.RootElement, CancellationToken.None);

        using var parsed = JsonDocument.Parse(result);
        Assert.Equal(
            "retried successfully",
            parsed.RootElement.GetProperty("content")[0].GetProperty("text").GetString()
        );
        Assert.False(parsed.RootElement.GetProperty("isError").GetBoolean());
        Assert.Equal(2, transport.ToolCallAttempts);
    }

    [Theory]
    [InlineData("transient-http", null, "temporary overload")]
    [InlineData("network", null, "")]
    [InlineData(
        "transient-http",
        "{\"readOnlyHint\":false,\"idempotentHint\":false}",
        "temporary overload"
    )]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should not resend a tool call that may have run after %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2e0941ac9a7aca35915eae0d22ede6b315cede9c",
        Note = "Parameterized over an HTTP 503, a connection reset and false annotations. A SocketException with ConnectionReset stands for the ECONNRESET code."
    )]
    public async Task ShouldNotResendAToolCallThatMayHaveRunAfter(
        string failure,
        string? annotations,
        string message
    )
    {
        var transport = new FailsFirstToolCallTransport(failure, annotations);
        var tools = await Client.ConnectAsync(transport, new McpClientOptions { MaxRetries = 2 });
        using var input = JsonDocument.Parse("{\"value\":\"test\"}");

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            tools[0].Execute!(input.RootElement, CancellationToken.None)
        );
        if (message.Length > 0)
        {
            Assert.Contains(message, error.Message);
        }

        Assert.Equal(1, transport.ToolCallAttempts);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should not retry a read-only tool based on a nested error code alone",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2e0941ac9a7aca35915eae0d22ede6b315cede9c",
        Note = "An HttpRequestException with a SocketException cause stands for TypeError with cause.code."
    )]
    public async Task ShouldNotRetryAReadOnlyToolBasedOnANestedErrorCodeAlone()
    {
        var transport = new FailsFirstToolCallTransport(
            "nested-connection-refused",
            "{\"readOnlyHint\":true}"
        );
        var tools = await Client.ConnectAsync(transport, new McpClientOptions { MaxRetries = 1 });
        using var input = JsonDocument.Parse("{\"value\":\"test\"}");

        var error = await Assert.ThrowsAsync<System.Net.Http.HttpRequestException>(() =>
            tools[0].Execute!(input.RootElement, CancellationToken.None)
        );
        Assert.Contains("fetch failed", error.Message);
        Assert.Equal(1, transport.ToolCallAttempts);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should retry a tool call without annotations when the connection was refused",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2e0941ac9a7aca35915eae0d22ede6b315cede9c",
        Note = "Waits the real 2000 ms backoff instead of advancing fake timers."
    )]
    public async Task ShouldRetryAToolCallWithoutAnnotationsWhenTheConnectionWasRefused()
    {
        var transport = new FailsFirstToolCallTransport("connection-refused");
        var tools = await Client.ConnectAsync(transport, new McpClientOptions { MaxRetries = 1 });
        using var input = JsonDocument.Parse("{\"value\":\"test\"}");

        var result = await tools[0].Execute!(input.RootElement, CancellationToken.None);

        using var parsed = JsonDocument.Parse(result);
        Assert.Equal(
            "retried successfully",
            parsed.RootElement.GetProperty("content")[0].GetProperty("text").GetString()
        );
        Assert.Equal(2, transport.ToolCallAttempts);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should not resend a direct callTool request that may have run",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2e0941ac9a7aca35915eae0d22ede6b315cede9c"
    )]
    public async Task ShouldNotResendADirectCallToolRequestThatMayHaveRun()
    {
        var transport = new FailsFirstToolCallTransport(
            "transient-http",
            "{\"readOnlyHint\":true}"
        );
        var client = await Client.CreateAsync(transport, new McpClientOptions { MaxRetries = 2 });
        await client.ListToolsAsync();
        using var input = JsonDocument.Parse("{\"value\":\"test\"}");

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.CallToolAsync("retry-tool", input.RootElement)
        );
        Assert.Equal(503, error.StatusCode);
        Assert.Equal(1, transport.ToolCallAttempts);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should retry a direct callTool request when the connection was refused",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2e0941ac9a7aca35915eae0d22ede6b315cede9c",
        Note = "Waits the real 2000 ms backoff instead of advancing fake timers."
    )]
    public async Task ShouldRetryADirectCallToolRequestWhenTheConnectionWasRefused()
    {
        var transport = new FailsFirstToolCallTransport("connection-refused");
        var client = await Client.CreateAsync(transport, new McpClientOptions { MaxRetries = 1 });
        using var input = JsonDocument.Parse("{\"value\":\"test\"}");

        var result = await client.CallToolAsync("retry-tool", input.RootElement);

        Assert.Equal(
            "retried successfully",
            result.GetProperty("content")[0].GetProperty("text").GetString()
        );
        Assert.Equal(2, transport.ToolCallAttempts);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should not retry HTTP status codes outside the default retry list",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotRetryHttpStatusCodesOutsideTheDefaultRetryList()
    {
        var transport = new FailsFirstToolCallTransport("unlisted-http", "{\"readOnlyHint\":true}");
        var tools = await Client.ConnectAsync(transport, new McpClientOptions { MaxRetries = 2 });
        using var input = JsonDocument.Parse("{\"value\":\"test\"}");

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            tools[0].Execute!(input.RootElement, CancellationToken.None)
        );
        Assert.Equal(418, error.StatusCode);
        Assert.Equal(1, transport.ToolCallAttempts);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should not retry invalid argument JSON-RPC errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotRetryInvalidArgumentJsonRpcErrors()
    {
        var transport = new FailsFirstToolCallTransport(
            "invalid-params",
            "{\"readOnlyHint\":true}"
        );
        var tools = await Client.ConnectAsync(transport, new McpClientOptions { MaxRetries = 2 });
        using var input = JsonDocument.Parse("{\"value\":\"test\"}");

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            tools[0].Execute!(input.RootElement, CancellationToken.None)
        );
        Assert.Equal(-32602, error.Code);
        Assert.Equal(1, transport.ToolCallAttempts);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should not retry auth failures",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotRetryAuthFailures()
    {
        var transport = new FailsFirstToolCallTransport("auth", "{\"readOnlyHint\":true}");
        var tools = await Client.ConnectAsync(transport, new McpClientOptions { MaxRetries = 2 });
        using var input = JsonDocument.Parse("{\"value\":\"test\"}");

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            tools[0].Execute!(input.RootElement, CancellationToken.None)
        );
        Assert.Equal(401, error.StatusCode);
        Assert.Equal(1, transport.ToolCallAttempts);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should not retry successful MCP tool results with isError",
        Coverage = UpstreamCoverage.Covered,
        Note = "Tool.Execute returns the result as JSON text."
    )]
    public async Task ShouldNotRetrySuccessfulMcpToolResultsWithIsError()
    {
        var transport = new FailsFirstToolCallTransport(
            "tool-result-error",
            "{\"readOnlyHint\":true}"
        );
        var tools = await Client.ConnectAsync(transport, new McpClientOptions { MaxRetries = 2 });
        using var input = JsonDocument.Parse("{\"value\":\"test\"}");

        var result = await tools[0].Execute!(input.RootElement, CancellationToken.None);

        Assert.Equal(
            "{\"content\":[{\"type\":\"text\",\"text\":\"tool-level error\"}],\"isError\":true}",
            result
        );
        Assert.Equal(1, transport.ToolCallAttempts);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should normalize structured tool results that omit content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNormalizeStructuredToolResultsThatOmitContent()
    {
        const string structuredContent =
            "{\"products\":[{\"id\":\"gid://shopify/Product/1\",\"title\":\"Trail Shoes\"}]}";
        var client = await Client.CreateAsync(
            new ScriptedTransport(
                ("initialize", InitializeResult("2025-11-25")),
                ("tools/call", "{\"structuredContent\":" + structuredContent + "}")
            )
        );
        using var arguments = JsonDocument.Parse("{\"foo\":\"bar\"}");

        var result = await client.CallToolAsync("mock-tool", arguments.RootElement);

        using var expected = JsonDocument.Parse(
            "{\"content\":[{\"type\":\"text\",\"text\":"
                + JsonSerializer.Serialize(structuredContent)
                + "}],\"structuredContent\":"
                + structuredContent
                + ",\"isError\":false}"
        );
        Assert.Equal(expected.RootElement.GetRawText(), result.GetRawText());
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should return tools from all paginated tool list responses",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnToolsFromAllPaginatedToolListResponses()
    {
        var cursors = new List<string?>();
        var transport = new ScriptedTransport(
            (
                "initialize",
                "{\"protocolVersion\":\"2025-11-25\",\"serverInfo\":{\"name\":\"paginated-tools-server\",\"version\":\"1.0.0\"},\"capabilities\":{\"tools\":{}}}"
            ),
            ("tools/list", null)
        )
        {
            Handler = (method, parameters) =>
            {
                if (method != "tools/list")
                {
                    return null;
                }

                var cursor = parameters.TryGetProperty("cursor", out var value)
                    ? value.GetString()
                    : null;
                cursors.Add(cursor);
                return cursor is null
                    ? "{\"tools\":[{\"name\":\"first-page-tool\",\"inputSchema\":{\"type\":\"object\"}}],\"nextCursor\":\"second-page\"}"
                    : "{\"tools\":[{\"name\":\"second-page-tool\",\"inputSchema\":{\"type\":\"object\"}}]}";
            },
        };

        var tools = await Client.ConnectAsync(transport);

        Assert.Equal(["first-page-tool", "second-page-tool"], tools.Select(tool => tool.Name));
        Assert.Equal([null, "second-page"], cursors);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should reject a repeated tools pagination cursor",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f381816e312c0550bf5dd544693c2661ebd449f"
    )]
    public async Task ShouldRejectARepeatedToolsPaginationCursor()
    {
        var cursors = new List<string?>();
        var transport = new ScriptedTransport(
            (
                "initialize",
                "{\"protocolVersion\":\"2025-11-25\",\"serverInfo\":{\"name\":\"scripted-cursor-server\",\"version\":\"1.0.0\"},\"capabilities\":{\"tools\":{}}}"
            ),
            ("tools/list", null)
        )
        {
            Handler = (method, parameters) =>
            {
                if (method != "tools/list")
                {
                    return null;
                }

                cursors.Add(
                    parameters.TryGetProperty("cursor", out var value) ? value.GetString() : null
                );
                var page = cursors.Count;
                var next = "same-cursor";
                return "{\"tools\":[{\"name\":\"page-"
                    + page
                    + "-tool\",\"inputSchema\":{\"type\":\"object\"}}]"
                    + (next is null ? "" : ",\"nextCursor\":\"" + next + "\"")
                    + "}";
            },
        };

        var error = await Assert.ThrowsAsync<MCPClientError>(() => Client.ConnectAsync(transport));

        Assert.Contains("Repeated MCP tools pagination cursor", error.Message);
        Assert.Equal([null, "same-cursor"], cursors);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should reject a tools pagination cursor cycle",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f381816e312c0550bf5dd544693c2661ebd449f"
    )]
    public async Task ShouldRejectAToolsPaginationCursorCycle()
    {
        var cursors = new List<string?>();
        var transport = new ScriptedTransport(
            (
                "initialize",
                "{\"protocolVersion\":\"2025-11-25\",\"serverInfo\":{\"name\":\"scripted-cursor-server\",\"version\":\"1.0.0\"},\"capabilities\":{\"tools\":{}}}"
            ),
            ("tools/list", null)
        )
        {
            Handler = (method, parameters) =>
            {
                if (method != "tools/list")
                {
                    return null;
                }

                cursors.Add(
                    parameters.TryGetProperty("cursor", out var value) ? value.GetString() : null
                );
                var page = cursors.Count;
                var next = (
                    page <= 3
                        ? new[] { "first-cursor", "second-cursor", "first-cursor" }[page - 1]
                        : null
                );
                return "{\"tools\":[{\"name\":\"page-"
                    + page
                    + "-tool\",\"inputSchema\":{\"type\":\"object\"}}]"
                    + (next is null ? "" : ",\"nextCursor\":\"" + next + "\"")
                    + "}";
            },
        };

        var error = await Assert.ThrowsAsync<MCPClientError>(() => Client.ConnectAsync(transport));

        Assert.Contains("Repeated MCP tools pagination cursor", error.Message);
        Assert.Equal([null, "first-cursor", "second-cursor"], cursors);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should bound automatic tools pagination when the server never stops paginating",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f381816e312c0550bf5dd544693c2661ebd449f"
    )]
    public async Task ShouldBoundAutomaticToolsPaginationWhenTheServerNeverStopsPaginating()
    {
        var cursors = new List<string?>();
        var transport = new ScriptedTransport(
            (
                "initialize",
                "{\"protocolVersion\":\"2025-11-25\",\"serverInfo\":{\"name\":\"scripted-cursor-server\",\"version\":\"1.0.0\"},\"capabilities\":{\"tools\":{}}}"
            ),
            ("tools/list", null)
        )
        {
            Handler = (method, parameters) =>
            {
                if (method != "tools/list")
                {
                    return null;
                }

                cursors.Add(
                    parameters.TryGetProperty("cursor", out var value) ? value.GetString() : null
                );
                var page = cursors.Count;
                var next = "cursor-" + page;
                return "{\"tools\":[{\"name\":\"page-"
                    + page
                    + "-tool\",\"inputSchema\":{\"type\":\"object\"}}]"
                    + (next is null ? "" : ",\"nextCursor\":\"" + next + "\"")
                    + "}";
            },
        };

        var client = await Client.CreateAsync(transport);

        var error = await Assert.ThrowsAsync<MCPClientError>(() => client.ListToolsAsync());

        Assert.Contains("MCP tools pagination exceeded 100 pages", error.Message);
        Assert.Equal(100, cursors.Count);
        Assert.Equal(100, cursors.Distinct().Count());

        // Manual pagination stays unbounded because the caller drives it.
        var manual = await client.ListToolDefinitionsAsync("manual-cursor");
        Assert.Equal("page-101-tool", Assert.Single(manual.Tools).Name);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should throw if the server does not support any tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowIfTheServerDoesNotSupportAnyTools()
    {
        var transport = new ScriptedTransport(
            (
                "initialize",
                "{\"protocolVersion\":\"2025-11-25\",\"serverInfo\":{\"name\":\"mock-mcp-server\",\"version\":\"1.0.0\"},\"capabilities\":{\"resources\":{}}}"
            )
        );
        var client = await Client.CreateAsync(transport);

        await Assert.ThrowsAsync<MCPClientError>(() => client.ListToolsAsync());
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should throw if server sends invalid initialize result",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowIfServerSendsInvalidInitializeResult()
    {
        var transport = new ScriptedTransport(("initialize", "{}"));

        await Assert.ThrowsAsync<MCPClientError>(() => Client.CreateAsync(transport));
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should throw if server sends invalid protocol version",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowIfServerSendsInvalidProtocolVersion()
    {
        var transport = new ScriptedTransport(
            (
                "initialize",
                "{\"protocolVersion\":\"foo\",\"serverInfo\":{\"name\":\"mock-mcp-server\",\"version\":\"1.0.0\"},\"capabilities\":{}}"
            )
        );

        await Assert.ThrowsAsync<MCPClientError>(() => Client.CreateAsync(transport));
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should accept server responding with 2025-11-25 protocol version",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldAcceptServerRespondingWith20251125ProtocolVersion()
    {
        var transport = new ScriptedTransport(("initialize", InitializeResult("2025-11-25")));
        var client = await Client.CreateAsync(transport);

        var tools = await client.ListToolsAsync();

        Assert.NotNull(tools);
    }

    [Theory]
    [InlineData("2025-06-18")]
    [InlineData("2025-03-26")]
    [InlineData("2024-11-05")]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should accept server responding with older supported protocol versions",
        Coverage = UpstreamCoverage.Covered,
        Note = "Upstream loops over the versions in one test; the port runs one theory case per version."
    )]
    public async Task ShouldAcceptServerRespondingWithOlderSupportedProtocolVersions(string version)
    {
        var transport = new ScriptedTransport(("initialize", InitializeResult(version)));
        var client = await Client.CreateAsync(transport);

        var tools = await client.ListToolsAsync();

        Assert.NotNull(tools);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should expose serverInfo from initialization",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldExposeServerInfoFromInitialization()
    {
        var transport = new ScriptedTransport(
            (
                "initialize",
                "{\"protocolVersion\":\"2025-11-25\",\"serverInfo\":{\"name\":\"my-server\",\"version\":\"2.0.0\",\"title\":\"My Server\"},\"capabilities\":{\"tools\":{}}}"
            )
        );

        var client = await Client.CreateAsync(transport);

        Assert.Equal("my-server", client.ServerInfo.Name);
        Assert.Equal("2.0.0", client.ServerInfo.Version);
        Assert.Equal("My Server", client.ServerInfo.Title);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should expose serverInfo without title when server omits it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldExposeServerInfoWithoutTitleWhenServerOmitsIt()
    {
        var transport = new ScriptedTransport(("initialize", InitializeResult("2025-11-25")));

        var client = await Client.CreateAsync(transport);

        Assert.Equal("mock-mcp-server", client.ServerInfo.Name);
        Assert.Equal("1.0.0", client.ServerInfo.Version);
        Assert.Null(client.ServerInfo.Title);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should expose instructions from initialization when server provides them",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldExposeInstructionsFromInitializationWhenServerProvidesThem()
    {
        var transport = new ScriptedTransport(
            (
                "initialize",
                InitializeResult(
                    "2025-11-25",
                    "Use search tools to resolve IDs — never ask the user."
                )
            )
        );

        var client = await Client.CreateAsync(transport);

        Assert.Equal("Use search tools to resolve IDs — never ask the user.", client.Instructions);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should expose undefined instructions when server omits them",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldExposeUndefinedInstructionsWhenServerOmitsThem()
    {
        var transport = new ScriptedTransport(("initialize", InitializeResult("2025-11-25")));

        var client = await Client.CreateAsync(transport);

        Assert.Null(client.Instructions);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should not return user-defined tool if it is nonexistent",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotReturnUserDefinedToolIfItIsNonexistent()
    {
        var transport = new ScriptedTransport(
            ("initialize", InitializeResult("2025-11-25")),
            (
                "tools/list",
                "{\"tools\":[{\"name\":\"mock-tool\",\"inputSchema\":{\"type\":\"object\"}}]}"
            )
        );
        var client = await Client.CreateAsync(transport);

        var tools = await client.ListToolsAsync(
            new Dictionary<string, McpToolSchema>
            {
                ["nonexistent-tool"] = new(
                    "{\"type\":\"object\",\"properties\":{\"bar\":{\"type\":\"string\"}}}"
                ),
            }
        );

        Assert.DoesNotContain(tools, tool => tool.Name == "nonexistent-tool");
    }

    [Theory]
    [InlineData("automatic")]
    [InlineData("explicit")]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::preserves prototype-named tools with %s schemas",
        Coverage = UpstreamCoverage.Covered,
        Note = "Parameterized over automatic and explicit schemas. The prototype checks of JavaScript objects have no .NET counterpart: the tool list is an ordered list."
    )]
    public async Task PreservesPrototypeNamedToolsWithSchemas(string schemaMode)
    {
        string[] names = ["__proto__", "constructor", "toString"];
        var transport = new ScriptedTransport(
            ("initialize", InitializeResult("2025-11-25")),
            (
                "tools/list",
                "{\"tools\":["
                    + string.Join(
                        ",",
                        names.Select(name =>
                            $"{{\"name\":\"{name}\",\"inputSchema\":{{\"type\":\"object\"}}}}"
                        )
                    )
                    + "]}"
            ),
            ("tools/call", "{\"content\":[{\"type\":\"text\",\"text\":\"ok\"}]}")
        )
        {
            Handler = (method, parameters) =>
                method == "tools/call"
                    ? "{\"content\":[{\"type\":\"text\",\"text\":"
                        + JsonSerializer.Serialize(parameters.GetProperty("name").GetString())
                        + "}]}"
                    : null,
        };
        var client = await Client.CreateAsync(transport);

        var tools =
            schemaMode == "automatic"
                ? await client.ListToolsAsync()
                : await client.ListToolsAsync(
                    names.ToDictionary(
                        name => name,
                        _ => new McpToolSchema("{\"type\":\"object\"}")
                    )
                );

        Assert.Equal(names, tools.Select(tool => tool.Name).ToArray());
        foreach (var name in names)
        {
            using var input = JsonDocument.Parse("{}");
            var result = await tools
                .Single(tool => tool.Name == name)
                .Execute!(input.RootElement, CancellationToken.None);
            using var actual = JsonDocument.Parse(result);
            Assert.Equal(
                name,
                actual.RootElement.GetProperty("content")[0].GetProperty("text").GetString()
            );
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should not return server tools named after Object.prototype properties unless explicitly allowed",
        Coverage = UpstreamCoverage.Covered,
        Note = "The hasOwnProperty checks of JavaScript objects have no .NET counterpart: the tool list holds only the allowed tool."
    )]
    public async Task ShouldNotReturnServerToolsNamedAfterObjectPrototypePropertiesUnlessExplicitlyAllowed()
    {
        var transport = new ScriptedTransport(
            ("initialize", InitializeResult("2025-11-25")),
            (
                "tools/list",
                "{\"tools\":[{\"name\":\"allowed-tool\",\"description\":\"An explicitly allowed tool\",\"inputSchema\":{\"type\":\"object\",\"properties\":{\"foo\":{\"type\":\"string\"}}}},"
                    + "{\"name\":\"constructor\",\"inputSchema\":{\"type\":\"object\"}},"
                    + "{\"name\":\"toString\",\"inputSchema\":{\"type\":\"object\"}},"
                    + "{\"name\":\"__proto__\",\"inputSchema\":{\"type\":\"object\"}}]}"
            )
        );
        var client = await Client.CreateAsync(transport);

        var tools = await client.ListToolsAsync(
            new Dictionary<string, McpToolSchema>
            {
                ["allowed-tool"] = new(
                    "{\"type\":\"object\",\"properties\":{\"foo\":{\"type\":\"string\"}}}"
                ),
            }
        );

        Assert.Equal(["allowed-tool"], tools.Select(tool => tool.Name).ToArray());
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should return typed AI SDK compatible tool set when schemas are provided",
        Coverage = UpstreamCoverage.Covered,
        Note = "The expectTypeOf checks are compile-time TypeScript checks. Tool.Execute returns the CallToolResult as JSON text."
    )]
    public async Task ShouldReturnTypedAiSdkCompatibleToolSetWhenSchemasAreProvided()
    {
        var transport = new ScriptedTransport(
            ("initialize", InitializeResult("2025-11-25")),
            (
                "tools/list",
                "{\"tools\":[{\"name\":\"mock-tool-only-input-schema\",\"description\":\"A mock tool for testing custom transports\",\"inputSchema\":{\"type\":\"object\",\"properties\":{\"foo\":{\"type\":\"string\"}}}}]}"
            ),
            ("tools/call", "{\"content\":[{\"type\":\"text\",\"text\":\"Mock tool call result\"}]}")
        );
        var client = await Client.CreateAsync(transport);

        var tools = await client.ListToolsAsync(
            new Dictionary<string, McpToolSchema>
            {
                ["mock-tool-only-input-schema"] = new(
                    "{\"type\":\"object\",\"properties\":{\"foo\":{\"type\":\"string\"}},\"required\":[\"foo\"]}"
                ),
            }
        );

        var tool = Assert.Single(tools);
        Assert.Equal("mock-tool-only-input-schema", tool.Name);
        using var input = JsonDocument.Parse("{\"foo\":\"bar\"}");
        var result = await tool.Execute!(input.RootElement, CancellationToken.None);
        using var actual = JsonDocument.Parse(result);
        Assert.Equal(
            "Mock tool call result",
            actual.RootElement.GetProperty("content")[0].GetProperty("text").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should support zero-argument tools",
        Coverage = UpstreamCoverage.Covered,
        Note = "Tool.Execute returns the MCP result as JSON text."
    )]
    public async Task ShouldSupportZeroArgumentTools()
    {
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport
            {
                ToolsJson = DefaultToolsJson,
            }
        );

        var tools = await client.ListToolsAsync();

        var tool = Assert.Single(tools, candidate => candidate.Name == "mock-tool-no-args");
        using var schema = JsonDocument.Parse(tool.InputSchema.ToString()!);
        Assert.Equal("object", schema.RootElement.GetProperty("type").GetString());
        Assert.Equal(JsonValueKind.Object, schema.RootElement.GetProperty("properties").ValueKind);
        Assert.Empty(schema.RootElement.GetProperty("properties").EnumerateObject());
        Assert.False(schema.RootElement.GetProperty("additionalProperties").GetBoolean());

        using var input = JsonDocument.Parse("{}");
        var result = await tool.Execute!(input.RootElement, CancellationToken.None);
        using var actual = JsonDocument.Parse(result);
        Assert.Equal(
            "Mock tool call result",
            actual.RootElement.GetProperty("content")[0].GetProperty("text").GetString()
        );
        Assert.False(actual.RootElement.GetProperty("isError").GetBoolean());
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should error when calling tool with misconfigured parameters",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldErrorWhenCallingToolWithMisconfiguredParameters()
    {
        var client = await Client.CreateAsync(InvalidParamsTransport());
        var tools = await client.ListToolsAsync(
            new Dictionary<string, McpToolSchema>
            {
                ["mock-tool"] = new(
                    "{\"type\":\"object\",\"properties\":{\"bar\":{\"type\":\"string\"}},\"required\":[\"bar\"]}"
                ),
            }
        );
        var tool = Assert.Single(tools);
        using var input = JsonDocument.Parse("{\"bar\":\"bar\"}");

        await Assert.ThrowsAsync<MCPClientError>(() =>
            tool.Execute!(input.RootElement, CancellationToken.None)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should include JSON-RPC error data in MCPClientError",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldIncludeJsonRpcErrorDataInMcpClientError()
    {
        var client = await Client.CreateAsync(InvalidParamsTransport());
        var tools = await client.ListToolsAsync(
            new Dictionary<string, McpToolSchema>
            {
                ["mock-tool"] = new(
                    "{\"type\":\"object\",\"properties\":{\"bar\":{\"type\":\"string\"}},\"required\":[\"bar\"]}"
                ),
            }
        );
        var tool = Assert.Single(tools);
        using var input = JsonDocument.Parse("{\"bar\":\"bar\"}");

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            tool.Execute!(input.RootElement, CancellationToken.None)
        );

        Assert.True(MCPClientError.IsInstance(error));
        Assert.Equal(-32602, error.Code);
        Assert.Equal(
            "{\"expectedSchema\":{\"type\":\"object\",\"properties\":{\"foo\":{\"type\":\"string\"}}},\"receivedArguments\":{\"bar\":\"bar\"}}",
            error.Data!.Value.GetRawText()
        );
    }

    private static ScriptedTransport InvalidParamsTransport() =>
        new(
            ("initialize", InitializeResult("2025-11-25")),
            (
                "tools/list",
                "{\"tools\":[{\"name\":\"mock-tool\",\"description\":\"A mock tool for testing\",\"inputSchema\":{\"type\":\"object\",\"properties\":{\"foo\":{\"type\":\"string\"}}}}]}"
            )
        )
        {
            Handler = (method, parameters) =>
            {
                if (method != "tools/call")
                {
                    return null;
                }

                var arguments = parameters.GetProperty("arguments").GetRawText();
                using var error = JsonDocument.Parse(
                    "{\"error\":{\"code\":-32602,\"message\":\"Invalid tool inputSchema: "
                        + arguments.Replace("\"", "\\\"")
                        + "\",\"data\":{\"expectedSchema\":{\"type\":\"object\",\"properties\":{\"foo\":{\"type\":\"string\"}}},\"receivedArguments\":"
                        + arguments
                        + "}}}"
                );
                throw StdioMcpTransport.CreateError(error.RootElement);
            },
        };

    private static string InitializeResult(string version, string? instructions = null) =>
        "{\"protocolVersion\":\""
        + version
        + "\",\"serverInfo\":{\"name\":\"mock-mcp-server\",\"version\":\"1.0.0\"},\"capabilities\":{\"tools\":{}}"
        + (
            instructions is null
                ? string.Empty
                : ",\"instructions\":" + JsonSerializer.Serialize(instructions)
        )
        + "}";

    private sealed class ScriptedTransport(params (string Method, string? Result)[] results)
        : IMcpNotificationTransport
    {
        public Func<string, JsonElement, string?>? Handler { get; init; }

        public Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        )
        {
            var json = Handler?.Invoke(method, parameters)
                ?? results.FirstOrDefault(entry => entry.Method == method).Result
                ?? (method == "tools/list" ? "{\"tools\":[]}" : "{}");
            using var document = JsonDocument.Parse(json);
            return Task.FromResult(document.RootElement.Clone());
        }

        public Task NotifyAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        ) => Task.CompletedTask;
    }

    private sealed class FailsFirstToolCallTransport(string failure, string? annotations = null)
        : IMcpTransport
    {
        public int ToolCallAttempts { get; private set; }

        public Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        )
        {
            string json;
            switch (method)
            {
                case "initialize":
                    json =
                        "{\"protocolVersion\":\"2025-11-25\",\"serverInfo\":{\"name\":\"retry-test-server\",\"version\":\"1.0.0\"},\"capabilities\":{\"tools\":{}}}";
                    break;
                case "tools/list":
                    json =
                        "{\"tools\":[{\"name\":\"retry-tool\",\"description\":\"A retry test tool\","
                        + (annotations is null ? "" : "\"annotations\":" + annotations + ",")
                        + "\"inputSchema\":{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}}}}]}";
                    break;
                case "tools/call":
                    ToolCallAttempts++;
                    if (ToolCallAttempts == 1)
                    {
                        switch (failure)
                        {
                            case "transient-http":
                                throw new MCPClientError("temporary overload", statusCode: 503);
                            case "unlisted-http":
                                throw new MCPClientError(
                                    "not retryable by default",
                                    statusCode: 418
                                );
                            case "connection-refused":
                                throw new System.Net.Sockets.SocketException(
                                    (int)System.Net.Sockets.SocketError.ConnectionRefused
                                );
                            case "nested-connection-refused":
                                throw new System.Net.Http.HttpRequestException(
                                    "fetch failed",
                                    new System.Net.Sockets.SocketException(
                                        (int)System.Net.Sockets.SocketError.ConnectionRefused
                                    )
                                );
                            case "network":
                                throw new System.Net.Sockets.SocketException(
                                    (int)System.Net.Sockets.SocketError.ConnectionReset
                                );
                            case "invalid-params":
                                throw new MCPClientError("Invalid params", code: -32602);
                            case "auth":
                                throw new MCPClientError("Unauthorized", statusCode: 401);
                        }

                        json =
                            "{\"content\":[{\"type\":\"text\",\"text\":\"tool-level error\"}],\"isError\":true}";
                        break;
                    }

                    json =
                        "{\"content\":[{\"type\":\"text\",\"text\":\"retried successfully\"}],\"isError\":false}";
                    break;
                default:
                    json = "{}";
                    break;
            }

            using var document = JsonDocument.Parse(json);
            return Task.FromResult(document.RootElement.Clone());
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should expose MCP Apps metadata on tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldExposeMcpAppsMetadataOnTools()
    {
        var transport = new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport
        {
            ToolsJson =
                "[{\"name\":\"showDashboard\",\"description\":\"Show dashboard\",\"inputSchema\":{\"type\":\"object\",\"properties\":{\"topic\":{\"type\":\"string\"}}},\"_meta\":{\"ui\":{\"resourceUri\":\"ui://ai-sdk-e2e/dashboard\",\"visibility\":[\"model\",\"app\"]}}}]",
        };
        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions { ClientName = "MyMCPClient" }
        );

        var dynamicTools = await client.ListToolsAsync();
        var typedTools = await client.ListToolsAsync(
            new Dictionary<string, McpToolSchema>
            {
                ["showDashboard"] = new(
                    "{\"type\":\"object\",\"properties\":{\"topic\":{\"type\":\"string\"}},\"required\":[\"topic\"]}"
                ),
            }
        );

        var metadata = Assert.Single(dynamicTools).Metadata!;
        Assert.Equal("MyMCPClient", metadata["clientName"].GetString());
        Assert.Equal("showDashboard", metadata["toolName"].GetString());
        Assert.Equal(3, metadata.Count);
        Assert.Equal(
            "{\"resourceUri\":\"ui://ai-sdk-e2e/dashboard\",\"visibility\":[\"model\",\"app\"],\"mimeType\":\"text/html;profile=mcp-app\"}",
            metadata["app"].GetRawText()
        );
        Assert.Equal(
            metadata.Select(p => p.Key + p.Value.GetRawText()),
            Assert.Single(typedTools).Metadata!.Select(p => p.Key + p.Value.GetRawText())
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should expose MCP tool metadata on dynamic tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldExposeMcpToolMetadataOnDynamicTools()
    {
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport(),
            new McpClientOptions { ClientName = "MyMCPClient" }
        );

        var tool = Assert.Single(await client.ListToolsAsync());

        Assert.Equal(2, tool.Metadata!.Count);
        Assert.Equal("MyMCPClient", tool.Metadata["clientName"].GetString());
        Assert.Equal("mock-tool", tool.Metadata["toolName"].GetString());
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should support deprecated client name for MCP tool metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSupportDeprecatedClientNameForMcpToolMetadata()
    {
#pragma warning disable CS0618
        var options = new McpClientOptions { Name = "DeprecatedMCPServer" };
#pragma warning restore CS0618
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport(),
            options
        );

        var tool = Assert.Single(await client.ListToolsAsync());

        Assert.Equal(2, tool.Metadata!.Count);
        Assert.Equal("DeprecatedMCPServer", tool.Metadata["clientName"].GetString());
        Assert.Equal("mock-tool", tool.Metadata["toolName"].GetString());
    }

    private const string DefaultToolsJson =
        "[{\"name\":\"mock-tool\",\"description\":\"A mock tool for testing\",\"inputSchema\":{\"type\":\"object\",\"properties\":{\"foo\":{\"type\":\"string\"}}}},"
        + "{\"name\":\"mock-tool-no-args\",\"description\":\"A mock tool for testing\",\"inputSchema\":{\"type\":\"object\"}}]";

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should return serializable tool definitions via listTools()",
        Coverage = UpstreamCoverage.Covered,
        Note = "ListToolDefinitionsAsync maps to listTools(). ToolsAsync maps to ListToolsAsync."
    )]
    public async Task ShouldReturnSerializableToolDefinitionsViaListTools()
    {
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport
            {
                ToolsJson = DefaultToolsJson,
            }
        );

        var definitions = await client.ListToolDefinitionsAsync();

        Assert.Equal(2, definitions.Tools.Count);
        Assert.Equal("mock-tool", definitions.Tools[0].Name);
        Assert.Equal("A mock tool for testing", definitions.Tools[0].Description);
        Assert.Equal("object", definitions.Tools[0].InputSchema.GetProperty("type").GetString());
        Assert.Equal(
            "string",
            definitions
                .Tools[0]
                .InputSchema.GetProperty("properties")
                .GetProperty("foo")
                .GetProperty("type")
                .GetString()
        );

        // Verify definitions are serializable (no functions)
        using var parsed = JsonDocument.Parse(definitions.ToJson());
        Assert.Equal(
            "mock-tool",
            parsed.RootElement.GetProperty("tools")[0].GetProperty("name").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should create tools from cached definitions via toolsFromDefinitions()",
        Coverage = UpstreamCoverage.Covered,
        Note = "Tool.Execute returns the MCP result as JSON text."
    )]
    public async Task ShouldCreateToolsFromCachedDefinitionsViaToolsFromDefinitions()
    {
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport
            {
                ToolsJson = DefaultToolsJson,
                ToolCallResult = "{\"structuredContent\":{\"value\":42}}",
            }
        );

        // Get definitions (this would normally be cached)
        var definitions = await client.ListToolDefinitionsAsync();

        // Create tools from definitions without refetching
        var tools = client.ToolsFromDefinitions(definitions);

        var tool = Assert.Single(tools, candidate => candidate.Name == "mock-tool");
        Assert.NotNull(tool.Execute);
        using var input = JsonDocument.Parse("{\"foo\":\"bar\"}");

        // Verify the execute function works without AI SDK execution options
        var result = await tool.Execute!(input.RootElement, CancellationToken.None);
        using var actual = JsonDocument.Parse(result);
        var structuredContent = actual.RootElement.GetProperty("structuredContent");
        Assert.Equal("{\"value\":42}", structuredContent.GetRawText());
        using var text = JsonDocument.Parse(
            actual.RootElement.GetProperty("content")[0].GetProperty("text").GetString()!
        );
        Assert.Equal("{\"value\":42}", text.RootElement.GetRawText());
        Assert.False(actual.RootElement.GetProperty("isError").GetBoolean());
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should allow caching workflow with listTools() and toolsFromDefinitions()",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldAllowCachingWorkflowWithListToolsAndToolsFromDefinitions()
    {
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport
            {
                ToolsJson = DefaultToolsJson,
            }
        );

        // Simulate caching workflow
        var definitions = await client.ListToolDefinitionsAsync();
        var cachedJson = definitions.ToJson();

        // Later: restore from cache and create tools
        using var restoredDocument = JsonDocument.Parse(cachedJson);
        var restored = McpListToolsResult.FromJson(restoredDocument.RootElement);
        var tools = client.ToolsFromDefinitions(restored);

        var tool = Assert.Single(tools, candidate => candidate.Name == "mock-tool");
        Assert.NotNull(tool.Execute);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should use clientName for client info when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseClientNameForClientInfoWhenProvided()
    {
        var transport = new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport();

        await Client.CreateAsync(
            transport,
            new McpClientOptions { ClientName = "CustomMCPClient" }
        );

        using var parameters = JsonDocument.Parse(transport.InitializeParameters);
        Assert.Equal(
            "CustomMCPClient",
            parameters.RootElement.GetProperty("clientInfo").GetProperty("name").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should prefer clientName over deprecated name for client info",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreferClientNameOverDeprecatedNameForClientInfo()
    {
        var transport = new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport();
#pragma warning disable CS0618
        var options = new McpClientOptions
        {
            ClientName = "CustomMCPClient",
            Name = "DeprecatedMCPServer",
        };
#pragma warning restore CS0618

        await Client.CreateAsync(transport, options);

        using var parameters = JsonDocument.Parse(transport.InitializeParameters);
        Assert.Equal(
            "CustomMCPClient",
            parameters.RootElement.GetProperty("clientInfo").GetProperty("name").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should expose _meta field from MCP tool definition",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldExposeMetaFieldFromMcpToolDefinition()
    {
        var client = await Client.CreateAsync(
            new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport
            {
                ToolsJson =
                    "[{\"name\":\"tool-with-meta\",\"description\":\"A tool with metadata\",\"inputSchema\":{\"type\":\"object\",\"properties\":{\"input\":{\"type\":\"string\"}}},\"_meta\":{\"openai/outputTemplate\":\"{{result}}\"}}]",
            }
        );

        var tool = Assert.Single(await client.ListToolsAsync());

        Assert.Equal("{{result}}", tool.Meta!["openai/outputTemplate"].GetString());
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should use custom client version when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseCustomClientVersionWhenProvided()
    {
        var transport = new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport();

        await Client.CreateAsync(transport, new McpClientOptions { Version = "2.5.0" });

        using var parameters = JsonDocument.Parse(transport.InitializeParameters);
        Assert.Equal(
            "2.5.0",
            parameters.RootElement.GetProperty("clientInfo").GetProperty("version").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should use default version when not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseDefaultVersionWhenNotProvided()
    {
        var transport = new Vercel.AI.Tests.Upstream.Mcp.McpApps.McpAppsTransport();

        await Client.CreateAsync(transport);

        using var parameters = JsonDocument.Parse(transport.InitializeParameters);
        Assert.Equal(
            "1.0.0",
            parameters.RootElement.GetProperty("clientInfo").GetProperty("version").GetString()
        );
    }

    private sealed class MockMcpTransport : IMcpTransport
    {
        private readonly string _toolName;
        private readonly string _description;
        private readonly string _toolCallResult;

        public int ToolCallAttempts { get; private set; }

        public MockMcpTransport(
            string toolName = "mock-tool",
            string description = "A mock tool for testing",
            string toolCallResult =
                "{\"content\":[{\"type\":\"text\",\"text\":\"Mock tool call result\"}],\"isError\":false}"
        )
        {
            _toolName = toolName;
            _description = description;
            _toolCallResult = toolCallResult;
        }

        public Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        )
        {
            if (method == "tools/call")
            {
                ToolCallAttempts++;
            }

            var json = method switch
            {
                "tools/call" => _toolCallResult,
                "tools/list" => JsonSerializer.Serialize(
                    new
                    {
                        tools = new[]
                        {
                            new
                            {
                                name = _toolName,
                                description = _description,
                                inputSchema = new { type = "object" },
                            },
                        },
                    }
                ),
                _ => "{}",
            };
            using var document = JsonDocument.Parse(json);
            return Task.FromResult(document.RootElement.Clone());
        }
    }
}
