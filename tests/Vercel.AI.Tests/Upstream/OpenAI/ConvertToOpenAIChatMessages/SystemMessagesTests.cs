// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.ConvertToOpenAIChatMessages.ConvertToOpenAIChatMessagesSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIChatMessages;

/// <summary>Port of <c>convert-to-openai-chat-messages.test.ts</c> &gt; <c>system messages</c>.</summary>
public sealed class SystemMessagesTests
{
    private const string Prefix =
        "packages/openai/src/chat/convert-to-openai-chat-messages.test.ts::";

    [Fact]
    [UpstreamTest(
        Prefix + "system messages::should forward system messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_forward_system_messages()
    {
        var result = Convert(new SystemModelMessage("You are a helpful assistant."));

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"system\",\"content\":\"You are a helpful assistant.\"}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "system messages::should convert system messages to developer messages when requested",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_system_messages_to_developer_messages_when_requested()
    {
        var result = Convert(new SystemModelMessage("You are a helpful assistant."), "developer");

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"developer\",\"content\":\"You are a helpful assistant.\"}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "system messages::should add a prompt cache breakpoint to a system message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_a_prompt_cache_breakpoint_to_a_system_message()
    {
        var result = Convert(new SystemModelMessage("You are a helpful assistant.", Breakpoint()));

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"system\",\"content\":[{\"type\":\"text\",\"text\":\"You are a helpful assistant.\",\"prompt_cache_breakpoint\":{\"mode\":\"explicit\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "system messages::should remove system messages when requested",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_remove_system_messages_when_requested()
    {
        var result = Convert(new SystemModelMessage("You are a helpful assistant."), "remove");

        Assert.Empty(result.Messages);
    }
}
