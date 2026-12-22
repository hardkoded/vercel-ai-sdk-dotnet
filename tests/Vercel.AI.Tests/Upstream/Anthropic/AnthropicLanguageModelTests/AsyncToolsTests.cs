// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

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
