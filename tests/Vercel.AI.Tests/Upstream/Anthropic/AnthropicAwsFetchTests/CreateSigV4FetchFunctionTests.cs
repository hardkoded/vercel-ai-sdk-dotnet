// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.AnthropicAwsFetchTests;

/// <summary>Port of <c>anthropic-aws-fetch.test.ts</c> &gt; <c>createSigV4FetchFunction</c>.</summary>
[Collection("AnthropicParity")]
public sealed class CreateSigV4FetchFunctionTests : IDisposable
{
    private readonly Func<string> _runtime = ApiCall.GetRuntimeEnvironmentUserAgent;

    // Upstream mocks getRuntimeEnvironmentUserAgent. The collection does not run in parallel with others.
    public CreateSigV4FetchFunctionTests() =>
        ApiCall.GetRuntimeEnvironmentUserAgent = () => "testenv";

    public void Dispose() => ApiCall.GetRuntimeEnvironmentUserAgent = _runtime;

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should bypass signing for non-POST requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldBypassSigningForNonPOSTRequests()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should bypass signing for non-POST requests"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should bypass signing if POST request has no body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldBypassSigningIfPOSTRequestHasNoBody()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should bypass signing if POST request has no body"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle a POST request with a string body and merge signed headers including user-agent",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleAPOSTRequestWithAStringBodyAndMergeSignedHeadersIncludingUserAgent()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle a POST request with a string body and merge signed headers including user-agent"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::shold handle a POST request with a Request object",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SholdHandleAPOSTRequestWithARequestObject()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::shold handle a POST request with a Request object"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should sign when input is a POST Request with body and no init",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSignWhenInputIsAPOSTRequestWithBodyAndNoInit()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should sign when input is a POST Request with body and no init"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle non-string body by stringifying it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleNonStringBodyByStringifyingIt()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle non-string body by stringifying it"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle Uint8Array body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleUint8ArrayBody()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle Uint8Array body"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle ArrayBuffer body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleArrayBufferBody()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle ArrayBuffer body"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should extract headers from a Headers instance",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldExtractHeadersFromAHeadersInstance()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should extract headers from a Headers instance"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle headers provided as an array",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleHeadersProvidedAsAnArray()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle headers provided as an array"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should call original fetch if init is undefined",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldCallOriginalFetchIfInitIsUndefined()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should call original fetch if init is undefined"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should correctly handle async credential providers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldCorrectlyHandleAsyncCredentialProviders()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should correctly handle async credential providers"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle async credential providers that reject",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleAsyncCredentialProvidersThatReject()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle async credential providers that reject"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should send non-ASCII header values without signing them",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_non_ASCII_header_values_without_signing_them()
    {
        await AnthropicAssertions.FetchNonAsciiHeader().ConfigureAwait(false);
    }
}
