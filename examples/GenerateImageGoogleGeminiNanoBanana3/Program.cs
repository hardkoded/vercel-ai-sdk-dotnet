// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Operations;

var apiKey = Environment.GetEnvironmentVariable("GOOGLE_GENERATIVE_AI_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("Set GOOGLE_GENERATIVE_AI_API_KEY to run this example.");
    return;
}

var google = GoogleProvider.Create(new GoogleOptions { ApiKey = apiKey });

// generate-image/google/gemini-nano-banana-3.ts
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest
    {
        Model = (IImageCaller)google.Image("gemini-nano-banana-3"),
        Text = "A nano banana in a fancy restaurant",
    }
);

var path = Path.Combine(Path.GetTempPath(), "gemini-nano-banana-3.png");
await File.WriteAllBytesAsync(path, result.Image.Data!);
Console.WriteLine("Saved " + path);
