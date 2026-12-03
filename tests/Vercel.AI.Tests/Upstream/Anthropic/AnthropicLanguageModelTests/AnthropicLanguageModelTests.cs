// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.AnthropicLanguageModelTests;

/// <summary>Port of the tests of <c>anthropic-language-model.test.ts</c> &gt; <c>AnthropicLanguageModel</c> that sit outside a nested <c>describe</c>.</summary>
public sealed class AnthropicLanguageModelTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel::ignores typed ping opt-in for non-streaming requests",
        Coverage = UpstreamCoverage.Covered,
        Commit = "97540149254736e8d566d432ccb7abf7b1cebbb3"
    )]
    public async Task Ignores_typed_ping_opt_in_for_non_streaming_requests()
    {
        var handler = AnthropicParity.Ok();

        var result = await AnthropicParity.Generate(
            AnthropicParity.Client(handler),
            "claude-3-haiku-20240307",
            AnthropicParity.WithProvider("{\"includePings\":true}")
        );

        Assert.Contains(result.Content, part => part is GeneratedText);
        using var body = JsonDocument.Parse(handler.Body);
        Assert.False(body.RootElement.TryGetProperty("includePings", out _));
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel::keeps a later system message in messages with midConversationSystemMessages",
        Coverage = UpstreamCoverage.Covered,
        Commit = "55d9909f1c40590f79f8773ec2dd1c2120433c84"
    )]
    public async Task Keeps_a_later_system_message_in_messages_with_midConversationSystemMessages()
    {
        var handler = AnthropicParity.Ok();
        var options = AnthropicParity.Hello();
        options.Prompt =
        [
            .. options.Prompt,
            new SystemModelMessage(
                "Be concise.",
                new Dictionary<string, JsonElement>
                {
                    ["anthropic"] = AnthropicParity.Json(
                        "{\"cacheControl\":{\"type\":\"ephemeral\"}}"
                    ),
                }
            ),
        ];
        options.ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["anthropic"] = AnthropicParity.Json("{\"midConversationSystemMessages\":true}"),
        };

        await AnthropicParity.Generate(
            AnthropicParity.Client(handler),
            "claude-3-haiku-20240307",
            options
        );

        var body = JsonNode.Parse(handler.Body)!;
        Assert.Null(body["system"]);
        Assert.Null(body["midConversationSystemMessages"]);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"Hello\"}]},{\"role\":\"system\",\"content\":[{\"type\":\"text\",\"text\":\"Be concise.\",\"cache_control\":{\"type\":\"ephemeral\"}}]}]"
                ),
                body["messages"]
            )
        );
        Assert.Contains("mid-conversation-system-2026-04-07", handler.Headers["anthropic-beta"]);
    }
}
