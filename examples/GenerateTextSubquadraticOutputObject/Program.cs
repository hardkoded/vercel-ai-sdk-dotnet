// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Subquadratic;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SUBQUADRATIC_API_KEY")))
{
    Console.WriteLine("Set SUBQUADRATIC_API_KEY to run this example.");
    return;
}

// generate-text/subquadratic/output-object.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = SubquadraticProvider.Create().LanguageModel("subq-savant-1.4"),
        Reasoning = "low",
        Output = OutputSpec.Object(
            """
            {
              "type": "object",
              "properties": {
                "recipe": {
                  "type": "object",
                  "properties": {
                    "name": { "type": "string" },
                    "ingredients": {
                      "type": "array",
                      "items": {
                        "type": "object",
                        "properties": {
                          "name": { "type": "string" },
                          "amount": { "type": "string" }
                        },
                        "required": ["name", "amount"],
                        "additionalProperties": false
                      }
                    },
                    "steps": { "type": "array", "items": { "type": "string" } }
                  },
                  "required": ["name", "ingredients", "steps"],
                  "additionalProperties": false
                }
              },
              "required": ["recipe"],
              "additionalProperties": false
            }
            """
        ),
        Prompt = "Generate a lasagna recipe.",
    }
);

Console.WriteLine(result.Output);
Console.WriteLine();
Console.WriteLine($"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out");
Console.WriteLine("Finish reason: " + result.FinishReason);
