// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Anthropic;

/// <summary>Response schemas of the Files API. Maps to <c>anthropic-files-api.ts</c>.</summary>
internal static class AnthropicFilesApi
{
    /// <summary>Maps to <c>anthropicUploadFileResponseSchema</c>, which upload and metadata responses use.</summary>
    public static JsonElement UploadFileResponseSchema(JsonElement response)
    {
        ZodFields.Object(response, "response");
        ZodFields.String(response, "id");
        NullishLiteral(response, "type", "file");
        ZodFields.NullishString(response, "filename");
        ZodFields.NullishString(response, "mime_type");
        ZodFields.NullishNumber(response, "size_bytes");
        ZodFields.NullishString(response, "created_at");
        NullishBoolean(response, "downloadable");
        ZodFields.NullishString(response, "expires_at");
        return response;
    }

    /// <summary>Maps to <c>anthropicDeleteFileResponseSchema</c>.</summary>
    public static JsonElement DeleteFileResponseSchema(JsonElement response)
    {
        ZodFields.Object(response, "response");
        NullishLiteral(response, "type", "file_deleted");
        ZodFields.String(response, "id");
        return response;
    }

    private static void NullishLiteral(JsonElement response, string name, string literal)
    {
        if (ZodFields.NullishString(response, name) is { } value && value != literal)
        {
            throw ZodFields.Expected(name, "\"" + literal + "\"");
        }
    }

    private static void NullishBoolean(JsonElement response, string name)
    {
        if (
            response.TryGetProperty(name, out var property)
            && property.ValueKind
                is not (JsonValueKind.Null or JsonValueKind.True or JsonValueKind.False)
        )
        {
            throw ZodFields.Expected(name, "boolean");
        }
    }
}
