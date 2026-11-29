// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Luma;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Luma.LumaFixture;
using LumaImageModelType = Vercel.AI.Luma.LumaImageModel;
using LumaProviderType = Vercel.AI.Luma.LumaProvider;

namespace Vercel.AI.Tests.Upstream.Luma.LumaImageModel;

/// <summary>Port of <c>luma-image-model.test.ts</c> &gt; <c>LumaImageModel</c> &gt; <c>constructor</c>.</summary>
public sealed class ConstructorTests
{
    private const string Prefix =
        "packages/luma/src/luma-image-model.test.ts::LumaImageModel > constructor::";

    [Fact]
    [UpstreamTest(
        Prefix + "should expose correct provider and model information",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_expose_correct_provider_and_model_information()
    {
        var model = (LumaImageModelType)
            LumaProviderType
                .Create(new OpenAICompatibleOptions { ApiKey = "test-key" })
                .ImageModel("test-model");
        Assert.Equal("luma.image", model.Provider);
        Assert.Equal("test-model", model.ModelId);
        Assert.Equal(1, model.MaxImagesPerCall);
    }
}
