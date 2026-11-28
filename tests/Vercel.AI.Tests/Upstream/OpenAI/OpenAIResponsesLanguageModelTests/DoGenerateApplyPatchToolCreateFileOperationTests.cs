// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAIResponsesLanguageModelTests.OpenAIResponsesGenerateSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; apply_patch tool &gt; create_file operation</c>.</summary>
public sealed class DoGenerateApplyPatchToolCreateFileOperationTests
{
    private const string Id = DoGenerate + " > apply_patch tool > create_file operation::";

    private static Task<(LanguageModelGenerateResult Result, OpenAICapture Capture)> Run() =>
        RunFixture(
            "gpt-5.1-2025-11-13",
            "openai-apply-patch-tool.1",
            [ProviderTool("openai.apply_patch", "apply_patch", "{}")]
        );

    [Fact]
    [UpstreamTest(Id + "should send request body with tool", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_request_body_with_tool()
    {
        var (_, capture) = await Run();

        AssertRequestBody(
            capture,
            "{\"input\":"
                + HelloInput
                + ",\"model\":\"gpt-5.1-2025-11-13\",\"tools\":[{\"type\":\"apply_patch\"}]}"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should include apply_patch tool call and result in content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_apply_patch_tool_call_and_result_in_content()
    {
        var (result, _) = await Run();

        OpenAIResponsesSupport.AssertContentSnapshot(
            result.Content,
            "openai-apply-patch-tool.1",
            includeCitations: true
        );
    }

    [Fact]
    [UpstreamTest(Id + "should use tool-calls finish reason", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_use_tool_calls_finish_reason()
    {
        var (result, _) = await Run();

        Assert.Equal(FinishReason.ToolCalls, result.FinishReason);
        Assert.Null(result.RawFinishReason);
    }
}
