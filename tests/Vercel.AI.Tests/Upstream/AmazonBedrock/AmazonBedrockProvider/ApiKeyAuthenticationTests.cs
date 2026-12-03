// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.AmazonBedrock;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockImageModel;
using BedrockProvider = Vercel.AI.AmazonBedrock.AmazonBedrockProvider;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockProvider;

[Collection("BedrockEndpointEnvironment")]
public sealed class ApiKeyAuthenticationTests : BedrockEndpointEnvironment
{
    private const string Prefix =
        "packages/amazon-bedrock/src/amazon-bedrock-provider.test.ts::AmazonBedrockProvider > createAmazonBedrock > API Key Authentication::";

    private static BedrockProvider CreateProvider(BedrockRecordingHandler handler) =>
        BedrockProvider.Create(
            new AmazonBedrockOptions
            {
                ApiKey = "test-api-key",
                Region = "us-east-1",
                Headers = new Dictionary<string, string?> { ["custom-header"] = "value" },
            },
            handler
        );

    private static void AssertApiKeyRequest(BedrockRecordingHandler handler)
    {
        Assert.Equal("Bearer test-api-key", handler.Headers["Authorization"]);
        Assert.Equal("value", handler.Headers["custom-header"]);
        Assert.Contains("ai-sdk-amazon-bedrock/", handler.Headers["user-agent"]);
    }

    private const string TextResponse =
        "{\"output\":{\"message\":{\"content\":[{\"text\":\"Hello\"}],\"role\":\"assistant\"}},\"stopReason\":\"end_turn\",\"usage\":{\"inputTokens\":1,\"outputTokens\":1,\"totalTokens\":2}}";

    private static async Task<BedrockRecordingHandler> SendAsync(AmazonBedrockOptions options)
    {
        var handler = new BedrockRecordingHandler(TextResponse);
        await BedrockProvider
            .Create(options, handler)
            .LanguageModel("anthropic.claude-v2")
            .DoGenerateAsync(
                new LanguageModelCallOptions { Prompt = [new UserModelMessage("Hello")] },
                CancellationToken.None
            );
        return handler;
    }

    private static void AssertBearer(BedrockRecordingHandler handler, string apiKey)
    {
        Assert.Equal("Bearer " + apiKey, handler.Headers["Authorization"]);
        Assert.False(handler.Headers.ContainsKey("x-amz-date"));
        Assert.Contains("ai-sdk-amazon-bedrock/", handler.Headers["user-agent"]);
    }

