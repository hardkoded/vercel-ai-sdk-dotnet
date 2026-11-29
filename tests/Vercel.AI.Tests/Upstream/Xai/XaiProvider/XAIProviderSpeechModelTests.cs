// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using static Vercel.AI.Tests.Upstream.Xai.XaiProvider.XaiProviderTestSupport;
using XaiSpeechType = Vercel.AI.Xai.XaiSpeechModel;

namespace Vercel.AI.Tests.Upstream.Xai.XaiProvider;

/// <summary>Port of <c>xai-provider.test.ts</c> &gt; <c>xAIProvider &gt; speechModel</c>.</summary>
public sealed class XAIProviderSpeechModelTests
{
    private const string Suite =
        "packages/xai/src/xai-provider.test.ts::xAIProvider > speechModel::";

    [Fact]
    [UpstreamTest(
        Suite + "should construct a speech model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_construct_a_speech_model_with_correct_configuration()
    {
        var provider = Create();

        var model = provider.SpeechModel();

        Assert.Equal("", model.ModelId);
        Assert.Equal("xai.speech", model.Provider);
        Assert.Equal(DefaultBaseUrl, provider.Options.BaseUrl);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should use custom baseURL and headers for speech models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_baseURL_and_headers_for_speech_models()
    {
        var provider = Create(
            CustomBaseUrl,
            new Dictionary<string, string?> { ["Custom-Header"] = "test-value" }
        );

        provider.SpeechModel();

        Assert.Equal(CustomBaseUrl, provider.Options.BaseUrl);
        AssertHeaders(await provider.CreateHeadersAsync(CancellationToken.None));
    }

    [Fact]
    [UpstreamTest(
        Suite + "should create a speech model via .speech() alias",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_a_speech_model_via_speech_alias()
    {
        var provider = Create();

        var model = provider.SpeechModel();

        Assert.IsType<XaiSpeechType>(model);
    }
}
