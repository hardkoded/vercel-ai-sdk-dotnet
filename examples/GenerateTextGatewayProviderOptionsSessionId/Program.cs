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

// generate-text/gateway/provider-options-session-id.ts
// Applications should use one session ID for every request in a conversation,
// agent run, or workflow.
var sessionId = $"sess_{Guid.NewGuid()}";
var client = new AiClient(GatewayProvider.Create());
var json = new JsonSerializerOptions { WriteIndented = true };

async Task<GenerateTextResult> GenerateInSession(string prompt) =>
    await client.GenerateTextAsync(
        new GenerateTextOptions
        {
            ModelId = "anthropic/claude-haiku-4.5",
            Prompt = prompt,
            ProviderOptions = new Dictionary<string, JsonElement>
            {
                ["gateway"] = JsonSerializer.SerializeToElement(
                new { sessionId }
                ),
            },
        }
    );

string Routing(GenerateTextResult result) =>
    result.ProviderMetadata is { } metadata
    && metadata.TryGetProperty("gateway", out var gateway)
    && gateway.TryGetProperty("routing", out var routing)
        ? JsonSerializer.Serialize(routing, json)
        : "undefined";

var firstResult = await GenerateInSession("Invent a new holiday in one sentence.");
Console.WriteLine("First response: " + firstResult.Text);
Console.WriteLine("First routing: " + Routing(firstResult));
Console.WriteLine();

var secondResult = await GenerateInSession("Invent a tradition for a new holiday in one sentence.");

// The second request reports the pinned provider under "affinity".
Console.WriteLine("Second response: " + secondResult.Text);
Console.WriteLine("Second routing: " + Routing(secondResult));
