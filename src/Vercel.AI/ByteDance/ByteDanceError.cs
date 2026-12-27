// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.ByteDance;

/// <summary>Error handling shared by the ByteDance image and video models.</summary>
internal static class ByteDanceError
{
    // Upstream's byteDanceErrorSchema.
    private static readonly JsonNode ErrorSchema = JsonStrings.ParseLiteral(
        """
        {
          "type": "object",
          "properties": {
            "error": {
              "type": ["object", "null"],
              "required": ["message"],
              "properties": {
                "message": { "type": "string" },
                "code": { "type": ["string", "null"] }
              }
            },
            "message": { "type": ["string", "null"] }
          }
        }
        """
    )!;

    private static readonly ResponseHandler<Exception> ErrorResponseHandler =
        ResponseHandlers.CreateJsonErrorResponseHandler(ErrorSchema, ErrorToMessage);

    /// <summary>
    /// Maps to <c>byteDanceFailedResponseHandler</c>. The status still picks the exception type of the port.
    /// </summary>
    public static async Task<Exception> FailedResponseHandler(
        HttpResponseMessage response,
        string url,
        object? requestBodyValues,
        CancellationToken cancellationToken
    )
    {
        var error = (ApiException)
            await ErrorResponseHandler(response, url, requestBodyValues, cancellationToken)
                .ConfigureAwait(false);
        var typed = ProviderHttp.MapStatusWithHeaders(
            (int)response.StatusCode,
            error.Message,
            error.ResponseBody,
            error.ResponseHeaders,
            url,
            requestBodyValues
        );
        typed.SetErrorData(error.ErrorData);
        return typed;
    }

    // `data.error?.message ?? data.message ?? 'Unknown error'`
    private static string ErrorToMessage(JsonElement data)
    {
        if (data.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object)
        {
            return error.GetProperty("message").GetStringValue()!;
        }

        return
            data.TryGetProperty("message", out var message)
            && message.ValueKind == JsonValueKind.String
            ? message.GetStringValue()!
            : "Unknown error";
    }
}
