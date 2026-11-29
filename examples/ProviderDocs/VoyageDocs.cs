// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;
using Vercel.AI.Voyage;

namespace ProviderDocs;

internal static class VoyageDocs
{
    public static async Task Example1(string key)
    {
        #region models-voyage-1
        var model = (VoyageProvider.VoyageEmbeddingModel)
            VoyageProvider.Create().EmbeddingModel("voyage-3.5");
        var result = await model.EmbedAsync(
            new VoyageEmbeddingRequest(new[] { "sunny day at the beach" }),
            CancellationToken.None
        );

        Console.WriteLine(result.Embeddings[0].Length);
        #endregion
    }

    public static async Task Example2(string key)
    {
        #region models-voyage-2
        var model = (VoyageProvider.VoyageRerankingModel)
            VoyageProvider.Create().RerankingModel("rerank-2.5");
        var result = await model.RerankAsync(
            new VoyageRerankRequest
            {
                Query = "What is an agent?",
                TextDocuments = new[] { "An agent calls tools in a loop.", "Bananas are yellow." },
                TopK = 1,
            },
            CancellationToken.None
        );

        foreach (var ranked in result.Ranking)
        {
            Console.WriteLine($"{ranked.Index}: {ranked.Score}");
        }
        #endregion
    }
}
