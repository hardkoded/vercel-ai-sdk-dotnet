// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertToOpenAIResponsesInputSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; system messages</c>.</summary>
public sealed class SystemMessagesTests
{
    private const string P =
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > system messages::";

    [Fact]
    [UpstreamTest(
        P + "should convert system messages to system role",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_system_messages_to_system_role()
    {
        var result = ConvertInput(
            new ModelMessage[] { new SystemModelMessage("Hello") },
            store: true
        );

        AssertInput("""[{ "role": "system", "content": "Hello" }]""", result.Input);
    }

    [Fact]
    [UpstreamTest(
        P + "should convert system messages to developer role",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_system_messages_to_developer_role()
    {
        var result = ConvertInput(
            new ModelMessage[] { new SystemModelMessage("Hello") },
            store: true,
            systemMessageMode: "developer"
        );

        AssertInput("""[{ "role": "developer", "content": "Hello" }]""", result.Input);
    }

    [Fact]
    [UpstreamTest(
        P + "should add a prompt cache breakpoint to a system message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_a_prompt_cache_breakpoint_to_a_system_message()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new SystemModelMessage(
                    "Hello",
                    Options("openai", """{"promptCacheBreakpoint":{"mode":"explicit"}}""")
                ),
            },
            store: true,
            systemMessageMode: "developer"
        );

        AssertInput(
            """
            [{
              "role": "developer",
              "content": [{
                "type": "input_text",
                "text": "Hello",
                "prompt_cache_breakpoint": { "mode": "explicit" }
              }]
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(P + "should remove system messages", Coverage = UpstreamCoverage.Covered)]
    public void Should_remove_system_messages()
    {
        var result = ConvertInput(
            new ModelMessage[] { new SystemModelMessage("Hello") },
            store: true,
            systemMessageMode: "remove"
        );

        Assert.Empty(result.Input);
    }
}
