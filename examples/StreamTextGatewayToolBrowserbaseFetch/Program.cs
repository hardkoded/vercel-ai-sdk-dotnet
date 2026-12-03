// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Gateway;
using Vercel.AI.Prompt;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AI_GATEWAY_API_KEY")))
{
    Console.WriteLine("Set AI_GATEWAY_API_KEY to run this example.");
    return;
}

var client = new AiClient(GatewayProvider.Create());

var stream = client.StreamTextAsync(
    new StreamTextOptions
    {
        ModelId = "amazon/ergo-1.0",
        Instructions = Instructions.From(
            "You can fetch web pages with browserbase_fetch. The package is hosted at https://github.com/hardkoded/vercel-ai-sdk-dotnet. Fetch its README from https://raw.githubusercontent.com/hardkoded/vercel-ai-sdk-dotnet/main/README.md before you write code, and use only the API it documents."
        ),
        Prompt =
            "Write a C# app in .NET that tests the amazon/ergo-1.0 model using the Vercel AI SDK For Dotnet nuget package.",
        StopWhen = StopWhen.IsStepCount(5),
        Tools = new[]
        {
            GatewayBrowserbaseFetch.Create(
                new GatewayBrowserbaseFetchConfig { Format = "markdown" }
            ),
        },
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
            Console.WriteLine($"Tool call: {call.ToolCall.ToolName} {call.ToolCall.ArgumentsJson}");
            break;
        case ToolResultPart result:
            Console.WriteLine("Tool result: " + result.Result.OutputJson);
            break;
        case ToolErrorPart error:
            Console.Error.WriteLine("Tool error: " + error.Result.OutputJson);
            break;
    }
}

Console.WriteLine();
Console.WriteLine("Token usage: " + await stream.Usage);
Console.WriteLine("Finish reason: " + await stream.FinishReason);
