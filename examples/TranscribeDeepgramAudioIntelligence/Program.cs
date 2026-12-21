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

var provider = DeepgramProvider.Create();

// Aura-2 produces a short two-sentence clip to analyze.
var speech = await GenerateSpeech.GenerateSpeechAsync(
    new GenerateSpeechRequest
    {
        Model = provider.SpeechModel("aura-2"),
        Voice = "thalia",
        Text =
            "Good morning, this is Priya Raman from Northwind Gardens. I would like to order three hundred tulip bulbs for delivery on April second.",
    },
    CancellationToken.None
);

var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest
    {
        Model = (ITranscriptionCaller)provider.TranscriptionModel("nova-3"),
        Audio = speech.Audio.Data,
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["deepgram"] = JsonSerializer.SerializeToElement(
                new
                {
                    summarize = "v2",
                    topics = true,
                    intents = true,
                    sentiment = true,
                    detectEntities = true,
                    diarize = true,
                }
            ),
        },
    }
);

var metadata = result.ProviderMetadata.TryGetProperty("deepgram", out var deepgram)
    ? deepgram
    : (JsonElement?)null;

static string Show(JsonElement? metadata, string name) =>
    metadata is { } value && value.TryGetProperty(name, out var found)
        ? found.GetRawText()
        : "(none)";

Console.WriteLine("Text: " + result.Text);
Console.WriteLine("Summary: " + Show(metadata, "summary"));
Console.WriteLine("Topics: " + Show(metadata, "topics"));
Console.WriteLine("Intents: " + Show(metadata, "intents"));
Console.WriteLine("Sentiments: " + Show(metadata, "sentiments"));
Console.WriteLine("Entities: " + Show(metadata, "entities"));
Console.WriteLine("Speaker labels: " + Show(metadata, "speakerLabels"));
Console.WriteLine("Usage: " + Show(metadata, "usage"));
