// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Deepgram;

/// <summary>The error response handler of the Deepgram API. Maps to <c>deepgramFailedResponseHandler</c> in <c>deepgram-error.ts</c>.</summary>
internal static class DeepgramFailedResponseHandler
{
    private static readonly JsonNode ErrorSchema = JsonStrings.ParseLiteral(
        """{"type":"object","required":["err_code","err_msg"],"properties":{"err_code":{"type":"string"},"err_msg":{"type":"string"},"request_id":{"type":"string"}}}"""
    )!;

    internal static ResponseHandler<Exception> Instance { get; } =
        ResponseHandlers.CreateJsonErrorResponseHandler(ErrorSchema, data =>
            data.GetProperty("err_msg").GetStringValue()!
        );
}
