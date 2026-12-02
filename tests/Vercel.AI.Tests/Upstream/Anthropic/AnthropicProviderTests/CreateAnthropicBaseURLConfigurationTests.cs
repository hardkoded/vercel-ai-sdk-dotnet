// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicProviderTests;

/// <summary>Port of <c>anthropic-provider.test.ts</c> &gt; <c>createAnthropic</c> &gt; <c>baseURL configuration</c>.</summary>
[Collection("AnthropicParity")]
public sealed class CreateAnthropicBaseURLConfigurationTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::uses the default Anthropic base URL when not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UsesTheDefaultAnthropicBaseURLWhenNotProvided()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::uses the default Anthropic base URL when not provided"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::uses ANTHROPIC_BASE_URL when set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UsesANTHROPICBASEURLWhenSet()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::uses ANTHROPIC_BASE_URL when set"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::normalizes a bare Anthropic API URL from ANTHROPIC_BASE_URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task NormalizesABareAnthropicAPIURLFromANTHROPICBASEURL()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::normalizes a bare Anthropic API URL from ANTHROPIC_BASE_URL"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::normalizes a bare Anthropic API URL from the baseURL option",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task NormalizesABareAnthropicAPIURLFromTheBaseURLOption()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::normalizes a bare Anthropic API URL from the baseURL option"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::prefers the baseURL option over ANTHROPIC_BASE_URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PrefersTheBaseURLOptionOverANTHROPICBASEURL()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::prefers the baseURL option over ANTHROPIC_BASE_URL"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::rejects an empty baseURL option during provider creation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsAnEmptyBaseURLOptionDuringProviderCreation()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::rejects an empty baseURL option during provider creation"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    public async Task Case_0503()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::sends Authorization Bearer header when authToken is provided"
            )
            .ConfigureAwait(false);
    }
}
