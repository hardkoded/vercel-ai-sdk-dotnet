// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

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
        Prompt =
            "Find recent reporting on US inflation, read the passages of the most relevant article that discuss the next Fed meeting, and summarize them.",
        Tools = new[]
        {
            GatewayTakoSearch.Create(
                new GatewayTakoSearchConfig
                {
                    Sources = new TakoSearchSourcesConfig
                    {
                        Web = new TakoWebSourceConfig { Count = 5 },
                    },
                }
            ),
            GatewayTakoContents.Create(),
        },
        StopWhen = StopWhen.IsStepCount(5),
    }
);

await foreach (var part in stream.Stream())
{
    switch (part)
    {
        case TextDeltaPart delta:
            Console.Write(delta.Text);
            break;
        case ToolCallPart call:
            Console.WriteLine(
                $"\nTool call: {call.ToolCall.ToolName} {call.ToolCall.ArgumentsJson}"
            );
            break;
        case ToolResultPart result:
            Console.WriteLine("\nTool result: " + result.Result.OutputJson);
            break;
        case ToolErrorPart error:
            Console.WriteLine("\nTool error: " + error.Result.OutputJson);
            break;
    }
}

Console.WriteLine();
Console.WriteLine("Token usage: " + await stream.Usage);
Console.WriteLine("Finish reason: " + await stream.FinishReason);
