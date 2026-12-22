// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using Vercel.AI.Meta;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;
using MetaImageModelType = Vercel.AI.Meta.MetaImageModel;
using MetaProviderType = Vercel.AI.Meta.MetaProvider;

namespace Vercel.AI.Tests.MetaImageModel;

/// <summary>Maps to the module-level provider, model and helpers of <c>meta-image-model.test.ts</c>.</summary>
internal static class MetaImageModelTestSupport
{
    internal const string Commit = "d3ac4a7ada6e3f30ba7f3305a05507e2b12914c1";
    internal const string Prefix = "packages/meta/src/meta-image-model.test.ts::MetaImageModel";
    internal const string GenerationsUrl = "https://api.meta.ai/v1/images/generations";
    internal const string EditsUrl = "https://api.meta.ai/v1/images/edits";
    internal const string PromptText = "A watercolor painting of a red fox";

    internal static string Fixture(string name) =>
        File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Fixtures", "Meta", name + ".json")
        );

    internal static (
        MetaProviderType Provider,
        MetaImageModelType Model,
        ParityHandler Handler
    ) Create(string? response = null, HttpStatusCode status = HttpStatusCode.OK)
    {
        var handler = new ParityHandler(_ =>
            status == HttpStatusCode.OK
                ? ParityHandler.Json(
                    response ?? Fixture("meta-image.1"),
                    ("x-request-id", "req_abc123")
                )
                : new HttpResponseMessage(status)
                {
                    Content = new StringContent(
                        response ?? "{}",
                        Encoding.UTF8,
                        "application/json"
                    ),
                }
        );
        var provider = MetaProviderType.Create(
            new OpenAICompatibleOptions { ApiKey = "test-api-key" },
            handler
        );
        return (provider, provider.Image("muse-image-1.0"), handler);
    }

    internal static ImageModelCall Call(
        string prompt = PromptText,
        IReadOnlyList<ImageModelFile>? files = null,
        ImageModelFile? mask = null,
        int n = 1,
        string? size = null,
        string? aspectRatio = null,
        int? seed = null,
        string providerOptions = "{}",
        IReadOnlyDictionary<string, string>? headers = null
    ) =>
        new(
            prompt,
            files,
            mask,
            n,
            size,
            aspectRatio,
            seed,
            OperationJson.ToDictionary(Json(providerOptions)),
            headers ?? new Dictionary<string, string>(),
            CancellationToken.None
        );

    internal static JsonElement Json(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    internal static void AssertJsonEqual(string expected, string actual) =>
        Assert.True(
            System.Text.Json.Nodes.JsonNode.DeepEquals(
                System.Text.Json.Nodes.JsonNode.Parse(expected),
                System.Text.Json.Nodes.JsonNode.Parse(actual)
            ),
            "Expected " + expected + " but was " + actual
        );

    internal static void AssertUnsupported(
        OperationWarning warning,
        string feature,
        string? details
    )
    {
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal(feature, warning.Feature);
        Assert.Equal(details, warning.Details);
    }
}
