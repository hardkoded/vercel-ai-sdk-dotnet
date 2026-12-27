// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Groq;

/// <summary>The error response handler of the Groq API. Maps to <c>groqFailedResponseHandler</c> in <c>groq-error.ts</c>.</summary>
internal static class GroqFailedResponseHandler
{
    private static readonly JsonNode ErrorSchema = JsonStrings.ParseLiteral(
        """{"type":"object","required":["error"],"properties":{"error":{"type":"object","required":["message","type"],"properties":{"message":{"type":"string"},"type":{"type":"string"}}}}}"""
    )!;

    internal static ResponseHandler<Exception> Instance { get; } =
        ResponseHandlers.CreateJsonErrorResponseHandler(ErrorSchema, data =>
            data.GetProperty("error").GetProperty("message").GetStringValue()!
        );
}
