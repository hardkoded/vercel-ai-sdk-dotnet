// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertToOpenAIResponsesInputSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; explicit message item types</c>.</summary>
public sealed class ExplicitMessageItemTypesTests
{
    private const string P =
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > explicit message item types::";

    [Fact]
    [UpstreamTest(
        P + "should add the message type to system, user, and assistant messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_the_message_type_to_system_user_and_assistant_messages()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new SystemModelMessage("You are helpful."),
                new UserModelMessage("Hello"),
                Assistant(new AssistantTextPart("Hi!")),
            },
            store: true,
            providerOptionsName: "azure",
            explicitMessageItemType: true
        );

        AssertInput(
            """
            [
              { "type": "message", "role": "system", "content": "You are helpful." },
              { "type": "message", "role": "user", "content": [{ "type": "input_text", "text": "Hello" }] },
              { "type": "message", "role": "assistant", "content": "Hi!" }
            ]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should add the message type to developer messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_the_message_type_to_developer_messages()
    {
        var result = ConvertInput(
            new ModelMessage[] { new SystemModelMessage("You are helpful.") },
            store: true,
            systemMessageMode: "developer",
            providerOptionsName: "azure",
            explicitMessageItemType: true
        );

        AssertInput(
            """[{ "type": "message", "role": "developer", "content": "You are helpful." }]""",
            result.Input
        );
    }
}
