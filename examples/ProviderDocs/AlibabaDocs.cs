// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Alibaba;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class AlibabaDocs
{
    public static async Task Example1(string key)
    {
        #region models-alibaba-1
        var model = AlibabaProvider.Create().LanguageModel("qwen-plus");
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

    public static async Task Example2(string key)
    {
        #region models-alibaba-2
        var provider = AlibabaProvider.Create(
            new AlibabaProviderSettings
            {
                EmbeddingBaseUrl = "https://dashscope.aliyuncs.com/api/v1",
                IncludeUsage = false,
            }
        );
        #endregion
    }

    public static async Task Example3(string key)
    {
        #region models-alibaba-3
        var model = AlibabaProvider.Create().Embedding("text-embedding-v4");
        #endregion
    }
}
