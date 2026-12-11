// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Inworld;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("INWORLD_API_KEY")))
{
    Console.WriteLine("Set INWORLD_API_KEY to run this example.");
    return;
}

#region generate-speech-inworld-basic
var result = await GenerateSpeech.GenerateSpeechAsync(
    new GenerateSpeechRequest
    {
        Model = InworldProvider.Create().Speech("inworld-tts-2"),
        Text = "Hello, welcome to Inworld! This is a test of the text-to-speech API.",
        Voice = "Ashley",
    }
);

Console.WriteLine("Audio bytes: " + result.Audio.Data.Length);
Console.WriteLine("Warnings: " + result.Warnings.Count);
Console.WriteLine("Responses: " + result.Responses.Count);
Console.WriteLine("Provider Metadata: " + result.ProviderMetadata);
await File.WriteAllBytesAsync("speech.mp3", result.Audio.Data);
#endregion
