// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gladia;

/// <summary>The error response handler of the Gladia API. Maps to <c>gladiaFailedResponseHandler</c> in <c>gladia-error.ts</c>.</summary>
internal static class GladiaFailedResponseHandler
{
    private static readonly JsonNode ErrorSchema = JsonStrings.ParseLiteral(
        """{"type":"object","required":["error"],"properties":{"error":{"type":"object","required":["message","code"],"properties":{"message":{"type":"string"},"code":{"type":"number"}}}}}"""
    )!;

    internal static ResponseHandler<Exception> Instance { get; } =
        ResponseHandlers.CreateJsonErrorResponseHandler(ErrorSchema, data =>
            data.GetProperty("error").GetProperty("message").GetStringValue()!
        );
}
