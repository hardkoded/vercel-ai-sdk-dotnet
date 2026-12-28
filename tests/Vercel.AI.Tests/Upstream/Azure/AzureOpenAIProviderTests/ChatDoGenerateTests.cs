// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Azure;
using Vercel.AI.Provider;
using AzureProvider = Vercel.AI.Azure.AzureOpenAIProvider;

namespace Vercel.AI.Tests.Upstream.Azure.AzureOpenAIProviderTests;

/// <summary>Port of <c>azure-openai-provider.test.ts</c> &gt; <c>chat</c> &gt; <c>doGenerate</c>.</summary>
public sealed class ChatDoGenerateTests
{
    private const string ChatResponse =
        "{\"choices\":[{\"index\":0,\"message\":{\"content\":\"ok\"},\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":1,\"completion_tokens\":1,\"total_tokens\":2}}";

    [Fact]
    [UpstreamTest(
        "packages/azure/src/azure-openai-provider.test.ts::chat > doGenerate::should set the correct default api version",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_set_the_correct_default_api_version()
    {
        var handler = new BedrockRecordingHandler(ChatResponse);
        var provider = AzureProvider.Create(
            new AzureOpenAIOptions { ApiKey = "test-api-key", ResourceName = "test-resource" },
            handler
        );

        await provider
            .ChatModel("test-deployment", null)
            .DoGenerateAsync(Call(new Dictionary<string, JsonElement>()), CancellationToken.None);

        Assert.Equal(
            "https://test-resource.openai.azure.com/openai/v1/chat/completions?api-version=v1",
            handler.Uri
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/azure/src/azure-openai-provider.test.ts::chat > doGenerate::should set the correct modified api version",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_set_the_correct_modified_api_version()
    {
        var handler = new BedrockRecordingHandler(ChatResponse);
        var provider = AzureProvider.Create(
            new AzureOpenAIOptions
            {
                ApiKey = "test-api-key",
                ResourceName = "test-resource",
                ApiVersion = "2025-04-01-preview",
            },
            handler
        );

        await provider
            .ChatModel("test-deployment", null)
            .DoGenerateAsync(Call(new Dictionary<string, JsonElement>()), CancellationToken.None);

        Assert.Contains("api-version=2025-04-01-preview", handler.Uri);
    }

    [Fact]
    [UpstreamTest(
        "packages/azure/src/azure-openai-provider.test.ts::chat > doGenerate::should pass headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_headers()
    {
        var handler = new BedrockRecordingHandler(ChatResponse);
        var options = new AzureOpenAIOptions
        {
            ApiKey = "test-api-key",
            ResourceName = "test-resource",
        };
        options.Headers["Custom-Provider-Header"] = "provider-header-value";
        var call = Call(new Dictionary<string, JsonElement>());
        call.Headers = new Dictionary<string, string?>
        {
            ["Custom-Request-Header"] = "request-header-value",
        };

        await AzureProvider
            .Create(options, handler)
            .ChatModel("test-deployment", null)
            .DoGenerateAsync(call, CancellationToken.None);

        AzureResponsesToolSupport.AssertRequestHeaders(
            handler.Headers,
            AzureResponsesToolSupport.ProviderAndRequestHeaders
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/azure/src/azure-openai-provider.test.ts::chat > doGenerate::should accept options under the azure key",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6400cf8b881c1167e97d09be7f1bc74c97781d9d"
    )]
    public async Task Should_accept_options_under_the_azure_key()
    {
        var handler = new BedrockRecordingHandler(ChatResponse);
        var provider = AzureProvider.Create(
            new AzureOpenAIOptions { ApiKey = "test-api-key", ResourceName = "test-resource" },
            handler
        );

        await provider
            .ChatModel("test-deployment", null)
            .DoGenerateAsync(
                Call(
                    new Dictionary<string, JsonElement>
                    {
                        ["azure"] = Parse("{\"user\":\"azure-user\"}"),
                    }
                ),
                CancellationToken.None
            );

        Assert.Equal("azure-user", JsonNode.Parse(handler.Body)!["user"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/azure/src/azure-openai-provider.test.ts::chat > doGenerate::should accept prompt cache breakpoints under the azure key",
        Coverage = UpstreamCoverage.Covered,
        Commit = "96cfeda1018583706a5deb9a68bcdaf357ca6b3e"
    )]
    public async Task Should_accept_prompt_cache_breakpoints_under_the_azure_key()
    {
        var handler = new BedrockRecordingHandler(ChatResponse);
        var provider = AzureProvider.Create(
            new AzureOpenAIOptions { ApiKey = "test-api-key", ResourceName = "test-resource" },
            handler
        );

        await provider
            .ChatModel("test-deployment", null)
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[]
                    {
                        new SystemModelMessage(
                            "Instructions",
                            new Dictionary<string, JsonElement>
                            {
                                ["azure"] = Parse(
                                    "{\"promptCacheBreakpoint\":{\"mode\":\"explicit\"}}"
                                ),
                            }
                        ),
                        new UserModelMessage("Hello"),
                    },
                },
                CancellationToken.None
            );

        var messages = JsonNode.Parse(handler.Body)!["messages"]!;
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"role\":\"system\",\"content\":[{\"type\":\"text\",\"text\":\"Instructions\",\"prompt_cache_breakpoint\":{\"mode\":\"explicit\"}}]},{\"role\":\"user\",\"content\":\"Hello\"}]"
                ),
                messages
            ),
            messages.ToJsonString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/azure/src/azure-openai-provider.test.ts::chat > doGenerate::should accept imageDetail under the azure key",
        Coverage = UpstreamCoverage.Covered,
        Commit = "293c9208ba0681fe017cd6cd22b2469b6dc8fa6a"
    )]
    public async Task Should_accept_imageDetail_under_the_azure_key()
    {
        var handler = new BedrockRecordingHandler(ChatResponse);
        var provider = AzureProvider.Create(
            new AzureOpenAIOptions { ApiKey = "test-api-key", ResourceName = "test-resource" },
            handler
        );

        await provider
            .ChatModel("test-deployment", null)
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[]
                    {
                        new UserModelMessage(
                            new UserContentPart[]
                            {
                                new FileContentPart(
                                    "image/png",
                                    "https://example.com/a.png",
                                    null,
                                    null
                                )
                                {
                                    ProviderOptions = new Dictionary<string, JsonElement>
                                    {
                                        ["azure"] = Parse("{\"imageDetail\":\"low\"}"),
                                    },
                                },
                            }
                        ),
                    },
                },
                CancellationToken.None
            );

        var messages = JsonNode.Parse(handler.Body)!["messages"]!;
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"role\":\"user\",\"content\":[{\"type\":\"image_url\",\"image_url\":{\"url\":\"https://example.com/a.png\",\"detail\":\"low\"}}]}]"
                ),
                messages
            ),
            messages.ToJsonString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/azure/src/azure-openai-provider.test.ts::chat > doGenerate::should merge openai and azure options, preferring azure",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6400cf8b881c1167e97d09be7f1bc74c97781d9d"
    )]
    public async Task Should_merge_openai_and_azure_options_preferring_azure()
    {
        var handler = new BedrockRecordingHandler(ChatResponse);
        var provider = AzureProvider.Create(
            new AzureOpenAIOptions { ApiKey = "test-api-key", ResourceName = "test-resource" },
            handler
        );

        await provider
            .ChatModel("test-deployment", null)
            .DoGenerateAsync(
                Call(
                    new Dictionary<string, JsonElement>
                    {
                        ["openai"] = Parse(
                            "{\"user\":\"openai-user\",\"logitBias\":{\"50256\":-100}}"
                        ),
                        ["azure"] = Parse("{\"user\":\"azure-user\"}"),
                    }
                ),
                CancellationToken.None
            );

        var body = JsonNode.Parse(handler.Body)!;
        Assert.Equal("azure-user", body["user"]!.GetValue<string>());
        Assert.Equal(-100, body["logit_bias"]!["50256"]!.GetValue<int>());
    }

    [Fact]
    [UpstreamTest(
        "packages/azure/src/azure-openai-provider.test.ts::chat > doGenerate::should use the baseURL correctly",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6400cf8b881c1167e97d09be7f1bc74c97781d9d"
    )]
    public async Task Should_use_the_baseURL_correctly()
    {
        var handler = new BedrockRecordingHandler(ChatResponse);
        var provider = AzureProvider.Create(
            new AzureOpenAIOptions
            {
                ApiKey = "test-api-key",
                BaseUrl = "https://test-resource.openai.azure.com/openai",
            },
            handler
        );

        await provider
            .ChatModel("test-deployment", null)
            .DoGenerateAsync(Call(new Dictionary<string, JsonElement>()), CancellationToken.None);

        Assert.Equal(
            "https://test-resource.openai.azure.com/openai/v1/chat/completions?api-version=v1",
            handler.Uri
        );
    }

    [Theory]
    [InlineData(
        "complete Azure OpenAI v1",
        "https://test-resource.openai.azure.com/openai/v1",
        "https://test-resource.openai.azure.com/openai/v1/chat/completions"
    )]
    [InlineData(
        "unversioned Foundry",
        "https://test-resource.services.ai.azure.com/openai",
        "https://test-resource.services.ai.azure.com/openai/v1/chat/completions?api-version=v1"
    )]
    [InlineData(
        "complete Foundry v1",
        "https://test-resource.services.ai.azure.com/openai/v1/",
        "https://test-resource.services.ai.azure.com/openai/v1/chat/completions"
    )]
    [InlineData(
        "unversioned Cognitive Services",
        "https://test-resource.cognitiveservices.azure.com/openai",
        "https://test-resource.cognitiveservices.azure.com/openai/v1/chat/completions?api-version=v1"
    )]
    [InlineData(
        "complete Cognitive Services v1",
        "https://test-resource.cognitiveservices.azure.com/openai/v1",
        "https://test-resource.cognitiveservices.azure.com/openai/v1/chat/completions"
    )]
    [InlineData(
        "unversioned Foundry project",
        "https://test-resource.services.ai.azure.com/api/projects/test-project/openai",
        "https://test-resource.services.ai.azure.com/api/projects/test-project/openai/v1/chat/completions"
    )]
    [InlineData(
        "complete Foundry project v1",
        "https://test-resource.services.ai.azure.com/api/projects/test-project/openai/v1",
        "https://test-resource.services.ai.azure.com/api/projects/test-project/openai/v1/chat/completions"
    )]
    [UpstreamTest(
        "packages/azure/src/azure-openai-provider.test.ts::chat > doGenerate::should use $name baseURL correctly",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6400cf8b881c1167e97d09be7f1bc74c97781d9d"
    )]
    public async Task Should_use_name_baseURL_correctly(
        string name,
        string baseUrl,
        string expectedUrl
    )
    {
        Assert.NotEmpty(name);
        var handler = new BedrockRecordingHandler(ChatResponse);
        var provider = AzureProvider.Create(
            new AzureOpenAIOptions { ApiKey = "test-api-key", BaseUrl = baseUrl },
            handler
        );

        await provider
            .ChatModel("test-deployment", null)
            .DoGenerateAsync(Call(new Dictionary<string, JsonElement>()), CancellationToken.None);

        Assert.Equal(expectedUrl, handler.Uri);
    }

    [Fact]
    [UpstreamTest(
        "packages/azure/src/azure-openai-provider.test.ts::chat > doGenerate::should use custom gateway baseURL as-is",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6400cf8b881c1167e97d09be7f1bc74c97781d9d"
    )]
    public async Task Should_use_custom_gateway_baseURL_as_is()
    {
        var handler = new BedrockRecordingHandler(ChatResponse);
        var provider = AzureProvider.Create(
            new AzureOpenAIOptions
            {
                ApiKey = "test-api-key",
                BaseUrl = "https://our-gateway.example.com/azure",
            },
            handler
        );

        await provider
            .ChatModel("test-deployment", null)
            .DoGenerateAsync(Call(new Dictionary<string, JsonElement>()), CancellationToken.None);

        Assert.Equal("https://our-gateway.example.com/azure/chat/completions", handler.Uri);
    }

    private static LanguageModelCallOptions Call(
        IReadOnlyDictionary<string, JsonElement> providerOptions
    )
    {
        return new LanguageModelCallOptions
        {
            Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
            ProviderOptions = providerOptions,
        };
    }

    private static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
