// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Inworld;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("INWORLD_API_KEY")))
{
    Console.WriteLine("Set INWORLD_API_KEY to run this example.");
    return;
}

#region generate-speech-inworld-delivery-mode
var result = await GenerateSpeech.GenerateSpeechAsync(
    new GenerateSpeechRequest
    {
        Model = InworldProvider.Create().Speech("inworld-tts-2"),
        Text =
            "[say excitedly] Inworld TTS-2 supports delivery modes, word timestamps, and lip-sync visemes.",
        Voice = "Ashley",
        Language = "en-US",
        OutputFormat = "opus",
        Speed = 1.05,
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["inworld"] = JsonSerializer.SerializeToElement(
                new
                {
                    deliveryMode = "CREATIVE",
                    timestampType = "WORD",
                    applyTextNormalization = "ON",
                    lipsyncConfig = new { visemeSet = "OPENXR" },
                }
            ),
        },
    }
);

Console.WriteLine("Audio bytes: " + result.Audio.Data.Length);
Console.WriteLine("Warnings: " + result.Warnings.Count);
Console.WriteLine("Provider Metadata: " + result.ProviderMetadata);
await File.WriteAllBytesAsync("speech.ogg", result.Audio.Data);
#endregion
