// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.AnthropicLanguageModelTests.AnthropicLanguageModelTestSupport;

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

    [Theory]
    [InlineData("generate", 11802, 192, 21581, 97)]
    [InlineData("stream", 11802, 172, 21553, 100)]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel::preserves recorded Advisor 1h cache writes on $mode",
        Coverage = UpstreamCoverage.Covered,
        Commit = "9415f5c0255005d8c2228e80c02d4b72ca004345"
    )]
    public async Task Preserves_recorded_Advisor_1h_cache_writes_on_mode(
        string mode,
        int firstWrite,
        int secondWrite,
        int input,
        int output
    )
    {
        int[] writes = [firstWrite, secondWrite];
        var options = Options(
            tools:
            [
                ProviderTool(
                    "anthropic.advisor_20260301",
                    "advisor",
                    """{"model":"claude-opus-4-8","caching":{"type":"ephemeral","ttl":"1h"}}"""
                ),
            ]
        );
        LanguageModelUsage usage;
        JsonElement? providerMetadata;
        if (mode == "generate")
        {
            var result = await DoGenerate(
                JsonFixture("anthropic-advisor-cache-1h"),
                options,
                "claude-sonnet-4-6"
            );
            usage = result.Usage;
            providerMetadata = result.ProviderMetadata;
        }
        else
        {
            var parts = await DoStream(
                ChunksFixture("anthropic-advisor-cache-1h"),
                options,
                "claude-sonnet-4-6"
            );
            var finish = parts.OfType<FinishStreamPart>().First();
            usage = finish.Usage;
            providerMetadata = finish.ProviderMetadata;
        }

        var raw = usage.Raw!.Value.GetProperty("iterations").EnumerateArray().ToArray();
        var rawAdvisor = raw.Where(row => row.GetProperty("type").GetString() == "advisor_message")
            .ToArray();
        Assert.Equal(writes.Length, rawAdvisor.Length);
        for (var i = 0; i < writes.Length; i++)
        {
            var split = rawAdvisor[i].GetProperty("cache_creation");
            Assert.Equal(0, split.GetProperty("ephemeral_5m_input_tokens").GetInt32());
            Assert.Equal(writes[i], split.GetProperty("ephemeral_1h_input_tokens").GetInt32());
        }

        var metadata = providerMetadata!
            .Value.GetProperty("anthropic")
            .GetProperty("iterations")
            .EnumerateArray()
            .Where(row => row.GetProperty("type").GetString() == "advisor_message")
            .ToArray();
        Assert.Equal(writes.Length, metadata.Length);
        for (var i = 0; i < writes.Length; i++)
        {
            Assert.Equal("claude-opus-4-8", metadata[i].GetProperty("model").GetString());
            var split = metadata[i].GetProperty("cacheCreation");
            Assert.Equal(0, split.GetProperty("ephemeral5mInputTokens").GetInt32());
            Assert.Equal(writes[i], split.GetProperty("ephemeral1hInputTokens").GetInt32());
        }

        Assert.Equal(input, usage.InputTokens);
        Assert.Equal(0, usage.CacheWriteTokens);
        Assert.Equal(output, usage.OutputTokens);
    }
}
