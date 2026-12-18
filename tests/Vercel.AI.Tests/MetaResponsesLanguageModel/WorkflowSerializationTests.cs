// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.MetaResponsesLanguageModel.Support;

namespace Vercel.AI.Tests.MetaResponsesLanguageModel;

/// <summary>Port of <c>meta-responses-language-model.test.ts</c> &gt; <c>MetaResponsesLanguageModel &gt; workflow serialization</c>.</summary>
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
        var capture = JsonFixture("meta-text.1");
        var model = (Vercel.AI.Meta.MetaResponsesLanguageModel)Model(capture);

        var serialized = model.Serialize();

        Assert.Equal("muse-spark-1.3", serialized.ModelId);
        Assert.Equal(
            ["baseURL", "headers", "provider"],
            serialized.Config.Keys.OrderBy(key => key, StringComparer.Ordinal)
        );
        Assert.Equal("meta.responses", serialized.Config["provider"]);
        Assert.Equal("https://api.meta.ai/v1", serialized.Config["baseURL"]);

        var headers = Assert.IsAssignableFrom<IDictionary<string, object?>>(
            serialized.Config["headers"]
        );
        Assert.Equal("Bearer test-api-key", headers["Authorization"]);
        Assert.StartsWith("ai-sdk/meta/", (string)headers["User-Agent"]!);

        var restored = Vercel.AI.Meta.MetaResponsesLanguageModel.Deserialize(
            JsonSerializer.Deserialize<SerializedModelOptions>(
                JsonSerializer.Serialize(serialized)
            )!,
            handler: capture
        );

        Assert.Equal("meta.responses", restored.Provider);
        Assert.Equal("muse-spark-1.3", restored.ModelId);

        await restored.DoGenerateAsync(Call(), CancellationToken.None);

        Assert.Equal("Bearer test-api-key", capture.Headers["Authorization"]);
        var body = BodyOf(capture);
        Assert.Equal("muse-spark-1.3", (string?)body["model"]);
        Assert.Equal("detailed", (string?)body["reasoning"]!["summary"]);
        Assert.False((bool)body["store"]!);
    }
}
