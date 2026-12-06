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

var stream = client.StreamTextAsync(
    new StreamTextOptions
    {
        ModelId = "openai/gpt-5.4-nano",
        Prompt = "Search for the latest research on quantum computing breakthroughs.",
        Tools = new[]
        {
            GatewayParallelSearch.Create(
                new GatewayParallelSearchConfig
                {
                    Mode = "advanced",
                    Location = "us",
                    MaxResults = 5,
                    SourcePolicy = new GatewayParallelSearchSourcePolicy
                    {
                        IncludeDomains = ["nature.com", "arxiv.org", "science.org"],
                    },
                    Excerpts = new GatewayParallelSearchExcerpts { MaxCharsPerResult = 8000 },
                    FetchPolicy = new GatewayParallelSearchFetchPolicy { MaxAgeSeconds = 3600 },
                }
            ),
        },
    }
);

var json = new JsonSerializerOptions { WriteIndented = true };
await foreach (var part in stream.Stream())
{
    switch (part)
    {
        case ReasoningDeltaPart reasoning:
            Console.Write($"\u001b[34m{reasoning.Text}\u001b[0m");
            break;
        case TextDeltaPart delta:
            Console.Write(delta.Text);
            break;
        case ToolCallPart call:
            Console.WriteLine("\nTool call: " + JsonSerializer.Serialize(call.ToolCall, json));
            break;
        case ToolResultPart result:
            Console.WriteLine("\nTool result: " + JsonSerializer.Serialize(result.Result, json));
            break;
        case ToolErrorPart error:
            Console.WriteLine("\nTool error: " + JsonSerializer.Serialize(error.Result, json));
            break;
    }
}

Console.WriteLine();
Console.WriteLine("Tool calls: " + JsonSerializer.Serialize(await stream.ToolCalls, json));
Console.WriteLine("Tool results: " + JsonSerializer.Serialize(await stream.ToolResults, json));
Console.WriteLine();
Console.WriteLine("Token usage: " + await stream.Usage);
Console.WriteLine("Finish reason: " + await stream.FinishReason);
Console.WriteLine("Provider metadata: " + await stream.ProviderMetadata);
