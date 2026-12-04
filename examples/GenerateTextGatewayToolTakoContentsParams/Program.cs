// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Gateway;
using Vercel.AI.Util;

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
        Prompt = "Find a Tako card for US monthly unemployment since 1990 and export its data.",
        Tools = new[]
        {
            GatewayTakoSearch.Create(),
            GatewayTakoContents.Create(
                new GatewayTakoContentsConfig
                {
                    // A download link keeps a long export out of the model's context.
                    Mode = "url",
                    ContentFormat = "csv",
                    MaxRows = 10_000,
                    MaxCostUsd = 0.5,
                }
            ),
        },
        StopWhen = StopWhen.IsStepCount(3),
    }
);

using var guardedFetch = new GuardedFetch();
foreach (var toolResult in result.ToolResults)
{
    if (toolResult.ToolName != "tako_contents")
    {
        continue;
    }

    // A call quoted above MaxCostUsd fails here; the error may include the quote.
    var contents = JsonSerializer.Deserialize<TakoContentsOutput>(toolResult.OutputJson);
    if (toolResult.IsError || contents?.Error is not null)
    {
        Console.Error.WriteLine("Tool error: " + toolResult.OutputJson);
        continue;
    }

    var output = contents?.Response;
    foreach (var item in output?.Contents ?? [])
    {
        if (item.Delivery != "url" || string.IsNullOrEmpty(item.Url))
        {
            continue;
        }

        // The link comes from a tool result, so fetch it as untrusted input.
        var response = await guardedFetch.FetchAsync(
            item.Url,
            new DownloadRequest(null, CancellationToken.None, "error")
        );
        if (response.Status is < 200 or >= 300)
        {
            Console.Error.WriteLine($"Download failed with HTTP {response.Status}");
            continue;
        }

        var path = $"tako-{output!.RequestId}.csv";
        await File.WriteAllBytesAsync(path, response.Body ?? []);
        Console.WriteLine($"Saved {item.TotalRows} rows from {item.SourceUrl} to {path}");
    }

    Console.WriteLine("Total cost (USD): " + output?.Usage?.TotalCostUsd);
}

Console.WriteLine();
Console.WriteLine("Text: " + result.Text);
Console.WriteLine("Token usage: " + result.Usage);
