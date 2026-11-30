// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;
using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.StreamExpectations;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>raw chunks</c>.</summary>
public sealed class RawChunksTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::raw chunks::should include raw chunks when includeRawChunks is true",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_raw_chunks_when_includeRawChunks_is_true()
    {
        var handler = Chunks(
            """{"id":"chat-id","choices":[{"delta":{"content":"Hello"}}]}""",
            """{"choices":[{"delta":{},"finish_reason":"stop"}]}"""
        );
        var options = TestPrompt();
        options.IncludeRawChunks = true;

        var events = await Stream(Model(handler), options);

        AssertJson(
            Join(
                StreamStart,
                """{"type":"raw","rawValue":{"choices":[{"delta":{"content":"Hello"}}],"id":"chat-id"}}""",
                """{"type":"response-metadata","id":"chat-id"}""",
                TextStart(),
                TextDelta("Hello"),
                """{"type":"raw","rawValue":{"choices":[{"delta":{},"finish_reason":"stop"}]}}""",
                TextEnd(),
                Finish("stop", "stop", NoUsage)
            ),
            PartsJson(events)
        );
    }
}
