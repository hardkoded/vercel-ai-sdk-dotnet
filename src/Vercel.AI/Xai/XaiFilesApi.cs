// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Xai;

/// <summary>A validated file response. Optional fields are null when the response did not return them.</summary>
internal sealed record XaiFilesResponse(
    string Id,
    long? Bytes,
    long? CreatedAt,
    long? ExpiresAt,
    string? FileName,
    string? Purpose,
    string? Status
);

/// <summary>A validated file delete response.</summary>
internal sealed record XaiFileDeleteResponse(string Id, bool Deleted);

/// <summary>Response schemas of the xAI Files API.</summary>
internal static class XaiFilesApi
{
    /// <summary>Maps to <c>xaiFilesResponseSchema</c>.</summary>
    public static XaiFilesResponse XaiFilesResponseSchema(JsonElement value)
    {
        var id = RequiredString(value, "id");
        _ = OptionalString(value, "object");
        return new XaiFilesResponse(
            id,
            OptionalNumber(value, "bytes"),
            OptionalNumber(value, "created_at"),
            OptionalNumber(value, "expires_at"),
            OptionalString(value, "filename"),
            OptionalString(value, "purpose"),
            OptionalString(value, "status")
        );
    }

    /// <summary>Maps to <c>xaiFileDeleteResponseSchema</c>.</summary>
    public static XaiFileDeleteResponse XaiFileDeleteResponseSchema(JsonElement value)
    {
        var id = RequiredString(value, "id");
        _ = OptionalString(value, "object");
        return
            value.TryGetProperty("deleted", out var deleted)
            && deleted.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? new XaiFileDeleteResponse(id, deleted.GetBoolean())
            : throw Expected("deleted", "boolean");
    }

    /// <summary>
    /// Parses and validates a response body. A body that fails throws the <c>Invalid JSON response</c> error of
    /// <c>createJsonResponseHandler</c>.
    /// </summary>
    public static T Parse<T>(
        string body,
        int statusCode,
        string url,
        IReadOnlyDictionary<string, string> responseHeaders,
        Func<JsonElement, T> schema,
        object? requestBodyValues = null
    )
    {
        var parsed = JsonParsing.SafeParse(body);
        Exception cause;
        if (parsed.Success && parsed.RawValue is { } value)
        {
            try
            {
                return schema(value);
            }
            catch (InvalidDataException error)
            {
                cause = new TypeValidationException(value, error, null);
            }
        }
        else
        {
            cause = parsed.Error
                ?? new JsonParseException(body, new JsonException("Invalid JSON response"));
        }

        throw new ApiException("Invalid JSON response", statusCode, body, cause)
        {
            Url = url,
            RequestBodyValues = requestBodyValues,
            ResponseHeaders = responseHeaders,
        };
    }

    private static string RequiredString(JsonElement value, string name) =>
        value.ValueKind == JsonValueKind.Object
        && value.TryGetProperty(name, out var property)
        && property.ValueKind == JsonValueKind.String
            ? property.GetStringValue()!
            : throw Expected(name, "string");

    // nullish: the field may be missing or null
    private static string? OptionalString(JsonElement value, string name)
    {
        if (!value.TryGetProperty(name, out var property))
        {
            return null;
        }

        return property.ValueKind switch
        {
            JsonValueKind.Null => null,
            JsonValueKind.String => property.GetStringValue(),
            _ => throw Expected(name, "string"),
        };
    }

    private static long? OptionalNumber(JsonElement value, string name)
    {
        if (!value.TryGetProperty(name, out var property))
        {
            return null;
        }

        if (property.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (property.ValueKind == JsonValueKind.Number)
        {
            if (property.TryGetInt64(out var number))
            {
                return number;
            }

            // a fraction is truncated; (double)long.MaxValue is 2^63, which a long cannot hold
            if (
                property.TryGetDouble(out var real)
                && real >= long.MinValue
                && real < long.MaxValue
            )
            {
                return (long)real;
            }
        }

        throw Expected(name, "number");
    }

    private static InvalidDataException Expected(string name, string type) =>
        new("Expected " + type + " at \"" + name + "\".");
}
