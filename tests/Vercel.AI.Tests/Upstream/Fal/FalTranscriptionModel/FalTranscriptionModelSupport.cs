// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.MoreProviders;
using FalProviderType = Vercel.AI.Fal.FalProvider;
using FalTranscriptionModelType = Vercel.AI.Fal.FalTranscriptionModel;

namespace Vercel.AI.Tests.Upstream.Fal.FalTranscriptionModel;

/// <summary>Shared fixtures for the ports of <c>fal-transcription-model.test.ts</c>.</summary>
internal static class FalTranscriptionModelSupport
{
    internal const string QueueUrl = "https://queue.fal.run/fal-ai/wizper";
    internal const string StatusUrl = "https://queue.fal.run/fal-ai/wizper/requests/test-id";
    internal const string Queued =
        "{\"status\":\"IN_QUEUE\",\"request_id\":\"test-id\",\"response_url\":\"https://queue.fal.run/fal-ai/wizper/requests/test-id/result\",\"status_url\":\"https://queue.fal.run/fal-ai/wizper/requests/test-id\",\"cancel_url\":\"https://queue.fal.run/fal-ai/wizper/requests/test-id/cancel\",\"logs\":null,\"metrics\":{},\"queue_position\":4}";
    internal const string Transcript =
        "{\"text\":\"Hello from the Versal AISDK.\",\"chunks\":[{\"timestamp\":[0,2.508],\"text\":\"Hello from the Versal AISDK.\"}],\"languages\":[\"en\"]}";
    internal static readonly byte[] AudioData = { 0x49, 0x44, 0x33, 0x04 };

    internal static ParityHandler Server(params (string Name, string Value)[] headers)
    {
        return new ParityHandler(call =>
            ParityHandler.Json(call.Uri.AbsoluteUri == StatusUrl ? Transcript : Queued, headers)
        );
    }

    internal static FalTranscriptionModelType CreateModel(
        ParityHandler handler,
        Func<DateTime>? clock = null
    )
    {
        return new FalTranscriptionModelType(
            FalProviderType.Create(
                new OpenAICompatibleOptions { ApiKey = "test-api-key" },
                handler
            ),
            "wizper",
            clock
        );
    }

    internal static TranscriptionModelCall Call(IReadOnlyDictionary<string, string>? headers = null)
    {
        return new TranscriptionModelCall(
            AudioData,
            "audio/wav",
            OperationJson.ToDictionary(JsonValues.EmptyObject()),
            headers ?? new Dictionary<string, string>(),
            CancellationToken.None
        );
    }
}
