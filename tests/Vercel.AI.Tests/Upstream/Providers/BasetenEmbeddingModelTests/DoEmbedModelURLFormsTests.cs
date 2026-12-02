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

/// <summary>Port of <c>baseten-embedding-model.test.ts</c> &gt; <c>doEmbed</c> &gt; <c>modelURL forms</c>.</summary>
public sealed class DoEmbedModelURLFormsTests
{
    [Fact]
    [UpstreamTest(
        "packages/baseten/src/baseten-embedding-model.test.ts::doEmbed > modelURL forms::should append /v1 to a bare /sync URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_sync_url_gains_a_v1_embeddings_path()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"data\":[]}" };
        var model = Embed(capture, "https://model.example/sync", "embed");
        await model.DoEmbedAsync(new[] { "hi" }, null, CancellationToken.None);
        Assert.Equal(
            "https://model.example/sync/v1/embeddings",
            capture.Requests[0].Uri!.AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/baseten/src/baseten-embedding-model.test.ts::doEmbed > modelURL forms::should not double up /v1 for a /sync/v1 URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_sync_v1_url_is_not_doubled()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"data\":[]}" };
        var model = Embed(capture, "https://model.example/sync/v1", "embed");
        await model.DoEmbedAsync(new[] { "hi" }, null, CancellationToken.None);
        Assert.Equal(
            "https://model.example/sync/v1/embeddings",
            capture.Requests[0].Uri!.AbsoluteUri
        );
    }
}
