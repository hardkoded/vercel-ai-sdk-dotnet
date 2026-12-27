// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mistral;

/// <summary>The error response of the Mistral API. Maps to <c>mistral-error.ts</c>.</summary>
internal static class MistralError
{
    private static readonly JsonNode ErrorSchema = JsonStrings.ParseLiteral(
        """{"type":"object","required":["object","message","type","param","code"],"properties":{"object":{"const":"error"},"message":{"type":"string"},"type":{"type":"string"},"param":{"type":["string","null"]},"code":{"type":["string","null"]}}}"""
    )!;

    /// <summary>Maps to <c>mistralFailedResponseHandler</c>.</summary>
    internal static ResponseHandler<Exception> MistralFailedResponseHandler { get; } =
        ResponseHandlers.CreateJsonErrorResponseHandler(ErrorSchema, data =>
            data.GetProperty("message").GetStringValue()!
        );
}
