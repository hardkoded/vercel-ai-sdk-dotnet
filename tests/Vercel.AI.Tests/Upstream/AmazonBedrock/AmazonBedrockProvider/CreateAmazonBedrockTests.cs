// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.AmazonBedrock;
using Vercel.AI.Provider;
using BedrockProvider = Vercel.AI.AmazonBedrock.AmazonBedrockProvider;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockProvider;

[Collection("BedrockEndpointEnvironment")]
public sealed class CreateAmazonBedrockTests : BedrockEndpointEnvironment
{
    [Fact]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-provider.test.ts::AmazonBedrockProvider > createAmazonBedrock::should pass headers to embedding model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_headers_to_embedding_model()
    {
        var handler = new BedrockRecordingHandler(
            "{\"embedding\":[0.1,0.2],\"inputTextTokenCount\":3}"
        );
        var provider = global::Vercel.AI.AmazonBedrock.AmazonBedrockProvider.Create(
            new AmazonBedrockOptions
            {
                Region = "us-east-1",
                AccessKeyId = "test-access-key",
                SecretAccessKey = "test-secret",
                Headers = new Dictionary<string, string?> { ["x-custom-header"] = "custom-value" },
            },
            handler
        );

        await provider
            .EmbeddingModel("amazon.titan-embed-text-v2:0")
            .DoEmbedAsync(new[] { "hello" }, null, CancellationToken.None);

        Assert.Equal("custom-value", handler.Headers["x-custom-header"]);
        Assert.Contains("ai-sdk-amazon-bedrock", handler.Headers["user-agent"]);
    }

    private static async Task<BedrockRecordingHandler> SendAsync(AmazonBedrockOptions options)
    {
        var handler = new BedrockRecordingHandler(
            "{\"output\":{\"message\":{\"content\":[{\"text\":\"Hello\"}],\"role\":\"assistant\"}},\"stopReason\":\"end_turn\",\"usage\":{\"inputTokens\":1,\"outputTokens\":1,\"totalTokens\":2}}"
        );
        var provider = BedrockProvider.Create(options, handler);
        await provider
            .LanguageModel("anthropic.claude-v2")
            .DoGenerateAsync(
                new LanguageModelCallOptions { Prompt = [new UserModelMessage("Hello")] },
                CancellationToken.None
            );
        return handler;
    }

    private static Func<CancellationToken, Task<AmazonBedrockCredentials>> DynamicCredentials() =>
        _ =>
            Task.FromResult(
                new AmazonBedrockCredentials(
                    "ignored",
                    "dynamic-access-key",
                    "dynamic-secret-key",
                    "dynamic-session-token"
                )
            );

