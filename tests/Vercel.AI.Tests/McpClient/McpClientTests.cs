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

        public Action<JsonElement>? OnMessage { get; set; }

        public Action<Exception>? OnError { get; set; }

        public void Receive(string json) => OnMessage!(JsonDocument.Parse(json).RootElement);

        public Task<JsonElement> NextSent() => _sent.Task.WaitAsync(TimeSpan.FromSeconds(10));

        public Task SendAsync(JsonElement message, CancellationToken cancellationToken = default)
        {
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
