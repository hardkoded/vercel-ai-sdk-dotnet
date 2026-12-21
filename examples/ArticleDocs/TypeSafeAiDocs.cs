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

internal static class TypeSafeAiDocs
{
    public static async Task Example1()
    {
        #region articles-typesafe-ai-1
        var provider = TypeSafeAiProvider.Create(new TypeSafeAiOptions { ApiKey = "..." });
        var result = await Decide.DecideAsync(
            new DecideRequest
            {
                Model = provider.DecisionModel("jev-1.16.0"),
                State = DecisionState.FromObject(new { message = "I was charged twice." }),
                Questions = new Dictionary<string, DecisionQuestion>
                {
                    ["requestsRefund"] = new DecisionQuestion(
                        "boolean",
                        "Is the customer requesting a refund?"
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example2()
    {
        #region articles-typesafe-ai-2
        var questions = new Dictionary<string, DecisionQuestion>
        {
            ["target"] = new DecisionQuestion("box", "The cat in the image"),
        };
        #endregion
    }

    public static async Task Example3(
        TypeSafeAiProvider provider,
        DecisionState state,
        Dictionary<string, DecisionQuestion> questions
    )
    {
        #region articles-typesafe-ai-3
        var result = await Decide.DecideAsync(
            new DecideRequest
            {
                Model = provider.DecisionModel("jev-latest"),
                State = state,
                Questions = questions,
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["typesafe"] = JsonSerializer.SerializeToElement(new { longContext = true }),
                },
            }
        );
        #endregion
    }

    public static async Task Example4()
    {
        #region articles-typesafe-ai-4
        static Dictionary<string, object?> Image(
            string path,
            Dictionary<string, object?> typesafe
        ) =>
            new()
            {
                ["type"] = "file",
                ["mediaType"] = "image/jpeg",
                ["data"] = new Dictionary<string, object?>
                {
                    ["type"] = "data",
                    ["data"] = File.ReadAllBytes(path),
                },
                ["providerOptions"] = new Dictionary<string, object?> { ["typesafe"] = typesafe },
            };

        var state = new List<object?>
        {
            new Dictionary<string, object?>
            {
                ["type"] = "json",
                ["value"] = new Dictionary<string, object?> { ["photo"] = "[found-dog]" },
            },
            Image("found-dog.jpg", new() { ["reference"] = "[found-dog]" }),
            Image(
                "lost-dog-poster.jpg",
                new() { ["reference"] = "[poster]", ["insertReference"] = false }
            ),
        };
        // Question: "Is the dog in `photo` the same dog as in [poster]?"
        #endregion
    }
}
