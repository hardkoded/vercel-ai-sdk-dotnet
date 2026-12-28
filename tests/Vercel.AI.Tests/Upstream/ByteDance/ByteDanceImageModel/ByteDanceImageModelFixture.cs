// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ByteDance;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using ByteDanceImageModelType = Vercel.AI.ByteDance.ByteDanceImageModel;

namespace Vercel.AI.Tests.Upstream.ByteDance.ByteDanceImageModel;

/// <summary>Shared model, handler and call helpers for the ByteDanceImageModel upstream tests.</summary>
internal static class ByteDanceImageModelFixture
{
    internal const string ImagePrompt =
        "A salamander in a forest pond at dusk surrounded by fireflies";
    internal const string ImageModelId = "seedream-5-0-260128";

    internal static ByteDanceImageModelType ImageModel(
        ParityHandler handler,
        Func<DateTimeOffset>? clock = null,
        IReadOnlyDictionary<string, string>? providerHeaders = null
    )
    {
        var options = new OpenAICompatibleOptions
        {
            ApiKey = "test-key",
            BaseUrl = "https://api.example.com",
        };
        foreach (var header in providerHeaders ?? new Dictionary<string, string>())
        {
            options.Headers[header.Key] = header.Value;
        }
        var provider = ByteDanceProvider.Create(options, handler);
        return new ByteDanceImageModelType(provider, ImageModelId, clock);
    }

    internal static ParityHandler ImageHandler(
        string body = "{\"data\":[{\"b64_json\":\"test1234\"},{\"b64_json\":\"test5678\"}]}"
    )
    {
        return new ParityHandler(_ => ParityHandler.Json(body));
    }

    internal static ImageModelCall ImageCall(
        string prompt = ImagePrompt,
        IReadOnlyList<ImageModelFile>? files = null,
        ImageModelFile? mask = null,
        string? size = null,
        string? aspectRatio = null,
        int? seed = null,
        string options = "{}",
        IReadOnlyDictionary<string, string>? headers = null
    )
    {
        return new ImageModelCall(
            prompt,
            files,
            mask,
            1,
            size,
            aspectRatio,
            seed,
            OperationJson.ToDictionary(OperationJson.Parse("{\"bytedance\":" + options + "}")),
            headers ?? new Dictionary<string, string>(),
            CancellationToken.None
        );
    }

    internal static void AssertImageUsage(ImageModelUsage usage, int? output, int? total)
    {
        Assert.Null(usage.InputTokens);
        Assert.Equal(output, usage.OutputTokens);
        Assert.Equal(total, usage.TotalTokens);
    }
}
