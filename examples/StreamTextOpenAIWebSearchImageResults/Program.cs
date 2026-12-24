// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_API_KEY")))
{
    Console.WriteLine("Set OPENAI_API_KEY to run this example.");
    return;
}

// stream-text/openai/web-search-image-results.ts
var stream = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = OpenAIProvider.Create().ResponsesModel("gpt-6-luna"),
        Prompt =
            "Search for recent photos and supporting text sources about the Golden Gate Bridge at sunset.",
        Tools =
        [
            ToTool(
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
                )
            ),
        ],
        ToolChoice = ToolChoice.Tool("web_search"),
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
        case ToolResultPart { Result: { ToolName: "web_search" } toolResult }:
            PrintImageResults(toolResult.GetOutput<JsonElement>());
            break;
        case ErrorPart error:
            Console.Error.WriteLine("Error: " + error.Error);
            break;
    }
}

static Tool ToTool(Vercel.AI.Provider.LanguageModelTool tool) =>
    Tool.ProviderDefined(tool.ProviderToolId!, tool.Name, tool.Args);

static void PrintImageResults(JsonElement output)
{
    if (!output.TryGetProperty("results", out var results))
    {
        return;
    }

    foreach (var item in results.EnumerateArray())
    {
        if (item.GetProperty("type").GetString() == "imageResult")
        {
            Console.WriteLine("Image result: " + item.GetRawText());
        }
    }
}
