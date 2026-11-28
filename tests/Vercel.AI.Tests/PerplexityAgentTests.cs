// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Perplexity;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.PerplexityLanguageModelTests.PerplexityAgentSupport;

namespace Vercel.AI.Tests;

/// <summary>.NET-only checks of the Perplexity Agent API model; upstream has no <c>it</c> for them.</summary>
public sealed class PerplexityAgentTests
{
    [Fact]
    public async Task Custom_base_url_routes_the_agent_path()
    {
        var handler = new AgentHandler(SampleResponse());
        var provider = PerplexityProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "secret",
                BaseUrl = "https://proxy.example/perplexity",
            },
            handler
        );

        await provider
            .LanguageModel("fast")
            .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None);

        Assert.Equal("https://proxy.example/perplexity/v1/agent", handler.Uri);
    }

    [Fact]
    public async Task Embeddings_stay_on_the_existing_client()
    {
        var handler = new AgentHandler(SampleResponse());
        var provider = Create(handler);

        var result = await provider
            .EmbeddingModel("pplx-embed-v1-4b")
            .DoEmbedAsync(new[] { "hello" }, null, CancellationToken.None);

        Assert.Contains("/embeddings", handler.Uri);
        Assert.DoesNotContain("/v1/agent", handler.Uri);
        Assert.Equal("Bearer secret", handler.Headers["Authorization"]);
        Assert.NotEmpty(result.Embeddings);
    }

    [Fact]
    public async Task Unsupported_sampling_warns_without_aliasing_sonar()
    {
        var handler = new AgentHandler(SampleResponse());
        var options = PromptOf("Hello");
        options.TopK = 1;
        options.Reasoning = "none";
        options.ToolChoice = ToolChoice.Required;
        var result = await Create(handler)
            .LanguageModel("sonar-pro")
            .DoGenerateAsync(options, CancellationToken.None);

        Assert.Contains(result.Warnings, warning =>
            warning.Type == "unsupported" && warning.Message == "topK"
        );
        Assert.Contains(result.Warnings, warning => warning.Message.Contains("reasoning"));
        Assert.Contains(result.Warnings, warning => warning.Message.Contains("toolChoice"));
        Assert.DoesNotContain(result.Warnings, warning => warning.Type == "deprecated");
        Assert.Equal("sonar-pro", Body(handler).GetProperty("model").GetString());
    }
}
