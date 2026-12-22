// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using Vercel.AI.Inworld;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;
using InworldProviderType = Vercel.AI.Inworld.InworldProvider;

namespace Vercel.AI.Tests.InworldSpeechModel;

/// <summary>Maps to the module-level provider, fixtures and <c>prepareJsonResponse</c> of <c>inworld-speech-model.test.ts</c>.</summary>
internal static class InworldSpeechModelTestSupport
{
    internal const string Url = "https://api.inworld.ai/tts/v1/voice";
    internal const string Base64ApiKey = "dGVzdC1rZXk6dGVzdC1zZWNyZXQ=";

    internal static string Fixture(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Inworld", name));

    internal static JsonElement JsonFixture(string name) => Json(Fixture(name));

    /// <summary>The module-level <c>provider</c>, with a handler that answers <paramref name="response"/>.</summary>
    internal static (InworldProviderType Provider, ParityHandler Handler) CreateProvider(
        string response,
        params (string Name, string Value)[] headers
    )
    {
        var handler = new ParityHandler(_ => ParityHandler.Json(response, headers));
        return (
            InworldProviderType.Create(
                new OpenAICompatibleOptions { ApiKey = Base64ApiKey },
                handler
            ),
            handler
        );
    }

    internal static SpeechModelCall SpeechCall(
        string text = "Hello, world!",
        string? voice = "Ashley",
        string? outputFormat = null,
        string? instructions = null,
        double? speed = null,
        string? language = null,
        string providerOptions = "{}",
        IReadOnlyDictionary<string, string>? headers = null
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
            headers ?? new Dictionary<string, string>(),
            CancellationToken.None
        );
    }

    internal static HttpResponseMessage Error(HttpStatusCode status, string body)
    {
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
    }

    internal static JsonElement Json(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    internal static JsonElement Body(ParityHandler handler, int index = 0)
    {
        return Json(handler.Calls[index].Text);
    }

    internal static void AssertWarnings(
        IReadOnlyList<OperationWarning> warnings,
        params (string Feature, string Details)[] expected
    )
    {
        Assert.Equal(expected.Length, warnings.Count);
        for (var i = 0; i < expected.Length; i++)
        {
            Assert.Equal("unsupported", warnings[i].Type);
            Assert.Equal(expected[i].Feature, warnings[i].Feature);
            Assert.Equal(expected[i].Details, warnings[i].Details);
        }
    }
}
