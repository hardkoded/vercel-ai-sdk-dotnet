// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; apply_patch tool streaming</c>.</summary>
public sealed class DoStreamApplyPatchToolStreamingTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > apply_patch tool streaming::";

    [Fact]
    [UpstreamTest(
        Id + "should handle apply_patch tool calls in streaming mode",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_apply_patch_tool_calls_in_streaming_mode()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse("openai-apply-patch-tool.1"),
            "gpt-5.1-2025-11-13",
            OpenAIResponsesStreamSupport.Options(
                tools: new[]
                {
                    OpenAIResponsesStreamSupport.ProviderTool(
                        "openai.apply_patch",
                        "apply_patch",
                        """{}"""
                    ),
                }
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.apply-patch"
        );

        var finish = Assert.IsType<FinishStreamPart>(
            Assert.Single(run.Parts.OfType<FinishStreamPart>())
        );
        Assert.Equal(FinishReason.ToolCalls, finish.FinishReason);
        Assert.Null(finish.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Id + "should stream apply_patch delete_file calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_apply_patch_delete_file_calls()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse("openai-apply-patch-tool-delete.1"),
            "gpt-5.1-2025-11-13",
            OpenAIResponsesStreamSupport.Options(
                tools: new[]
                {
                    OpenAIResponsesStreamSupport.ProviderTool(
                        "openai.apply_patch",
                        "apply_patch",
                        """{}"""
                    ),
                }
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.apply-patch-delete"
        );
    }
}
