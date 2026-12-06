// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Gateway;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AI_GATEWAY_API_KEY")))
{
    Console.WriteLine("Set AI_GATEWAY_API_KEY to run this example.");
    return;
}

var client = new AiClient(GatewayProvider.Create());

var result = await client.GenerateTextAsync(
    new GenerateTextOptions
    {
        ModelId = "openai/gpt-5.4-nano",
        Prompt = "Search for recent AI regulation news from trusted sources.",
        Tools = new[]
        {
            GatewayExaSearch.Create(
                new GatewayExaSearchConfig
                {
                    Type = "fast",
                    NumResults = 5,
                    Category = "news",
                    IncludeDomains = ["reuters.com", "bbc.com", "nytimes.com"],
                    Contents = new GatewayExaSearchContentsConfig
                    {
                        Highlights = true,
                        MaxAgeHours = 24,
                    },
                }
            ),
        },
    }
);

var json = new JsonSerializerOptions { WriteIndented = true };
Console.WriteLine("Text: " + result.Text);
Console.WriteLine();
Console.WriteLine("Reasoning: " + result.ReasoningText);
Console.WriteLine();
Console.WriteLine("Tool calls: " + JsonSerializer.Serialize(result.ToolCalls, json));
Console.WriteLine("Tool results: " + JsonSerializer.Serialize(result.ToolResults, json));
Console.WriteLine();
Console.WriteLine("Token usage: " + result.Usage);
Console.WriteLine("Finish reason: " + result.FinishReason);
Console.WriteLine("Provider metadata: " + result.ProviderMetadata);
