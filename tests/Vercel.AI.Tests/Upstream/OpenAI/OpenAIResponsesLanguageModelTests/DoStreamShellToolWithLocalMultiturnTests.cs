// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; shell tool with local multiturn</c>.</summary>
public sealed class DoStreamShellToolWithLocalMultiturnTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > shell tool with local multiturn::";

    [Fact]
    [UpstreamTest(
        Id + "should stream follow-up response after local shell tool history",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_follow_up_response_after_local_shell_tool_history()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse("openai-shell-local-multiturn.1"),
            "gpt-5.2",
            DoGenerateShellToolWithLocalMultiturnTests.Options()
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.shell-local-multiturn"
        );
    }
}
