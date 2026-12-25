// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using Vercel.AI;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Xai;

if (
    string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GOOGLE_GENERATIVE_AI_API_KEY"))
    || string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XAI_API_KEY"))
)
{
    Console.WriteLine("Set GOOGLE_GENERATIVE_AI_API_KEY and XAI_API_KEY to run this example.");
    return;
}

#region stream-transcription-google-basic
// At 16kHz, 16-bit mono PCM, 3,200 bytes represents 100ms of audio.
const int chunkSize = 3200;
const int bytesPerSecond = 32000;

// Generate a dictated note as raw PCM audio (16kHz, 16-bit, mono), one
// sentence at a time:
string[] sentences =
[
    "Note to self: book a venue for the team offsite.",
    "Then ask Sam whether the second week of March works for everyone.",
];

// One deadline covers speech generation and transcription.
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
var xai = XaiProvider.Create();
var clips = await Task.WhenAll(
    sentences.Select(async text =>
    {
        var speech = await GenerateSpeech.GenerateSpeechAsync(
            new GenerateSpeechRequest
            {
                Model = xai.SpeechModel(),
                Text = text,
                OutputFormat = "pcm",
                ProviderOptions = new XaiSpeechModelOptions { SampleRate = 16000 },
            },
            timeout.Token
        );
        return speech.Audio.Data;
    })
);

// The speaker pauses between sentences and stops recording after the last
// one:
var pause = new byte[2 * bytesPerSecond];
byte[] bytes = [.. clips.SelectMany(clip => pause.Concat(clip)).Skip(pause.Length)];

// Stream the audio in 100ms chunks, as a microphone would:
var audio = new AudioChunkStream();
var recordingStopped = new Stopwatch();
var feed = Task.Run(async () =>
{
    for (var offset = 0; offset < bytes.Length; offset += chunkSize)
    {
        audio.Write(bytes.AsSpan(offset, Math.Min(chunkSize, bytes.Length - offset)).ToArray());
        await Task.Delay(100);
    }

    recordingStopped.Start();
    audio.Complete();
});

var result = StreamTranscription.Start(
    new StreamTranscriptionRequest
    {
        Model = (ITranscriptionCaller)
            GoogleProvider.Create().TranscriptionModel("gemini-3.5-transcribe-live"),
        Audio = audio,
        InputAudioFormat = new AudioFormat("audio/pcm", 16000),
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
        Console.WriteLine("final: " + part.Text);
    }
}

await feed;
Console.WriteLine("Text: " + await result.Text);
Console.WriteLine(
    $"Transcript ready {recordingStopped.ElapsedMilliseconds}ms after recording stopped"
);
Console.WriteLine(
    "Warnings: "
        + string.Join(
            ", ",
            (await result.Warnings).Select(warning =>
                warning.Type + " " + (warning.Message ?? warning.Feature)
            )
        )
);
#endregion
