// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceFixture;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel.ByteDanceVideoModelFixture;

namespace Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel;

/// <summary>Port of <c>bytedance-video-model.test.ts</c> &gt; <c>ByteDanceVideoModel</c> &gt; <c>constructor</c>.</summary>
public sealed class ConstructorTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-video-model.test.ts::ByteDanceVideoModel > constructor::";

    [Fact]
    [UpstreamTest(
        Prefix + "should expose correct provider and model information",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_expose_correct_provider_and_model_information()
    {
        var model = VideoModel(new ParityHandler());
        Assert.Equal("bytedance.video", model.Provider);
        Assert.Equal(VideoModelId, model.ModelId);
        Assert.Equal(1, model.MaxVideosPerCall);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should support different model IDs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_support_different_model_IDs()
    {
        Assert.Equal(
            "seedance-1-5-pro-251215",
            VideoModel(new ParityHandler(), "seedance-1-5-pro-251215").ModelId
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should support custom model IDs", Coverage = UpstreamCoverage.Covered)]
    public void Should_support_custom_model_IDs()
    {
        Assert.Equal("custom-model-id", VideoModel(new ParityHandler(), "custom-model-id").ModelId);
    }
}
