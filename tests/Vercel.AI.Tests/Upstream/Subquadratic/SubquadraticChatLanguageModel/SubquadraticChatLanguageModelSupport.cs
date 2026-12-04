// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Subquadratic;
using SubquadraticChatLanguageModelType = Vercel.AI.Subquadratic.SubquadraticChatLanguageModel;
using SubquadraticProviderType = Vercel.AI.Subquadratic.SubquadraticProvider;

namespace Vercel.AI.Tests.Upstream.Subquadratic.SubquadraticChatLanguageModel;

/// <summary>Fixtures and helpers shared by the <c>subquadratic-chat-language-model.test.ts</c> port.</summary>
internal static class SubquadraticChatLanguageModelSupport
{
    internal static JsonObject ChatFixture() => LoadJson("chat-completion.json");

    internal static JsonObject EncryptedChatFixture() =>
        LoadJson("chat-completion-encrypted-reasoning.json");

    internal static string StreamFixture() => Load("chat-completion-stream.txt");

    internal static string EncryptedStreamFixture() =>
        Load("chat-completion-encrypted-reasoning-stream.txt");

    /// <summary>The upstream <c>prompt</c>.</summary>
    internal static IReadOnlyList<ModelMessage> Prompt { get; } =
    [new UserModelMessage("What is 17*23? Reply with only the number.")];

    /// <summary>The upstream <c>tools</c>.</summary>
    internal static IReadOnlyList<LanguageModelTool> Tools { get; } =
    [
        new LanguageModelTool(
            "weather",
            null,
            ChatTestSupport.Json("{\"type\":\"object\",\"properties\":{}}")
        ),
        new LanguageModelTool(
            "time",
            null,
            ChatTestSupport.Json("{\"type\":\"object\",\"properties\":{}}")
        ),
    ];

    internal static LanguageModelCallOptions Options(
        Action<LanguageModelCallOptions>? configure = null
    )
    {
        var options = new LanguageModelCallOptions { Prompt = Prompt };
        configure?.Invoke(options);
        return options;
    }

    /// <summary>The upstream <c>createModel</c>.</summary>
    internal static (ILanguageModel Model, RequestCaptureHandler Capture) CreateModel(
        string? response = null,
        string mediaType = "application/json"
    )
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody = response ?? ChatFixture().ToJsonString(),
            MediaType = mediaType,
        };
        var provider = SubquadraticProviderType.Create(
            new OpenAICompatibleOptions { ApiKey = "test-key" },
            capture
        );
        return (provider.LanguageModel("subq-savant-1.4"), capture);
    }

    /// <summary>The upstream <c>prepare</c>.</summary>
    internal static async Task<(JsonObject Body, IReadOnlyList<CallWarning> Warnings)> Prepare(
        Action<LanguageModelCallOptions>? configure = null,
        IReadOnlyList<ModelMessage>? prompt = null
    )
    {
        var (model, capture) = CreateModel();
        var options = Options(configure);
        if (prompt != null)
        {
            options.Prompt = prompt;
        }

        var result = await model.DoGenerateAsync(options, CancellationToken.None);
        return (ChatTestSupport.Body(capture), result.Warnings);
    }

    private static JsonObject LoadJson(string name) => (JsonObject)JsonNode.Parse(Load(name))!;

    private static string Load(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Subquadratic", name));
}
