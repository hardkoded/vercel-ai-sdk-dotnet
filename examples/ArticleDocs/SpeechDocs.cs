// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Builder;
using Vercel.AI;
using Vercel.AI.Alibaba;
using Vercel.AI.AmazonBedrock;
using Vercel.AI.Anthropic;
using Vercel.AI.AspNetCore;
using Vercel.AI.AssemblyAI;
using Vercel.AI.Azure;
using Vercel.AI.Baseten;
using Vercel.AI.BlackForestLabs;
using Vercel.AI.ByteDance;
using Vercel.AI.Cartesia;
using Vercel.AI.Cerebras;
using Vercel.AI.Cohere;
using Vercel.AI.Deepgram;
using Vercel.AI.DeepInfra;
using Vercel.AI.DeepSeek;
using Vercel.AI.ElevenLabs;
using Vercel.AI.Fal;
using Vercel.AI.Fireworks;
using Vercel.AI.FishAudio;
using Vercel.AI.Gateway;
using Vercel.AI.Gateway.VercelOidc;
using Vercel.AI.GenerateObject;
using Vercel.AI.GenerateText;
using Vercel.AI.Gladia;
using Vercel.AI.GmiCloud;
using Vercel.AI.Google;
using Vercel.AI.Groq;
using Vercel.AI.HeyGen;
using Vercel.AI.HuggingFace;
using Vercel.AI.Hume;
using Vercel.AI.KlingAI;
using Vercel.AI.Liquid;
using Vercel.AI.Luma;
using Vercel.AI.Mcp;
using Vercel.AI.MiniMax;
using Vercel.AI.Mistral;
using Vercel.AI.Moonshot;
using Vercel.AI.OpenAI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.OpenResponses;
using Vercel.AI.OpenTelemetry;
using Vercel.AI.Operations;
using Vercel.AI.Parallel;
using Vercel.AI.Perplexity;
using Vercel.AI.Prodia;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.QuiverAI;
using Vercel.AI.Replicate;
using Vercel.AI.RevAI;
using Vercel.AI.ScaleDown;
using Vercel.AI.Tencent;
using Vercel.AI.Testing;
using Vercel.AI.TogetherAI;
using Vercel.AI.TypeSafeAi;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using Vercel.AI.Voyage;
using Vercel.AI.WebFetch;
using Vercel.AI.Xai;
using Vercel.AI.Zai;
using static ArticleDocs.AppCode;

namespace ArticleDocs;

internal static class SpeechDocs
{
    public static async Task Example1(
        IStreamingSpeechCaller speechModel,
        IAsyncEnumerable<SpeechTextPart> textDeltas
    )
    {
        #region articles-speech-1
        var result = StreamSpeech.Start(
            new StreamSpeechRequest
            {
                Model = speechModel, // an IStreamingSpeechCaller
                TextStream = textDeltas, // an IAsyncEnumerable<SpeechTextPart>
                Voice = "21m00Tcm4TlvDq8ikWAM",
                OutputFormat = new SpeechAudioFormat("audio/mpeg"),
            }
        );

        await foreach (var chunk in result.AudioStream)
        {
            // chunk is a byte[] of audio in generation order
        }

        Console.WriteLine((await result.Usage).InputCharacters); // e.g. 512
        #endregion
    }

    public static async Task Example2(IStreamingSpeechCaller speechModel, string alice, string bob)
    {
        #region articles-speech-2
        var result = StreamSpeech.Start(
            new StreamSpeechRequest
            {
                Model = speechModel,
                TextParts = new[]
                {
                    new SpeechTextPart("Did you hear? ", voice: alice),
                    new SpeechTextPart("No, what?", voice: bob),
                },
            }
        );
        #endregion
    }

    public static async Task Example3(IAsyncEnumerable<SpeechTextPart> textDeltas)
    {
        #region articles-speech-3
        var result = StreamSpeech.Start(
            new StreamSpeechRequest
            {
                Model = (IStreamingSpeechCaller)
                    ElevenLabsProvider.Create().SpeechModel("eleven_flash_v2_5"),
                TextStream = textDeltas, // an IAsyncEnumerable<SpeechTextPart>
                Voice = "21m00Tcm4TlvDq8ikWAM",
                OutputFormat = new SpeechAudioFormat("audio/pcm", 24000),
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["elevenlabs"] = JsonSerializer.SerializeToElement(
                        new
                        {
                            streaming = new
                            {
                                chunkLengthSchedule = new[] { 50, 120, 160 },
                                syncAlignment = true,
                            },
                        }
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example4(string alice, string bob)
    {
        #region articles-speech-4
        var result = StreamSpeech.Start(
            new StreamSpeechRequest
            {
                Model = (IStreamingSpeechCaller)
                    ElevenLabsProvider.Create().SpeechModel("eleven_v4"),
                TextParts = new[]
                {
                    new SpeechTextPart("Did you hear we can stream dialogue now? ", voice: alice),
                    new SpeechTextPart("Over one socket? That is neat.", voice: bob),
                },
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["elevenlabs"] = JsonSerializer.SerializeToElement(
                        new
                        {
                            dialogue = new
                            {
                                voices = new[] { alice, bob },
                                voiceSettings = new { stability = 0.5 },
                            },
                        }
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example5()
    {
        #region articles-speech-5
        var model = (GoogleSpeechModel)GoogleProvider.Create().SpeechModel("gemini-3.8-flash-tts");
        var result = await model.GenerateAsync(
            new GoogleSpeechCall("Guten Morgen! Willkommen beim AI SDK.") { Language = "de-DE" },
            CancellationToken.None
        );
        #endregion
    }

    public static async Task Example6()
    {
        #region articles-speech-6
        var model = AssemblyAIProvider.Create().Speech("assemblyai-tts-1");
        var result = await model.GenerateAsync(
            new AssemblyAISpeechRequest("Hola, mundo!")
            {
                Voice = "aai-kyla",
                Language = "es",
                OutputFormat = "wav",
            },
            CancellationToken.None
        );
        Console.WriteLine(result.Usage?.Characters);
        #endregion
    }

    public static async Task Example7(ITranscriptionCaller model)
    {
        #region articles-speech-7
        var transcript = await Transcribe.TranscribeAsync(
            new TranscribeRequest
            {
                Model = model,
                Audio = await File.ReadAllBytesAsync("audio.mp3"),
                Telemetry = new TelemetryOptions
                {
                    FunctionId = "transcribe-customer-call",
                    Integrations = [new MyTelemetry()], // MyTelemetry.OnEnd prints ((TranscriptionEndEvent)e).Audio.ByteLength
                },
            }
        );
        #endregion
    }
}
