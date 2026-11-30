// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Ui;

/// <summary>Builds the error for a failed UI request. Maps to <c>createUIApiCallError</c>.</summary>
public static class CreateUIApiCallError
{
    /// <summary>Reads the body of <paramref name="response"/> and wraps it in an <see cref="ApiCallError"/>.</summary>
    public static async Task<ApiCallError> CreateAsync(
        HttpResponseMessage response,
        string url,
        string fallbackMessage,
        CancellationToken cancellationToken = default
    )
    {
        var responseBody =
            response.Content is null
                ? string.Empty
                : await CancellableReads
                    .ReadAsStringAsync(response.Content, cancellationToken)
                    .ConfigureAwait(false);

        return new ApiCallError(
            message: responseBody.Length > 0 ? responseBody : fallbackMessage,
            url: url,
            // UI requests can contain prompts, messages, and other sensitive values.
            // Keep them out of client-facing error objects.
            requestBodyValues: null,
            statusCode: (int)response.StatusCode,
            responseBody: responseBody
        );
    }
}
