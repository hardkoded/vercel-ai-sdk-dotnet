// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.Baseten;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.BasetenTestSupport;

namespace Vercel.AI.Tests.BasetenProviderTests;

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>imageModel</c>.</summary>
public sealed class ImageModelTests
{
    [Fact]
    [UpstreamTest(
        "packages/baseten/src/baseten-provider.unit.test.ts::BasetenProvider > imageModel::should throw NoSuchModelError for unsupported image models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Images_are_rejected()
    {
        var error = Assert.Throws<AiSdkException>(() =>
            BasetenProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .ImageModel("image")
        );
        Assert.Equal("Provider 'baseten' does not support image model 'image'.", error.Message);
    }
}
