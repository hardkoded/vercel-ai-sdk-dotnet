// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.AmazonBedrock;
using Vercel.AI.Provider;
using BedrockAnthropicProvider = Vercel.AI.AmazonBedrock.AmazonBedrockAnthropicProvider;
using BedrockProvider = Vercel.AI.AmazonBedrock.AmazonBedrockProvider;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.RegionValidation;

/// <summary>Port of <c>region-validation.test.ts</c>: one <c>describe</c> run for the runtime, anthropic and mantle providers.</summary>
[Collection("BedrockEndpointEnvironment")]
public sealed class NameRegionValidationTests : BedrockEndpointEnvironment
{
    private const string Suite =
        "packages/amazon-bedrock/src/region-validation.test.ts::${name} region validation::";

    public static TheoryData<string> Providers => ["runtime", "anthropic", "mantle"];

    public static TheoryData<string, string> InvalidRegions
    {
        get
        {
            var data = new TheoryData<string, string>();
            foreach (var name in new[] { "runtime", "anthropic", "mantle" })
            {
                foreach (
                    var region in new[]
                    {
                        "evil.example.com/#",
                        "user@internal:8080/#",
                        "us-east-1/../..",
                        "us east 1",
                        "",
                        "region\n",
                    }
                )
                {
                    data.Add(name, region);
                }
            }

            return data;
        }
    }

    public static TheoryData<string, string> UnusedRegions
    {
        get
        {
            var data = new TheoryData<string, string>();
            foreach (var name in new[] { "runtime", "anthropic", "mantle" })
            {
                data.Add(name, "us-east-1");
                data.Add(name, "not a region");
            }

            return data;
        }
    }

    private static ILanguageModel Create(
        string name,
        HttpMessageHandler handler,
        string? region,
        string? baseUrl = null
    )
    {
        const string apiKey = "test-key";
        switch (name)
        {
            case "runtime":
                var runtime = new AmazonBedrockOptions { ApiKey = apiKey, BaseUrl = baseUrl };
                if (region != null)
                {
                    runtime.Region = region;
                }

                return BedrockProvider.Create(runtime, handler).LanguageModel("test-model");
            case "anthropic":
                var anthropic = new AmazonBedrockAnthropicOptions
                {
                    ApiKey = apiKey,
                    BaseUrl = baseUrl,
                };
                if (region != null)
                {
                    anthropic.Region = region;
                }

                return BedrockAnthropicProvider
                    .Create(anthropic, handler)
                    .LanguageModel("test-model");
            default:
                var mantle = new BedrockMantleOptions { ApiKey = apiKey, BaseUrl = baseUrl };
                if (region != null)
                {
                    mantle.Region = region;
                }

                return BedrockMantleProvider.Create(mantle, handler).LanguageModel("test-model");
        }
    }

    private static LanguageModelCallOptions Hello() =>
        new() { Prompt = new ModelMessage[] { new UserModelMessage("Hello") } };

    [Theory]
    [MemberData(nameof(InvalidRegions))]
    [UpstreamTest(Suite + "rejects %j before fetching", Coverage = UpstreamCoverage.Covered)]
    public async Task Rejects_region_before_fetching(string name, string region)
    {
        var handler = new CapturingHandler();

        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            Create(name, handler, region).DoGenerateAsync(Hello(), CancellationToken.None)
        );

        Assert.Equal("region", error.ParamName);
        Assert.Equal(0, handler.Calls);
    }

    [Theory]
    [MemberData(nameof(Providers))]
    [UpstreamTest(Suite + "uses the environment region", Coverage = UpstreamCoverage.Covered)]
    public async Task Uses_the_environment_region(string name)
    {
        Environment.SetEnvironmentVariable("AWS_REGION", "user@internal/#");
        var handler = new CapturingHandler();

        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            Create(name, handler, null)
                .DoGenerateAsync(
                    new LanguageModelCallOptions { Prompt = [] },
                    CancellationToken.None
                )
        );

        Assert.Equal("region", error.ParamName);
        Assert.Equal(0, handler.Calls);
    }

    [Theory]
    [MemberData(nameof(UnusedRegions))]
    [UpstreamTest(
        Suite + "sends to a custom endpoint regardless of unused region %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_to_a_custom_endpoint_regardless_of_unused_region(
        string name,
        string region
    )
    {
        var handler = new CapturingHandler();

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Create(name, handler, region, "https://proxy.example/v1")
                .DoGenerateAsync(
                    new LanguageModelCallOptions { Prompt = [] },
                    CancellationToken.None
                )
        );

        Assert.Contains("captured", error.ToString());
        Assert.Contains("https://proxy.example/v1", handler.Uri);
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
