// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doGenerate &gt; tool call (fixture)</c>.</summary>
public sealed class DoGenerateToolCallFixtureTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > tool call (fixture)::should extract tool call content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_tool_call_content()
    {
        var handler = JsonFixture("xai-tool-call");

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(Snapshot("doGenerate-tool-call").ToJsonString(), ResultJson(result));
    }
}
