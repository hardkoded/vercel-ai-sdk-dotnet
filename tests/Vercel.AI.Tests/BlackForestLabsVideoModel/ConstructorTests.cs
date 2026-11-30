// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.BlackForestLabsVideoModel.BlackForestLabsVideoModelFixture;
using Model = Vercel.AI.BlackForestLabs.BlackForestLabsVideoModel;

namespace Vercel.AI.Tests.BlackForestLabsVideoModel;

/// <summary>Port of <c>black-forest-labs-video-model.test.ts</c> &gt; <c>BlackForestLabsVideoModel</c> &gt; <c>constructor</c>.</summary>
public sealed class ConstructorTests
{
    [Fact]
    [UpstreamTest(
        "packages/black-forest-labs/src/black-forest-labs-video-model.test.ts::BlackForestLabsVideoModel > constructor::should expose correct provider and model information",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ShouldExposeCorrectProviderAndModelInformation()
    {
        var model = CreateModel(CreateServer());

        Assert.Equal("black-forest-labs.video", model.Provider);
        Assert.Equal("flux-3-video", model.ModelId);
        Assert.Equal("v4", model.SpecificationVersion);
        Assert.Equal(1, model.MaxVideosPerCall);
    }

    [Fact]
    [UpstreamTest(
        "packages/black-forest-labs/src/black-forest-labs-video-model.test.ts::BlackForestLabsVideoModel > constructor::should support workflow serialization",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ShouldSupportWorkflowSerialization()
    {
        var serialized = CreateModel(CreateServer(), () =>
                DateTimeOffset.FromUnixTimeMilliseconds(0)
            )
            .Serialize();

        Assert.Equal("flux-3-video", serialized.ModelId);
        Assert.Equal(
            new[] { "provider", "baseURL", "headers", "pollIntervalMillis", "pollTimeoutMillis" },
            serialized.Config.Keys.OrderBy(key =>
                Array.IndexOf(
                    new[]
                    {
                        "provider",
                        "baseURL",
                        "headers",
                        "pollIntervalMillis",
                        "pollTimeoutMillis",
                    },
                    key
                )
            )
        );
        Assert.Equal("black-forest-labs.video", serialized.Config["provider"]);
        Assert.Equal(TestBaseUrl, serialized.Config["baseURL"]);
        var headers = Assert.IsType<Dictionary<string, object?>>(serialized.Config["headers"]);
        Assert.Equal(new Dictionary<string, object?> { ["x-key"] = "test-key" }, headers);
        Assert.Equal(1, serialized.Config["pollIntervalMillis"]);
        Assert.Equal(5000, serialized.Config["pollTimeoutMillis"]);

        var model = Model.Deserialize(serialized, CreateServer());

        Assert.Equal("black-forest-labs.video", model.Provider);
        Assert.Equal("flux-3-video", model.ModelId);
    }
}