    [Fact]
    [UpstreamTest(
        File + "should create a provider instance with default options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_create_a_provider_instance_with_default_options()
    {
        var handler = await SendAsync(
            new AmazonBedrockOptions
            {
                Region = "us-east-1",
                AccessKeyId = "test-access-key",
                SecretAccessKey = "test-secret",
            }
        );

        Assert.StartsWith(
            "https://bedrock-runtime.us-east-1.amazonaws.com/",
            handler.Uri,
            StringComparison.Ordinal
        );
        Assert.Contains("ai-sdk-amazon-bedrock/", handler.Headers["user-agent"]);
    }

    [Fact]
    [UpstreamTest(
        File + "should create a provider instance with custom options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_create_a_provider_instance_with_custom_options()
    {
        var handler = await SendAsync(
            new AmazonBedrockOptions
            {
                Region = "eu-west-1",
                BaseUrl = "https://custom.url",
                AccessKeyId = "test-access-key",
                SecretAccessKey = "test-secret",
                Headers = new Dictionary<string, string?> { ["custom-header"] = "value" },
            }
        );

        Assert.StartsWith("https://custom.url/", handler.Uri, StringComparison.Ordinal);
        Assert.Equal("value", handler.Headers["custom-header"]);
        Assert.Contains("ai-sdk-amazon-bedrock/", handler.Headers["user-agent"]);
    }

    [Fact]
    [UpstreamTest(
        File + "should accept a credentialProvider in options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_accept_a_credentialProvider_in_options()
    {
        var handler = await SendAsync(
            new AmazonBedrockOptions
            {
                Region = "us-east-1",
                CredentialProvider = DynamicCredentials(),
            }
        );

        Assert.StartsWith(
            "https://bedrock-runtime.us-east-1.amazonaws.com/",
            handler.Uri,
            StringComparison.Ordinal
        );
        Assert.Contains("ai-sdk-amazon-bedrock/", handler.Headers["user-agent"]);
        Assert.Contains("Credential=dynamic-access-key/", handler.Headers["Authorization"]);
        Assert.Equal("dynamic-session-token", handler.Headers["x-amz-security-token"]);
    }

    [Fact]
    [UpstreamTest(
        File + "should prioritize credentialProvider over static credentials",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prioritize_credentialProvider_over_static_credentials()
    {
        var handler = await SendAsync(
            new AmazonBedrockOptions
            {
                Region = "us-east-1",
                AccessKeyId = "static-access-key",
                SecretAccessKey = "static-secret-key",
                SessionToken = "static-session-token",
                CredentialProvider = DynamicCredentials(),
            }
        );

        Assert.Contains("Credential=dynamic-access-key/", handler.Headers["Authorization"]);
        Assert.DoesNotContain("static-access-key", handler.Headers["Authorization"]);
        Assert.Equal("dynamic-session-token", handler.Headers["x-amz-security-token"]);
    }

    private const string File =
        "packages/amazon-bedrock/src/amazon-bedrock-provider.test.ts::AmazonBedrockProvider > createAmazonBedrock::";

    private static string RuntimeBaseUrl(AmazonBedrockOptions options)
    {
        var uri = BedrockProvider.Create(options).ConverseUri("anthropic.claude-v2");
        return uri.GetLeftPart(UriPartial.Authority);
    }

    [Theory]
    [InlineData("cn-north-1", "amazonaws.com.cn")]
    [InlineData("us-gov-west-1", "amazonaws.com")]
    [InlineData("us-iso-east-1", "c2s.ic.gov")]
    [InlineData("us-isob-east-1", "sc2s.sgov.gov")]
    [InlineData("eu-isoe-west-1", "cloud.adc-e.uk")]
    [InlineData("us-isof-south-1", "csp.hci.ic.gov")]
    [InlineData("eusc-de-east-1", "amazonaws.eu")]
    [UpstreamTest(
        File + "resolves the Bedrock Runtime endpoint for %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Resolves_the_Bedrock_Runtime_endpoint_for(string region, string dnsSuffix)
    {
        Assert.Equal(
            $"https://bedrock-runtime.{region}.{dnsSuffix}",
            RuntimeBaseUrl(new AmazonBedrockOptions { Region = region })
        );
    }

    [Fact]
    [UpstreamTest(
        File + "uses an explicit base URL without loading a region",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Uses_an_explicit_base_URL_without_loading_a_region()
    {
        Environment.SetEnvironmentVariable(
            "AWS_ENDPOINT_URL_BEDROCK_RUNTIME",
            "https://runtime.example.com"
        );
        Environment.SetEnvironmentVariable("AWS_ENDPOINT_URL", "https://global.example.com");

        Assert.Equal(
            "https://explicit.example.com",
            RuntimeBaseUrl(
                new AmazonBedrockOptions
                {
                    Region = "not a region",
                    BaseUrl = "https://explicit.example.com/",
                }
            )
        );
    }

    [Fact]
    [UpstreamTest(
        File + "prefers the service-specific Bedrock Runtime endpoint over the global endpoint",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Prefers_the_service_specific_Bedrock_Runtime_endpoint_over_the_global_endpoint()
    {
        Environment.SetEnvironmentVariable(
            "AWS_ENDPOINT_URL_BEDROCK_RUNTIME",
            "https://runtime.example.com/"
        );
        Environment.SetEnvironmentVariable("AWS_ENDPOINT_URL", "https://global.example.com");

        Assert.Equal(
            "https://runtime.example.com",
            RuntimeBaseUrl(new AmazonBedrockOptions { Region = "not a region" })
        );
    }

    [Fact]
    [UpstreamTest(
        File + "uses the global endpoint override when no service-specific endpoint is set",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Uses_the_global_endpoint_override_when_no_service_specific_endpoint_is_set()
    {
        Environment.SetEnvironmentVariable("AWS_ENDPOINT_URL", "https://global.example.com/");

        Assert.Equal(
            "https://global.example.com",
            RuntimeBaseUrl(new AmazonBedrockOptions { Region = "not a region" })
        );
    }

    [Fact]
    [UpstreamTest(
        File + "uses a separate service-specific endpoint for Bedrock Agent Runtime",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_a_separate_service_specific_endpoint_for_Bedrock_Agent_Runtime()
    {
        Environment.SetEnvironmentVariable(
            "AWS_ENDPOINT_URL_BEDROCK_RUNTIME",
            "https://runtime.example.com"
        );
        Environment.SetEnvironmentVariable(
            "AWS_ENDPOINT_URL_BEDROCK_AGENT_RUNTIME",
            "https://agent-runtime.example.com"
        );

        var handler = await Rerank(new AmazonBedrockOptions { Region = "us-east-1" });

        Assert.StartsWith("https://agent-runtime.example.com/rerank", handler.Uri);
    }

    [Fact]
    [UpstreamTest(
        File + "resolves the Bedrock Agent Runtime endpoint for a non-standard AWS partition",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Resolves_the_Bedrock_Agent_Runtime_endpoint_for_a_non_standard_AWS_partition()
    {
        var handler = await Rerank(new AmazonBedrockOptions { Region = "eu-isoe-west-1" });

        Assert.StartsWith(
            "https://bedrock-agent-runtime.eu-isoe-west-1.cloud.adc-e.uk/rerank",
            handler.Uri
        );
    }

    private static async Task<BedrockRecordingHandler> Rerank(AmazonBedrockOptions options)
    {
        var handler = new BedrockRecordingHandler(
            "{\"results\":[{\"index\":0,\"relevanceScore\":0.5}]}"
        );
        options.AccessKeyId = "AKIA";
        options.SecretAccessKey = "secret";
        var provider = BedrockProvider.Create(options, handler);
        using var providerOptions = System.Text.Json.JsonDocument.Parse("{}");
        var model = (AmazonBedrockRerankingModel)provider.RerankingModel("amazon.rerank-v1:0");
        await model.DoRerankAsync(
            "q",
            new[] { "a" },
            1,
            providerOptions.RootElement,
            CancellationToken.None
        );
        return handler;
    }
}
