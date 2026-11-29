// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.MiniMax;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class MinimaxDocs
{
    public static async Task Example1(string key)
    {
        #region models-minimax-1
        var model = MiniMaxProvider.Create().Chat("minimax-m3.1-flash");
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
