// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>OpenAIResponses</c> classes.</summary>
internal static class OpenAIResponsesTestSupport
{
    internal const string Generate =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::";

    internal static async Task<LanguageModelGenerateResult> GenerateFromJson(string json)
    {
        var capture = new OpenAICapture { ResponseJson = json };
        return await OpenAITestSupport
            .Provider(capture)
            .ResponsesModel("gpt-4o")
            .DoGenerateAsync(OpenAITestSupport.Hello(), CancellationToken.None)
            .ConfigureAwait(false);
    }

    // The `createModel` and `new OpenAIResponsesLanguageModel(modelId, { provider, providerOptionsName, ... })` of the upstream test file.
    internal static OpenAIResponsesLanguageModel CustomModel(
        OpenAICapture capture,
        string modelId,
        string providerName = "openai",
        string providerOptionsName = "openai",
        bool supportsEncryptedReasoningWithPreviousResponseId = true
    ) =>
        new(
            OpenAICompatibleProvider.Create(
                new OpenAICompatibleOptions { ApiKey = "APIKEY", ProviderName = providerName },
                capture
            ),
            modelId,
            providerOptionsName
        )
        {
            SupportsEncryptedReasoningWithPreviousResponseId =
                supportsEncryptedReasoningWithPreviousResponseId,
        };
}
