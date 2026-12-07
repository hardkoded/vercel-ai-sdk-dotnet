// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Subquadratic;

/// <summary>The error response of the Subquadratic Decisions API (<c>{ detail: { message, error_type } }</c>). Maps to <c>subquadratic-error.ts</c>.</summary>
internal static class SubquadraticError
{
    private static readonly JsonNode ErrorSchema = JsonNode.Parse(
        """{"type":"object","required":["detail"],"properties":{"detail":{"type":"object","required":["message"],"properties":{"message":{"type":"string"},"error_type":{"type":["string","null"]}}}}}"""
    )!;

    /// <summary>Maps to <c>subquadraticDecisionFailedResponseHandler</c>.</summary>
    internal static ResponseHandler<Exception> SubquadraticDecisionFailedResponseHandler { get; } =
        ResponseHandlers.CreateJsonErrorResponseHandler(
            ErrorSchema,
            data =>
            {
                var error = data.GetProperty("detail");
                var message = error.GetProperty("message").GetString()!;
                return error.TryGetProperty("error_type", out var code)
                    && code.ValueKind == System.Text.Json.JsonValueKind.String
                    ? message + " (" + code.GetString() + ")"
                    : message;
            }
        );
}
