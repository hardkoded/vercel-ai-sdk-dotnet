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

#region auto-routing-generate
var client = new AiClient(GatewayProvider.Create());

var result = await client.GenerateTextAsync(
    new GenerateTextOptions
    {
        ModelId = GatewayModelId.VercelAuto, // "vercel/auto"
        Prompt = "Explain the difference between optimistic and pessimistic locking.",
    }
);

Console.WriteLine(result.Text);
#endregion

#region auto-routing-served-model
if (
    result.ProviderMetadata is { } metadata
    && metadata.TryGetProperty("gateway", out var gateway)
    && gateway.TryGetProperty("routing", out var routing)
)
{
    Console.WriteLine($"Model: {routing.GetProperty("canonicalSlug")}");
    Console.WriteLine($"Provider: {routing.GetProperty("finalProvider")}");
}
#endregion

Console.WriteLine();
Console.WriteLine("Routing decision:");
Console.WriteLine(Router(result));

#region auto-routing-session
var sessionId = $"sess_{Guid.NewGuid()}";

async Task<GenerateTextResult> Ask(string prompt) =>
    await client.GenerateTextAsync(
        new GenerateTextOptions
        {
            ModelId = GatewayModelId.VercelAuto,
            Prompt = prompt,
            ProviderOptions = new GatewayProviderOptions { SessionId = sessionId },
        }
    );

var first = await Ask("Rename the variable `cnt` to `count` in: var cnt = items.Length;");
var second = await Ask(
    "Now use your smartest model and explain when that rename could break reflection-based code."
);
#endregion

Console.WriteLine();
Console.WriteLine("First turn: " + Router(first));
Console.WriteLine("Second turn: " + Router(second));

#region auto-routing-router
static string Router(GenerateTextResult result)
{
    if (
        result.ProviderMetadata is not { } metadata
        || !metadata.TryGetProperty("gateway", out var gateway)
        || !gateway.TryGetProperty("router", out var router)
    )
    {
        return "no routing decision";
    }

    var model = gateway.GetProperty("routing").GetProperty("canonicalSlug");
    var outcome =
        router.TryGetProperty("decision", out var decision)
        && decision.TryGetProperty("outcome", out var value)
            ? value.ToString()
            : "none";
    var switched =
        decision.ValueKind == JsonValueKind.Object
        && decision.TryGetProperty("switch", out var direction)
            ? $"; switch: {direction}"
            : "";
    var candidates = router.TryGetProperty("candidates", out var list)
        ? string.Join(
            ", ",
            list.EnumerateArray()
                .Select(c => $"{c.GetProperty("model")}@{c.GetProperty("provider")}")
        )
        : "";
    return $"{model} (outcome: {outcome}{switched}; candidates: {candidates})";
}
#endregion
