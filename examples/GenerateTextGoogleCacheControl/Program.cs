// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Google;
using Vercel.AI.Provider;

var apiKey = Environment.GetEnvironmentVariable("GOOGLE_GENERATIVE_AI_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("Set GOOGLE_GENERATIVE_AI_API_KEY to run this example.");
    return;
}

var google = GoogleProvider.Create(new GoogleOptions { ApiKey = apiKey });

// generate-text/google/cache-control.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = google.LanguageModel("gemini-4-hydrogen"),
        Prompt = "Summarize the benefits of static type checking in two sentences.",
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["google"] = JsonSerializer.SerializeToElement(
                new { cacheControl = new { mode = "OFF" } }
            ),
        },
    }
);

Console.WriteLine(result.Text);
Console.WriteLine(result.Usage);
