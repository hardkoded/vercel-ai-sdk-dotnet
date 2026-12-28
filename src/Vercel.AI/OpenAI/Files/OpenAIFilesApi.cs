// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>A validated file response. Optional fields are null when the response did not return them.</summary>
internal sealed record OpenAIFilesResponse(
    string Id,
    double? Bytes,
    double? CreatedAt,
    string? Filename,
    string? Purpose,
    string? Status,
    double? ExpiresAt
);

/// <summary>A validated file delete response.</summary>
internal sealed record OpenAIFileDeleteResponse(string Id, bool Deleted);

/// <summary>Response schemas of the OpenAI Files API.</summary>
internal static class OpenAIFilesApi
{
    /// <summary>Maps to <c>openaiFilesResponseSchema</c>.</summary>
    public static OpenAIFilesResponse OpenAIFilesResponseSchema(JsonElement value)
    {
        ZodFields.Object(value, "response");
        var id = ZodFields.String(value, "id");
        _ = ZodFields.NullishString(value, "object");
        return new OpenAIFilesResponse(
            id,
            ZodFields.NullishNumber(value, "bytes"),
            ZodFields.NullishNumber(value, "created_at"),
            ZodFields.NullishString(value, "filename"),
            ZodFields.NullishString(value, "purpose"),
            ZodFields.NullishString(value, "status"),
            ZodFields.NullishNumber(value, "expires_at")
        );
    }

    /// <summary>Maps to <c>openaiFileDeleteResponseSchema</c>.</summary>
    public static OpenAIFileDeleteResponse OpenAIFileDeleteResponseSchema(JsonElement value)
    {
        ZodFields.Object(value, "response");
        var id = ZodFields.String(value, "id");
        _ = ZodFields.NullishString(value, "object");
        return new OpenAIFileDeleteResponse(id, ZodFields.Boolean(value, "deleted"));
    }
}
