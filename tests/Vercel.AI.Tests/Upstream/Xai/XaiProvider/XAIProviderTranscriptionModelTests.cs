// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using static Vercel.AI.Tests.Upstream.Xai.XaiProvider.XaiProviderTestSupport;
using XaiTranscriptionType = Vercel.AI.Xai.XaiTranscriptionModel;

namespace Vercel.AI.Tests.Upstream.Xai.XaiProvider;

/// <summary>Port of <c>xai-provider.test.ts</c> &gt; <c>xAIProvider &gt; transcriptionModel</c>.</summary>
public sealed class XAIProviderTranscriptionModelTests
{
    private const string Suite =
        "packages/xai/src/xai-provider.test.ts::xAIProvider > transcriptionModel::";

    [Fact]
    [UpstreamTest(
        Suite + "should construct a transcription model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_construct_a_transcription_model_with_correct_configuration()
    {
        var provider = Create();

        var model = provider.TranscriptionModel();

        Assert.Equal("", model.ModelId);
        Assert.Equal("xai.transcription", model.Provider);
        Assert.Equal(DefaultBaseUrl, provider.Options.BaseUrl);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should use custom baseURL and headers for transcription models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_baseURL_and_headers_for_transcription_models()
    {
        var provider = Create(
            CustomBaseUrl,
            new Dictionary<string, string?> { ["Custom-Header"] = "test-value" }
        );

        provider.TranscriptionModel();

        Assert.Equal(CustomBaseUrl, provider.Options.BaseUrl);
        AssertHeaders(await provider.CreateHeadersAsync(CancellationToken.None));
    }

    [Fact]
    [UpstreamTest(
        Suite + "should create a transcription model via .transcription() alias",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_a_transcription_model_via_transcription_alias()
    {
        var provider = Create();

        var model = provider.TranscriptionModel();

        Assert.IsType<XaiTranscriptionType>(model);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should pass the transcription model id to the constructor",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_the_transcription_model_id_to_the_constructor()
    {
        var provider = Create();

        var model = provider.TranscriptionModel("grok-voice-transcribe-2.0");

        Assert.Equal("grok-voice-transcribe-2.0", model.ModelId);
    }
}
