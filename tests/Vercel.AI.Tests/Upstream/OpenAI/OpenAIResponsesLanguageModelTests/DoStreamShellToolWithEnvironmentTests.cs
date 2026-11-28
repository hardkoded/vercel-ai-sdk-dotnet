// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; shell tool with environment</c>.</summary>
public sealed class DoStreamShellToolWithEnvironmentTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > shell tool with environment::";

    [Fact]
    [UpstreamTest(
        Id + "should stream shell tool results with server-executed output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_shell_tool_results_with_server_executed_output()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse("openai-shell-skills.1"),
            "gpt-5.2",
            OpenAIResponsesStreamSupport.Options(
                tools: new[]
                {
                    OpenAIResponsesStreamSupport.ProviderTool(
                        "openai.shell",
                        "shell",
                        """{"environment":{"type":"containerAuto"}}"""
                    ),
                }
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.shell-env"
        );
    }
}
