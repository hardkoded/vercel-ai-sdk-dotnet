// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Tests.MoreProviders;
using MetaProviderType = Vercel.AI.Meta.MetaProvider;

namespace Vercel.AI.Tests.MetaProvider;

/// <summary>Maps to the module-level fixtures and <c>generate</c> helper of <c>meta-provider.test.ts</c>.</summary>
internal static class MetaProviderTestSupport
{
    internal const string Commit = "d3ac4a7ada6e3f30ba7f3305a05507e2b12914c1";
    internal const string Prefix = "packages/meta/src/meta-provider.test.ts::";
    internal const string ResponsesUrl = "https://api.meta.ai/v1/responses";
    internal const string ProxyResponsesUrl = "https://proxy.example.com/meta/v1/responses";

    internal const string ResponseBody =
        "{\"id\":\"resp_abc123\",\"created_at\":1714502400,\"model\":\"muse-spark-1.3\",\"output\":[{\"id\":\"msg_abc123\",\"type\":\"message\",\"role\":\"assistant\",\"content\":[{\"type\":\"output_text\",\"text\":\"Hello\",\"annotations\":[]}]}],\"usage\":{\"input_tokens\":1,\"output_tokens\":1,\"total_tokens\":2}}";

    internal static ParityHandler Handler() => new(_ => ParityHandler.Json(ResponseBody));

    internal static async Task<ParityCall> GenerateAsync(
        MetaProviderType provider,
        ParityHandler handler
    )
    {
        await provider
            .LanguageModel("muse-spark-1.3")
            .DoGenerateAsync(
                new Vercel.AI.Provider.LanguageModelCallOptions
                {
                    Prompt = [new Vercel.AI.Provider.UserModelMessage("Hello")],
                },
                CancellationToken.None
            );

        return handler.Calls[^1];
    }

    internal static MetaProviderType Create(
        ParityHandler handler,
        OpenAICompatibleOptions? options = null
    ) =>
        MetaProviderType.Create(
            options ?? new OpenAICompatibleOptions { ApiKey = "test-api-key" },
            handler
        );

    internal static JsonElement Json(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
