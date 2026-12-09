// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Alibaba;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class AlibabaDocs
{
    public static async Task Example1(string key)
    {
        #region models-alibaba-1
        var model = AlibabaProvider.Create().LanguageModel("qwen-plus");
        var result = await Ai.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = model,
                Prompt = "Invent a new holiday and describe its traditions.",
            }
        );

        Console.WriteLine(result.Text);
        #endregion
    }

    public static async Task Example2(string key)
    {
        #region models-alibaba-2
        var provider = AlibabaProvider.Create(
            new AlibabaProviderSettings
            {
                EmbeddingBaseUrl = "https://dashscope.aliyuncs.com/api/v1",
                IncludeUsage = false,
            }
        );
        #endregion
    }

    public static async Task Example3(string key)
    {
        #region models-alibaba-3
        var model = AlibabaProvider.Create().Embedding("text-embedding-v4");
        #endregion
    }

    public static async Task Example4(string key)
    {
        #region models-alibaba-4
        var result = await Ai.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = AlibabaProvider.Create().LanguageModel("qwen4-max"),
                Prompt = "How many \"r\"s are in the word \"strawberry\"?",
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["alibaba"] = JsonDocument
                        .Parse("""{"reasoningEffort":"xhigh"}""")
                        .RootElement.Clone(),
                },
            }
        );

        Console.WriteLine("Reasoning:");
        Console.WriteLine(result.ReasoningText);
        Console.WriteLine();
        Console.WriteLine("Text:");
        Console.WriteLine(result.Text);
        Console.WriteLine();
        Console.WriteLine(
            $"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out"
        );
        Console.WriteLine("Finish reason: " + result.FinishReason);
        #endregion
    }

    public static async Task Example5(string key)
    {
        #region models-alibaba-5
        // Demonstrates a 1-hour explicit cache with automatic caching. The cached prefix must contain at
        // least 1,024 tokens. `mode: 'implicit'` only places the breakpoint automatically at the end of
        // the input; the cache entry it writes is an explicit cache entry with the requested TTL.
        var longDocument = string.Concat(
            Enumerable.Repeat("Paris is the capital of France. ", 400)
        );

        foreach (
            var question in new[] { "Summarize this document.", "What is the capital of France?" }
        )
        {
            var result = await Ai.GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = AlibabaProvider.Create().LanguageModel("qwen4-max"),
                    ProviderOptions = new Dictionary<string, JsonElement>
                    {
                        ["alibaba"] = JsonDocument
                            .Parse(
                                """{"enableThinking":false,"promptCacheOptions":{"mode":"implicit","ttl":"1h"}}"""
                            )
                            .RootElement.Clone(),
                    },
                    Messages =
                    [
                        new UserModelMessage(longDocument),
                        new AssistantModelMessage([
                            new AssistantTextPart("I have read the document."),
                        ]),
                        new UserModelMessage(question),
                    ],
                }
            );

            var cacheWritesByTtl =
                result.FinalStep.Usage.Raw is { } raw
                && raw.TryGetProperty("prompt_tokens_details", out var promptTokensDetails)
                && promptTokensDetails.TryGetProperty("cache_creation", out var cacheCreation)
                    ? cacheCreation.GetRawText()
                    : null;

            Console.WriteLine("Question: " + question);
            Console.WriteLine(
                "Text: " + result.Text.Substring(0, Math.Min(80, result.Text.Length))
            );
            Console.WriteLine($"Cache read tokens: {result.Usage.CacheReadTokens ?? 0}");
            Console.WriteLine($"Cache write tokens: {result.Usage.CacheWriteTokens ?? 0}");
            Console.WriteLine($"Cache writes by TTL: {cacheWritesByTtl}");
            Console.WriteLine();
        }
        #endregion
    }

    public static async Task Example6(string key)
    {
        #region models-alibaba-6
        var result = await Ai.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = AlibabaProvider.Create().LanguageModel("qwen4-max"),
                Messages =
                [
                    new UserModelMessage([
                        new TextContentPart("Describe what happens in this video."),
                        new FileContentPart(
                            "video/mp4",
                            "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/en-US/20250415/nvwkcj/test.mp4",
                            null,
                            null
                        ),
                    ]),
                ],
            }
        );

        Console.WriteLine("Text:");
        Console.WriteLine(result.Text);
        Console.WriteLine();
        Console.WriteLine(
            $"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out"
        );
        #endregion
    }
}
