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

internal static class StreamingDocs
{
    public static async Task Example1()
    {
        #region articles-streaming-1
        var client = new AiClient(GatewayProvider.Create());

        var stream = client.StreamTextAsync(
            new StreamTextOptions
            {
                ModelId = "openai/gpt-6-astra",
                Prompt = "Draft a changelog entry.",
            }
        );

        await foreach (var delta in stream.TextStream())
        {
            Console.Write(delta);
        }

        Console.WriteLine();
        Console.WriteLine(await stream.FinishReason);
        #endregion
    }

    public static async Task Example2(StreamTextResult result)
    {
        #region articles-streaming-2
        await foreach (var partialObject in result.PartialOutputStream())
        {
            Console.WriteLine(partialObject);
        }
        #endregion
    }

    public static async Task Example3(ILanguageModel model)
    {
        #region articles-streaming-3
        var result = Ai.StreamTextLowMemoryAsync(
            new StreamTextOptions { Model = model, Prompt = "Hi" }
        );
        await foreach (var delta in result.TextStream())
        {
            Console.Write(delta);
        }
        #endregion
    }

    public static async Task Example4(
        Microsoft.AspNetCore.Builder.WebApplication app,
        AiClient client,
        ILanguageModel model
    )
    {
        #region articles-streaming-4
        app.MapPost("/chat", (ChatRequest request) =>
        {
            var stream = client.StreamTextAsync(
                new StreamTextOptions { Model = model, Prompt = request.Prompt }
            );
            return stream.ToUIMessageStreamResult(keepAliveMs: 15_000);
        });
        #endregion
    }

    public static async Task Example5(AiClient client, ILanguageModel model)
    {
        #region articles-streaming-5
        var controller = new AbortController();
        var stream = client.StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Prompt = "Draft a changelog entry.",
                AbortSignal = controller.Signal,
                OnAbort = (context, _) =>
                {
                    Console.WriteLine($"Aborted after {context.Steps.Count} steps.");
                    return Task.CompletedTask;
                },
            }
        );

        controller.Abort(new JsError("manual abort"));
        #endregion
    }

    public static async Task Example6(AiClient client, ILanguageModel model)
    {
        #region articles-streaming-6
        var result = await client.GenerateTextAsync(
            new GenerateTextOptions { Model = model, Prompt = "Summarize the news." }
        );
        foreach (var part in result.Content.OfType<GeneratedText>())
        {
            foreach (var citation in part.Citations ?? Array.Empty<Citation>())
            {
                Console.WriteLine($"{citation.Source} {citation.StartIndex}-{citation.EndIndex}");
            }
        }
        #endregion
    }

    public static async Task Example7(StreamTextResult result)
    {
        #region articles-streaming-7
        var chunks = UIMessageStreamConverter.ToUIMessageStream(result.Stream());

        await foreach (
            var message in UIMessageStreamConverter.ReadUIMessageStream(
                new ReadUIMessageStreamOptions(chunks)
            )
        )
        {
            Console.WriteLine(message.Parts.Count);
        }
        #endregion
    }

    public static async Task Example8(AiClient client, ILanguageModel model, Tool weather)
    {
        #region articles-streaming-8
        var steering = Steering.ExperimentalCreateSteering();

        var result = client.StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Tools = [weather],
                StopWhen = StopWhen.IsStepCount(10),
                Prompt = "What is the weather in Paris?",
                ExperimentalSteering = steering,
            }
        );

        // e.g. when the user sends another message while the agent is running:
        var outcome = await steering.SteerAsync("I meant Paris, Texas.");
        #endregion
    }

    public static async Task Example9()
    {
        var options = new StreamTextOptions
        {
            #region articles-streaming-9
            PrepareStep = context => new PrepareStepUpdate
            {
                Messages =
                [
                    .. context.InitialMessages,
                    .. context.Steps.SelectMany(step =>
                        (step.ExperimentalSteeringMessages ?? [])
                            .Cast<ModelMessage>()
                            .Concat(step.Response.Messages)
                    ),
                    // steering messages for the current step:
                    .. context.ExperimentalSteeringMessages ?? [],
                ],
            },
            #endregion
        };
    }

    public static async Task Example10(ISteering steering)
    {
        #region articles-streaming-10
        await steering.SteerAsync(
            "Stop, use the other file.",
            new SteerOptions { Interrupt = true }
        );
        #endregion
    }

    public static async Task Example11(AiClient client, ILanguageModel model)
    {
        #region articles-streaming-11
        StreamTextTransform stopWord = options =>
            (stream, ct) => StopAtWord(stream, options.StopStream, ct);
        var result = client.StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Prompt = "...",
                ExperimentalTransform = [stopWord],
            }
        );
        #endregion
    }

    public static async Task Example12(AiClient client, ILanguageModel model)
    {
        #region articles-streaming-12
        var result = client.StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Prompt = "...",
                StreamRetries = 0,
                OnErrorRetry = (error, ct) =>
                    Task.FromResult<StreamTextOnErrorResult?>(
                        IsTransient(error) ? new StreamTextOnErrorResult { Retry = true } : null
                    ),
            }
        );
        #endregion
    }
}
