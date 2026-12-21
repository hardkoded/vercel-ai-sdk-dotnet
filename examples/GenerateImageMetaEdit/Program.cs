// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Meta;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("META_API_KEY")))
{
    Console.WriteLine("Set META_API_KEY to run this example.");
    return;
}

// generate-image/meta/edit.ts
if (args.Length == 0)
{
    Console.WriteLine("Pass the path of a PNG image to edit as the first argument.");
    return;
}

var prompt = "Turn the cat into a golden retriever dog";
Console.WriteLine("PROMPT: " + prompt);

var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest
    {
        Model = MetaProvider.Create().Image("muse-image-1.0"),
        Prompt = new ImagePrompt(prompt, [await File.ReadAllBytesAsync(args[0])]),
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["meta"] = JsonSerializer.SerializeToElement(
                new
                {
                    outputFormat = "png",
                    reasoningStrength = "low",
                    user = "ai-sdk-example",
                }
            ),
        },
    }
);

var path = Path.Combine(Path.GetTempPath(), "generate-image-meta-edit.png");
await File.WriteAllBytesAsync(path, result.Image.Data!);
Console.WriteLine("Saved " + path);
