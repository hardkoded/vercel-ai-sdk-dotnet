// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Deepgram;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DEEPGRAM_API_KEY")))
{
    Console.WriteLine("Set DEEPGRAM_API_KEY to run this example.");
    return;
}

#region transcribe-deepgram-nova-3-medical
var provider = DeepgramProvider.Create();

// Aura-2 produces a short clinical note to transcribe.
var speech = await GenerateSpeech.GenerateSpeechAsync(
    new GenerateSpeechRequest
    {
        Model = provider.SpeechModel("aura-2"),
        Voice = "thalia",
        Text =
            "The patient was prescribed ten milligrams of atorvastatin daily for hyperlipidemia, and metformin for type two diabetes.",
    },
    CancellationToken.None
);

// Nova-3 Medical is an English model tuned for clinical vocabulary.
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest
    {
        Model = (ITranscriptionCaller)provider.TranscriptionModel("nova-3-medical"),
        Audio = speech.Audio.Data,
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["deepgram"] = JsonSerializer.SerializeToElement(new { smartFormat = true }),
        },
    }
);

Console.WriteLine("Text: " + result.Text);
Console.WriteLine("Duration: " + result.DurationInSeconds);
Console.WriteLine("Warnings: " + result.Warnings.Count);
#endregion
