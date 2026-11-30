// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceFixture;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceImageModel.ByteDanceImageModelFixture;

namespace Vercel.AI.Tests.Upstream.ByteDance.ByteDanceImageModel;

/// <summary>Port of <c>bytedance-image-model.test.ts</c> &gt; <c>ByteDanceImageModel</c> &gt; <c>constructor</c>.</summary>
public sealed class ConstructorTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-image-model.test.ts::ByteDanceImageModel > constructor::";

    [Fact]
    [UpstreamTest(
        Prefix + "should expose correct provider and model information",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_expose_correct_provider_and_model_information()
    {
        var model = ImageModel(new ParityHandler());
        Assert.Equal("bytedance.image", model.Provider);
        Assert.Equal(ImageModelId, model.ModelId);
        Assert.Equal(1, model.MaxImagesPerCall);
    }
}
