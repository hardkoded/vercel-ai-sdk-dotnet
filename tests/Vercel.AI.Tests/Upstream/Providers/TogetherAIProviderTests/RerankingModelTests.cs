// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using Vercel.AI.TogetherAI;

namespace Vercel.AI.Tests.TogetherAIProviderTests;

/// <summary>Port of <c>togetherai-provider.test.ts</c> &gt; <c>TogetherAIProvider</c> &gt; <c>rerankingModel</c>.</summary>
public sealed class RerankingModelTests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > rerankingModel::should construct a reranking model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reranking_models_use_the_together_reranking_model_and_base_url()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"results\":[]}" };
        var model = Assert.IsType<TogetherAIRerankingModel>(
            TogetherAIProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .RerankingModel("Salesforce/Llama-Rank-v1")
        );
        Assert.Equal("Salesforce/Llama-Rank-v1", model.ModelId);
        await model.DoRerankAsync("query", new[] { "a" }, 1, CancellationToken.None);
        Assert.Equal("https://api.together.xyz/v1/rerank", capture.Requests[0].Uri!.AbsoluteUri);
    }
}
