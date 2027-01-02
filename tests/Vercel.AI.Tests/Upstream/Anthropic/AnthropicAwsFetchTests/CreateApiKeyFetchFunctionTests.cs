// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.AnthropicAwsFetchTests;

/// <summary>Port of <c>anthropic-aws-fetch.test.ts</c> &gt; <c>createApiKeyFetchFunction</c>.</summary>
[Collection("AnthropicParity")]
public sealed class CreateApiKeyFetchFunctionTests : IDisposable
{
    private readonly Func<string> _runtime = ApiCall.GetRuntimeEnvironmentUserAgent;

    // Upstream mocks getRuntimeEnvironmentUserAgent. The collection does not run in parallel with others.
    public CreateApiKeyFetchFunctionTests() =>
        ApiCall.GetRuntimeEnvironmentUserAgent = () => "testenv";

    public void Dispose() => ApiCall.GetRuntimeEnvironmentUserAgent = _runtime;

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should add x-api-key header with user-agent",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldAddXApiKeyHeaderWithUserAgent()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should add x-api-key header with user-agent"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should merge x-api-key header with existing headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldMergeXApiKeyHeaderWithExistingHeaders()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should merge x-api-key header with existing headers"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work with Headers instance",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldWorkWithHeadersInstance()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work with Headers instance"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work with headers as array",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldWorkWithHeadersAsArray()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work with headers as array"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work with GET requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldWorkWithGETRequests()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work with GET requests"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work when no headers are provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldWorkWhenNoHeadersAreProvided()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work when no headers are provided"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work when init is undefined",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldWorkWhenInitIsUndefined()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work when init is undefined"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should override existing x-api-key header",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldOverrideExistingXApiKeyHeader()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should override existing x-api-key header"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should use default fetch when no custom fetch provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseDefaultFetchWhenNoCustomFetchProvided()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should use default fetch when no custom fetch provided"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should resolve default fetch lazily when no custom fetch provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldResolveDefaultFetchLazilyWhenNoCustomFetchProvided()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should resolve default fetch lazily when no custom fetch provided"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should handle empty string API key",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleEmptyStringAPIKey()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should handle empty string API key"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should preserve request body and other properties",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreserveRequestBodyAndOtherProperties()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should preserve request body and other properties"
            )
            .ConfigureAwait(false);
    }
}
