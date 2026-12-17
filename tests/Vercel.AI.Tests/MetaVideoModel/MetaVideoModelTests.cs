// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.MetaVideoModel.MetaVideoModelTestSupport;

namespace Vercel.AI.Tests.MetaVideoModel;

/// <summary>Port of <c>meta-video-model.test.ts</c> &gt; <c>MetaVideoModel</c>, outside any nested describe.</summary>
public sealed class MetaVideoModelTests
{
    [Fact]
    [UpstreamTest(
        Prefix + "::exposes the model information and implements start/status only",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Exposes_the_model_information_and_implements_start_status_only()
    {
        var model = CreateModel(new Server().Handler);

        Assert.Equal("meta.video", model.Provider);
        Assert.Equal("muse-video-2.0", model.ModelId);
        Assert.Equal("v4", model.SpecificationVersion);
        Assert.Equal(1, model.MaxVideosPerCall);
        Assert.False(model.CanGenerate);
        Assert.True(model.CanStart);
        Assert.True(model.CanStatus);
        await Assert.ThrowsAsync<NotSupportedException>(() =>
            model.DoGenerateAsync(Call(), CancellationToken.None)
        );
    }
}
