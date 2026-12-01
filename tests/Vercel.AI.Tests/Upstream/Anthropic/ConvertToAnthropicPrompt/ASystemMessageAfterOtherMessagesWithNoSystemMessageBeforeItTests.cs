// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Anthropic;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.ConvertToAnthropicPrompt;

/// <summary>Port of <c>convert-to-anthropic-prompt.test.ts</c> &gt; <c>system messages</c> &gt; <c>a system message after other messages with no system message before it</c>.</summary>
public sealed class ASystemMessageAfterOtherMessagesWithNoSystemMessageBeforeItTests
{
    private const string Prefix =
        "packages/anthropic/src/convert-to-anthropic-prompt.test.ts::system messages > a system message after other messages with no system message before it::";

    private static ModelMessage[] Prompt()
    {
        using var document = JsonDocument.Parse(
            "{\"anthropic\":{\"cacheControl\":{\"type\":\"ephemeral\"}}}"
        );
        var options = document
            .RootElement.EnumerateObject()
            .ToDictionary(property => property.Name, property => property.Value.Clone());
        return [new UserModelMessage("hi"), new SystemModelMessage("be concise", options)];
    }

    private static void AssertJson(string expected, JsonNode? actual) =>
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expected), actual),
            "Expected " + expected + " but was " + (actual?.ToJsonString() ?? "null")
        );

    [Fact]
    [UpstreamTest(
        Prefix + "should become the top-level system prompt by default",
        Coverage = UpstreamCoverage.Covered,
        Commit = "55d9909f1c40590f79f8773ec2dd1c2120433c84"
    )]
    public void Should_become_the_top_level_system_prompt_by_default()
    {
        var result = AnthropicPrompt.Convert(Prompt());

        AssertJson(
            "[{\"type\":\"text\",\"text\":\"be concise\",\"cache_control\":{\"type\":\"ephemeral\"}}]",
            result.System
        );
        Assert.Single(result.Messages);
        AssertJson(
            "{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"hi\"}]}",
            result.Messages[0]
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should stay in place with its cache control when keepMidConversationSystemMessages is set",
        Coverage = UpstreamCoverage.Covered,
        Commit = "55d9909f1c40590f79f8773ec2dd1c2120433c84"
    )]
    public void Should_stay_in_place_with_its_cache_control_when_keepMidConversationSystemMessages_is_set()
    {
        var result = AnthropicPrompt.Convert(Prompt(), keepMidConversationSystemMessages: true);

        Assert.Null(result.System);
        Assert.Equal(2, result.Messages.Count);
        AssertJson(
            "{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"hi\"}]}",
            result.Messages[0]
        );
        AssertJson(
            "{\"role\":\"system\",\"content\":[{\"type\":\"text\",\"text\":\"be concise\",\"cache_control\":{\"type\":\"ephemeral\"}}]}",
            result.Messages[1]
        );
        Assert.Contains("mid-conversation-system-2026-04-07", result.Betas);
    }
}
