// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Meta;
using Vercel.AI.OpenAI;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("META_API_KEY")))
{
    Console.WriteLine("Set META_API_KEY to run this example.");
    return;
}

// generate-text/meta/web-search.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = MetaProvider.Create().LanguageModel("muse-spark-1.3"),
        Prompt = "What happened in San Francisco last week?",
        Tools =
        [
            ToTool(
                MetaTools.WebSearch(
                    new OpenAIWebSearchToolOptions
                    {
                        SearchContextSize = "medium",
                        UserLocation = new OpenAIApproximateLocation
                        {
                            City = "San Francisco",
                            Region = "California",
                        },
                    }
                )
            ),
        ],
        ProviderOptions = new MetaLanguageModelResponsesOptions
        {
            SafetyIdentifier = "ai-sdk-example",
        },
    }
);

Console.WriteLine(result.Text);
Console.WriteLine();
Console.WriteLine("Sources: " + result.Sources.Count);
Console.WriteLine("Token usage: " + result.Usage);

static Tool ToTool(Vercel.AI.Provider.LanguageModelTool tool)
{
    var declared = Tool.ProviderDefined(tool.ProviderToolId!, tool.Name, tool.Args);
    declared.IsProviderExecuted = true; // Meta runs the web search.
    return declared;
}
