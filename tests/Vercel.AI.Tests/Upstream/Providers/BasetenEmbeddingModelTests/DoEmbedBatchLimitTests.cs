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

namespace Vercel.AI.Tests.BasetenEmbeddingModelTests;

/// <summary>Port of <c>baseten-embedding-model.test.ts</c> &gt; <c>doEmbed</c> &gt; <c>batch limit</c>.</summary>
public sealed class DoEmbedBatchLimitTests
{
    [Fact]
    [UpstreamTest(
        "packages/baseten/src/baseten-embedding-model.test.ts::doEmbed > batch limit::should reject more than 128 values",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task More_than_128_embeddings_are_rejected()
    {
        var values = new string[129];
        for (var i = 0; i < values.Length; i++)
        {
            values[i] = "v";
        }

        var model = Embed(new RequestCaptureHandler(), "https://model.example/sync/v1", "embed");
        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            model.DoEmbedAsync(values, null, CancellationToken.None)
        );
        Assert.Contains("128", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Embedding + " > batch limit::should accept 128 values",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Embeddings_accept_128_values()
    {
        var values = new string[128];
        var data = new string[128];
        for (var i = 0; i < values.Length; i++)
        {
            values[i] = "value " + i;
            data[i] = "{\"object\":\"embedding\",\"index\":" + i + ",\"embedding\":[0.1]}";
        }

        var capture = new RequestCaptureHandler
        {
            ResponseBody = "{\"object\":\"list\",\"data\":[" + string.Join(",", data) + "]}",
        };
        var result = await Embed(capture, SyncUrl, null)
            .DoEmbedAsync(values, null, CancellationToken.None);
        Assert.Equal(128, result.Embeddings.Count);
    }
}
