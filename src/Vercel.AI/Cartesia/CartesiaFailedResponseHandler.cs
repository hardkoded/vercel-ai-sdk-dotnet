// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Cartesia;

/// <summary>The error response handler of the Cartesia API. Maps to <c>cartesiaFailedResponseHandler</c> in <c>cartesia-error.ts</c>.</summary>
internal static class CartesiaFailedResponseHandler
{
    internal static ResponseHandler<Exception> Instance { get; } =
        ResponseHandlers.CreateJsonErrorResponseHandler(CartesiaProvider.ErrorSchema, data =>
            data.GetProperty("title").GetStringValue()
            + ": "
            + data.GetProperty("message").GetStringValue()
        );
}
