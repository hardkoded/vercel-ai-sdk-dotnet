// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Deepgram;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DEEPGRAM_API_KEY")))
{
    Console.WriteLine("Set DEEPGRAM_API_KEY to run this example.");
    return;
}

#region generate-speech-deepgram-flux
var result = await GenerateSpeech.GenerateSpeechAsync(
    new GenerateSpeechRequest
    {
        Model = DeepgramProvider.Create().SpeechModel("flux"),
        Text = "Hello, welcome to Deepgram! This is a test of Flux text to speech.",
        Voice = "haley",
        ProviderOptions = new DeepgramSpeechModelOptions { Expressivity = 1 },
    },
    CancellationToken.None
);

Console.WriteLine("Audio bytes: " + result.Audio.Data.Length);
Console.WriteLine("Warnings: " + result.Warnings.Count);
Console.WriteLine("Provider Metadata: " + result.ProviderMetadata);
await File.WriteAllBytesAsync("speech.mp3", result.Audio.Data);
#endregion
