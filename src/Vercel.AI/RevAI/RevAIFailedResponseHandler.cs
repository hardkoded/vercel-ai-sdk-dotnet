// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.RevAI;

/// <summary>The error response handler of the Rev.ai API. Maps to <c>revaiFailedResponseHandler</c> in <c>revai-error.ts</c>.</summary>
internal static class RevAIFailedResponseHandler
{
    private static readonly JsonNode ErrorSchema = JsonStrings.ParseLiteral(
        """{"type":"object","required":["error"],"properties":{"error":{"type":"object","required":["message","code"],"properties":{"message":{"type":"string"},"code":{"type":"number"}}}}}"""
    )!;

    internal static ResponseHandler<Exception> Instance { get; } =
        ResponseHandlers.CreateJsonErrorResponseHandler(ErrorSchema, data =>
            data.GetProperty("error").GetProperty("message").GetStringValue()!
        );
}
