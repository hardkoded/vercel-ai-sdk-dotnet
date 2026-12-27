// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Voyage;

/// <summary>The error response of the Voyage API. Maps to <c>voyage-error.ts</c>.</summary>
internal static class VoyageError
{
    private static readonly JsonNode ErrorSchema = JsonStrings.ParseLiteral(
        """{"type":"object","required":["detail"],"properties":{"detail":{"type":"string"}}}"""
    )!;

    /// <summary>Maps to <c>voyageFailedResponseHandler</c>.</summary>
    internal static ResponseHandler<Exception> VoyageFailedResponseHandler { get; } =
        ResponseHandlers.CreateJsonErrorResponseHandler(ErrorSchema, data =>
            data.GetProperty("detail").GetStringValue()!
        );
}
