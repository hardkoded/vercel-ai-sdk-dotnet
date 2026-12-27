// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Cohere;

/// <summary>The error response of the Cohere API. Maps to <c>cohere-error.ts</c>.</summary>
internal static class CohereError
{
    private static readonly JsonNode ErrorSchema = JsonStrings.ParseLiteral(
        """{"type":"object","required":["message"],"properties":{"message":{"type":"string"}}}"""
    )!;

    /// <summary>Maps to <c>cohereFailedResponseHandler</c>.</summary>
    internal static ResponseHandler<Exception> CohereFailedResponseHandler { get; } =
        ResponseHandlers.CreateJsonErrorResponseHandler(ErrorSchema, data =>
            data.GetProperty("message").GetStringValue()!
        );
}
