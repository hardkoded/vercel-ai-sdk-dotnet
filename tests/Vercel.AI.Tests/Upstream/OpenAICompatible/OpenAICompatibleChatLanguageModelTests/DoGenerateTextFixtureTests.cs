// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doGenerate &gt; text (fixture)</c>.</summary>
public sealed class DoGenerateTextFixtureTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > text (fixture)::should extract text content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_text_content()
    {
        var handler = JsonFixture("xai-text");

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(Snapshot("doGenerate-text").ToJsonString(), ResultJson(result));
    }
}
