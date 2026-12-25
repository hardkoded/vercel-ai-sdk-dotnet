// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_API_KEY")))
{
    Console.WriteLine("Set OPENAI_API_KEY to run this example.");
    return;
}

// generate-text/openai/web-search-image-results.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = OpenAIProvider.Create().ResponsesModel("gpt-6-luna"),
        Prompt =
            "Search for recent photos and supporting text sources about the Golden Gate Bridge at sunset.",
        Tools =
        [
            OpenAITools.WebSearch(
                new OpenAIWebSearchToolOptions
                {
                    SearchContentTypes = ["image", "text"],
                    ImageSettings = new OpenAIWebSearchImageSettings
                    {
                        MaxResults = 3,
                        Caption = true,
                    },
                }
            ),
        ],
        ToolChoice = ToolChoice.Tool("web_search"),
    }
);

Console.WriteLine("Text:\n" + result.Text);

foreach (var toolResult in result.ToolResults)
{
    if (!toolResult.IsError && toolResult.ToolName == "web_search")
    {
        PrintImageResults(toolResult.GetOutput<OpenAIWebSearchOutput>());
    }
}

static void PrintImageResults(OpenAIWebSearchOutput? output)
{
    foreach (var item in output?.Results ?? [])
    {
        if (item.Type == "imageResult")
        {
            Console.WriteLine(
                $"Image result: {item.ImageUrl} ({item.ImageWidth}x{item.ImageHeight}) "
                    + $"from {item.SourceWebsiteUrl}, thumbnail {item.ThumbnailUrl}, caption {item.Caption}"
            );
        }
    }
}
