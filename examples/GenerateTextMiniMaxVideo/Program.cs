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

// generate-text/minimax/video.ts
var fileId = Environment.GetEnvironmentVariable("MINIMAX_VIDEO_FILE_ID");
var partOptions = new MiniMaxVideoPartOptions { Fps = 1 }.ToProviderOptions();

// A URL works too: new FileContentPart("video/mp4", "https://samplelib.com/mp4/sample-20s.mp4", null, null)
var video = !string.IsNullOrEmpty(fileId)
    ? FileContentPart.FromProviderReference(
        "video/mp4",
        new Dictionary<string, string> { ["minimax"] = fileId },
        providerOptions: partOptions
    )
    : new FileContentPart("video/mp4", null, File.ReadAllBytes("data/prudence.mp4"), null)
    {
        ProviderOptions = partOptions,
    };

var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Reasoning = "low",
        MaxOutputTokens = 16384,
        Messages =
        [
            new UserModelMessage([
                new TextContentPart("Describe what happens in this video."),
                video,
            ]),
        ],
    }
);

Console.WriteLine(result.Text);
Console.WriteLine($"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out");
Console.WriteLine("Finish reason: " + result.FinishReason);
