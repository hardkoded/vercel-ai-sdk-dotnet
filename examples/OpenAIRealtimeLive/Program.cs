// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_API_KEY")))
{
    Console.WriteLine("Set OPENAI_API_KEY to run this example.");
    return;
}

// 20 ms of silent mono PCM16 at 24 kHz; replace with microphone audio.
var silence = Convert.ToBase64String(new byte[960]);

using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
await using var session = await ConnectRealtime.ConnectAsync(
    new ConnectRealtimeOptions(OpenAIProvider.Create().RealtimeModel("gpt-live-1.2"))
    {
        SessionConfig = new RealtimeModelV4SessionConfig
        {
            Instructions = "Keep replies to one short sentence.",
            InputAudioFormatType = "audio/pcm",
            InputAudioFormatRate = 24000,
            OutputAudioFormatType = "audio/pcm",
            OutputAudioFormatRate = 24000,
            // Reply sooner when the caller pauses: Low, Medium (default) or High.
            ProviderOptions = new SharedProviderOptions
            {
                {
                    "openai",
                    new OpenAIRealtimeModelLiveOptions
                    {
                        SpeechEagerness = OpenAIRealtimeModelLiveSpeechEagerness.High,
                    }.ToJsonObject()
                },
            },
        },
        AbortSignal = timeout.Token,
    }
);

using var audio = new CancellationTokenSource();
Task? audioLoop = null;
CancellationTokenSource? quiet = null;
var outputBytes = 0;
try
{
    await foreach (var serverEvent in session.Events)
    {
        switch (serverEvent.Type)
        {
            case "session-started":
                Console.WriteLine("Session started: " + serverEvent.SessionId);
                if (
                    serverEvent.Raw is { } raw
                    && raw.TryGetProperty("session", out var started)
                    && started.TryGetProperty("speech_eagerness", out var eagerness)
                )
                {
                    Console.WriteLine("Speech eagerness: " + eagerness.GetString());
                }

                await session.SendAsync(
                    new RealtimeModelV4ClientEvent("context-append")
                    {
                        Content = "Greet the caller now, then listen.",
                        DelegationId = null,
                        ProviderOptions = new SharedProviderOptions
                        {
                            { "openai", new { channel = "instructions" } },
                        },
                    }
                );
                audioLoop = Task.Run(async () =>
                {
                    while (!audio.IsCancellationRequested)
                    {
                        try
                        {
                            await session.SendAsync(
                                new RealtimeModelV4ClientEvent("input-audio-append")
                                {
                                    Audio = silence,
                                }
                            );
                        }
                        catch (InvalidOperationException)
                        {
                            // A failed send aborts the session, unless the example is closing it.
                            // The event loop reports why it ended.
                            if (!audio.IsCancellationRequested)
                            {
                                await timeout.CancelAsync();
                            }

                            return;
                        }

                        await Task.Delay(20, audio.Token);
                    }
                });
                break;
            case "audio-chunk":
                outputBytes += Convert.FromBase64String(serverEvent.Delta!).Length;
                break;
            case "transcript-fragment" when serverEvent.Speaker == "assistant":
                Console.Write(serverEvent.Delta);
                // Close once the spoken reply has been quiet for 4 seconds.
                _ = CloseWhenQuietAsync();
                break;
            case "session-closed":
                Console.WriteLine();
                Console.WriteLine("Output audio bytes: " + outputBytes);
                Console.WriteLine("Final usage: " + serverEvent.Usage?.Seconds + " s");
                return;
            case "error":
                throw new InvalidOperationException(serverEvent.Message);
        }
    }

    throw new InvalidOperationException("Socket closed before final usage");
}
finally
{
    await audio.CancelAsync();
    if (quiet is not null)
    {
        await quiet.CancelAsync();
    }

    if (audioLoop is not null)
    {
        try
        {
            await audioLoop;
        }
        catch (OperationCanceledException) { }
    }
}

async Task CloseWhenQuietAsync()
{
    // Each new fragment restarts the quiet timer.
    var next = new CancellationTokenSource();
    var previous = Interlocked.Exchange(ref quiet, next);
    if (previous is not null)
    {
        await previous.CancelAsync();
    }

    try
    {
        await Task.Delay(4_000, next.Token);
        await audio.CancelAsync();
        await session.CloseAsync();
    }
    catch (OperationCanceledException) { }
}
