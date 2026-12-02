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

/// <summary>Port of <c>togetherai-provider.test.ts</c> &gt; <c>getModelStructuredOutputSupport</c>.</summary>
public sealed class GetModelStructuredOutputSupportTests
{
    [Theory]
    [InlineData("deepseek-ai/DeepSeek-V4-Flash-0731", true)]
    [InlineData("deepseek-ai/DeepSeek-V4.1-Flash", true)]
    [InlineData("deepseek-ai/DeepSeek-V4.1-Flash-1017", true)]
    [InlineData("openai/gpt-oss-120b", true)]
    [InlineData("zai-org/GLM-5.2", true)]
    [InlineData("zai-org/GLM-5.3-Flash", true)]
    [InlineData("moonshotai/Kimi-K3", true)]
    [InlineData("MiniMaxAI/MiniMax-M3.1-Flash", true)]
    [InlineData("zai-org/GLM-5.3", false)]
    [InlineData("custom-model-id", false)]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::getModelStructuredOutputSupport::returns structured output support for %s as %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Structured_output_support_matches_the_model_id(string modelId, bool expected)
    {
        Assert.Equal(expected, TogetherAIProvider.SupportsStructuredOutputs(modelId));
    }
}
