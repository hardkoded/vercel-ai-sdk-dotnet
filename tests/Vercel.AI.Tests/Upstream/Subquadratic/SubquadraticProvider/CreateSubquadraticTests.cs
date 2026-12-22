// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Subquadratic;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using SubquadraticProviderType = Vercel.AI.Subquadratic.SubquadraticProvider;

namespace Vercel.AI.Tests.Upstream.Subquadratic.SubquadraticProvider;

/// <summary>Port of <c>subquadratic-provider.test.ts</c> &gt; <c>createSubquadratic</c>.</summary>
public sealed class CreateSubquadraticTests
{
    private const string Prefix =
        "packages/subquadratic/src/subquadratic-provider.test.ts::createSubquadratic::";
    private const string Commit = "5af5999435bfe5fbfc84931e92533c67854df99e";
    private const string KeyVariable = "SUBQUADRATIC_API_KEY";

    private static string ChatFixture =>
        File.ReadAllText(
            Path.Combine(
                AppContext.BaseDirectory,
                "Fixtures",
                "Subquadratic",
                "chat-completion.json"
            )
        );

    private static DecisionModelCall DecideCall() =>
        new(
            [new DecisionModelTextPart("Refund me.")],
            new Dictionary<string, DecisionQuestion>
            {
                ["refund"] = new("boolean", DecisionInput.From("Refund request?")),
            },
            OperationJson.ToDictionary(JsonDocument.Parse("{}").RootElement.Clone()),
            new Dictionary<string, string>(),
            CancellationToken.None
        );

    private static LanguageModelCallOptions GenerateCall() =>
        new() { Prompt = [new UserModelMessage("Hi")] };

    [Fact]
    [UpstreamTest(
        Prefix + "creates chat and decision models and rejects other model types",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Creates_chat_and_decision_models_and_rejects_other_model_types()
    {
        var provider = SubquadraticProviderType.Create();
        var chat = provider.LanguageModel("subq-savant-1.4");
        Assert.Equal("subquadratic.chat", chat.Provider);
        Assert.Equal("subq-savant-1.4", chat.ModelId);
        Assert.Empty(chat.SupportedUrls);
        Assert.Equal("subquadratic.chat", provider.CreateChatModel("subq-savant-latest").Provider);
        var decision = provider.DecisionModel("subq-snap-1.2");
        Assert.Equal("subquadratic.decision", decision.Provider);
        Assert.Equal("subq-snap-1.2", decision.ModelId);
        Assert.Throws<AiSdkException>(() => provider.EmbeddingModel("other"));
        Assert.Throws<AiSdkException>(() => provider.ImageModel("other"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [UpstreamTest(
        Prefix
            + "uses explicit or environment keys and the default decision endpoint (explicit=%s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Uses_explicit_or_environment_keys_and_the_default_decision_endpoint(
        bool explicitKey
    )
    {
        var previous = Environment.GetEnvironmentVariable(KeyVariable);
        Environment.SetEnvironmentVariable(KeyVariable, "env-key");
        try
        {
            var handler = new ParityHandler(_ =>
                ParityHandler.Json("{\"answers\":{\"refund\":{\"type\":\"noul\",\"noul\":0.9}}}")
            );
            var provider = SubquadraticProviderType.Create(
                new OpenAICompatibleOptions
                {
                    ApiKey = explicitKey ? Resolvable<string>.From("explicit-key") : null,
                },
                handler
            );
            var result = await provider
                .DecisionModel("subq-snap-latest")
                .DoDecideAsync(DecideCall());
            Assert.Null(result.Usage);
            Assert.Equal("subq-snap-latest", result.Response!.ModelId);
            var call = Assert.Single(handler.Calls);
            Assert.Equal("https://api.subq.ai/v1/systemone", call.Uri.AbsoluteUri);
            Assert.Equal(
                "Bearer " + (explicitKey ? "explicit-key" : "env-key"),
                call.Header("authorization")
            );
            Assert.Contains("ai-sdk/subquadratic/", call.Header("user-agent"));
            Assert.Equal(
                "subq-snap-latest",
                JsonDocument.Parse(call.Body!).RootElement.GetProperty("model").GetString()
            );
        }
        finally
        {
            Environment.SetEnvironmentVariable(KeyVariable, previous);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends chat requests to the default and custom base URLs with headers",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_chat_requests_to_the_default_and_custom_base_URLs_with_headers()
    {
        var handler = new ParityHandler(_ => ParityHandler.Json(ChatFixture));
        var first = SubquadraticProviderType.Create(
            new OpenAICompatibleOptions { ApiKey = "test-key" },
            handler
        );
        await first
            .LanguageModel("subq-savant-1.4")
            .DoGenerateAsync(GenerateCall(), CancellationToken.None);
        var customOptions = new OpenAICompatibleOptions
        {
            ApiKey = "test-key",
            BaseUrl = "https://example.com/v1/",
        };
        customOptions.Headers["x-custom"] = "value";
        var second = SubquadraticProviderType.Create(customOptions, handler);
        await second
            .LanguageModel("subq-savant-1.4")
            .DoGenerateAsync(GenerateCall(), CancellationToken.None);

        Assert.Equal(
            new[]
            {
                "https://api.subq.ai/v1/chat/completions",
                "https://example.com/v1/chat/completions",
            },
            handler.Calls.Select(call => call.Uri.AbsoluteUri).ToArray()
        );
        var headers = handler.Calls[1];
        Assert.Equal("Bearer test-key", headers.Header("authorization"));
        Assert.Equal("value", headers.Header("x-custom"));
        Assert.Contains("ai-sdk/subquadratic/", headers.Header("user-agent"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "loads credentials lazily and reports a missing key",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Loads_credentials_lazily_and_reports_a_missing_key()
    {
        var previous = Environment.GetEnvironmentVariable(KeyVariable);
        Environment.SetEnvironmentVariable(KeyVariable, null);
        try
        {
            var provider = SubquadraticProviderType.Create(handler: new ParityHandler());
            var decisionError = await Assert.ThrowsAsync<LoadAPIKeyError>(() =>
                provider.DecisionModel("subq-snap-1.2").DoDecideAsync(DecideCall())
            );
            Assert.Contains(KeyVariable, decisionError.Message);
            var chatError = await Assert.ThrowsAsync<LoadAPIKeyError>(() =>
                provider
                    .LanguageModel("subq-savant-1.4")
                    .DoGenerateAsync(GenerateCall(), CancellationToken.None)
            );
            Assert.Contains(KeyVariable, chatError.Message);
        }
        finally
        {
            Environment.SetEnvironmentVariable(KeyVariable, previous);
        }
    }
}
