// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Anthropic.RegionValidation;

/// <summary>Port of <c>region-validation.test.ts</c>: the <c>anthropic-aws region validation</c> describe.</summary>
[Collection("AnthropicParity")]
public sealed class NameRegionValidationTests
{
    private const string Suite =
        "packages/anthropic-aws/src/region-validation.test.ts::${name} region validation::";

    [Theory]
    [InlineData("evil.example.com/#")]
    [InlineData("user@internal:8080/#")]
    [InlineData("us-east-1/../..")]
    [InlineData("us east 1")]
    [InlineData("")]
    [InlineData("region\n")]
    [UpstreamTest(Suite + "rejects %j before fetching", Coverage = UpstreamCoverage.Covered)]
    public async Task Rejects_region_before_fetching(string region)
    {
        var handler = new CapturingHandler();

        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            Create(handler, region)
                .LanguageModel("test-model")
                .DoGenerateAsync(AnthropicParity.Hello(), CancellationToken.None)
        );

        Assert.Equal("region", error.ParamName);
        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    [UpstreamTest(Suite + "uses the environment region", Coverage = UpstreamCoverage.Covered)]
    public async Task Uses_the_environment_region()
    {
        using var environment = new EnvScope().Set("AWS_REGION", "user@internal/#");
        var handler = new CapturingHandler();

        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            Create(handler, null)
                .LanguageModel("test-model")
                .DoGenerateAsync(
                    new LanguageModelCallOptions { Prompt = [] },
                    CancellationToken.None
                )
        );

        Assert.Equal("region", error.ParamName);
        Assert.Equal(0, handler.Calls);
    }

    [Theory]
    [InlineData("us-east-1")]
    [InlineData("not a region")]
    [UpstreamTest(
        Suite + "sends to a custom endpoint regardless of unused region %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_to_a_custom_endpoint_regardless_of_unused_region(string region)
    {
        var handler = new CapturingHandler();

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Create(handler, region, "https://proxy.example/v1")
                .LanguageModel("test-model")
                .DoGenerateAsync(
                    new LanguageModelCallOptions { Prompt = [] },
                    CancellationToken.None
                )
        );

        Assert.Contains("captured", error.ToString());
        Assert.Contains("https://proxy.example/v1", handler.Uri);
    }

    private static Vercel.AI.Anthropic.AnthropicAwsProvider Create(
        HttpMessageHandler handler,
        string? region,
        string? baseUrl = null
    )
    {
        var options = new AnthropicOptions
        {
            Region = region,
            ApiKey = "test-key",
            WorkspaceId = "test-workspace",
        };
        if (baseUrl != null)
        {
            options.BaseUrl = baseUrl;
        }

        return Vercel.AI.Anthropic.AnthropicAwsProvider.Create(options, handler);
    }

    private sealed class CapturingHandler : HttpMessageHandler
    {
        public int Calls { get; private set; }

        public string Uri { get; private set; } = string.Empty;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Calls++;
            Uri = request.RequestUri?.AbsoluteUri ?? string.Empty;
            throw new HttpRequestException("captured");
        }
    }
}
