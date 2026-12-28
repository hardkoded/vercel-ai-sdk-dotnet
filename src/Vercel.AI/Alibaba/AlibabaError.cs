// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Alibaba;

/// <summary>The error response of the Alibaba OpenAI-compatible API. Maps to <c>alibaba-error.ts</c>.</summary>
internal static class AlibabaError
{
    // Upstream's alibabaErrorDataSchema.
    private static readonly JsonNode ErrorSchema = JsonStrings.ParseLiteral(
        """
        {
          "type": "object",
          "required": ["error"],
          "properties": {
            "error": {
              "type": "object",
              "required": ["message"],
              "properties": {
                "message": { "type": "string" },
                "code": { "type": ["string", "null"] },
                "type": { "type": ["string", "null"] }
              }
            }
          }
        }
        """
    )!;

    private static readonly ResponseHandler<Exception> ErrorResponseHandler =
        ResponseHandlers.CreateJsonErrorResponseHandler(ErrorSchema, data =>
            data.GetProperty("error").GetProperty("message").GetStringValue()!
        );

    /// <summary>
    /// Maps to <c>alibabaFailedResponseHandler</c>. The status still picks the exception type of the port.
    /// </summary>
    internal static async Task<Exception> AlibabaFailedResponseHandler(
        HttpResponseMessage response,
        string url,
        object? requestBodyValues,
        CancellationToken cancellationToken
    )
    {
        var error = (ApiException)
            await ErrorResponseHandler(response, url, requestBodyValues, cancellationToken)
                .ConfigureAwait(false);
        return ProviderHttp.WithMessage(error, error.Message);
    }
}
