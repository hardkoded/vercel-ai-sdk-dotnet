// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Cohere;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;

namespace Vercel.AI.Tests.Upstream.Cohere.CohereTranscriptionModel;

/// <summary>Shared setup of the ported <c>cohere-transcription-model.test.ts</c>: the upstream <c>audioData</c>, <c>provider</c> and <c>model</c>.</summary>
internal static class CohereTranscriptionTestSupport
{
    public static readonly byte[] AudioData = { 1, 2, 3, 4 };

    public static ParityHandler FixtureHandler(
        string filename,
        params (string Name, string Value)[] headers
    ) => new(_ => ParityHandler.Json(CohereTestSupport.Fixture(filename + ".json"), headers));

    public static CohereProvider CohereProviderFor(
        ParityHandler handler,
        CohereOptions? options = null
    ) => CohereProvider.Create(options ?? new CohereOptions { ApiKey = "test-api-key" }, handler);

    public static ITranscriptionCaller TranscriptionModel(
        ParityHandler handler,
        string modelId = "cohere-transcribe-2.0"
    ) => (ITranscriptionCaller)CohereProviderFor(handler).TranscriptionModel(modelId);

    public static TranscriptionModelCall Call(
        byte[]? audio = null,
        string mediaType = "audio/mpeg",
        string providerOptions = "{}",
        IReadOnlyList<string>? timestampGranularities = null,
        IReadOnlyDictionary<string, string>? headers = null
    ) =>
        new(
            audio ?? AudioData,
            mediaType,
            OperationJson.ToDictionary(CohereTestSupport.Json(providerOptions)),
            headers ?? new Dictionary<string, string>(),
            CancellationToken.None
        )
        {
            TimestampGranularities = timestampGranularities,
        };
}
