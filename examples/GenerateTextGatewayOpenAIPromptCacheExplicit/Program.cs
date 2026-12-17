// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AI_GATEWAY_API_KEY")))
{
    Console.WriteLine("Set AI_GATEWAY_API_KEY to run this example.");
    return;
}

// generate-text/gateway/openai-prompt-cache-explicit.ts
var stablePrefix = string.Concat(
    Enumerable.Repeat(
        "A support ticket must include the account ID, incident time, observed behavior, expected behavior, and attempted mitigations. ",
        128
    )
);

// A fresh key ensures the first request demonstrates a cache write. Applications
// should reuse a stable key for requests that share the same prefix.
var promptCacheKey = $"ai-sdk:gateway:{Guid.NewGuid()}";
var client = new AiClient(GatewayProvider.Create());

async Task<GenerateTextResult> GenerateWithCachedPrefix(string question) =>
    await client.GenerateTextAsync(
        new GenerateTextOptions
        {
            ModelId = "openai/gpt-6-sol",
            Reasoning = "none",
            MaxOutputTokens = 80,
            ProviderOptions = new Dictionary<string, JsonElement>
            {
                ["openai"] = JsonSerializer.SerializeToElement(
                    new
                    {
                        promptCacheKey,
                        promptCacheOptions = new { mode = "explicit", ttl = "30m" },
                    }
                ),
            },
            Messages =
            [
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new TextContentPart(stablePrefix)
                        {
                            ProviderOptions = new Dictionary<string, JsonElement>
                            {
                                ["openai"] = JsonSerializer.SerializeToElement(
                                    new { promptCacheBreakpoint = new { mode = "explicit" } }
                                ),
                            },
                        },
                        new TextContentPart(question),
                    }
                ),
            ],
        }
    );

var firstResult = await GenerateWithCachedPrefix("Summarize the required ticket fields.");
Console.WriteLine("First response: " + firstResult.Text);
Console.WriteLine("First usage: " + firstResult.Usage);
Console.WriteLine();

await Task.Delay(1000);

var secondResult = await GenerateWithCachedPrefix(
    "Which required field describes troubleshooting already performed?"
);
Console.WriteLine("Second response: " + secondResult.Text);
Console.WriteLine("Second usage: " + secondResult.Usage);
Console.WriteLine();
Console.WriteLine("Cache writes: " + firstResult.Usage.CacheWriteTokens);
Console.WriteLine("Cache reads: " + secondResult.Usage.CacheReadTokens);