    private static void AssertSigV4(BedrockRecordingHandler handler)
    {
        Assert.StartsWith(
            "AWS4-HMAC-SHA256 ",
            handler.Headers["Authorization"],
            StringComparison.Ordinal
        );
        Assert.True(handler.Headers.ContainsKey("x-amz-date"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use API key when provided in options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_API_key_when_provided_in_options()
    {
        var handler = await SendAsync(
            new AmazonBedrockOptions { ApiKey = "test-api-key", Region = "us-east-1" }
        );

        AssertBearer(handler, "test-api-key");
        Assert.StartsWith(
            "https://bedrock-runtime.us-east-1.amazonaws.com/",
            handler.Uri,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use API key from environment variable",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_API_key_from_environment_variable()
    {
        Environment.SetEnvironmentVariable("AWS_BEARER_TOKEN_BEDROCK", "env-api-key");

        var handler = await SendAsync(new AmazonBedrockOptions { Region = "us-east-1" });

        AssertBearer(handler, "env-api-key");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prioritize options.apiKey over environment variable",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prioritize_options_apiKey_over_environment_variable()
    {
        Environment.SetEnvironmentVariable("AWS_BEARER_TOKEN_BEDROCK", "env-api-key");

        var handler = await SendAsync(
            new AmazonBedrockOptions { ApiKey = "options-api-key", Region = "us-east-1" }
        );

        AssertBearer(handler, "options-api-key");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should fall back to SigV4 when no API key provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_fall_back_to_SigV4_when_no_API_key_provided()
    {
        var handler = await SendAsync(
            new AmazonBedrockOptions
            {
                Region = "us-east-1",
                AccessKeyId = "test-access-key",
                SecretAccessKey = "test-secret-key",
            }
        );

        AssertSigV4(handler);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass custom fetch function to API key authentication",
        Coverage = UpstreamCoverage.Covered,
        Note = "The custom fetch is the HttpMessageHandler passed to Create."
    )]
    public async Task Should_pass_custom_fetch_function_to_API_key_authentication()
    {
        var handler = await SendAsync(
            new AmazonBedrockOptions { ApiKey = "test-api-key", Region = "us-east-1" }
        );

        Assert.Equal(1, handler.Calls);
        AssertBearer(handler, "test-api-key");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass custom fetch function to SigV4 authentication",
        Coverage = UpstreamCoverage.Covered,
        Note = "The custom fetch is the HttpMessageHandler passed to Create."
    )]
    public async Task Should_pass_custom_fetch_function_to_SigV4_authentication()
    {
        var handler = await SendAsync(
            new AmazonBedrockOptions
            {
                Region = "us-east-1",
                AccessKeyId = "test-access-key",
                SecretAccessKey = "test-secret-key",
            }
        );

        Assert.Equal(1, handler.Calls);
        AssertSigV4(handler);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should maintain backward compatibility with existing SigV4 authentication",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_maintain_backward_compatibility_with_existing_SigV4_authentication()
    {
        var handler = await SendAsync(
            new AmazonBedrockOptions
            {
                Region = "eu-west-1",
                AccessKeyId = "test-access-key",
                SecretAccessKey = "test-secret-key",
                SessionToken = "test-session-token",
            }
        );

        AssertSigV4(handler);
        Assert.Equal("test-session-token", handler.Headers["x-amz-security-token"]);
        Assert.StartsWith(
            "https://bedrock-runtime.eu-west-1.amazonaws.com/",
            handler.Uri,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "does not use AWS_SESSION_TOKEN from env when both access keys are passed as options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_use_AWS_SESSION_TOKEN_from_env_when_both_access_keys_are_passed_as_options()
    {
        Environment.SetEnvironmentVariable(
            "AWS_SESSION_TOKEN",
            "env-session-token-should-not-be-used"
        );

        var handler = await SendAsync(
            new AmazonBedrockOptions
            {
                Region = "us-east-1",
                AccessKeyId = "from-options-ak",
                SecretAccessKey = "from-options-sk",
            }
        );

        Assert.Contains("Credential=from-options-ak/", handler.Headers["Authorization"]);
        Assert.False(handler.Headers.ContainsKey("x-amz-security-token"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "uses options.sessionToken when both access keys are passed as options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_options_sessionToken_when_both_access_keys_are_passed_as_options()
    {
        var handler = await SendAsync(
            new AmazonBedrockOptions
            {
                Region = "us-east-1",
                AccessKeyId = "from-options-ak",
                SecretAccessKey = "from-options-sk",
                SessionToken = "explicit-session",
            }
        );

        Assert.Equal("explicit-session", handler.Headers["x-amz-security-token"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should work with credential provider when no API key is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_work_with_credential_provider_when_no_API_key_is_provided()
    {
        var handler = await SendAsync(
            new AmazonBedrockOptions
            {
                Region = "us-east-1",
                CredentialProvider = _ =>
                    Task.FromResult(
                        new AmazonBedrockCredentials(
                            "us-east-1",
                            "dynamic-access-key",
                            "dynamic-secret-key",
                            "dynamic-session-token"
                        )
                    ),
            }
        );

        AssertSigV4(handler);
        Assert.Contains("Credential=dynamic-access-key/", handler.Headers["Authorization"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should work with embedding models when using API key",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_work_with_embedding_models_when_using_API_key()
    {
        var handler = new BedrockRecordingHandler(
            "{\"embedding\":[0.1,0.2],\"inputTextTokenCount\":3}"
        );

        await CreateProvider(handler)
            .EmbeddingModel("amazon.titan-embed-text-v1")
            .DoEmbedAsync(new[] { "hello" }, null, CancellationToken.None);

        AssertApiKeyRequest(handler);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should work with image models when using API key",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_work_with_image_models_when_using_API_key()
    {
        var handler = new BedrockRecordingHandler(BedrockImageTestSupport.ImagesBody);

        await CreateProvider(handler)
            .Image("amazon.titan-image-generator")
            .DoGenerateAsync(BedrockImageTestSupport.Call(), CancellationToken.None);

        AssertApiKeyRequest(handler);
    }
}
