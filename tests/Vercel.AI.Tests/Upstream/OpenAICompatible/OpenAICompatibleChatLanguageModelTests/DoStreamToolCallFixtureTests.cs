// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doStream &gt; tool call (fixture)</c>.</summary>
public sealed class DoStreamToolCallFixtureTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doStream > tool call (fixture)::should stream tool call content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_tool_call_content()
    {
        var handler = ChunksFixture("xai-tool-call");

        var events = await Stream(Model(handler), TestPrompt());

        AssertJson(Snapshot("doStream-tool-call").ToJsonString(), PartsJson(events));
    }
}
