// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using static Vercel.AI.Tests.Upstream.OpenAI.OpenAIResponsesPrepareTools.OpenAIResponsesPrepareToolsSupport;

namespace Vercel.AI.Tests.OpenAIResponsesVideo;

/// <summary>Port of <c>openai-responses-video.test.ts</c> &gt; <c>OpenAI Responses video understanding &gt; prepareResponsesTools</c>.</summary>
public sealed class PrepareResponsesToolsTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-video.test.ts::OpenAI Responses video understanding > prepareResponsesTools::";

    private static PreparedResponsesTools Prepare(
        bool supportsVideoUnderstanding,
        params Vercel.AI.Provider.LanguageModelTool[] tools
    ) =>
        OpenAIResponsesLanguageModel.PrepareResponsesTools(
            tools,
            null,
            new PrepareResponsesToolsOptions
            {
                SupportsVideoUnderstanding = supportsVideoUnderstanding,
            }
        );

    [Fact]
    [UpstreamTest(
        Id + "prepares openai.video_read with server execution by default when supported",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Prepares_openai_video_read_with_server_execution_by_default_when_supported()
    {
        var result = Prepare(true, ProviderTool("openai.video_read", "video_read", "{}"));

        AssertTools(result, """[{"type":"video_read","execution":"server"}]""");
    }

    [Fact]
    [UpstreamTest(
        Id + "prepares openai.video_read with explicit client execution",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Prepares_openai_video_read_with_explicit_client_execution()
    {
        var result = Prepare(
            true,
            ProviderTool("openai.video_read", "video_read", """{"execution":"client"}""")
        );

        AssertTools(result, """[{"type":"video_read","execution":"client"}]""");
    }

    [Fact]
    [UpstreamTest(
        Id + "rejects openai.video_read when the model does not support video understanding",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Rejects_openai_video_read_when_the_model_does_not_support_video_understanding()
    {
        Assert.Throws<UnsupportedFunctionalityException>(() =>
            Prepare(
                false,
                ProviderTool("openai.video_read", "video_read", """{"execution":"server"}""")
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "rejects duplicate openai.video_read tools in one request",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Rejects_duplicate_openai_video_read_tools_in_one_request()
    {
        Assert.Throws<UnsupportedFunctionalityException>(() =>
            Prepare(
                true,
                ProviderTool("openai.video_read", "video_read", """{"execution":"server"}"""),
                ProviderTool("openai.video_read", "video_read_2", """{"execution":"server"}""")
            )
        );
    }
}
