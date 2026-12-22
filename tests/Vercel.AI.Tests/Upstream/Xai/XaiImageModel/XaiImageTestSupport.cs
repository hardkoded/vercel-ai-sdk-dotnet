// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Xai;
using Model = Vercel.AI.Xai.XaiImageModel;

namespace Vercel.AI.Tests.Upstream.Xai.XaiImageModel;

/// <summary>Shared fixtures for the xAI image tests. Mirrors the top of <c>xai-image-model.test.ts</c>.</summary>
internal static class XaiImageTestSupport
{
    public const string Commit = "f630e0d735688a2e50c8d904436cb0f3ea25f33c";
    public const string Prompt = "A cute baby sea otter";
    public const string BaseUrl = "https://api.example.com";
    public const string GenerationsUrl = BaseUrl + "/images/generations";
    public const string EditsUrl = BaseUrl + "/images/edits";
    public const string UpstreamCommit = "cb13b443293671799ae7036473d9492e33f46a3f";
    public const string ImageUrl = "https://api.example.com/images/generated.png";
    public const string SecondImageUrl = "https://api.example.com/images/generated-2.png";
    public const string DefaultResponse = "{\"data\":[{\"b64_json\":\"dGVzdA==\"}]}";

    /// <summary>Port of <c>createTestServer</c>: both endpoints answer <see cref="DefaultResponse"/>.</summary>
    public static ParityHandler Server(string response = DefaultResponse)
    {
        return new ParityHandler(_ => ParityHandler.Json(response));
    }

    /// <summary>Port of <c>createTestServer</c> with the two generated image URLs served as binary and <paramref name="response"/> for both endpoints.</summary>
    public static ParityHandler ServerWithImages(Func<ParityCall, string> response)
    {
        return new ParityHandler(call =>
            call.Uri.AbsoluteUri switch
            {
                ImageUrl => ParityHandler.TestServerBinary(Encoding.UTF8.GetBytes("first-image")),
                SecondImageUrl => ParityHandler.TestServerBinary(
                    Encoding.UTF8.GetBytes("second-image")
                ),
                _ => ParityHandler.Json(response(call)),
            }
        );
    }

    /// <summary>Port of <c>createModel</c>.</summary>
    public static Model CreateModel(
        ParityHandler handler,
        Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>>? headers = null,
        Func<DateTime>? currentDate = null
    )
    {
        return new Model(
            "grok-imagine-image",
            new XaiImageModelConfig(
                "xai.image",
                BaseUrl,
                headers
                    ?? (
                        _ =>
                            Task.FromResult<IReadOnlyDictionary<string, string?>>(
                                new Dictionary<string, string?> { ["api-key"] = "test-key" }
                            )
                    ),
                new HttpClient(handler)
            )
            {
                CurrentDate = currentDate,
            }
        );
    }

    /// <summary>The <c>doGenerate</c> argument of the upstream tests, with overrides.</summary>
    public static ImageModelCall Call(
        string? prompt = Prompt,
        IReadOnlyList<ImageModelFile>? files = null,
        ImageModelFile? mask = null,
        string? size = null,
        string? aspectRatio = null,
        int? seed = null,
        string? xai = null,
        int n = 1,
        IReadOnlyDictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default
    )
    {
        return new ImageModelCall(
            prompt,
            files,
            mask,
            n,
            size,
            aspectRatio,
            seed,
            OperationJson.ToDictionary(
                JsonDocument.Parse(xai == null ? "{}" : "{\"xai\":" + xai + "}").RootElement.Clone()
            ),
            headers ?? new Dictionary<string, string>(),
            cancellationToken
        );
    }

    public static JsonNode Body(ParityCall call) => JsonNode.Parse(call.Text)!;

    /// <summary><c>toStrictEqual</c> for JSON.</summary>
    public static void AssertJson(string expected, JsonNode? actual)
    {
        var expectedNode = JsonNode.Parse(expected);
        Assert.True(
            JsonNode.DeepEquals(expectedNode, actual),
            "Expected " + expectedNode?.ToJsonString() + " but was " + actual?.ToJsonString()
        );
    }

    public static HttpResponseMessage Error(HttpStatusCode status, string body)
    {
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
    }

    public static ImageModelFile PngFile() =>
        ImageModelFile.FromFile([137, 80, 78, 71], "image/png");
}
