// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using Vercel.AI.TogetherAI;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>TogetherAI</c> classes.</summary>
internal static class TogetherAITestSupport
{
    internal const string Prompt = "A cute baby sea otter";

    internal const string DiffusionModel = "stabilityai/stable-diffusion-xl";

    internal const string ImageResponse =
        "{\"id\":\"test-id\",\"data\":[{\"index\":0,\"b64_json\":\"dGVzdA==\"}],\"model\":\"stabilityai/stable-diffusion-xl\",\"object\":\"list\"}";

    internal const string RerankTests =
        "packages/togetherai/src/reranking/togetherai-reranking-model.test.ts::doRerank > ";

    internal const string RerankFixture =
        "{\"id\":\"oGs6Zt9-62bZhn-99529372487b1b0a\",\"object\":\"rerank\",\"model\":\"Salesforce/Llama-Rank-v1\",\"results\":[{\"index\":0,\"relevance_score\":0.6475887154399037,\"document\":{}},{\"index\":5,\"relevance_score\":0.6323295373206566,\"document\":{}}],\"usage\":{\"prompt_tokens\":2966,\"completion_tokens\":0,\"total_tokens\":2966}}";

    internal static RequestCaptureHandler RerankCapture()
    {
        return new RequestCaptureHandler { ResponseBody = RerankFixture };
    }

    internal static RerankModelDocuments ObjectDocuments()
    {
        return new RerankModelDocuments(
            "object",
            new object?[]
            {
                new JsonObject { ["example"] = "sunny day at the beach" },
                new JsonObject { ["example"] = "rainy day in the city" },
            }
        );
    }

    internal static RerankModelDocuments TextDocuments()
    {
        return new RerankModelDocuments(
            "text",
            new object?[] { "sunny day at the beach", "rainy day in the city" }
        );
    }

    internal static async Task AssertRerankResponse(RerankModelDocuments documents)
    {
        var capture = RerankCapture();
        capture.ResponseHeaders["x-request-id"] = "req-1";
        var response = (await Rerank(capture, documents)).Response!;
        Assert.Equal("oGs6Zt9-62bZhn-99529372487b1b0a", response.Id);
        Assert.Equal("Salesforce/Llama-Rank-v1", response.ModelId);
        Assert.Equal("req-1", response.Headers!["x-request-id"]);
        JsonAssert.Equal(response.Body!.Value, RerankFixture);
    }

    internal static Task<RerankModelResponse> Rerank(
        RequestCaptureHandler capture,
        RerankModelDocuments documents
    )
    {
        var model = (TogetherAIRerankingModel)
            TogetherAIProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "test-api-key" }, capture)
                .RerankingModel("Salesforce/Llama-Rank-v1");
        using var options = JsonDocument.Parse("{\"togetherai\":{\"rankFields\":[\"example\"]}}");
        return model.DoRerankAsync(
            new RerankModelCall(
                documents,
                "rainy day",
                2,
                OperationJson.ToDictionary(options.RootElement.Clone()),
                null,
                CancellationToken.None
            ),
            CancellationToken.None
        );
    }

    internal static IReadOnlyDictionary<string, JsonElement> Options(string togetherai)
    {
        using var document = JsonDocument.Parse(togetherai);
        return new Dictionary<string, JsonElement>
        {
            ["togetherai"] = document.RootElement.Clone(),
        };
    }

    internal static TogetherAIImageModel Image(RequestCaptureHandler capture, string modelId)
    {
        return (TogetherAIImageModel)
            TogetherAIProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .ImageModel(modelId);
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

    internal static void WithEnvironment(string name, string? value, Action action)
    {
        var previous = Environment.GetEnvironmentVariable(name);
        Environment.SetEnvironmentVariable(name, value);
        try
        {
            action();
        }
        finally
        {
            Environment.SetEnvironmentVariable(name, previous);
        }
    }

    internal static async Task WithEnvironmentAsync(string name, string? value, Func<Task> action)
    {
        var previous = Environment.GetEnvironmentVariable(name);
        Environment.SetEnvironmentVariable(name, value);
        try
        {
            await action();
        }
        finally
        {
            Environment.SetEnvironmentVariable(name, previous);
        }
    }

    internal sealed class PendingHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            throw new InvalidOperationException("The request was not cancelled.");
        }
    }
}
