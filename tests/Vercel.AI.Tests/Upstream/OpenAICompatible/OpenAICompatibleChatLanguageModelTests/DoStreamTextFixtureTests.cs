// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doStream &gt; text (fixture)</c>.</summary>
public sealed class DoStreamTextFixtureTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doStream > text (fixture)::should stream text content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_text_content()
    {
        var handler = ChunksFixture("xai-text");

        var events = await Stream(Model(handler), TestPrompt());

        AssertJson(Snapshot("doStream-text").ToJsonString(), PartsJson(events));
    }
}
