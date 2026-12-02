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

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>textEmbeddingModel</c> &gt; <c>default (plain HTTP) path</c>.</summary>
public sealed class TextEmbeddingModelDefaultPlainHTTPPathTests
{
    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "textEmbeddingModel > default (plain HTTP) path::should cap embeddings per call at 128 so embedMany splits larger inputs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Embeddings_are_capped_at_128_per_call()
    {
        Assert.Equal(128, Embed(new RequestCaptureHandler(), SyncUrl, null).MaxEmbeddingsPerCall);
    }
}
