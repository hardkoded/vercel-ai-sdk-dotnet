// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Anthropic;

/// <summary>A validated skill response. Optional fields are null when the response did not return them.</summary>
internal sealed record AnthropicSkillResponse(
    string Id,
    string? DisplayTitle,
    string? Name,
    string? Description,
    string? LatestVersion,
    string Source,
    string CreatedAt,
    string UpdatedAt
);

/// <summary>A validated skill version response.</summary>
internal sealed record AnthropicSkillVersionResponse(string? Name, string? Description);

/// <summary>Response schemas of the Anthropic Skills API.</summary>
internal static class AnthropicSkillsApi
{
    /// <summary>Maps to <c>anthropicSkillResponseSchema</c>.</summary>
    public static AnthropicSkillResponse AnthropicSkillResponseSchema(JsonElement value)
    {
        ZodFields.Object(value, "response");
        return new AnthropicSkillResponse(
            ZodFields.String(value, "id"),
            ZodFields.NullishString(value, "display_title"),
            ZodFields.NullishString(value, "name"),
            ZodFields.NullishString(value, "description"),
            ZodFields.NullishString(value, "latest_version"),
            ZodFields.String(value, "source"),
            ZodFields.String(value, "created_at"),
            ZodFields.String(value, "updated_at")
        );
    }

    /// <summary>Maps to <c>anthropicSkillVersionResponseSchema</c>.</summary>
    public static AnthropicSkillVersionResponse AnthropicSkillVersionResponseSchema(
        JsonElement value
    )
    {
        ZodFields.Object(value, "response");
        ZodFields.String(value, "type");
        ZodFields.String(value, "skill_id");
        return new AnthropicSkillVersionResponse(
            ZodFields.NullishString(value, "name"),
            ZodFields.NullishString(value, "description")
        );
    }
}
