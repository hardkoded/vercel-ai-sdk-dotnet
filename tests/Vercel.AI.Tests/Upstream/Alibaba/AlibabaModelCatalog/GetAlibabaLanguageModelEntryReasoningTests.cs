// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Alibaba;

namespace Vercel.AI.Tests.Upstream.Alibaba.AlibabaModelCatalog;

/// <summary>Port of <c>alibaba-model-catalog.test.ts</c> &gt; <c>getAlibabaLanguageModelEntry reasoning</c>.</summary>
public sealed class GetAlibabaLanguageModelEntryReasoningTests
{
    private const string Prefix =
        "packages/alibaba/src/alibaba-model-catalog.test.ts::getAlibabaLanguageModelEntry reasoning::";

    [Fact]
    [UpstreamTest(
        Prefix + "declares no effort list for a thinking-budget model",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Declares_no_effort_list_for_a_thinking_budget_model()
    {
        var entry = Vercel.AI.Alibaba.AlibabaModelCatalog.GetAlibabaLanguageModelEntry("qwen-plus");

        Assert.Null(entry.Capabilities.Reasoning.Efforts);
        Assert.Empty(entry.Capabilities.Reasoning.PortableEfforts!);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "declares the accepted efforts for a model with known levels",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Declares_the_accepted_efforts_for_a_model_with_known_levels()
    {
        var entry = Vercel.AI.Alibaba.AlibabaModelCatalog.GetAlibabaLanguageModelEntry("glm-5.3");

        Assert.Equal(["low", "high", "max"], entry.Capabilities.Reasoning.Efforts!);
        Assert.Equal(["low", "high", "max"], entry.Capabilities.Reasoning.PortableEfforts!);
    }

    [Theory]
    [InlineData("qwen3.7-max-2026-09-01", "none,minimal,low,medium,high,xhigh")]
    [InlineData("qwen3-max-2026-01-23", "")]
    [InlineData("kimi-k3.1-pro", null)]
    [UpstreamTest(Prefix + "resolves the unlisted model %s", Coverage = UpstreamCoverage.Covered)]
    public void Resolves_the_unlisted_model_modelId(string modelId, string? portableEfforts)
    {
        var entry = Vercel.AI.Alibaba.AlibabaModelCatalog.GetAlibabaLanguageModelEntry(modelId);

        Assert.Equal(
            portableEfforts,
            entry.Capabilities.Reasoning.PortableEfforts == null
                ? null
                : string.Join(",", entry.Capabilities.Reasoning.PortableEfforts)
        );
    }
}
