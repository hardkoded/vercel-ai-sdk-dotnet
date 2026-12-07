// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.FishAudio;

/// <summary>The error response handler of the Fish Audio API. Maps to <c>fishAudioFailedResponseHandler</c> in <c>fish-audio-error.ts</c>.</summary>
internal static class FishAudioFailedResponseHandler
{
    private static readonly JsonNode ErrorSchema = JsonNode.Parse(
        """{"type":"object","properties":{"status":{"type":["number","null"]},"message":{"type":["string","null"]}}}"""
    )!;

    internal static ResponseHandler<Exception> Instance { get; } =
        ResponseHandlers.CreateJsonErrorResponseHandler(
            ErrorSchema,
            data =>
                data.TryGetProperty("message", out var message)
                && message.ValueKind == JsonValueKind.String
                    ? message.GetString()!
                    : "Unknown Fish Audio error"
        );
}
