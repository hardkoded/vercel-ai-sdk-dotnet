// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Anthropic;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.AnthropicLanguageModelTests;

/// <summary>Port of <c>anthropic-language-model.test.ts</c> &gt; <c>AnthropicLanguageModel &gt; async tools</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AsyncToolsTests
{
    private const string Prefix =
        "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > async tools::";

    private const string Commit = "98d8322c7394946f01e5ad718896f9ce4bd139b3";

    private const string RunCommit = "9bd9af3701410788495157702f13f1dc21184c9e";

    private static LanguageModelTool Wait() =>
        LanguageModelTool.ProviderDefined(
            "anthropic.wait_20261101",
            "wait",
            AnthropicParity.Json("{\"maxWaitSeconds\":30}")
        );

    private static ModelMessage[] Prompt() =>
        [
            new UserModelMessage("Hello"),
            new AssistantModelMessage([
                new AssistantToolCallPart(new GeneratedToolCall("a", "build", "{}")),
            ]),
            new ToolModelMessage("a", "build", "Building", false, "text")
            {
                ProviderOptions = new AnthropicToolResultProviderOptions
                {
                    Status = AnthropicToolResultStatus.Running,
                },
            },
        ];

    [Fact]
    [UpstreamTest(
        Prefix + "sends the wait tool and running result without is_error",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_the_wait_tool_and_running_result_without_is_error()
    {
        var handler = LanguageModelTestSupport.JsonFixture("anthropic-text");

        await AnthropicParity.Generate(
            AnthropicParity.Client(handler),
            "claude-opus-4-8",
            new LanguageModelCallOptions
            {
                Prompt = Prompt(),
                Tools =
                [
                    new LanguageModelTool(
                        "build",
                        null,
                        AnthropicParity.Json("{\"type\":\"object\"}")
                    ),
                    Wait(),
                ],
            }
        );

        var body = JsonNode.Parse(handler.Body)!;
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "{\"type\":\"wait_20261101\",\"name\":\"wait\",\"max_wait_seconds\":30}"
                ),
                body["tools"]![1]
            )
        );
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"type\":\"tool_result\",\"tool_use_id\":\"a\",\"status\":\"running\",\"content\":\"Building\"}]"
                ),
                body["messages"]![2]!["content"]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps wait alongside a selected async function when forced choice falls back",
        Coverage = UpstreamCoverage.Covered,
        Commit = RunCommit
    )]
    public async Task Keeps_wait_alongside_a_selected_async_function_when_forced_choice_falls_back()
    {
        var handler = LanguageModelTestSupport.JsonFixture("anthropic-text");

        await AnthropicParity.Generate(
            AnthropicParity.Client(handler),
            "claude-opus-5-5",
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                Tools = [AsyncBuild(), Function("other"), Wait()],
                ToolChoice = ToolChoice.Tool("build"),
            }
        );

        var body = JsonNode.Parse(handler.Body)!;
        Assert.Equal(["build", "wait"], ToolNames(body));
        Assert.Equal("wait_20261101", (string?)body["tools"]![1]!["type"]);
        Assert.Equal("auto", (string?)body["tool_choice"]!["type"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "replaces a running result when an empty turn leaves both results in one message",
        Coverage = UpstreamCoverage.Covered,
        Commit = RunCommit
    )]
    public async Task Replaces_a_running_result_when_an_empty_turn_leaves_both_results_in_one_message()
    {
        var handler = LanguageModelTestSupport.JsonFixture("anthropic-text");

        await AnthropicParity.Generate(
            AnthropicParity.Client(handler),
            "claude-opus-4-8",
            new LanguageModelCallOptions
            {
                Prompt =
                [
                    .. Prompt(),
                    new AssistantModelMessage([new AssistantTextPart("")]),
                    new ToolModelMessage("a", "build", "Done", false, "text"),
                ],
                Tools = [Function("build"), Wait()],
            }
        );

        var body = JsonNode.Parse(handler.Body)!;
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"type\":\"tool_result\",\"tool_use_id\":\"a\",\"content\":\"Done\"}]"
                ),
                body["messages"]![2]!["content"]
            )
        );
    }

    [Theory]
    [InlineData("none", new[] { "json" })]
    [InlineData("tool", new[] { "build", "wait", "json" })]
    [UpstreamTest(
        Prefix + "keeps wait only when JSON mode retains async tools ($choice.type)",
        Coverage = UpstreamCoverage.Covered,
        Commit = RunCommit
    )]
    public async Task Keeps_wait_only_when_JSON_mode_retains_async_tools(
        string choice,
        string[] expected
    )
    {
        var handler = LanguageModelTestSupport.JsonFixture("anthropic-text");

        await AnthropicParity.Generate(
            AnthropicParity.Client(handler),
            "claude-opus-4-8",
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                Tools = [AsyncBuild(), Wait()],
                ToolChoice = choice == "none" ? ToolChoice.None : ToolChoice.Tool("build"),
                JsonSchema = AnthropicParity.Json("{\"type\":\"object\"}"),
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["anthropic"] = AnthropicParity.Json("{\"structuredOutputMode\":\"jsonTool\"}"),
                },
            }
        );

        Assert.Equal(expected, ToolNames(JsonNode.Parse(handler.Body)!));
    }

    private static LanguageModelTool Function(string name) =>
        new(name, null, AnthropicParity.Json("{\"type\":\"object\"}"));

    private static LanguageModelTool AsyncBuild() =>
        new("build", null, AnthropicParity.Json("{\"type\":\"object\"}"))
        {
            ProviderOptions = new AnthropicToolOptions { Async = true },
        };

    private static IEnumerable<string?> ToolNames(JsonNode body) =>
        body["tools"]!.AsArray().Select(tool => (string?)tool!["name"]);

    [Fact]
    [UpstreamTest(
        Prefix + "requires the wait tool for a running call",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Requires_the_wait_tool_for_a_running_call()
    {
        var handler = AnthropicParity.Ok();

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            AnthropicParity.Generate(
                AnthropicParity.Client(handler),
                "claude-opus-4-8",
                new LanguageModelCallOptions { Prompt = Prompt() }
            )
        );

        Assert.Contains("wait_20261101", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "checks model support before sending a request",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Checks_model_support_before_sending_a_request()
    {
        var language = (AnthropicLanguageCapabilities)
            AnthropicModelCapabilitiesLookup
                .Get("claude-opus-4-8")!
                .Endpoints["messages"]
                .Capabilities.Language!;
        Assert.Equal(ModelCapability.Supported, ((AnthropicToolCapabilities)language.Tools).Async);
        var handler = AnthropicParity.Ok();

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            AnthropicParity.Generate(
                AnthropicParity.Client(handler),
                "claude-opus-4-7",
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                    Tools = [Wait()],
                }
            )
        );

        Assert.Contains("does not support async tools", error.Message);
        Assert.Equal(0, handler.Calls);
    }
}
