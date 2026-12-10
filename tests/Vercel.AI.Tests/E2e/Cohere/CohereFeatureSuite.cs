// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Cohere;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.E2e.Cohere;

/// <summary>Port of examples/ai-functions/src/e2e/cohere.test.ts: models and shared helpers for the feature suite.</summary>
internal static class CohereFeatureSuite
{
    public const string Category = "RealModel";

    /// <summary>The upstream languageModels list, all with the default chat capabilities.</summary>
    public static IEnumerable<object[]> LanguageModels()
    {
        yield return new object[] { "command-a-plus-05-2026" };
        yield return new object[] { "command-a-03-2025" };
        yield return new object[] { "command-r-plus-08-2024" };
        yield return new object[] { "command-r-08-2024" };
    }

    public static void SkipWithoutApiKey()
    {
        Skip.If(string.IsNullOrEmpty(Environment.GetEnvironmentVariable("COHERE_API_KEY")));
    }

    public static ILanguageModel Chat(string modelId) =>
        CohereProvider.Create().LanguageModel(modelId);

    public static AiClient Client() =>
        new AiClient(GatewayProvider.Create(new GatewayOptions { ApiKey = "unused" }));

    public static byte[] Fixture(string name) =>
        File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", name));
}
