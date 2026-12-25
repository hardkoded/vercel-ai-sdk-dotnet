// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.ElevenLabs;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;

if (
    string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ELEVENLABS_API_KEY"))
    || string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_API_KEY"))
)
{
    Console.WriteLine("Set ELEVENLABS_API_KEY and OPENAI_API_KEY to run this example.");
    return;
}

#region stream-transcription-elevenlabs-entity-redaction
// OpenAI generates the test audio: raw 24 kHz, 16-bit, mono PCM.
var turns = new List<byte[]>();
foreach (
    var (voice, text) in new[]
    {
        ("alloy", "My name is John Smith. You can call me at five five five, zero one four two."),
    }
)
{
    var speech = await GenerateSpeech.GenerateSpeechAsync(
        new GenerateSpeechRequest
        {
            Model = OpenAIProvider.Create().SpeechModel("gpt-4o-mini-tts"),
            Voice = voice,
            Text = text,
            OutputFormat = "pcm",
        },
        CancellationToken.None
    );
    turns.Add(speech.Audio.Data);
}

// At 24 kHz, 4800 bytes are 100ms of audio. The chunks are paced like microphone input.
const int chunkSize = 4800;
var audio = new AudioChunkStream();
var feed = Task.Run(async () =>
{
    for (var turn = 0; turn < turns.Count; turn++)
    {
        var bytes = turns[turn];
        if (turn > 0)
        {
            bytes = [.. new byte[chunkSize * 1], .. bytes];
        }

        for (var offset = 0; offset < bytes.Length; offset += chunkSize)
        {
            audio.Write(bytes.AsSpan(offset, Math.Min(chunkSize, bytes.Length - offset)).ToArray());
            await Task.Delay(100);
        }
    }

    audio.Complete();
});

using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(120));
var result = StreamTranscription.Start(
    new StreamTranscriptionRequest
    {
        Model = (ITranscriptionCaller)
            ElevenLabsProvider.Create().TranscriptionModel("scribe_v3_live"),
        Audio = audio,
        InputAudioFormat = new AudioFormat("audio/pcm", 24000),
        ProviderOptions = new ElevenLabsTranscriptionModelOptions
        {
            Streaming = new ElevenLabsTranscriptionStreamingOptions
            {
                EntityDetection = ["all"],
                EntityRedaction = ["pii"],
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

    if (part.Type == "transcript-final")
    {
        Console.WriteLine("final: " + part.Text);
    }
}

await feed;

// Transcript parts and the result text are not redacted.
Console.WriteLine("Text: " + await result.Text);

var metadata = ElevenLabsStreamingTranscriptionProviderMetadata.From(await result.ProviderMetadata);
foreach (var entity in (metadata?.CommittedTranscriptEntities ?? []).SelectMany(t => t.Entities))
{
    Console.WriteLine("Entity: " + entity.EntityType + " " + entity.Text);
}

foreach (var transcript in metadata?.RedactedTranscripts ?? [])
{
    Console.WriteLine("Redacted: " + transcript.RedactedText);
}
#endregion
