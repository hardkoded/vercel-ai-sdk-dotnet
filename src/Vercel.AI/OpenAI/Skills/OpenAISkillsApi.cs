// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>A validated skill response. Optional fields are null when the response did not return them.</summary>
internal sealed record OpenAISkillResponse(
    string Id,
    string? Name,
    string? Description,
    string? DefaultVersion,
    string? LatestVersion,
    double CreatedAt,
    double? UpdatedAt
);

/// <summary>Response schemas of the OpenAI Skills API.</summary>
internal static class OpenAISkillsApi
{
    /// <summary>Maps to <c>openaiSkillResponseSchema</c>.</summary>
    public static OpenAISkillResponse OpenAISkillResponseSchema(JsonElement value)
    {
        ZodFields.Object(value, "response");
        return new OpenAISkillResponse(
            ZodFields.String(value, "id"),
            ZodFields.NullishString(value, "name"),
            ZodFields.NullishString(value, "description"),
            ZodFields.NullishString(value, "default_version"),
            ZodFields.NullishString(value, "latest_version"),
            ZodFields.Number(value, "created_at"),
            ZodFields.NullishNumber(value, "updated_at")
        );
    }
}
