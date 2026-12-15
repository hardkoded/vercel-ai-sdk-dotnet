// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.McpClient;

public sealed class McpClientTests
{
    private const string Prefix = "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::";

    [Fact]
    [UpstreamTest(
        Prefix + "should list resources from the server",
        Note = "Uses an in-memory transport instead of the mocked SSE transport."
    )]
    public async Task Should_list_resources_from_the_server()
    {
        var client = await Client.CreateAsync(new ScriptedTransport(), new McpClientOptions());

        var resources = await client.ListResourcesAsync();

        var resource = Assert.Single(resources.Resources);
        Assert.Equal("Mock resource", resource.Description);
        Assert.Equal("text/plain", resource.MimeType);
        Assert.Equal("resource.txt", resource.Name);
        Assert.Equal("file:///mock/resource.txt", resource.Uri);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should read resource contents",
        Note = "Uses an in-memory transport instead of the mocked SSE transport."
    )]
    public async Task Should_read_resource_contents()
    {
        var client = await Client.CreateAsync(new ScriptedTransport(), new McpClientOptions());

        var result = await client.ReadResourceAsync("file:///mock/resource.txt");

        var content = Assert.Single(result.Contents);
        Assert.Equal("text/plain", content.MimeType);
        Assert.Equal("Mock resource content", content.Text);
        Assert.Equal("file:///mock/resource.txt", content.Uri);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should list resource templates",
        Note = "Uses an in-memory transport instead of the mocked SSE transport."
    )]
    public async Task Should_list_resource_templates()
    {
        var client = await Client.CreateAsync(new ScriptedTransport(), new McpClientOptions());

        var templates = await client.ListResourceTemplatesAsync();

        var template = Assert.Single(templates.ResourceTemplates);
        Assert.Equal("Mock template", template.Description);
        Assert.Equal("mock-template", template.Name);
        Assert.Equal("file:///{path}", template.UriTemplate);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass the cursor when listing resource templates",
        Commit = "d3943ba838e3497b3e920748ec953d20269d63ef"
    )]
    public async Task Should_pass_the_cursor_when_listing_resource_templates()
    {
        var transport = new ScriptedTransport();
        var client = await Client.CreateAsync(transport, new McpClientOptions());

        var result = await client.ListResourceTemplatesAsync("page-2");

        Assert.Null(result.NextCursor);
        Assert.Contains(transport.Calls, call =>
            call.Method == "resources/templates/list"
            && call.Parameters == "{\"cursor\":\"page-2\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should page through resource templates with the returned cursor",
        Commit = "d3943ba838e3497b3e920748ec953d20269d63ef"
    )]
    public async Task Should_page_through_resource_templates_with_the_returned_cursor()
    {
        var client = await Client.CreateAsync(
            new ScriptedTransport { Paged = true },
            new McpClientOptions()
        );

        var page1 = await client.ListResourceTemplatesAsync();
        var page2 = await client.ListResourceTemplatesAsync(page1.NextCursor);

        Assert.Equal(["first"], page1.ResourceTemplates.Select(t => t.Name));
        Assert.Equal(["second"], page2.ResourceTemplates.Select(t => t.Name));
        Assert.Null(page2.NextCursor);
    }

    [Fact]
    [UpstreamTest(Prefix + "should request completions from the server")]
    public async Task Should_request_completions_from_the_server()
    {
        var transport = new ScriptedTransport(completions: true);
        var client = await Client.CreateAsync(transport, new McpClientOptions());

        var completion = await client.CompleteAsync(
            new McpCompleteParams(
                McpCompletionReference.Resource("kubernetes://namespaced/{plural}/{namespace}"),
                "namespace",
                "auth"
            )
            {
                ContextArguments = new Dictionary<string, string> { ["plural"] = "deployments" },
            }
        );

        Assert.Equal(["auth", "auth-staging"], completion.Values);
        Assert.Equal(2, completion.Total);
        Assert.False(completion.HasMore);
        var sent = Assert.Single(transport.Calls, call => call.Method == "completion/complete");
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "{\"ref\":{\"type\":\"ref/resource\",\"uri\":\"kubernetes://namespaced/{plural}/{namespace}\"},\"argument\":{\"name\":\"namespace\",\"value\":\"auth\"},\"context\":{\"arguments\":{\"plural\":\"deployments\"}}}"
                ),
                JsonNode.Parse(sent.Parameters)
            )
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should throw if the server does not support completions")]
    public async Task Should_throw_if_the_server_does_not_support_completions()
    {
        var transport = new ScriptedTransport();
        var client = await Client.CreateAsync(transport, new McpClientOptions());

        await Assert.ThrowsAsync<MCPClientError>(() =>
            client.CompleteAsync(
                new McpCompleteParams(
                    McpCompletionReference.Prompt("code_review"),
                    "language",
                    "py"
                )
            )
        );
        Assert.DoesNotContain(transport.Calls, call => call.Method == "completion/complete");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should list prompts from the server with %s",
        Note = "Only listPrompts is covered. The deprecated experimental_listPrompts alias is not ported. Uses an in-memory transport instead of the mocked SSE transport."
    )]
    public async Task Should_list_prompts_from_the_server()
    {
        var client = await Client.CreateAsync(new ScriptedTransport(), new McpClientOptions());

        var prompts = await client.ListPromptsAsync();

        var prompt = Assert.Single(prompts.Prompts);
        Assert.Equal("code_review", prompt.Name);
        Assert.Equal("Request Code Review", prompt.Title);
        Assert.Equal(
            "Asks the LLM to analyze code quality and suggest improvements",
            prompt.Description
        );
        var argument = Assert.Single(prompt.Arguments!);
        Assert.Equal("code", argument.Name);
        Assert.Equal("The code to review", argument.Description);
        Assert.True(argument.Required);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should get a prompt by name with %s",
        Note = "Only getPrompt is covered. The deprecated experimental_getPrompt alias is not ported. Uses an in-memory transport instead of the mocked SSE transport."
    )]
    public async Task Should_get_a_prompt_by_name()
    {
        var transport = new ScriptedTransport();
        var client = await Client.CreateAsync(transport, new McpClientOptions());

        var prompt = await client.GetPromptAsync(
            "code_review",
            new Dictionary<string, JsonElement>
            {
                ["code"] = JsonDocument.Parse("\"print(42)\"").RootElement,
            }
        );

        Assert.Equal("Code review prompt", prompt.Description);
        var message = Assert.Single(prompt.Messages);
        Assert.Equal("user", message.Role);
        Assert.Equal("text", message.Content.Type);
        Assert.Equal(
            "Please review this code:\nfunction add(a, b) { return a + b; }",
            message.Content.Text
        );
        var sent = Assert.Single(transport.Calls, call => call.Method == "prompts/get");
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse("{\"name\":\"code_review\",\"arguments\":{\"code\":\"print(42)\"}}"),
                JsonNode.Parse(sent.Parameters)
            )
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should throw if the server does not support prompts")]
    public async Task Should_throw_if_the_server_does_not_support_prompts()
    {
        var client = await Client.CreateAsync(
            new ScriptedTransport(prompts: false, resources: false),
            new McpClientOptions()
        );

        await Assert.ThrowsAsync<MCPClientError>(() => client.ListPromptsAsync());
        await Assert.ThrowsAsync<MCPClientError>(() => client.GetPromptAsync("code_review"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should resume from an initial initialize result without reinitializing",
        Note = "Uses an in-memory transport instead of the mocked SSE transport."
    )]
    public async Task Should_resume_from_an_initial_initialize_result_without_reinitializing()
    {
        var transport = new LifecycleTransport();
        var initial = new McpInitializeResult(
            Client.LatestProtocolVersion,
            JsonDocument.Parse("{\"tools\":{}}").RootElement.Clone(),
            new McpConfiguration("resumed-server", "1.0.0"),
            "Cached server instructions"
        );

        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions { InitialInitializeResult = initial }
        );

        Assert.Equal(1, transport.StartCalls);
        Assert.Empty(transport.Calls);
        Assert.Equal(Client.LatestProtocolVersion, transport.ProtocolVersion);
        Assert.Equal("resumed-server", client.ServerInfo.Name);
        Assert.Equal("1.0.0", client.ServerInfo.Version);
        Assert.Same(initial, client.InitializeResult);
        Assert.Equal("Cached server instructions", client.Instructions);

        var listed = await client.ListToolDefinitionsAsync();
        Assert.Empty(listed.Tools);
        Assert.Equal(["tools/list"], transport.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should close transport when client is closed",
        Note = "Uses an in-memory transport instead of the mocked SSE transport."
    )]
    public async Task Should_close_transport_when_client_is_closed()
    {
        var transport = new LifecycleTransport();
        var client = await Client.CreateAsync(transport, new McpClientOptions());

        await client.CloseAsync();

        Assert.True(transport.CloseCalled);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should time out initialization and close the transport",
        Note = "Waits for the real 100ms timer instead of fake timers."
    )]
    public async Task Should_time_out_initialization_and_close_the_transport()
    {
        var transport = new LifecycleTransport { HangStart = true };

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            Client.CreateAsync(
                transport,
                new McpClientOptions
                {
                    InitializationOptions = new McpRequestOptions { Timeout = 100 },
                }
            )
        );

        Assert.Equal("MCP client initialization timed out after 100ms", error.Message);
        Assert.True(transport.CloseCalled);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should abort initialization and close the transport",
        Note = "The abort reason is the OperationCanceledException of the token."
    )]
    public async Task Should_abort_initialization_and_close_the_transport()
    {
        var transport = new LifecycleTransport { HangStart = true };
        using var abort = new CancellationTokenSource();
        var creating = Client.CreateAsync(
            transport,
            new McpClientOptions
            {
                InitializationOptions = new McpRequestOptions { CancellationToken = abort.Token },
            }
        );

        abort.Cancel();

        var error = await Assert.ThrowsAsync<MCPClientError>(() => creating);
        Assert.Equal("MCP client initialization was aborted", error.Message);
        Assert.IsAssignableFrom<OperationCanceledException>(error.InnerException);
        Assert.True(transport.CloseCalled);
    }

    [Theory]
    [InlineData("timeout")]
    [InlineData("maximum total timeout")]
    [UpstreamTest(
        Prefix + "should reject a request at its %s",
        Note = "Waits for the real 100ms timer instead of fake timers. The responseHandlers map has no counterpart."
    )]
    public async Task Should_reject_a_request_at_its_option(string option)
    {
        var transport = new LifecycleTransport { HangCalls = true };
        var client = await Client.CreateAsync(transport, new McpClientOptions());
        var options =
            option == "timeout"
                ? new McpRequestOptions { Timeout = 100 }
                : new McpRequestOptions { MaxTotalTimeout = 100 };

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.ListToolDefinitionsAsync(options: options)
        );

        Assert.Equal("Request timed out after 100ms", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass request deadline signals to custom transports",
        Note = "The deadline signal is the CancellationToken the transport receives. Waits for the real 100ms timer."
    )]
    public async Task Should_pass_request_deadline_signals_to_custom_transports()
    {
        var transport = new LifecycleTransport { HangCalls = true };
        var client = await Client.CreateAsync(transport, new McpClientOptions());

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.ListToolDefinitionsAsync(options: new McpRequestOptions { Timeout = 100 })
        );

        Assert.Equal("Request timed out after 100ms", error.Message);
        Assert.True(transport.LastCallToken.CanBeCanceled);
        Assert.True(transport.LastCallToken.IsCancellationRequested);
        Assert.True(transport.RequestAborted);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw Abort Error if tool call request is aborted",
        Note = "Uses an in-memory transport instead of the mocked SSE transport."
    )]
    public async Task Should_throw_Abort_Error_if_tool_call_request_is_aborted()
    {
        var transport = new LifecycleTransport { ToolName = "mock-tool" };
        var tools = await Client.ConnectAsync(transport);
        var tool = tools.Single(t => t.Name == "mock-tool");
        using var abort = new CancellationTokenSource();
        abort.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            tool.Execute!(JsonDocument.Parse("{\"foo\":\"bar\"}").RootElement, abort.Token)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject in-flight tool call request when aborted",
        Note = "The responseHandlers map has no counterpart."
    )]
    public async Task Should_reject_in_flight_tool_call_request_when_aborted()
    {
        var transport = new LifecycleTransport { HangCalls = true };
        var client = await Client.CreateAsync(transport, new McpClientOptions());
        using var abort = new CancellationTokenSource();

        var calling = client.CallToolAsync(
            "hanging-tool",
            options: new McpRequestOptions { CancellationToken = abort.Token }
        );
        Assert.Equal("tools/call", await transport.NextCall());

        abort.Cancel();

        var error = await Assert.ThrowsAsync<MCPClientError>(() => calling);
        Assert.Equal("Request was aborted", error.Message);
        Assert.IsAssignableFrom<OperationCanceledException>(error.InnerException);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use onUncaughtError callback if provided",
        Note = "Uses an in-memory transport instead of the mocked SSE transport."
    )]
    public async Task Should_use_onUncaughtError_callback_if_provided()
    {
        var transport = new LifecycleTransport { SendErrorOnStart = true };
        Exception? uncaught = null;

        await Client.CreateAsync(
            transport,
            new McpClientOptions { OnUncaughtError = error => uncaught = error }
        );

        Assert.NotNull(uncaught);
    }

    internal sealed class LifecycleTransport
        : IMcpLifecycleTransport,
            IMcpServerRequestTransport,
            IMcpProtocolVersionDiscoveryTransport
    {
        private readonly TaskCompletionSource<string> _call = new(
            TaskCreationOptions.RunContinuationsAsynchronously
        );

        public bool HangStart { get; init; }

        public string? ToolName { get; init; }

        public bool HangCalls { get; init; }

        public bool SendErrorOnStart { get; init; }

        public int StartCalls { get; private set; }

        public bool CloseCalled { get; private set; }

        public bool RequestAborted { get; private set; }

        public CancellationToken LastCallToken { get; private set; }

        public List<string> Calls { get; } = [];

        public Action<JsonElement>? OnMessage { get; set; }

        public Action<Exception>? OnError { get; set; }

        public bool SupportsProtocolVersionDiscovery => false;

        public bool WaitsForProtocolVersionDiscovery => false;

        public string? ProtocolVersion { get; private set; }

        public void SetProtocolVersion(string version) => ProtocolVersion = version;

        public Task<string> NextCall() => _call.Task.WaitAsync(TimeSpan.FromSeconds(10));

        public async Task StartAsync(CancellationToken cancellationToken = default)
        {
            StartCalls++;
            if (SendErrorOnStart)
            {
                OnError?.Invoke(new InvalidOperationException("Unknown error"));
            }

            if (HangStart)
            {
                await Task.Delay(Timeout.Infinite, cancellationToken);
            }
        }

        public Task CloseAsync(CancellationToken cancellationToken = default)
        {
            CloseCalled = true;
            return Task.CompletedTask;
        }

        public Task SendAsync(JsonElement message, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public async Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        )
        {
            Calls.Add(method);
            if (method == "tools/call")
            {
                _call.TrySetResult(method);
            }

            LastCallToken = cancellationToken;
            if (HangCalls && method != "initialize")
            {
                try
                {
                    await Task.Delay(Timeout.Infinite, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    RequestAborted = true;
                    throw;
                }
            }

            return method switch
            {
                "initialize" => JsonDocument
                    .Parse(
                        "{\"protocolVersion\":\""
                            + Client.LatestLegacyProtocolVersion
                            + "\",\"capabilities\":{\"tools\":{}},\"serverInfo\":{\"name\":\"mock\",\"version\":\"1.0.0\"}}"
                    )
                    .RootElement.Clone(),
                _ => JsonDocument
                    .Parse(
                        ToolName is null
                            ? "{\"tools\":[]}"
                            : "{\"tools\":[{\"name\":\""
                                + ToolName
                                + "\",\"inputSchema\":{\"type\":\"object\"}}]}"
                    )
                    .RootElement.Clone(),
            };
        }
    }

    internal sealed class ScriptedTransport(
        bool completions = false,
        bool prompts = true,
        bool resources = true
    ) : IMcpServerRequestTransport
    {
        private readonly TaskCompletionSource<JsonElement> _sent = new(
            TaskCreationOptions.RunContinuationsAsynchronously
        );

        public List<(string Method, string Parameters)> Calls { get; } = [];

        public bool Paged { get; init; }

        public Action<JsonElement>? OnMessage { get; set; }

        public Action<Exception>? OnError { get; set; }

        public void Receive(string json) => OnMessage!(JsonDocument.Parse(json).RootElement);

        public Task<JsonElement> NextSent() => _sent.Task.WaitAsync(TimeSpan.FromSeconds(10));

        public int SentCount { get; private set; }

        public Task SendAsync(JsonElement message, CancellationToken cancellationToken = default)
        {
            SentCount++;
            _sent.TrySetResult(message.Clone());
            return Task.CompletedTask;
        }

        public Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        )
        {
            Calls.Add((method, parameters.GetRawText()));
            var capabilities = new JsonObject { ["tools"] = new JsonObject() };
            if (resources)
            {
                capabilities["resources"] = new JsonObject();
            }

            if (prompts)
            {
                capabilities["prompts"] = new JsonObject();
            }

            if (completions)
            {
                capabilities["completions"] = new JsonObject();
            }

            var result = method switch
            {
                "initialize" => new JsonObject
                {
                    ["protocolVersion"] = Client.LatestLegacyProtocolVersion,
                    ["capabilities"] = capabilities,
                    ["serverInfo"] = new JsonObject { ["name"] = "mock", ["version"] = "1.0.0" },
                },
                "resources/list" => JsonNode
                    .Parse(
                        "{\"resources\":[{\"uri\":\"file:///mock/resource.txt\",\"name\":\"resource.txt\",\"description\":\"Mock resource\",\"mimeType\":\"text/plain\"}]}"
                    )!
                    .AsObject(),
                "resources/read" => JsonNode
                    .Parse(
                        "{\"contents\":[{\"uri\":\"file:///mock/resource.txt\",\"mimeType\":\"text/plain\",\"text\":\"Mock resource content\"}]}"
                    )!
                    .AsObject(),
                "resources/templates/list"
                    when parameters.TryGetProperty("cursor", out var cursor)
                        && cursor.GetString() == "page-2" => JsonNode
                    .Parse(
                        "{\"resourceTemplates\":[{\"uriTemplate\":\"file:///b/{path}\",\"name\":\"second\"}]}"
                    )!
                    .AsObject(),
                "resources/templates/list" when Paged => JsonNode
                    .Parse(
                        "{\"resourceTemplates\":[{\"uriTemplate\":\"file:///a/{path}\",\"name\":\"first\"}],\"nextCursor\":\"page-2\"}"
                    )!
                    .AsObject(),
                "resources/templates/list" => JsonNode
                    .Parse(
                        "{\"resourceTemplates\":[{\"uriTemplate\":\"file:///{path}\",\"name\":\"mock-template\",\"description\":\"Mock template\"}]}"
                    )!
                    .AsObject(),
                "prompts/list" => JsonNode
                    .Parse(
                        "{\"prompts\":[{\"name\":\"code_review\",\"title\":\"Request Code Review\",\"description\":\"Asks the LLM to analyze code quality and suggest improvements\",\"arguments\":[{\"name\":\"code\",\"description\":\"The code to review\",\"required\":true}]}]}"
                    )!
                    .AsObject(),
                "prompts/get" => JsonNode
                    .Parse(
                        "{\"description\":\"Code review prompt\",\"messages\":[{\"role\":\"user\",\"content\":{\"type\":\"text\",\"text\":\"Please review this code:\\nfunction add(a, b) { return a + b; }\"}}]}"
                    )!
                    .AsObject(),
                "completion/complete" => JsonNode
                    .Parse(
                        "{\"completion\":{\"values\":[\"auth\",\"auth-staging\"],\"total\":2,\"hasMore\":false}}"
                    )!
                    .AsObject(),
                _ => new JsonObject(),
            };
            using var document = JsonDocument.Parse(result.ToJsonString());
            return Task.FromResult(document.RootElement.Clone());
        }
    }
}
