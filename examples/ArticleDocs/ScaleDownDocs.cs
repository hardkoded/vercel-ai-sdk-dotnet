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

internal static class ScaleDownDocs
{
    public static async Task Example1()
    {
        #region articles-scaledown-1
        var provider = ScaleDownProvider.Create(new ScaleDownProviderSettings { ApiKey = "..." });
        var result = await Decide.DecideAsync(
            new DecideRequest
            {
                Model = provider.DecisionModel("classify-1"),
                State = "The export button crashes in Safari. It works in Chrome.",
                Questions = new Dictionary<string, DecisionQuestion>
                {
                    ["hasWorkaround"] = new DecisionQuestion(
                        "boolean",
                        "Can the user work around this issue?"
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example2()
    {
        #region articles-scaledown-2
        var result = await Extract.ExtractAsync(
            new ExtractRequest
            {
                Model = ScaleDownProvider.Default.ExtractionModel("extract-1"),
                State = "Invoice INV-2041 from Acme Corp. Contacts: Ana, Bo.",
                Fields = new Dictionary<string, ExtractionField>
                {
                    ["invoiceNumber"] = new("text", DecisionInput.From("The invoice number")),
                    ["vendor"] = new("text", DecisionInput.From("Company that issued the invoice")),
                    ["contacts"] = new("list", DecisionInput.From("Contact names"))
                    {
                        Items = "text",
                    },
                },
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["scaledown"] = JsonSerializer.SerializeToElement(new { threshold = 0.5 }),
                },
            }
        );
        #endregion
    }
}
