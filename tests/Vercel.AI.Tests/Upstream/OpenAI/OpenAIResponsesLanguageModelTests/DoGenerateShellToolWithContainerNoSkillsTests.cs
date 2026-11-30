// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAIResponsesLanguageModelTests.OpenAIResponsesGenerateSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; shell tool with container (no skills)</c>.</summary>
public sealed class DoGenerateShellToolWithContainerNoSkillsTests
{
    private const string Id = DoGenerate + " > shell tool with container (no skills)::";

    private static Task<(LanguageModelGenerateResult Result, OpenAICapture Capture)> Run() =>
        RunFixture(
            "gpt-5.2",
            "openai-shell-container.1",
            [ProviderTool("openai.shell", "shell", """{"environment":{"type":"containerAuto"}}""")]
        );

    [Fact]
    [UpstreamTest(
        Id + "should send request body with shell tool and container environment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_request_body_with_shell_tool_and_container_environment()
    {
        var (_, capture) = await Run();

        AssertRequestBody(
            capture,
            "{\"input\":"
                + HelloInput
                + ",\"model\":\"gpt-5.2\",\"tools\":[{\"environment\":{\"type\":\"container_auto\"},\"type\":\"shell\"}]}"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should include shell tool call and server-executed result in content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_shell_tool_call_and_server_executed_result_in_content()
    {
        var (result, _) = await Run();

        OpenAIResponsesSupport.AssertContentSnapshot(
            result.Content,
            "openai-shell-container.1",
            includeCitations: true
        );
    }
}
