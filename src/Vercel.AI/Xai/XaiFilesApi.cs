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
    double? Bytes,
    double? CreatedAt,
    double? ExpiresAt,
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
        ZodFields.Object(value, "response");
        var id = ZodFields.String(value, "id");
        _ = ZodFields.NullishString(value, "object");
        return new XaiFilesResponse(
            id,
            ZodFields.NullishNumber(value, "bytes"),
            ZodFields.NullishNumber(value, "created_at"),
            ZodFields.NullishNumber(value, "expires_at"),
            ZodFields.NullishString(value, "filename"),
            ZodFields.NullishString(value, "purpose"),
            ZodFields.NullishString(value, "status")
        );
    }

    /// <summary>Maps to <c>xaiFileDeleteResponseSchema</c>.</summary>
    public static XaiFileDeleteResponse XaiFileDeleteResponseSchema(JsonElement value)
    {
        ZodFields.Object(value, "response");
        var id = ZodFields.String(value, "id");
        _ = ZodFields.NullishString(value, "object");
        return new XaiFileDeleteResponse(id, ZodFields.Boolean(value, "deleted"));
    }
}
