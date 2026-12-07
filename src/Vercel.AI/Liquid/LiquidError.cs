// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Liquid;

/// <summary>The error response of the Liquid API. Maps to <c>liquid-error.ts</c>.</summary>
internal static class LiquidError
{
    private static readonly JsonNode ErrorSchema = JsonNode.Parse(
        """{"type":"object","required":["error"],"properties":{"error":{"type":"object","required":["message"],"properties":{"message":{"type":"string"},"code":{"type":["string","null"]}}}}}"""
    )!;

    /// <summary>Maps to <c>liquidFailedResponseHandler</c>.</summary>
    internal static ResponseHandler<Exception> LiquidFailedResponseHandler { get; } =
        ResponseHandlers.CreateJsonErrorResponseHandler(
            ErrorSchema,
            data =>
            {
                var error = data.GetProperty("error");
                var message = error.GetProperty("message").GetString()!;
                return error.TryGetProperty("code", out var code)
                    && code.ValueKind == System.Text.Json.JsonValueKind.String
                    ? message + " (" + code.GetString() + ")"
                    : message;
            }
        );
}
