// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.TopazVideoModel.TopazVideoModelFixture;

namespace Vercel.AI.Tests.TopazVideoModel;

/// <summary>Port of <c>topaz-video-model.test.ts</c> &gt; <c>TopazVideoModel</c> &gt; <c>constructor</c>.</summary>
public sealed class ConstructorTests
{
    private const string Id =
        "packages/topaz/src/topaz-video-model.test.ts::TopazVideoModel > constructor::";

    [Fact]
    [UpstreamTest(
        Id + "exposes provider and model information",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ExposesProviderAndModelInformation()
    {
        var model = CreateModel(CreateServer());

        Assert.Equal("topaz.video", model.Provider);
        Assert.Equal("starlight-precise-2.6", model.ModelId);
        Assert.Equal("v4", model.SpecificationVersion);
        Assert.Equal(1, model.MaxVideosPerCall);
    }

    [Fact]
    [UpstreamTest(
        Id + "supports workflow serialization",
        Coverage = UpstreamCoverage.Partial,
        Note = "The .NET provider also carries its accept header in the serialized config, so the headers are asserted by entry rather than by exact equality."
    )]
    public void SupportsWorkflowSerialization()
    {
        var model = CreateModel(CreateServer());

        var serialized = model.Serialize();

        Assert.Equal("starlight-precise-2.6", serialized.ModelId);
        Assert.Equal("topaz.video", serialized.Config["provider"]);
        Assert.Equal(TestBaseUrl, serialized.Config["baseURL"]);
        var headers = Assert.IsType<Dictionary<string, object?>>(serialized.Config["headers"]);
        Assert.Equal("test-key", headers["X-API-Key"]);
        Assert.Equal("application/json", headers["accept"]);
        Assert.Equal(3, serialized.Config.Count);

        var restored = Vercel.AI.Topaz.TopazVideoModel.Deserialize(
            JsonSerializer.Deserialize<SerializedModelOptions>(
                JsonSerializer.Serialize(serialized)
            )!
        );

        Assert.Equal("topaz.video", restored.Provider);
        Assert.Equal("starlight-precise-2.6", restored.ModelId);
    }
}
