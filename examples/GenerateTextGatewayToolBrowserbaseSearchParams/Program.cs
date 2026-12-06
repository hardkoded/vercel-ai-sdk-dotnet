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
Console.WriteLine("Text: " + result.Text);
Console.WriteLine();
Console.WriteLine("Tool calls: " + JsonSerializer.Serialize(result.ToolCalls, json));
Console.WriteLine("Tool results: " + JsonSerializer.Serialize(result.ToolResults, json));
Console.WriteLine();
Console.WriteLine("Token usage: " + result.Usage);
Console.WriteLine("Finish reason: " + result.FinishReason);
