// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Liquid;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class LiquidDocs
{
    public static async Task Example1(string key)
    {
        #region models-liquid-1
        var model = LiquidProvider.Create().DecisionModel("d1.2");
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
}
