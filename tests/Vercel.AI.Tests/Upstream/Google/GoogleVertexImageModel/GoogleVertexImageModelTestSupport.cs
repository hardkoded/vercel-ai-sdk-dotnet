// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;

namespace Vercel.AI.Tests.Upstream.Google.GoogleVertexImageModel;

/// <summary>Shared setup for <c>google-vertex-image-model.test.ts</c>.</summary>
internal static class GoogleVertexImageModelTestSupport
{
    public const string TestUrl =
        "https://api.example.com/models/gemini-2.5-flash-image:generateContent";

    public static GoogleVertexProvider CreateProvider(
        RecordingHandler handler,
        Action<VertexOptions>? configure = null
    )
    {
        var options = new VertexOptions
        {
            BaseUrl = "https://api.example.com",
            GenerateAuthToken = _ => Task.FromResult("test-key"),
        };
        configure?.Invoke(options);
        return GoogleVertexProvider.Create(options, handler);
    }

    public static Vercel.AI.Google.GoogleVertexImageModel Model(
        RecordingHandler handler,
        string modelId = "gemini-2.5-flash-image",
        Action<VertexOptions>? configure = null
    )
    {
        return new Vercel.AI.Google.GoogleVertexImageModel(
            CreateProvider(handler, configure),
            modelId
        );
    }

    public static ImageModelCall Call(
        string prompt,
        IReadOnlyList<ImageModelFile>? files = null,
        ImageModelFile? mask = null,
        string? size = null,
        string? aspectRatio = null,
        int? seed = null,
        string providerOptions = "{}",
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
            GoogleTestSupport.Element(providerOptions),
            headers ?? new Dictionary<string, string>(),
            CancellationToken.None
        );
    }

    public static RecordingHandler Response(
        string images = "[{\"mimeType\":\"image/png\",\"data\":\"AQID\"}]",
        string? usage =
            "{\"promptTokenCount\":10,\"candidatesTokenCount\":100,\"totalTokenCount\":110}",
        string finishReason = "STOP",
        string? groundingMetadata = null
    )
    {
        var parts = new JsonArray();
        foreach (var image in JsonNode.Parse(images)!.AsArray())
        {
            parts.Add(
                new JsonObject
                {
                    ["inlineData"] = new JsonObject
                    {
                        ["mimeType"] = (string?)image!["mimeType"],
                        ["data"] = (string?)image["data"],
                    },
                }
            );
        }

        var candidate = new JsonObject
        {
            ["content"] = new JsonObject { ["parts"] = parts, ["role"] = "model" },
            ["finishReason"] = finishReason,
        };
        if (groundingMetadata != null)
        {
            candidate["groundingMetadata"] = JsonNode.Parse(groundingMetadata);
        }

        var body = new JsonObject
        {
            ["candidates"] = new JsonArray(candidate),
        };
        if (usage != null)
        {
            body["usageMetadata"] = JsonNode.Parse(usage);
        }

        return new RecordingHandler { ResponseText = body.ToJsonString() };
    }
}
