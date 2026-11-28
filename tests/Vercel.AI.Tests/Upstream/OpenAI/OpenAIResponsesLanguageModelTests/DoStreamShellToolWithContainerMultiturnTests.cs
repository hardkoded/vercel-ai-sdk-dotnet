// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; shell tool with container multiturn</c>.</summary>
public sealed class DoStreamShellToolWithContainerMultiturnTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > shell tool with container multiturn::";

    [Fact]
    [UpstreamTest(
        Id + "should stream follow-up response after shell tool history",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_follow_up_response_after_shell_tool_history()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse("openai-shell-container-multiturn.1"),
            "gpt-5.2",
            DoGenerateShellToolWithContainerMultiturnTests.Options()
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.shell-container-multiturn"
        );
    }
}
