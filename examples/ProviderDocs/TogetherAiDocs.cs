// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.TogetherAI;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class TogetherAiDocs
{
    public static async Task Example1(string key)
    {
        #region models-together-ai-1
        var model = TogetherAIProvider.Create().CreateChatModel("together-chat-model");
        var result = await Ai.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = model,
                Prompt = "Invent a new holiday and describe its traditions.",
            }
        );

        Console.WriteLine(result.Text);
        #endregion
    }
}
