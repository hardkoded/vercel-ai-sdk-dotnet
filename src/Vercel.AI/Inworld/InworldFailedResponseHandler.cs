// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Inworld;

/// <summary>The error response handler of the Inworld API. Maps to <c>inworldFailedResponseHandler</c> in <c>inworld-error.ts</c>.</summary>
internal static class InworldFailedResponseHandler
{
    internal static ResponseHandler<Exception> Instance { get; } =
        ResponseHandlers.CreateJsonErrorResponseHandler(InworldProvider.ErrorSchema, data =>
            data.TryGetProperty("message", out var message)
            && message.ValueKind == JsonValueKind.String
                ? message.GetStringValue()!
                : "Unknown Inworld error"
        );
}
