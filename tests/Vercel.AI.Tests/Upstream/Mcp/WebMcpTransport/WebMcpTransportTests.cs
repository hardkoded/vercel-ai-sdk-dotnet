// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.Mcp;
using Vercel.AI.Prompt;
using Vercel.AI.ProviderUtils;
using Client = Vercel.AI.Mcp.McpClient;
using Transport = Vercel.AI.Mcp.WebMcpTransport;

namespace Vercel.AI.Tests.Upstream.Mcp.WebMcpTransport;

/// <summary>Port of <c>webmcp-transport.test.ts</c> &gt; <c>WebMCPTransport</c>.</summary>
public sealed class WebMcpTransportTests : IAsyncLifetime
{
    private const string Prefix =
        "packages/mcp/src/tool/webmcp-transport.test.ts::WebMCPTransport::";
    private const string Commit = "2052b77ab22e6a6f86389752557e260db939d152";

    private static readonly WebMcpTool Cart = new()
    {
        Name = "getCart",
        Title = "Shopping cart",
        Description = "Read the current cart",
        Origin = "https://shop.example",
        Window = new object(),
    };

    private Client? _client;

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        if (_client is not null)
        {
            await _client.CloseAsync();
            _client = null;
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "discovers tools through the public client and preserves schemas and browser metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task DiscoversToolsThroughThePublicClientAndPreservesSchemasAndBrowserMetadata()
    {
        var tool = With(Cart);
        tool.InputSchema = Json(
            "{\"type\":\"object\",\"additionalProperties\":{\"type\":\"string\"}}"
        );
        tool.OutputSchema = Json(
            "{\"type\":\"object\",\"properties\":{\"items\":{\"type\":\"number\"}}}"
        );
        tool.Annotations = new WebMcpToolAnnotations
        {
            ReadOnlyHint = true,
            UntrustedContentHint = true,
            ConsequentialHint = false,
            Debugging = false,
        };
        var context = new FakeModelContext(tool);
        var transport = new Transport(context, ["https://shop.example"]);
        var client = _client = await Client.CreateAsync(transport);

        Assert.Equal("webmcp", client.ServerInfo.Name);
        Assert.Equal("{\"tools\":{}}", client.InitializeResult.Capabilities.GetRawText());
        var definitions = await client.ListToolDefinitionsAsync();
        Assert.Equal(["https://shop.example"], Assert.Single(context.GetToolsOrigins));
        var listed = Assert.Single(definitions.Tools);
        Assert.Matches(new Regex("^webmcp_[A-Za-z0-9_-]{43}_getCart$"), listed.Name);
        Assert.Equal(tool.Title, listed.Title);
        Assert.Equal(tool.Description, listed.Description);
        Assert.Equal(tool.InputSchema!.Value.GetRawText(), listed.InputSchema.GetRawText());
        Assert.Equal(
            tool.OutputSchema!.Value.GetRawText(),
            listed.OutputSchema!.Value.GetRawText()
        );
        Assert.True(listed.Annotations!.ReadOnlyHint);
        Assert.Null(listed.Annotations.DestructiveHint);
        Assert.Equal(
            "{\"name\":\"getCart\",\"origin\":\"https://shop.example\",\"annotations\":{\"readOnlyHint\":true,\"untrustedContentHint\":true,\"consequentialHint\":false,\"debugging\":false}}",
            listed.Meta!["ai-sdk.dev/webmcp"].GetRawText()
        );
        Assert.DoesNotContain("window", definitions.ToJson());
    }

    [Theory]
    [InlineData("{\"items\":2}", "{\"items\":2}", "{\"items\":2}")]
    [InlineData("\"Cart is empty\"", "\"Cart is empty\"", "Cart is empty")]
    [InlineData("null", "null", "null")]
    [InlineData("[1,true]", "[1,true]", "[1,true]")]
    [InlineData(
        "{\"isError\":true,\"content\":[]}",
        "{\"isError\":true,\"content\":[]}",
        "{\"isError\":true,\"content\":[]}"
    )]
    // A JavaScript string can hold a lone surrogate. The expected text writes it as an escape.
    [InlineData("\"\\ud800\"", "\"\\ud800\"", "\\ud800")]
    [InlineData("{\"note\":\"\\ud800\"}", "{\"note\":\"\\ud800\"}", "{\"note\":\"\\ud800\"}")]
    [UpstreamTest(
        Prefix
            + "converts the serialized WebMCP result %s without treating application data as an MCP envelope",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task ConvertsTheSerializedWebMcpResultWithoutTreatingApplicationDataAsAnMcpEnvelope(
        string serialized,
        string value,
        string text
    )
    {
        var context = new FakeModelContext(Cart)
        {
            Execute = (_, _, _) => Task.FromResult(serialized),
        };
        var (client, _) = await Connect(context);
        var tools = await client.ListToolsAsync();
        var getCart = Assert.Single(tools, tool => tool.Name == "getCart");
        Assert.NotEqual(JsonValueKind.Undefined, getCart.InputSchema.ValueKind);
        using var input = JsonDocument.Parse("{\"productId\":\"shirt\"}");
        var output = await getCart.Execute!(input.RootElement, CancellationToken.None);

        var call = Assert.Single(context.Calls);
        Assert.Same(Cart, call.Tool);
        Assert.Equal("{\"productId\":\"shirt\"}", call.Input!.Value.GetRawText());
        Assert.True(call.Token.CanBeCanceled);
        using var result = JsonDocument.Parse(output);
        var content = Assert.Single(result.RootElement.GetProperty("content").EnumerateArray());
        Assert.Equal("text", content.GetProperty("type").GetString());
        Assert.Equal(text, Escaped(content.GetProperty("text").GetStringValue()!));
        Assert.Equal(
            JsonStrings.ParseNode(value)?.ToJsonString(),
            JsonStrings
                .ParseNode(result.RootElement.GetProperty("structuredContent").GetRawText())
                ?.ToJsonString()
        );
        var modelOutput = Assert.IsType<ContentToolModelOutput>(
            getCart.ToModelOutput!(new ToolModelOutputCall("1", Json("{}"), output))
        );
        var part = Assert.Single(modelOutput.Value);
        Assert.Equal("text", part.Type);
        Assert.Equal(text, Escaped(part.Text!));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "discovers before a direct call and supplies an empty object for omitted input",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task DiscoversBeforeADirectCallAndSuppliesAnEmptyObjectForOmittedInput()
    {
        var (client, context) = await Connect();
        await client.CallToolAsync("getCart");
        Assert.Single(context.GetToolsOrigins);
        AssertLastCall(context, Cart);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps same-named tools with different sources bound to their own frames",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task KeepsSameNamedToolsWithDifferentSourcesBoundToTheirOwnFrames()
    {
        var page = new WebMcpTool
        {
            Name = Cart.Name,
            Description = Cart.Description,
            Origin = Cart.Origin,
            Source = new object(),
        };
        var frame = With(page);
        frame.Source = new object();
        var (client, context) = await Connect(page, frame);

        Assert.Equal(["getCart", "getCart_2"], await Names(client));

        context.Tools = [frame, page];
        Assert.Equal(["getCart_2", "getCart"], await Names(client));

        await client.CallToolAsync("getCart");
        AssertLastCall(context, page);
        await client.CallToolAsync("getCart_2");
        AssertLastCall(context, frame);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "keeps colliding tool names bound to their original frame and origin across rediscovery",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task KeepsCollidingToolNamesBoundToTheirOriginalFrameAndOriginAcrossRediscovery()
    {
        var otherFrame = With(Cart);
        otherFrame.Window = new object();
        var otherOrigin = With(Cart);
        otherOrigin.Origin = "https://other.example";
        var suffixed = With(Cart);
        suffixed.Name = "getCart_2";
        var (client, context) = await Connect(Cart, otherFrame, otherOrigin, suffixed);
        Assert.Equal(["getCart", "getCart_2", "getCart_3", "getCart_2_2"], await Names(client));

        context.Tools = [suffixed, otherOrigin, otherFrame];
        Assert.Equal(["getCart_2_2", "getCart_3", "getCart_2"], await Names(client));
        await client.CallToolAsync("getCart_2");
        AssertLastCall(context, otherFrame);
        var error = await Assert.ThrowsAsync<MCPClientError>(() => client.CallToolAsync("getCart"));
        Assert.Equal(-32602, error.Code);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "namespaces every origin before assigning aliases, even when a secondary origin appears first",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task NamespacesEveryOriginBeforeAssigningAliasesEvenWhenASecondaryOriginAppearsFirst()
    {
        var secondary = With(Cart);
        secondary.Origin = "https://other.example";
        secondary.Window = new object();
        string[] fromOrigins = [secondary.Origin];
        var (client, context) = await Connect([secondary], fromOrigins);
        var secondaryName = (await Names(client))[0];

        Assert.Matches(new Regex("^webmcp_[A-Za-z0-9_-]{43}_getCart$"), secondaryName);
        Assert.True(secondaryName.Length <= 64);
        Assert.DoesNotContain(await client.ListToolsAsync(), tool => tool.Name == "getCart");
        using var secret = JsonDocument.Parse("{\"secret\":\"input\"}");
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.CallToolAsync("getCart", secret.RootElement)
        );
        Assert.Equal(-32602, error.Code);
        Assert.Empty(context.Calls);

        context.Tools = [secondary, Cart];
        var names = await Names(client);
        Assert.Equal(secondaryName, names[0]);
        Assert.NotEqual(secondaryName, names[1]);
        await client.CallToolAsync(names[1]);
        AssertLastCall(context, Cart);
        await client.CloseAsync();

        var (second, _) = await Connect([Cart, secondary], fromOrigins);
        Assert.Equal(names.AsEnumerable().Reverse(), await Names(second));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps origin namespaces intact for long and crafted tool names",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task KeepsOriginNamespacesIntactForLongAndCraftedToolNames()
    {
        var (client, context) = await Connect([Cart], ["https://other.example"]);
        var trustedName = (await Names(client))[0];
        var secondary = With(Cart);
        secondary.Origin = "https://other.example";
        secondary.Window = new object();
        context.Tools =
        [
            With(secondary, name: trustedName),
            With(Cart, name: new string('x', 128)),
            With(Cart, name: new string('x', 127) + "y"),
            With(secondary, name: new string('x', 128)),
        ];
        var names = await Names(client);

        Assert.Equal(4, names.Distinct().Count());
        Assert.DoesNotContain(trustedName, names);
        foreach (var name in names)
        {
            Assert.Matches(new Regex("^webmcp_[A-Za-z0-9_-]{43}_"), name);
            Assert.True(name.Length <= 64);
        }

        Assert.Equal(names[1].Substring(0, 51), names[2].Substring(0, 51));
        Assert.NotEqual(names[1].Substring(0, 51), names[3].Substring(0, 51));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "releases removed descriptors while reserving aliases for their original owners",
        Coverage = UpstreamCoverage.Covered,
        Note = "The upstream toHaveProperty('tools', new Map()) check reads the private _tools field by reflection.",
        Commit = Commit
    )]
    public async Task ReleasesRemovedDescriptorsWhileReservingAliasesForTheirOriginalOwners()
    {
        var (client, context, transport) = await ConnectWithTransport(null, null);
        await client.ListToolDefinitionsAsync();
        context.Tools = [];
        await client.ListToolDefinitionsAsync();
        var tools = (System.Collections.IDictionary)
            typeof(Transport)
                .GetField(
                    "_tools",
                    System.Reflection.BindingFlags.Instance
                        | System.Reflection.BindingFlags.NonPublic
                )!
                .GetValue(transport)!;
        Assert.Empty(tools);
        var error = await Assert.ThrowsAsync<MCPClientError>(() => client.CallToolAsync("getCart"));
        Assert.Equal(-32602, error.Code);

        var replacement = With(Cart);
        replacement.Window = new object();
        context.Tools = [replacement];
        Assert.Equal("getCart_2", (await Names(client))[0]);
        context.Tools = [Cart];
        Assert.Equal("getCart", (await Names(client))[0]);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "skips new registrations from an exhausted origin without recycling approved names",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task SkipsNewRegistrationsFromAnExhaustedOriginWithoutRecyclingApprovedNames()
    {
        var (client, context) = await Connect();
        await client.ListToolDefinitionsAsync();
        for (var i = 1; i < 1024; i++)
        {
            context.Tools = [With(Cart, name: "tool_" + i)];
            await client.ListToolDefinitionsAsync();
        }

        var last = With(Cart, name: "tool_1023");
        var fresh = With(Cart);
        fresh.Window = new object();
        context.Tools = [fresh, last];
        Assert.Equal([last.Name], await Names(client));
        await client.CallToolAsync(last.Name);
        AssertLastCall(context, last);
        var error = await Assert.ThrowsAsync<MCPClientError>(() => client.CallToolAsync("getCart"));
        Assert.Equal(-32602, error.Code);

        context.Tools = [];
        Assert.Empty(await Names(client));
        error = await Assert.ThrowsAsync<MCPClientError>(() => client.CallToolAsync("tool_1023"));
        Assert.Equal(-32602, error.Code);
        context.Tools = [Cart];
        Assert.Equal("getCart", (await Names(client))[0]);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "limits an oversized snapshot per origin without excluding trusted tools listed last",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task LimitsAnOversizedSnapshotPerOriginWithoutExcludingTrustedToolsListedLast()
    {
        var secondary = With(Cart);
        secondary.Origin = "https://other.example";
        secondary.Window = new object();
        var tools = Enumerable
            .Range(0, 1025)
            .Select(i => With(secondary, name: "tool_" + i))
            .Append(Cart)
            .ToArray();
        var (client, context) = await Connect(tools.ToList(), [secondary.Origin]);
        var definitions = await Names(client);
        Assert.Equal(1025, definitions.Count);
        var trustedName = definitions[1024];
        await client.CallToolAsync(trustedName);
        AssertLastCall(context, Cart);
        context.Tools = [Cart];
        Assert.Equal([trustedName], await Names(client));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "isolates rotating origin quotas and admits new trusted tools after the secondary frame is removed",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task IsolatesRotatingOriginQuotasAndAdmitsNewTrustedToolsAfterTheSecondaryFrameIsRemoved()
    {
        var secondary = With(Cart);
        secondary.Origin = "https://other.example";
        secondary.Window = new object();
        var (client, context) = await Connect([Cart], [secondary.Origin]);
        var trustedName = (await Names(client))[0];
        string? secondaryName = null;
        for (var i = 0; i < 1024; i++)
        {
            context.Tools = [With(secondary, name: "rotating_" + i), Cart];
            var listed = await Names(client);
            Assert.Equal(2, listed.Count);
            secondaryName = listed[0];
        }

        var newTrusted = With(Cart, name: "newTrustedTool");
        context.Tools = [With(secondary, name: "overflow"), Cart, newTrusted];
        var definitions = await client.ListToolDefinitionsAsync();
        var metas = definitions.Tools.Select(tool => tool.Meta!["ai-sdk.dev/webmcp"]).ToList();
        Assert.Equal(2, metas.Count);
        Assert.Equal(Cart.Name, metas[0].GetProperty("name").GetString());
        Assert.Equal(Cart.Origin, metas[0].GetProperty("origin").GetString());
        Assert.Equal(newTrusted.Name, metas[1].GetProperty("name").GetString());
        Assert.Equal(Cart.Origin, metas[1].GetProperty("origin").GetString());
        Assert.Equal(trustedName, definitions.Tools[0].Name);
        await client.CallToolAsync(trustedName);
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.CallToolAsync(secondaryName!)
        );
        Assert.Equal(-32602, error.Code);

        context.Tools = [newTrusted];
        Assert.Equal([definitions.Tools[1].Name], await Names(client));
        await client.CallToolAsync(definitions.Tools[1].Name);
        AssertLastCall(context, newTrusted);
        error = await Assert.ThrowsAsync<MCPClientError>(() => client.CallToolAsync(trustedName));
        Assert.Equal(-32602, error.Code);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "refreshes schemas and definitions when tools are listed again",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task RefreshesSchemasAndDefinitionsWhenToolsAreListedAgain()
    {
        var (client, context) = await Connect();
        Assert.Equal(
            "{\"type\":\"object\",\"properties\":{}}",
            (await client.ListToolDefinitionsAsync()).Tools[0].InputSchema.GetRawText()
        );
        var updated = With(Cart);
        updated.Description = "Updated cart";
        updated.InputSchema = Json(
            "{\"type\":\"object\",\"properties\":{\"currency\":{\"type\":\"string\"}}}"
        );
        context.Tools = [updated];
        var tool = (await client.ListToolDefinitionsAsync()).Tools[0];
        Assert.Equal("getCart", tool.Name);
        Assert.Equal(updated.Description, tool.Description);
        Assert.Equal(updated.InputSchema.Value.GetRawText(), tool.InputSchema.GetRawText());
        await client.CallToolAsync("getCart");
        AssertLastCall(context, updated);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "reports callback failures as tool errors and permission failures as request errors",
        Coverage = UpstreamCoverage.Covered,
        Note = "A WebMcpException carries the DOM error name that upstream reads from error.name.",
        Commit = Commit
    )]
    public async Task ReportsCallbackFailuresAsToolErrorsAndPermissionFailuresAsRequestErrors()
    {
        var attempts = 0;
        var context = new FakeModelContext(Cart)
        {
            Execute = (_, _, _) =>
                ++attempts == 1
                    ? throw new WebMcpException(
                        WebMcpException.OperationError,
                        "Cart service unavailable"
                    )
                    : throw new WebMcpException("NotAllowedError", "Tools are disabled"),
        };
        var (client, _) = await Connect(context);
        var result = await client.CallToolAsync("getCart");
        Assert.True(result.GetProperty("isError").GetBoolean());
        Assert.Equal(
            "Cart service unavailable",
            result.GetProperty("content")[0].GetProperty("text").GetString()
        );
        var error = await Assert.ThrowsAsync<MCPClientError>(() => client.CallToolAsync("getCart"));
        Assert.Contains("Tools are disabled", error.Message);
    }

    [Theory]
    [InlineData("not JSON: private result")]
    [InlineData("{\"items\":2,\"private\":\"private result\",\"__proto__\":{}}")]
    [UpstreamTest(
        Prefix + "rejects invalid results without exposing their contents: %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task RejectsInvalidResultsWithoutExposingTheirContents(string text)
    {
        var context = new FakeModelContext(Cart) { Execute = (_, _, _) => Task.FromResult(text) };
        var (client, transport) = await Connect(context);
        var messages = new List<JsonElement>();
        transport.OnMessage = messages.Add;

        var error = await Assert.ThrowsAsync<MCPClientError>(() => client.CallToolAsync("getCart"));
        Assert.Equal(-32603, error.Code);
        Assert.Equal("Invalid JSON returned by WebMCP tool", error.Message);
        var last = messages[^1];
        Assert.Equal("2.0", last.GetProperty("jsonrpc").GetString());
        Assert.Equal(JsonValueKind.Number, last.GetProperty("id").ValueKind);
        Assert.Equal(
            "{\"code\":-32603,\"message\":\"Invalid JSON returned by WebMCP tool\"}",
            last.GetProperty("error").GetRawText()
        );
    }

    [Theory]
    [InlineData("abort")]
    [InlineData("close")]
    [UpstreamTest(
        Prefix + "cancels the browser invocation on %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task CancelsTheBrowserInvocationOn(string action)
    {
        var started = new TaskCompletionSource<CancellationToken>();
        var context = new FakeModelContext(Cart)
        {
            Execute = async (_, _, token) =>
            {
                started.SetResult(token);
                await Task.Delay(Timeout.Infinite, token);
                return string.Empty;
            },
        };
        var (client, _) = await Connect(context);
        using var controller = new CancellationTokenSource();
        var invocation = client.CallToolAsync("getCart", cancellationToken: controller.Token);
        var executionSignal = await started.Task;
        if (action == "abort")
        {
            controller.Cancel();
        }
        else
        {
            await client.CloseAsync();
        }

        await Assert.ThrowsAnyAsync<Exception>(() => invocation);
        Assert.True(executionSignal.IsCancellationRequested);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns JSON-RPC errors for unsupported methods and invalid arguments",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task ReturnsJsonRpcErrorsForUnsupportedMethodsAndInvalidArguments()
    {
        var (_, context, transport) = await ConnectWithTransport(null, null);
        var messages = new List<JsonElement>();
        transport.OnMessage = messages.Add;
        await transport.SendAsync(Json("{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"unknown\"}"));
        Assert.Equal(
            "{\"jsonrpc\":\"2.0\",\"id\":1,\"error\":{\"code\":-32601,\"message\":\"Unsupported WebMCP method: unknown\"}}",
            messages[^1].GetRawText()
        );
        await transport.SendAsync(
            Json(
                "{\"jsonrpc\":\"2.0\",\"id\":2,\"method\":\"tools/call\",\"params\":{\"name\":\"getCart\",\"arguments\":[]}}"
            )
        );
        Assert.Equal(
            "{\"jsonrpc\":\"2.0\",\"id\":2,\"error\":{\"code\":-32602,\"message\":\"Invalid WebMCP tool call\"}}",
            messages[^1].GetRawText()
        );
        Assert.Empty(context.Calls);
    }

    private static string Escaped(string text) => text.Replace("\ud800", "\\ud800");

    private static JsonElement Json(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    /// <summary>Copies <paramref name="tool"/> like JavaScript's object spread: the owner handles stay the same references.</summary>
    private static WebMcpTool With(WebMcpTool tool, string? name = null) =>
        new()
        {
            Name = name ?? tool.Name,
            Title = tool.Title,
            Description = tool.Description,
            InputSchema = tool.InputSchema,
            OutputSchema = tool.OutputSchema,
            Origin = tool.Origin,
            Source = tool.Source,
            Window = tool.Window,
            Annotations = tool.Annotations,
        };

    private static async Task<List<string>> Names(Client client) =>
        (await client.ListToolDefinitionsAsync()).Tools.Select(tool => tool.Name).ToList();

    private static void AssertLastCall(FakeModelContext context, WebMcpTool tool)
    {
        var call = context.Calls[^1];
        Assert.Same(tool, call.Tool);
        Assert.Equal("{}", call.Input!.Value.GetRawText());
        Assert.True(call.Token.CanBeCanceled);
    }

    private Task<(Client Client, FakeModelContext Context)> Connect() => Connect(Cart);

    private Task<(Client Client, FakeModelContext Context)> Connect(params WebMcpTool[] tools) =>
        Connect(tools.ToList(), null);

    private async Task<(Client Client, FakeModelContext Context)> Connect(
        List<WebMcpTool> tools,
        IReadOnlyList<string>? fromOrigins
    )
    {
        var (client, context, _) = await ConnectWithTransport(tools, fromOrigins);
        return (client, context);
    }

    private async Task<(Client Client, Transport Transport)> Connect(FakeModelContext context)
    {
        var transport = new Transport(context);
        var client = _client = await Client.CreateAsync(transport);
        return (client, transport);
    }

    private async Task<(
        Client Client,
        FakeModelContext Context,
        Transport Transport
    )> ConnectWithTransport(List<WebMcpTool>? tools, IReadOnlyList<string>? fromOrigins)
    {
        var context = new FakeModelContext(tools ?? [Cart]);
        var transport = new Transport(context, fromOrigins);
        var client = _client = await Client.CreateAsync(transport);
        return (client, context, transport);
    }

    private sealed class FakeModelContext : IWebMcpModelContext
    {
        public FakeModelContext(params WebMcpTool[] tools) => Tools = tools.ToList();

        public FakeModelContext(List<WebMcpTool> tools) => Tools = tools;

        public List<WebMcpTool> Tools { get; set; }

        public List<IReadOnlyList<string>?> GetToolsOrigins { get; } = [];

        public List<(WebMcpTool Tool, JsonElement? Input, CancellationToken Token)> Calls { get; } =
        [];

        public Func<
            WebMcpTool,
            JsonElement?,
            CancellationToken,
            Task<string>
        > Execute { get; set; } = (_, _, _) => Task.FromResult("{\"items\":2}");

        public Task<IReadOnlyList<WebMcpTool>> GetToolsAsync(
            IReadOnlyList<string>? fromOrigins = null,
            CancellationToken cancellationToken = default
        )
        {
            GetToolsOrigins.Add(fromOrigins);
            return Task.FromResult<IReadOnlyList<WebMcpTool>>(Tools.ToList());
        }

        public Task<string> ExecuteToolAsync(
            WebMcpTool tool,
            JsonElement? inputObject = null,
            CancellationToken cancellationToken = default
        )
        {
            Calls.Add((tool, inputObject, cancellationToken));
            return Execute(tool, inputObject, cancellationToken);
        }
    }
}
