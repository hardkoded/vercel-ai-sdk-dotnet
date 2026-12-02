// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.MistralChatLanguageModelTests.MistralChatTestSupport;

namespace Vercel.AI.Tests.MistralChatLanguageModelTests;

/// <summary>Port of <c>mistral-chat-language-model.test.ts</c> &gt; <c>doGenerate &gt; text</c>.</summary>
public sealed class DoGenerateTextTests
{
    private const string Prefix =
        "packages/mistral/src/mistral-chat-language-model.test.ts::doGenerate > text::";

    private static readonly string ExpectedText =
        "**Holiday Name: \"World Kindness Day of Sharing\"**\n\n**Date:** The third Saturday in October\n\n**Purpose:** To celebrate and promote acts of kindness, generosity, and connection by sharing something meaningful with others—whether it's time, skills, stories, or physical items.\n\n### **Traditions & Customs:**\n\n1. **\"Share a Skill\" Exchanges:**\n   - People teach others something they're good at—cooking, crafting, gardening, or even life advice—free of charge. Community centers, schools, and online platforms host skill-sharing sessions.\n\n2. **\"Story Swap\" Gatherings:**\n   - Friends and strangers meet in parks, cafes, or virtual spaces to share personal stories, jokes, or wisdom. The goal is to foster empathy and connection through storytelling.\n\n3. **\"Kindness Kits\" for Strangers:**\n   - People assemble small care packages (handwritten notes, snacks, seeds, or handmade crafts) and leave them in public places (libraries, bus stops, parks) for others to find.\n\n4. **\"Pay It Forward\" Chains:**\n   - Individuals perform random acts of kindness (buying coffee for the next person, donating to a cause, or helping a neighbor) and encourage others to do the same.\n\n5. **\"Memory Lane\" Sharing:**\n   - Families and friends gather to share old photos, heirlooms, or family recipes, passing down traditions and creating new ones.\n\n6. **\"Global Kindness Map\":**\n   - An interactive online map where people pin acts of kindness they've done or received, inspiring others to contribute.\n\n**Symbol:** A **hand holding a heart** (representing giving and compassion).\n\n**Food & Drink:** \"Kindness Cookies\" (homemade treats shared with neighbors) and \"Unity Tea\" (a blend of herbs from different cultures, symbolizing harmony).\n\n**Why It's Special:** Unlike commercial holidays, this day focuses on **meaningful human connection**—reminding everyone that kindness is a universal language.\n\nWould you celebrate it? What would you share? 😊";

    [Fact]
    [UpstreamTest(Prefix + "should extract text content", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_extract_text_content()
    {
        var capture = JsonFixture("mistral-text");

        var result = await Model(capture).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        var text = Assert.IsType<GeneratedText>(Assert.Single(result.Content));
        Assert.Equal(ExpectedText, text.Text);
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("stop", result.RawFinishReason);
        Assert.Equal("5319bd0299614c679a0068a4f2c8ffd0", result.ResponseId);
        Assert.Equal("mistral-small-latest", result.ResponseModelId);
        Assert.Equal(
            new DateTimeOffset(2026, 1, 22, 13, 32, 0, TimeSpan.Zero),
            result.ResponseTimestamp
        );
        Assert.Equal(2, result.ResponseHeaders.Count);
        Assert.Equal("2287", result.ResponseHeaders["content-length"]);
        Assert.StartsWith("application/json", result.ResponseHeaders["content-type"]);
        var usage = result.Usage;
        Assert.Equal(13, usage.InputTokens);
        Assert.Equal(13, usage.NoCacheInputTokens);
        Assert.Null(usage.CacheReadTokens);
        Assert.Null(usage.CacheWriteTokens);
        Assert.Equal(434, usage.OutputTokens);
        Assert.Equal(434, usage.TextTokens);
        Assert.Null(usage.ReasoningTokens);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(usage.Raw!.Value.GetRawText()),
                JsonNode.Parse(
                    "{\"completion_tokens\":434,\"prompt_tokens\":13,\"total_tokens\":447}"
                )
            )
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(Prefix + "should send correct request body", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_correct_request_body()
    {
        var capture = JsonFixture("mistral-text");

        await Model(capture).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        Assert.True(
            JsonNode.DeepEquals(
                Body(capture),
                JsonNode.Parse(
                    "{\"messages\":[{\"content\":[{\"text\":\"Hello\",\"type\":\"text\"}],\"role\":\"user\"}],\"model\":\"mistral-small-latest\"}"
                )
            )
        );
    }
}
