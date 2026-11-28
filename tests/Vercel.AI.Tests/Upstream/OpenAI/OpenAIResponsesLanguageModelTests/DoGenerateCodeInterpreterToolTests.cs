// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.OpenAIResponsesLanguageModelTests.OpenAIResponsesGenerateSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; code interpreter tool</c>.</summary>
public sealed class DoGenerateCodeInterpreterToolTests
{
    private const string Id = DoGenerate + " > code interpreter tool::";

    private static Task<(LanguageModelGenerateResult Result, OpenAICapture Capture)> Run() =>
        RunFixture(
            "gpt-5-nano",
            "openai-code-interpreter-tool.1",
            [ProviderTool("openai.code_interpreter", "codeExecution", "{}")]
        );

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
            "{\"include\":[\"code_interpreter_call.outputs\"],\"input\":"
                + HelloInput
                + ",\"model\":\"gpt-5-nano\",\"tools\":[{\"container\":{\"type\":\"auto\"},\"type\":\"code_interpreter\"}]}"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should include code interpreter tool call, result, and annotations in content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_code_interpreter_tool_call_result_and_annotations_in_content()
    {
        var (result, _) = await Run();

        OpenAIResponsesSupport.AssertContentSnapshot(
            result.Content,
            "openai-code-interpreter-tool.1",
            includeCitations: true
        );

        var source = Assert.IsType<GeneratedDocumentSource>(
            Assert.Single(result.Content, part =>
                part is GeneratedSource || part is GeneratedDocumentSource
            )
        );
        Assert.Equal("id-0", source.Id);
        Assert.Equal("two_dice_sums_10000.txt", source.Filename);
        Assert.Equal("text/plain", source.MediaType);
        var metadata = source.ProviderMetadata!.Value.GetProperty("openai");
        Assert.Equal(
            "cfile_6903bf45e3288191af3d56e6d23c3a4d",
            metadata.GetProperty("fileId").GetString()
        );
        Assert.Equal(
            "cntr_6903bf2c0470819090b2b1e63e0b66800c139a5d654a42ec",
            metadata.GetProperty("containerId").GetString()
        );
    }
}
