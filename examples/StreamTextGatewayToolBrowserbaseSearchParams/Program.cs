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
        ModelId = "openai/gpt-5.6-luna",
        Prompt =
            "Use Browserbase Search to find three recent reviews comparing e-readers for outdoor reading. Return their titles and URLs.",
        Tools = new[]
        {
            GatewayBrowserbaseSearch.Create(new GatewayBrowserbaseSearchConfig { NumResults = 3 }),
        },
    }
);

var json = new JsonSerializerOptions { WriteIndented = true };
await foreach (var part in stream.Stream())
{
    switch (part)
    {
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
Console.WriteLine("Token usage: " + await stream.Usage);
Console.WriteLine("Finish reason: " + await stream.FinishReason);
