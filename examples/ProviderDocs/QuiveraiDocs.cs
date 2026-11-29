// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.QuiverAI;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class QuiveraiDocs
{
    public static async Task Example1(string key)
    {
        #region models-quiverai-1
        var model = QuiverAIProvider.Create().LanguageModel("arrow-2");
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
