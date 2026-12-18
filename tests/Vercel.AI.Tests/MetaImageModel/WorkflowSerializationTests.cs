// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.MetaImageModel.MetaImageModelTestSupport;

namespace Vercel.AI.Tests.MetaImageModel;

/// <summary>Port of <c>meta-image-model.test.ts</c> &gt; <c>workflow serialization</c>.</summary>
public sealed class WorkflowSerializationTests
{
    [Fact]
    [UpstreamTest(
        Prefix + " > workflow serialization::restores a model that sends the same request",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Restores_a_model_that_sends_the_same_request()
    {
        var (_, model, handler) = Create();

        var serialized = model.Serialize();

        Assert.Equal("muse-image-1.0", serialized.ModelId);
        Assert.Equal(
            ["baseURL", "headers", "provider"],
            serialized.Config.Keys.OrderBy(key => key, StringComparer.Ordinal)
        );
        Assert.Equal("meta.image", serialized.Config["provider"]);
        Assert.Equal("https://api.meta.ai/v1", serialized.Config["baseURL"]);

        var headers = Assert.IsAssignableFrom<IDictionary<string, object?>>(
            serialized.Config["headers"]
        );
        Assert.Equal("Bearer test-api-key", headers["Authorization"]);
        Assert.StartsWith("ai-sdk/meta/", (string)headers["User-Agent"]!);

        var restored = Vercel.AI.Meta.MetaImageModel.Deserialize(
            JsonSerializer.Deserialize<SerializedModelOptions>(
                JsonSerializer.Serialize(serialized)
            )!,
            handler: handler
        );
        var result = await restored.DoGenerateAsync(Call(), CancellationToken.None);

        Assert.Single(result.Images);
        Assert.Equal("Bearer test-api-key", handler.Calls[0].Headers["Authorization"]);
    }
}
