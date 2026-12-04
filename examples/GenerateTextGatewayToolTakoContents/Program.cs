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
        Prompt =
            "Find a Tako card for Nvidia quarterly revenue, fetch its rows, and report the largest quarter-over-quarter increase.",
        Tools = new[] { GatewayTakoSearch.Create(), GatewayTakoContents.Create() },
        StopWhen = StopWhen.IsStepCount(5),
    }
);

Console.WriteLine("Text: " + result.Text);
Console.WriteLine();

foreach (var toolResult in result.ToolResults)
{
    if (toolResult.ToolName != "tako_contents")
    {
        continue;
    }

    // A failed call, such as one refused by MaxCostUsd, is a tool error.
    var contents = JsonSerializer.Deserialize<TakoContentsOutput>(toolResult.OutputJson);
    if (toolResult.IsError || contents?.Error is not null)
    {
        Console.Error.WriteLine("Tool error: " + toolResult.OutputJson);
        continue;
    }

    var output = contents?.Response;
    foreach (var item in output?.Contents ?? [])
    {
        Console.WriteLine($"{item.SourceUrl}: {item.Delivery}, {item.TotalRows ?? 0} rows");
    }

    Console.WriteLine("Total cost (USD): " + output?.Usage?.TotalCostUsd);
}

Console.WriteLine();
Console.WriteLine("Token usage: " + result.Usage);
Console.WriteLine("Finish reason: " + result.FinishReason);
