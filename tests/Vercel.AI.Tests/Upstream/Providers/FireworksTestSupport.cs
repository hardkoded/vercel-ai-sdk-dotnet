// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Fireworks;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>Fireworks</c> classes.</summary>
internal static class FireworksTestSupport
{
    internal const string Flux = "accounts/fireworks/models/flux-1-dev-fp8";
    internal const string Kontext = "accounts/fireworks/models/flux-kontext-pro";
    internal const string Sized = "accounts/fireworks/models/playground-v2-5-1024px-aesthetic";
    internal const string ImageTests =
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > ";
    internal const string AsyncTests =
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > async models (flux-kontext-*)::";
    internal const string ProviderTests =
        "packages/fireworks/src/fireworks-provider.test.ts::FireworksProvider > ";

    internal static RequestCaptureHandler KontextCapture()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "edited-image-data" };
        capture.Bodies.Enqueue("{\"request_id\":\"edit-request-123\"}");
        capture.Bodies.Enqueue(
            "{\"id\":\"edit-request-123\",\"status\":\"Ready\",\"result\":{\"sample\":\"https://edit-result.example.com/image.png\"}}"
        );
        return capture;
    }

    internal static RequestCaptureHandler Stream(string chunk)
    {
        return new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(chunk),
        };
    }

    internal static JsonObject Transform(string json)
    {
        var provider = FireworksProvider.Create(new OpenAICompatibleOptions { ApiKey = "secret" });
        var body = JsonNode.Parse(json)!.AsObject();
        return provider.Options.TransformRequestBody!(body, new List<CallWarning>());
    }

    internal static FireworksImageModel Image(RequestCaptureHandler capture, string modelId)
    {
        return (FireworksImageModel)
            FireworksProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .ImageModel(modelId);
    }

    internal static OpenAICompatibleLanguageModel Chat(RequestCaptureHandler capture)
    {
        return (OpenAICompatibleLanguageModel)
            FireworksProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .LanguageModel("m");
    }

    internal static RequestCaptureHandler Error(string body)
    {
        return new RequestCaptureHandler
        {
            Status = HttpStatusCode.BadRequest,
            ResponseBody = body,
        };
    }

    internal sealed class PendingHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}
