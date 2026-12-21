// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Deepgram;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DEEPGRAM_API_KEY")))
{
    Console.WriteLine("Set DEEPGRAM_API_KEY to run this example.");
    return;
}

#region stream-transcribe-deepgram-flux
var provider = DeepgramProvider.Create();

// Flux TTS produces the test audio: raw 16 kHz PCM.
var speech = await GenerateSpeech.GenerateSpeechAsync(
    new GenerateSpeechRequest
    {
        Model = provider.SpeechModel("flux"),
        Voice = "haley",
        Text = "Hello from the AI SDK! Flux detects when a speaker has finished their turn.",
        OutputFormat = "pcm",
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["deepgram"] = JsonSerializer.SerializeToElement(new { sampleRate = 16000 }),
        },
    },
    CancellationToken.None
);

// Two seconds of trailing silence let Flux end the turn on its own.
var bytes = new byte[speech.Audio.Data.Length + 64000];
speech.Audio.Data.CopyTo(bytes, 0);

// Flux recommends 80ms chunks (2560 bytes here), paced like microphone input.
const int chunkSize = 2560;
var audio = new AudioChunkStream();
var feed = Task.Run(async () =>
{
    for (var offset = 0; offset < bytes.Length; offset += chunkSize)
    {
        audio.Write(bytes.AsSpan(offset, Math.Min(chunkSize, bytes.Length - offset)).ToArray());
        await Task.Delay(80);
    }

    audio.Complete();
});

using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
var result = StreamTranscribe.Start(
    new StreamTranscribeRequest
    {
        Model = (ITranscriptionCaller)provider.TranscriptionModel("flux-general-en"),
        Audio = audio,
        InputAudioFormat = new AudioFormat("audio/pcm", 16000),
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["deepgram"] = JsonSerializer.SerializeToElement(
                new { streaming = new { eotThreshold = 0.7, eotTimeoutMs = 3000 } }
            ),
        },
        CancellationToken = timeout.Token,
    }
);

await foreach (var part in result.FullStream)
{
    if (part.Type == "error")
    {
        throw part.Error!;
    }

    if (part.Type is "transcript-partial" or "transcript-final")
    {
        // ProviderMetadata.deepgram.event is the Flux turn event, e.g.
        // StartOfTurn, Update, or EndOfTurn.
        Console.WriteLine(
            part.Type
                + " "
                + part.ProviderMetadata?.GetProperty("deepgram").GetProperty("event")
                + " "
                + part.Text
        );
    }
}

await feed;
Console.WriteLine("Text: " + await result.Text);
Console.WriteLine("Segments: " + (await result.Segments).Count);
Console.WriteLine("Duration: " + await result.DurationInSeconds);
#endregion
