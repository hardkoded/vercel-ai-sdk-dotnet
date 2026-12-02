// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.Baseten;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>Baseten</c> classes.</summary>
internal static class BasetenTestSupport
{
    internal const string Embedding =
        "packages/baseten/src/baseten-embedding-model.test.ts::doEmbed";
    internal const string Provider =
        "packages/baseten/src/baseten-provider.unit.test.ts::BasetenProvider > ";
    internal const string SyncUrl = "https://model-123.api.baseten.co/environments/production/sync";
    internal static readonly string[] TestValues =
    {
        "sunny day at the beach",
        "rainy day in the city",
    };

    internal static RequestCaptureHandler EmbeddingCapture()
    {
        return new RequestCaptureHandler
        {
            ResponseBody =
                "{\"object\":\"list\",\"data\":[{\"object\":\"embedding\",\"index\":0,\"embedding\":[0.1,0.2,0.3]},{\"object\":\"embedding\",\"index\":1,\"embedding\":[0.4,0.5,0.6]}],\"model\":\"not-required\",\"usage\":{\"prompt_tokens\":8,\"total_tokens\":8}}",
        };
    }

    internal static OpenAICompatibleEmbeddingModel Embed(
        RequestCaptureHandler capture,
        string url,
        string? modelId
    )
    {
        var provider = BasetenProvider.Create(
            new BasetenOptions { ApiKey = "secret", ModelUrl = url },
            capture
        );
        return (OpenAICompatibleEmbeddingModel)provider.EmbeddingModel(modelId ?? string.Empty);
    }

    internal static RequestCaptureHandler Stream()
    {
        return new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(
                "{\"choices\":[{\"delta\":{\"content\":\"Hi\"},\"finish_reason\":\"stop\"}]}"
            ),
        };
    }
}
