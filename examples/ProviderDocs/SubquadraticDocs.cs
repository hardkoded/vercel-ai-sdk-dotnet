// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.GenerateText;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.Subquadratic;

namespace ProviderDocs;

internal static class SubquadraticDocs
{
    public static async Task Example1(string key)
    {
        #region models-subquadratic-1
        var model = SubquadraticProvider.Create().LanguageModel("subq-savant-1.4");
        var result = await Ai.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = model,
                Prompt =
                    "In three bullets, explain indemnification, limitation of liability, and insurance requirements.",
            }
        );

        Console.WriteLine(result.Text);
        #endregion
    }

    public static async Task Example2(string key)
    {
        #region models-subquadratic-2
        var model = SubquadraticProvider.Create().DecisionModel("subq-snap-1.2");
        var result = await Decide.DecideAsync(
            new DecideRequest
            {
                Model = model,
                State = "I was charged twice for my subscription. Please refund the duplicate.",
                Questions = new Dictionary<string, DecisionQuestion>
                {
                    ["category"] = new(
                        "choice",
                        "Which team should handle this request?",
                        new DecisionChoiceCriteria(
                            new Dictionary<string, DecisionInput?>
                            {
                                ["billing"] = "Charges, invoices, and refunds",
                                ["technical"] = "Bugs and outages",
                            }
                        )
                    ),
                },
            }
        );

        foreach (var answer in result.Answers)
        {
            Console.WriteLine($"{answer.Key}: {answer.Value.Choice}");
        }
        #endregion
    }

    public static async Task Example3(string key)
    {
        #region articles-subquadratic-1
        var subquadratic = SubquadraticProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = Environment.GetEnvironmentVariable("SUBQUADRATIC_API_KEY"),
            }
        );
        #endregion
    }

    public static async Task Example4(string key)
    {
        var subquadratic = SubquadraticProvider.Create();
        #region articles-subquadratic-2
        var result = await Ai.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = subquadratic.LanguageModel("subq-savant-1.4"),
                Prompt = "Summarize the open questions in this contract.",
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["subquadratic"] = JsonDocument
                        .Parse("""{"reasoningEffort":"max"}""")
                        .RootElement.Clone(),
                },
            }
        );
        #endregion
    }

    public static async Task Example5(string key, byte[] photo)
    {
        var subquadratic = SubquadraticProvider.Create();
        #region articles-subquadratic-3
        var result = await Decide.DecideAsync(
            new DecideRequest
            {
                Model = subquadratic.DecisionModel("subq-snap-1.2"),
                State = DecisionState.From([
                    new DecisionTextPart("A photo from a customer upload."),
                    new DecisionFilePart("image/png", FilePartInput.FromBytes(photo)),
                ]),
                Questions = new Dictionary<string, DecisionQuestion>
                {
                    ["animal"] = new(
                        "choice",
                        "Which animal is shown?",
                        new DecisionChoiceCriteria(
                            new Dictionary<string, DecisionInput?>
                            {
                                ["cat"] = null,
                                ["dog"] = null,
                                ["bird"] = null,
                            }
                        )
                    ),
                },
            }
        );
        #endregion
    }
}
