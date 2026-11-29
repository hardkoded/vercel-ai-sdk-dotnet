// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using Vercel.AI.Luma;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using LumaProviderType = Vercel.AI.Luma.LumaProvider;

namespace Vercel.AI.Tests.Upstream.Luma;

/// <summary>Shared server, request and response helpers for the Luma upstream tests.</summary>
internal static class LumaFixture
{
    internal const string Prompt = "A cute baby sea otter";
    internal const string GenerationUrl =
        "https://api.example.com/dream-machine/v1/generations/image";
    internal const string StatusUrl =
        "https://api.example.com/dream-machine/v1/generations/test-generation-id";
    internal const string ImageUrl = "https://api.example.com/image.png";
    internal const string Queued =
        "{\"id\":\"test-generation-id\",\"generation_type\":\"image\",\"state\":\"queued\",\"created_at\":\"2024-01-01T00:00:00Z\",\"model\":\"test-model\",\"request\":{\"generation_type\":\"image\",\"model\":\"test-model\",\"prompt\":\"A cute baby sea otter\"}}";
    internal static readonly byte[] ImageBytes = Encoding.UTF8.GetBytes("test-binary-content");

    internal static async Task AssertCompletedResponseParses(string references)
    {
        var result = await Generate(Server(Completed(references)), new LumaImageRequest(Prompt));
        Assert.Equal(ImageBytes, Assert.Single(result.Images).Data);
    }

    internal static void AssertUnsupported(ModelWarning warning, string feature, string details)
    {
        var unsupported = Assert.IsType<UnsupportedWarning>(warning);
        Assert.Equal("unsupported", unsupported.Type);
        Assert.Equal(feature, unsupported.Feature);
        Assert.Equal(details, unsupported.Details);
    }

    internal static Task<LumaImageGeneration> Generate(
        ParityHandler handler,
        LumaImageRequest request
    )
    {
        var options = new OpenAICompatibleOptions { BaseUrl = "https://api.example.com" };
        options.Headers["api-key"] = "test-key";
        return LumaProviderType
            .Create(options, handler)
            .GenerateImageAsync("test-model", request, CancellationToken.None);
    }

    internal static ParityHandler Server(string? status = null)
    {
        status ??= Completed(string.Empty);
        return new ParityHandler(call =>
            call.Uri.AbsoluteUri switch
            {
                GenerationUrl => ParityHandler.Json(Queued),
                StatusUrl => ParityHandler.Json(status),
                ImageUrl => ParityHandler.Bytes(ImageBytes, null),
                _ => new HttpResponseMessage(HttpStatusCode.NotFound),
            }
        );
    }

    internal static string Completed(string references)
    {
        var extra = references.Length == 0 ? string.Empty : "," + references;
        return "{\"id\":\"test-generation-id\",\"generation_type\":\"image\",\"state\":\"completed\",\"created_at\":\"2024-01-01T00:00:00Z\",\"assets\":{\"image\":\""
            + ImageUrl
            + "\"},\"model\":\"test-model\",\"request\":{\"generation_type\":\"image\",\"model\":\"test-model\",\"prompt\":\"A cute baby sea otter\""
            + extra
            + "}}";
    }

    internal static JsonElement Options(string luma)
    {
        return JsonDocument.Parse("{\"luma\":" + luma + "}").RootElement.Clone();
    }

    internal static ImageModelFile[] Urls(params string[] urls)
    {
        return urls.Select(url => ImageModelFile.FromUrl(url)).ToArray();
    }
}
