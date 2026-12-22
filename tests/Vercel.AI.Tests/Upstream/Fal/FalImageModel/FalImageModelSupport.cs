// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using FalImageModelType = Vercel.AI.Fal.FalImageModel;
using FalProviderType = Vercel.AI.Fal.FalProvider;

namespace Vercel.AI.Tests.Upstream.Fal.FalImageModel;

/// <summary>Shared fixtures for the ports of <c>fal-image-model.test.ts</c>.</summary>
internal static class FalImageModelSupport
{
    internal const string ImagePrefix =
        "packages/fal/src/fal-image-model.test.ts::FalImageModel > ";
    internal const string Prompt = "A cute baby sea otter";
    internal const string GenerateUrl = "https://api.example.com/fal-ai/qwen-image";
    internal const string ImageUrl = "https://api.example.com/image.png";
    internal const string DefaultResponse =
        "{\"images\":[{\"url\":\"https://api.example.com/image.png\",\"width\":1024,\"height\":1024,\"content_type\":\"image/png\"}]}";
    internal static readonly byte[] ImageBytes = Encoding.UTF8.GetBytes("test-binary-content");
    internal static readonly byte[] PngBytes = { 137, 80, 78, 71 };

    internal static ParityHandler Server(
        string response = DefaultResponse,
        string imageUrl = ImageUrl
    )
    {
        return new ParityHandler(call =>
            call.Uri.AbsoluteUri == imageUrl
                ? ParityHandler.Bytes(ImageBytes, "image/png")
                : ParityHandler.Json(response)
        );
    }

    internal static Task<ImageModelResult> Generate(
        ParityHandler handler,
        ImageModelCall call,
        Func<DateTime>? clock = null,
        string modelId = "fal-ai/qwen-image"
    )
    {
        var provider = FalProviderType.Create(
            new OpenAICompatibleOptions
            {
                BaseUrl = "https://api.example.com",
                ApiKey = "test-key",
            },
            handler
        );
        return new FalImageModelType(provider, modelId, clock).DoGenerateAsync(
            call,
            CancellationToken.None
        );
    }

    internal static ImageModelCall Call(
        string prompt = Prompt,
        int n = 1,
        string? size = null,
        string? aspectRatio = null,
        int? seed = null,
        string? fal = null,
        IReadOnlyList<ImageModelFile>? files = null,
        ImageModelFile? mask = null,
        IReadOnlyDictionary<string, string>? headers = null
    )
    {
        var providerOptions = JsonSerializer.SerializeToElement(
            fal == null ? new JsonObject() : new JsonObject { ["fal"] = JsonNode.Parse(fal) }
        );
        return new ImageModelCall(
            prompt,
            files,
            mask,
            n,
            size,
            aspectRatio,
            seed,
            OperationJson.ToDictionary(providerOptions),
            headers ?? new Dictionary<string, string>(),
            CancellationToken.None
        );
    }
}
