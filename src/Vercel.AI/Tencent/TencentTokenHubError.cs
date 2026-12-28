// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tencent;

/// <summary>TokenHub error handling. Upstream <c>tencent-tokenhub-error.ts</c>.</summary>
internal static class TencentTokenHubError
{
    /// <summary>
    /// Message of a failed TokenHub response: <c>{ code, message }</c> or <c>{ error: { message } }</c>. Null when the body is neither.
    /// Upstream <c>tencentTokenHubErrorDataSchema</c> with <c>errorToMessage</c>.
    /// </summary>
    internal static string? ReadErrorMessage(string? body)
    {
        try
        {
            using var document = SecureJson.ParseDocument(body ?? string.Empty);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            if (
                root.TryGetProperty("error", out var error)
                && error.ValueKind == JsonValueKind.Object
            )
            {
                return
                    error.TryGetProperty("message", out var nested)
                    && nested.ValueKind == JsonValueKind.String
                    ? nested.GetStringValue()
                    : null;
            }

            return
                root.TryGetProperty("code", out var code)
                && code.ValueKind is JsonValueKind.Number or JsonValueKind.String
                && root.TryGetProperty("message", out var message)
                && message.ValueKind == JsonValueKind.String
                ? message.GetStringValue()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// TokenHub's Kling endpoints follow the Kling envelope, where a non-zero <c>code</c> marks a failed request even when the HTTP status is 2xx.
    /// Throws when it does. Upstream <c>createTencentTokenHubResponseHandler</c>.
    /// </summary>
    internal static JsonElement ReadResponse(
        ProviderExchangeResult response,
        string url,
        Action<JsonElement> schema
    )
    {
        var root = ResponseHandlers.ParseJsonResponse(
            response.Body,
            response.StatusCode,
            url,
            response.Headers,
            value =>
            {
                schema(value);
                return value.Clone();
            }
        );

        if (root.TryGetProperty("code", out var code) && code.ValueKind != JsonValueKind.Null)
        {
            var failed =
                code.ValueKind == JsonValueKind.Number
                    ? code.GetDouble() != 0
                    : code.GetStringValue() != "0";
            if (failed)
            {
                var message = ZodFields.NullishString(root, "message");
                throw new ApiException(
                    message ?? "TokenHub request failed with code " + code.ToString(),
                    response.StatusCode,
                    response.Body
                )
                {
                    Url = url,
                    ResponseHeaders = response.Headers,
                    IsRetryable = false,
                    ErrorData = root,
                };
            }
        }

        return root;
    }
}
