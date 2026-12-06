// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.AmazonBedrock;
using Catalog = Vercel.AI.AmazonBedrock.AmazonBedrockModelCatalog;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockModelCatalog;

public sealed class AmazonErgoTests
{
    private const string Commit = "f82fe83ff7ace86424d07315aa63afca8932ea91";

    [Theory]
    [InlineData("us.amazon.ergo-1.0")]
    [InlineData("global.amazon.ergo-1.0")]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-model-catalog.test.ts::Amazon Ergo::should declare the capabilities of %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Should_declare_the_capabilities_of(string modelId)
    {
        var language = Catalog.GetAmazonBedrockLanguageModelEntry(modelId).Language;

        Assert.True(language.Inputs.Image == ModelCapability.Unsupported);
        Assert.True(language.ObjectGeneration == ModelCapability.Supported);
        Assert.True(language.Tools.Usage == ModelCapability.Supported);
        Assert.True(language.Tools.Streaming == ModelCapability.Supported);
        Assert.True(language.Reasoning.Support == ModelCapability.Supported);
        Assert.True(language.Sampling.Temperature == ModelCapability.Unsupported);
        Assert.True(language.Sampling.TopP == ModelCapability.Unsupported);
    }

    [Theory]
    [InlineData("us.amazon.ergo-1.0")]
    [InlineData("global.amazon.ergo-1.0")]
    // not listed in the catalog
    [InlineData("arn:aws:bedrock:us-east-1:123456789012:inference-profile/global.amazon.ergo-1.0")]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-model-catalog.test.ts::Amazon Ergo::should resolve the request configuration of %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Should_resolve_the_request_configuration_of(string modelId)
    {
        var config = Catalog.GetAmazonBedrockLanguageModelEntry(modelId).RequestConfig;

        Assert.Equal(AmazonBedrockClaude.No, config.Claude);
        Assert.Equal(
            AmazonBedrockReasoningEffortField.ReasoningEffortLowMax,
            config.ReasoningEffort
        );
        Assert.Equal(AmazonBedrockRejectedSetting.All, config.RejectedSettings);
        Assert.Equal(AmazonBedrockToolCallIdFormat.Any, config.ToolCallIdFormat);
    }

    [Fact]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-model-catalog.test.ts::Amazon Ergo::should not treat other Amazon models as Amazon Ergo",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Should_not_treat_other_Amazon_models_as_Amazon_Ergo()
    {
        var config = Catalog
            .GetAmazonBedrockLanguageModelEntry("us.amazon.nova-pro-v1:0")
            .RequestConfig;

        Assert.Equal(AmazonBedrockReasoningEffortField.Unknown, config.ReasoningEffort);
        Assert.Equal(AmazonBedrockRejectedSetting.None, config.RejectedSettings);
    }
}
