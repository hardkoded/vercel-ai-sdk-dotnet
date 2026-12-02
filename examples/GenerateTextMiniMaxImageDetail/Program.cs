// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.MiniMax;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(MiniMaxProvider.ApiKeyVariable)))
{
    Console.WriteLine("Set MINIMAX_API_KEY to run this example.");
    return;
}

var model = MiniMaxProvider.Create().Chat("minimax-m3.1-flash");

// generate-text/minimax/image-detail.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Reasoning = "low",
        MaxOutputTokens = 16384,
        Messages =
        [
            new UserModelMessage([
                new TextContentPart("Describe the image, including any readable text."),
                new FileContentPart(
                    "image/png",
                    null,
                    File.ReadAllBytes("data/comic-cat.png"),
                    null
                )
                {
                    ProviderOptions = new MiniMaxImagePartOptions
                    {
                        Detail = "high",
                    }.ToProviderOptions(),
                },
            ]),
        ],
    }
);

Console.WriteLine(result.Text);
Console.WriteLine($"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out");
Console.WriteLine("Finish reason: " + result.FinishReason);
