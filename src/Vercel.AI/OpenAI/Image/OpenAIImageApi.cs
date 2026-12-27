// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>Response schema of the OpenAI Images API.</summary>
internal static class OpenAIImageApi
{
    /// <summary>
    /// Maps to <c>openaiImageResponseSchema</c>. It returns the value as it is, so a reader takes only these fields.
    /// </summary>
    public static JsonElement OpenAIImageResponseSchema(JsonElement value)
    {
        ZodFields.Object(value, "response");
        _ = ZodFields.NullishNumber(value, "created");
        if (!value.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
        {
            throw ZodFields.Expected("data", "array");
        }

        foreach (var item in data.EnumerateArray())
        {
            ZodFields.Object(item, "data");
            _ = ZodFields.String(item, "b64_json");
            _ = ZodFields.NullishString(item, "revised_prompt");
        }

        _ = ZodFields.NullishString(value, "background");
        _ = ZodFields.NullishString(value, "output_format");
        _ = ZodFields.NullishString(value, "size");
        _ = ZodFields.NullishString(value, "quality");
        if (ZodFields.NullishObject(value, "svg_usage") is { } svgUsage)
        {
            _ = ZodFields.NullishString(svgUsage, "model");
            _ = ZodFields.NullishNumber(svgUsage, "input_tokens");
            _ = ZodFields.NullishNumber(svgUsage, "output_tokens");
            _ = ZodFields.NullishNumber(svgUsage, "reasoning_tokens");
            _ = ZodFields.NullishNumber(svgUsage, "total_tokens");
        }

        if (ZodFields.NullishObject(value, "usage") is { } usage)
        {
            _ = ZodFields.NullishNumber(usage, "input_tokens");
            _ = ZodFields.NullishNumber(usage, "output_tokens");
            _ = ZodFields.NullishNumber(usage, "total_tokens");
            if (ZodFields.NullishObject(usage, "input_tokens_details") is { } details)
            {
                _ = ZodFields.NullishNumber(details, "image_tokens");
                _ = ZodFields.NullishNumber(details, "text_tokens");
            }
        }

        return value;
    }
}
