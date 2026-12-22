// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;
using InworldProviderType = Vercel.AI.Inworld.InworldProvider;

namespace Vercel.AI.Tests.InworldTranscriptionModel;

/// <summary>Maps to the module-level provider, fixtures and <c>prepareJsonResponse</c> of <c>inworld-transcription-model.test.ts</c>.</summary>
internal static class InworldTranscriptionModelTestSupport
{
    internal const string Url = "https://api.inworld.ai/stt/v1/transcribe";
    internal const string Base64ApiKey = "dGVzdC1rZXk6dGVzdC1zZWNyZXQ=";

    internal static readonly byte[] AudioData = { 0, 1, 2, 3, 4 };

    internal static readonly string AudioBase64 = Convert.ToBase64String(AudioData);

    internal static string Fixture(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Inworld", name));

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

    internal static TranscriptionModelCall TranscriptionCall(
        string mediaType = "audio/mpeg",
        string providerOptions = "{}",
        IReadOnlyDictionary<string, string>? headers = null
    )
    {
        return new TranscriptionModelCall(
            AudioData,
            mediaType,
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
}
