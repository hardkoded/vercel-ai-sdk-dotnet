// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Mcp;
using Vercel.AI.Prompt;

namespace Vercel.AI.Tests.Upstream.Mcp.CreateMcpTools;

/// <summary>Port of <c>create-mcp-tools.test.ts</c> &gt; <c>createMCPTools</c>.</summary>
public sealed class CreateMcpToolsTests
{
    private static IReadOnlyList<Tool> Create(string definitions)
    {
        using var document = JsonDocument.Parse(definitions);
        return McpTools.CreateMcpTools(document.RootElement);
    }

    private static string Json(JsonElement value) => JsonSerializer.Serialize(value);

    private static ToolModelOutput ToModelOutput(Tool tool, string output)
    {
        using var input = JsonDocument.Parse("{}");
        return tool.ToModelOutput!(new ToolModelOutputCall("call-1", input.RootElement, output));
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/create-mcp-tools.test.ts::createMCPTools::creates dynamic tools without execute functions or a connection",
        Coverage = UpstreamCoverage.Covered,
        Note = "Executable code cannot be passed in the JSON definitions, so the forwarded execute property of the upstream test has no equivalent."
    )]
    public void CreatesDynamicToolsWithoutExecuteFunctionsOrAConnection()
    {
        var tools = Create(
            "[{\"name\":\"getCart\",\"description\":\"Read the cart\",\"inputSchema\":{\"type\":\"object\"}}]"
        );

        var getCart = Assert.Single(tools);
        Assert.Equal("getCart", getCart.Name);
        Assert.True(getCart.IsDynamic);
        Assert.Equal("Read the cart", getCart.Description);
        Assert.Null(getCart.Execute);
        Assert.Null(getCart.ExecuteWithOptions);
        Assert.Equal(
            "{\"type\":\"object\",\"properties\":{},\"additionalProperties\":false}",
            Json(getCart.InputSchema)
        );
        Assert.Empty(Create("[]"));
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/create-mcp-tools.test.ts::createMCPTools::preserves schemas, titles, annotations, and MCP metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public void PreservesSchemasTitlesAnnotationsAndMcpMetadata()
    {
        const string inputSchema =
            "{\"type\":\"object\",\"properties\":{\"currency\":{\"type\":\"string\",\"enum\":[\"USD\",\"EUR\"]}},\"required\":[\"currency\"]}";
        const string annotations = "{\"title\":\"Fallback title\",\"readOnlyHint\":true}";
        const string meta =
            "{\"ai-sdk.dev/webmcp\":{\"name\":\"getCart\",\"origin\":\"https://shop.example\"},\"ui\":{\"resourceUri\":\"ui://cart/view.html\"}}";
        var getCart = Assert.Single(
            Create(
                "[{\"name\":\"getCart\",\"title\":\"Cart\",\"inputSchema\":"
                    + inputSchema
                    + ",\"annotations\":"
                    + annotations
                    + ",\"_meta\":"
                    + meta
                    + "}]"
            )
        );

        Assert.Equal(
            inputSchema.TrimEnd('}') + ",\"additionalProperties\":false}",
            Json(getCart.InputSchema)
        );
        Assert.Equal("Cart", getCart.Title);
        Assert.Equal(
            "{\"toolName\":\"getCart\",\"title\":\"Cart\",\"annotations\":"
                + annotations
                + ",\"app\":{\"resourceUri\":\"ui://cart/view.html\",\"mimeType\":\"text/html;profile=mcp-app\"}}",
            JsonSerializer.Serialize(getCart.Metadata)
        );
        Assert.Equal(meta, JsonSerializer.Serialize(getCart.Meta));
        Assert.Equal(
            "Fallback title",
            Assert
                .Single(
                    Create(
                        "[{\"name\":\"getCart\",\"inputSchema\":"
                            + inputSchema
                            + ",\"annotations\":"
                            + annotations
                            + "}]"
                    )
                )
                .Title
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/create-mcp-tools.test.ts::createMCPTools::converts forwarded MCP results into model content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ConvertsForwardedMcpResultsIntoModelContent()
    {
        var getCart = Assert.Single(
            Create("[{\"name\":\"getCart\",\"inputSchema\":{\"type\":\"object\"}}]")
        );

        var output = Assert.IsType<ContentToolModelOutput>(
            ToModelOutput(
                getCart,
                "{\"content\":[{\"type\":\"text\",\"text\":\"Cart total: $75\"},{\"type\":\"image\",\"data\":\"aGVsbG8=\",\"mimeType\":\"image/png\"}]}"
            )
        );

        Assert.Equal(2, output.Value.Count);
        Assert.Equal("text", output.Value[0].Type);
        Assert.Equal("Cart total: $75", output.Value[0].Text);
        var file = Assert.IsType<FileToolModelContentPart>(output.Value[1]);
        Assert.Equal("image/png", file.MediaType);
        Assert.Equal("data", file.Data.Type);
        Assert.Equal("aGVsbG8=", file.Data.TextData);
    }

    public static TheoryData<string, string, string, string> ErrorResults =>
        new()
        {
            {
                "single text part",
                "{\"content\":[{\"type\":\"text\",\"text\":\"Payment failed: card declined\"}],\"isError\":true}",
                "error-text",
                "\"Payment failed: card declined\""
            },
            {
                "multiple text parts",
                "{\"content\":[{\"type\":\"text\",\"text\":\"Payment failed\"},{\"type\":\"text\",\"text\":\"Card declined\"}],\"isError\":true}",
                "error-text",
                "\"Payment failed\\nCard declined\""
            },
            {
                "mixed content parts",
                "{\"content\":[{\"type\":\"text\",\"text\":\"Render failed\"},{\"type\":\"image\",\"data\":\"aGVsbG8=\",\"mimeType\":\"image/png\"}],\"_meta\":{\"requestId\":\"r-1\"},\"isError\":true}",
                "error-json",
                "[{\"type\":\"text\",\"text\":\"Render failed\"},{\"type\":\"image\",\"data\":\"aGVsbG8=\",\"mimeType\":\"image/png\"}]"
            },
            {
                "empty content with structuredContent",
                "{\"content\":[],\"structuredContent\":{\"error\":\"city not found\"},\"isError\":true}",
                "error-json",
                "{\"error\":\"city not found\"}"
            },
            {
                "empty content without structuredContent",
                "{\"content\":[],\"isError\":true}",
                "error-json",
                "null"
            },
            {
                "structuredContent without content",
                "{\"structuredContent\":{\"code\":\"CARD_DECLINED\"},\"isError\":true}",
                "error-json",
                "{\"code\":\"CARD_DECLINED\"}"
            },
            {
                "legacy toolResult",
                "{\"toolResult\":{\"message\":\"legacy failure\"},\"isError\":true}",
                "error-json",
                "{\"message\":\"legacy failure\"}"
            },
        };

    [Theory]
    [MemberData(nameof(ErrorResults))]
    [UpstreamTest(
        "packages/mcp/src/tool/create-mcp-tools.test.ts::createMCPTools::converts an MCP error result with $name into error model output",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e63004b42bf4383fef5e4201514e2085bc259c8e"
    )]
    public void ConvertsAnMcpErrorResultIntoErrorModelOutput(
        string name,
        string output,
        string expectedType,
        string expectedValue
    )
    {
        Assert.NotEmpty(name);
        var charge = Assert.Single(
            Create("[{\"name\":\"charge\",\"inputSchema\":{\"type\":\"object\"}}]")
        );

        var result = ToModelOutput(charge, output);

        Assert.Equal(expectedType, result.Type);
        var value = result switch
        {
            ErrorTextToolModelOutput text => JsonSerializer.Serialize(text.Value),
            ErrorJsonToolModelOutput json => json.Value.GetRawText(),
            _ => throw new InvalidOperationException(result.GetType().Name),
        };
        Assert.Equal(expectedValue, value);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/create-mcp-tools.test.ts::createMCPTools::does not treat a non-MCP domain object with isError: true as an MCP error",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e63004b42bf4383fef5e4201514e2085bc259c8e"
    )]
    public void DoesNotTreatANonMcpDomainObjectWithIsErrorTrueAsAnMcpError()
    {
        var checkHealth = Assert.Single(
            Create("[{\"name\":\"checkHealth\",\"inputSchema\":{\"type\":\"object\"}}]")
        );

        var output = Assert.IsType<JsonToolModelOutput>(
            ToModelOutput(checkHealth, "{\"isError\":true,\"code\":42}")
        );

        Assert.Equal("{\"isError\":true,\"code\":42}", output.Value.GetRawText());
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("[null]")]
    [InlineData("[{\"name\":\"getCart\"}]")]
    [InlineData("[{\"name\":42,\"inputSchema\":{}}]")]
    [InlineData("[{\"name\":\"getCart\",\"inputSchema\":\"invalid\"}]")]
    [InlineData(
        "[{\"name\":\"getCart\",\"inputSchema\":{},\"annotations\":{\"readOnlyHint\":\"yes\"}}]"
    )]
    [UpstreamTest(
        "packages/mcp/src/tool/create-mcp-tools.test.ts::createMCPTools::rejects malformed tool definitions: %j",
        Coverage = UpstreamCoverage.Covered,
        Note = "The upstream undefined case is the JSON null here."
    )]
    public void RejectsMalformedToolDefinitions(string definitions)
    {
        var error = Assert.Throws<MCPClientError>(() => Create(definitions));
        Assert.Contains("Invalid MCP tool definitions", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/create-mcp-tools.test.ts::createMCPTools::rejects duplicate names instead of silently replacing tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public void RejectsDuplicateNamesInsteadOfSilentlyReplacingTools()
    {
        var error = Assert.Throws<MCPClientError>(() =>
            Create(
                "[{\"name\":\"getCart\",\"inputSchema\":{}},{\"name\":\"getCart\",\"inputSchema\":{}}]"
            )
        );
        Assert.Contains("Duplicate MCP tool name \"getCart\"", error.Message);
    }

    [Theory]
    [InlineData("{\"ui\":{\"resourceUri\":\"https://example.com/cart\"}}")]
    [InlineData("{\"ui\":{\"resourceUri\":42}}")]
    [InlineData("{\"ui/resourceUri\":\"https://example.com/cart\"}")]
    [InlineData("{\"ui/resourceUri\":42}")]
    [UpstreamTest(
        "packages/mcp/src/tool/create-mcp-tools.test.ts::createMCPTools::wraps invalid MCP App resource URI metadata: %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public void WrapsInvalidMcpAppResourceUriMetadata(string meta)
    {
        var error = Assert.Throws<MCPClientError>(() =>
            Create("[{\"name\":\"getCart\",\"inputSchema\":{},\"_meta\":" + meta + "}]")
        );

        Assert.Equal("Invalid MCP tool definition \"getCart\"", error.Message);
        Assert.Contains("Invalid MCP App resource URI:", error.InnerException!.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/create-mcp-tools.test.ts::createMCPTools::preserves prototype-named tools without modifying the record prototype",
        Coverage = UpstreamCoverage.Covered,
        Note = "The tools are a list, which has no prototype to modify. The test checks that the names survive."
    )]
    public void PreservesPrototypeNamedToolsWithoutModifyingTheRecordPrototype()
    {
        string[] names = ["__proto__", "constructor", "toString"];
        var tools = Create(
            "["
                + string.Join(
                    ",",
                    names.Select(name =>
                        "{\"name\":\"" + name + "\",\"inputSchema\":{\"type\":\"object\"}}"
                    )
                )
                + "]"
        );

        Assert.Equal(names, tools.Select(tool => tool.Name));
        Assert.All(tools, tool => Assert.True(tool.IsDynamic));
    }
}
