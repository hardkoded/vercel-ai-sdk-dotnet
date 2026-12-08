// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.TopazImageModel.TopazImageModelFixture;

namespace Vercel.AI.Tests.TopazImageModel;

/// <summary>Port of <c>topaz-image-model.test.ts</c> &gt; <c>TopazImageModel</c> &gt; <c>constructor</c>.</summary>
public sealed class ConstructorTests
{
    private const string Id =
        "packages/topaz/src/topaz-image-model.test.ts::TopazImageModel > constructor::";

    [Fact]
    [UpstreamTest(
        Id + "exposes provider and model information",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ExposesProviderAndModelInformation()
    {
        var model = CreateBasicModel(new TopazServer());

        Assert.Equal("topaz.image", model.Provider);
        Assert.Equal("wonder-3.5", model.ModelId);
        Assert.Equal("V4", model.SpecificationVersion);
        Assert.Equal(1, model.MaxImagesPerCall);
        Assert.Equal(true, model.SupportsFileInputs);
        Assert.Equal(false, model.SupportsMaskInputs);
    }

    [Fact]
    [UpstreamTest(
        Id + "supports workflow serialization",
        Coverage = UpstreamCoverage.Partial,
        Note = "The .NET provider also carries its accept header in the serialized config, so the headers are asserted by entry rather than by exact equality."
    )]
    public void SupportsWorkflowSerialization()
    {
        var model = CreateBasicModel(new TopazServer());

        var serialized = model.Serialize();

        Assert.Equal("wonder-3.5", serialized.ModelId);
        Assert.Equal("topaz.image", serialized.Config["provider"]);
        Assert.Equal(TestBaseUrl, serialized.Config["baseURL"]);
        var headers = Assert.IsType<Dictionary<string, object?>>(serialized.Config["headers"]);
        Assert.Equal("test-key", headers["X-API-Key"]);
        Assert.Equal("application/json", headers["accept"]);
        Assert.Equal(3, serialized.Config.Count);

        var restored = Vercel.AI.Topaz.TopazImageModel.Deserialize(
            JsonSerializer.Deserialize<SerializedModelOptions>(
                JsonSerializer.Serialize(serialized)
            )!
        );

        Assert.Equal("topaz.image", restored.Provider);
        Assert.Equal("wonder-3.5", restored.ModelId);
    }
}
