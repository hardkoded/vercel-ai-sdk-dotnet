// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.RegularExpressions;
using Vercel.AI.Cartesia;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>Cartesia</c> classes.</summary>
internal static class CartesiaTestSupport
{
    internal const string Speech =
        "packages/cartesia/src/cartesia-speech-model.test.ts::CartesiaSpeechModel > doGenerate::";
    internal const string Transcription =
        "packages/cartesia/src/cartesia-transcription-model.test.ts::doGenerate > ";

    internal static (CartesiaSpeechModel Model, ParityHandler Handler) SpeechModel()
    {
        var handler = new ParityHandler(_ => ParityHandler.Bytes(new byte[100], "audio/mp3"));
        var provider = CartesiaProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "test-api-key" },
            handler
        );
        return (new CartesiaSpeechModel(provider, "sonic-3.5"), handler);
    }

    internal static SpeechModelCall SpeechCall(
        string text = "Hello, world!",
        string? voice = "test-voice-id",
        string? outputFormat = null,
        string? instructions = null,
        double? speed = null,
        string? language = null,
        string providerOptions = "{}"
    )
    {
        return new SpeechModelCall(
            text,
            voice,
            outputFormat,
            instructions,
            speed,
            language,
            OperationJson.ToDictionary(Json(providerOptions)),
            new Dictionary<string, string>(),
            CancellationToken.None
        );
    }

    internal static JsonElement Json(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    internal static JsonElement Body(ParityHandler handler)
    {
        return Json(handler.Calls[0].Text);
    }

    internal static void AssertWarning(
        IReadOnlyList<OperationWarning> warnings,
        string feature,
        string details
    )
    {
        var warning = Assert.Single(warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal(feature, warning.Feature);
        Assert.Equal(details, warning.Details);
    }
}
