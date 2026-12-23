// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Gateway;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AI_GATEWAY_API_KEY")))
{
    Console.WriteLine("Set AI_GATEWAY_API_KEY to run this example.");
    return;
}

#region generate-structured-data
var client = new AiClient(GatewayProvider.Create());

var result = await client.GenerateTextAsync(
    new GenerateTextOptions
    {
        ModelId = "openai/gpt-6-astra",
        Output = OutputSpec.Object<RecipeResponse>(),
        Prompt = "Generate a lasagna recipe.",
    }
);

Console.WriteLine(result.Output);

sealed record RecipeResponse(Recipe Recipe);

sealed record Recipe(
    string Name,
    IReadOnlyList<Ingredient> Ingredients,
    IReadOnlyList<string> Steps
);

sealed record Ingredient(string Name, string Amount);
#endregion
