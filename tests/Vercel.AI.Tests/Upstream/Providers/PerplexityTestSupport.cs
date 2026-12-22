// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Perplexity;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>Perplexity</c> classes.</summary>
internal static class PerplexityTestSupport
{
    internal const string Embedding =
        "packages/perplexity/src/perplexity-embedding-model.test.ts::doEmbed::";
    internal static readonly string[] TestValues =
    {
        "sunny day at the beach",
        "rainy day in the city",
    };
    internal static readonly double[][] DummyEmbeddings =
    {
        new double[] { 1, -2, 3, 127, -128 },
        new double[] { -1, 2, -3, 100, -50 },
    };

    internal static PerplexityEmbeddingModel Model(RequestCaptureHandler capture)
    {
        return (PerplexityEmbeddingModel)
            PerplexityProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "test-api-key" }, capture)
                .EmbeddingModel("pplx-embed-v1-4b");
    }

    internal static RequestCaptureHandler Capture(
        string usage = "{\"prompt_tokens\":8,\"total_tokens\":8}"
    )
    {
        var data = new List<string>();
        for (var i = 0; i < DummyEmbeddings.Length; i++)
        {
            var bytes = Array.ConvertAll(DummyEmbeddings[i], value =>
                unchecked((byte)(sbyte)value)
            );
            data.Add(
                "{\"object\":\"embedding\",\"index\":"
                    + i
                    + ",\"embedding\":\""
                    + Convert.ToBase64String(bytes)
                    + "\"}"
            );
        }

        return new RequestCaptureHandler
        {
            ResponseBody =
                "{\"object\":\"list\",\"data\":["
                + string.Join(",", data)
                + "],\"model\":\"pplx-embed-v1-4b\",\"usage\":"
                + usage
                + "}",
        };
    }

    internal static EmbeddingModelCall Call(
        string providerOptions = "{}",
        IReadOnlyDictionary<string, string>? headers = null
    )
    {
        using var document = JsonDocument.Parse(providerOptions);
        return new EmbeddingModelCall(
            TestValues,
            headers ?? new Dictionary<string, string>(),
            OperationJson.ToDictionary(document.RootElement.Clone()),
            CancellationToken.None
        );
    }
}
