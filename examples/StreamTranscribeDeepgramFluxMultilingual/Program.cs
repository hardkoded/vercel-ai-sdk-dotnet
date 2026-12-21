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

#region stream-transcribe-deepgram-flux-multilingual
var provider = DeepgramProvider.Create();

// A Spanish Flux TTS voice produces the test audio: raw 16 kHz PCM.
var speech = await GenerateSpeech.GenerateSpeechAsync(
    new GenerateSpeechRequest
    {
        Model = provider.SpeechModel("flux"),
        Voice = "carmen",
        Language = "es",
        Text = "¡Hola! Esta es una prueba de transcripción multilingüe con Flux.",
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
        Model = (ITranscriptionCaller)provider.TranscriptionModel("flux-general-multi"),
        Audio = audio,
        InputAudioFormat = new AudioFormat("audio/pcm", 16000),
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["deepgram"] = JsonSerializer.SerializeToElement(
                new { streaming = new { languageHints = new[] { "en", "es" } } }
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

    if (part.Type == "transcript-final")
    {
        Console.WriteLine(
            "final: "
                + part.Text
                + " languages: "
                + part.ProviderMetadata?.GetProperty("deepgram").GetProperty("languages")
        );
    }
}

await feed;
Console.WriteLine("Text: " + await result.Text);
Console.WriteLine("Language: " + await result.Language);
Console.WriteLine("Duration: " + await result.DurationInSeconds);
#endregion
