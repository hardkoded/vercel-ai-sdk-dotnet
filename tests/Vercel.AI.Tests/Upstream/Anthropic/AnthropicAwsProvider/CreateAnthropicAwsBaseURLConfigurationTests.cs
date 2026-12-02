// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicAwsProvider;

/// <summary>Port of <c>anthropic-aws-provider.test.ts</c> &gt; <c>createAnthropicAws</c> &gt; <c>baseURL configuration</c>.</summary>
[Collection("AnthropicParity")]
public sealed class CreateAnthropicAwsBaseURLConfigurationTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::createAnthropicAws > baseURL configuration::uses the default Claude Platform on AWS base URL with region templating",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UsesTheDefaultClaudePlatformOnAWSBaseURLWithRegionTemplating()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::createAnthropicAws > baseURL configuration::uses the default Claude Platform on AWS base URL with region templating"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::createAnthropicAws > baseURL configuration::reads AWS_REGION from the environment when region option is omitted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReadsAWSREGIONFromTheEnvironmentWhenRegionOptionIsOmitted()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::createAnthropicAws > baseURL configuration::reads AWS_REGION from the environment when region option is omitted"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::createAnthropicAws > baseURL configuration::prefers the baseURL option over the default template",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PrefersTheBaseURLOptionOverTheDefaultTemplate()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::createAnthropicAws > baseURL configuration::prefers the baseURL option over the default template"
            )
            .ConfigureAwait(false);
    }
}
