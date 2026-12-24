// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Meta;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;

namespace ProviderDocs;

internal static class MetaDocs
{
    public static async Task Example1()
    {
        #region models-meta-1
        var result = await Ai.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = MetaProvider.Create().LanguageModel("muse-spark-1.3"),
                Prompt = "Explain why the sky is blue in two sentences.",
            }
        );

        Console.WriteLine(result.Text);
        #endregion
    }

    public static async Task Example2()
    {
        #region models-meta-2
        var result = await Ai.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = MetaProvider.Create().LanguageModel("muse-spark-1.3"),
                Prompt = "How many prime numbers are there between 100 and 200?",
                Reasoning = "high",
            }
        );

        Console.WriteLine(result.ReasoningText);
        #endregion
    }

    public static async Task Example3()
    {
        #region models-meta-3
        var result = await Ai.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = MetaProvider.Create().LanguageModel("muse-spark-1.3"),
                Prompt = "How many prime numbers are there between 100 and 200?",
                ProviderOptions = new MetaLanguageModelResponsesOptions
                {
                    ReasoningEffort = "max",
                    ReasoningSummary = "auto",
                },
            }
        );

        Console.WriteLine(result.Text);
        #endregion
    }

    public static async Task Example4()
    {
        #region models-meta-4
        var result = await Ai.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = MetaProvider.Create().LanguageModel("muse-spark-1.3"),
                Prompt = "What happened in San Francisco last week?",
                Tools =
                [
                    ToTool(
                        MetaTools.WebSearch(
                            new OpenAIWebSearchToolOptions { SearchContextSize = "medium" }
                        )
                    ),
                ],
            }
        );

        Console.WriteLine(result.Text);
        #endregion
    }

    public static async Task Example5()
    {
        #region models-meta-5
        var result = await GenerateImage.GenerateImageAsync(
            new GenerateImageRequest
            {
                Model = MetaProvider.Create().Image("muse-image-1.0"),
                Text = "A watercolor painting of a red fox in a snowy pine forest",
                Size = "1792x1024",
            }
        );

        await File.WriteAllBytesAsync("fox.webp", result.Image.Data!);
        #endregion
    }

    private static Tool ToTool(Vercel.AI.Provider.LanguageModelTool tool)
    {
        var declared = Tool.ProviderDefined(tool.ProviderToolId!, tool.Name, tool.Args);
        declared.IsProviderExecuted = true; // Meta runs the web search.
        return declared;
    }
}
