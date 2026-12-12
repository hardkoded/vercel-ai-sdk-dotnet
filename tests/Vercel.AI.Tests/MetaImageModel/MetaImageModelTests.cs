// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Meta;
using static Vercel.AI.Tests.MetaImageModel.MetaImageModelTestSupport;

namespace Vercel.AI.Tests.MetaImageModel;

public sealed class MetaImageModelTests
{
    [Fact]
    [UpstreamTest(
        Prefix + "::exposes the model information",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Exposes_the_model_information()
    {
        var (_, model, _) = Create();

        Assert.Equal("meta.image", model.Provider);
        Assert.Equal("muse-image-1.0", model.ModelId);
        Assert.Equal("v4", model.SpecificationVersion);
        Assert.Equal(10, model.MaxImagesPerCall);
        Assert.True(model.SupportsFileInputs);
        Assert.False(model.SupportsMaskInputs);
    }
}
