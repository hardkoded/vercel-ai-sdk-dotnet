// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.DeepInfra;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using ImageModelFile = Vercel.AI.Operations.ImageModelFile;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>DeepInfra</c> classes.</summary>
internal static class DeepInfraTestSupport
{
    internal const string Prompt = "A cute baby sea otter";

    internal const string ImageModelId = "stability-ai/sdxl";

    internal const string EditModelId = "black-forest-labs/FLUX.1-Kontext-dev";

    internal const string ImageResponse = "{\"images\":[\"data:image/png;base64,dGVzdA==\"]}";

    internal const string EditResponse =
        "{\"created\":1234567890,\"data\":[{\"b64_json\":\"ZWRpdGVk\"}]}";

    internal static readonly byte[] EditedImage = Encoding.UTF8.GetBytes("edited");

    internal static readonly DateTimeOffset Stamp = new(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);

    internal static DeepInfraImageModel Image(RequestCaptureHandler capture, string modelId)
    {
        return (DeepInfraImageModel)
            DeepInfraProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .ImageModel(modelId);
    }

    internal static DeepInfraImageModel EditModel(RequestCaptureHandler capture)
    {
        var options = new OpenAICompatibleOptions
        {
            ApiKey = "secret",
            ImageBaseUrl = "https://edit.example.com/inference",
        };
        return (DeepInfraImageModel)
            DeepInfraProvider.Create(options, capture).ImageModel(EditModelId);
    }

    internal static ImageModelFile Png()
    {
        return ImageModelFile.FromFile(new byte[] { 137, 80, 78, 71 }, "image/png");
    }

    internal static string ChatResponse(string model, string usage)
    {
        return "{\"id\":\"test-id\",\"object\":\"chat.completion\",\"created\":1234567890,\"model\":\""
            + model
            + "\",\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"Test response\"},\"finish_reason\":\"stop\"}],\"usage\":"
            + usage
            + "}";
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
