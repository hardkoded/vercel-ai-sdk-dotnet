// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_API_KEY")))
{
    Console.WriteLine("Set OPENAI_API_KEY to run this example.");
    return;
}

#region stream-transcription-openai-gpt-live-transcribe
var openai = OpenAIProvider.Create();

// Generate raw PCM audio (24kHz, 16-bit, mono) to transcribe.
var speech = await GenerateSpeech.GenerateSpeechAsync(
    new GenerateSpeechRequest
    {
        Model = new OpenAISpeechModel(openai, "gpt-4o-mini-tts"),
        Text = "Hello from the AI SDK! Streaming transcription is experimental.",
        OutputFormat = "pcm",
    },
    CancellationToken.None
);

// Stream the raw audio in chunks, as a microphone would.
const int chunkSize = 16 * 1024;
var audio = new AudioChunkStream();
for (var offset = 0; offset < speech.Audio.Data.Length; offset += chunkSize)
{
    audio.Write(
        speech
            .Audio.Data.AsSpan(offset, Math.Min(chunkSize, speech.Audio.Data.Length - offset))
            .ToArray()
    );
}

audio.Complete();

using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
var result = StreamTranscription.Start(
    new StreamTranscriptionRequest
    {
        Model = (ITranscriptionCaller)openai.TranscriptionModel("gpt-live-transcribe"),
        Audio = audio,
        InputAudioFormat = new AudioFormat("audio/pcm", 24000),
        ProviderOptions = new OpenAITranscriptionModelOptions
        {
            Language = "en",
            Keywords = ["AI SDK"],
            Prompt = "A developer introduces streaming transcription.",
            Streaming = new OpenAIStreamingTranscriptionOptions
            {
                Delay = OpenAITranscriptionDelay.Low,
            },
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

    if (part.Type == "transcript-delta")
    {
        Console.Write(part.Delta);
    }
}

Console.WriteLine();
Console.WriteLine("Text: " + await result.Text);
Console.WriteLine("Language: " + await result.Language);
Console.WriteLine("Duration: " + await result.DurationInSeconds);
Console.WriteLine("Warnings: " + (await result.Warnings).Count);
Console.WriteLine("Responses: " + (await result.Responses).Count);
#endregion
