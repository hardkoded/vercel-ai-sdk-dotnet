// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAIResponsesLanguageModelTests.OpenAIResponsesGenerateSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; shell tool</c>.</summary>
public sealed class DoGenerateShellToolTests
{
    private const string Id = DoGenerate + " > shell tool::";

    private static Task<(LanguageModelGenerateResult Result, OpenAICapture Capture)> Run() =>
        RunFixture("gpt-5.1", "openai-shell-tool.1", [ProviderTool("openai.shell", "shell", "{}")]);

    [Fact]
    [UpstreamTest(
        Id + "should send request body with include and tool",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_request_body_with_include_and_tool()
    {
        var (_, capture) = await Run();

        AssertRequestBody(
            capture,
            "{\"input\":" + HelloInput + ",\"model\":\"gpt-5.1\",\"tools\":[{\"type\":\"shell\"}]}"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should include shell tool call and result in content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_shell_tool_call_and_result_in_content()
    {
        var (result, _) = await Run();

        OpenAIResponsesSupport.AssertContentSnapshot(
            result.Content,
            "openai-shell-tool.1",
            includeCitations: true
        );
    }
}
