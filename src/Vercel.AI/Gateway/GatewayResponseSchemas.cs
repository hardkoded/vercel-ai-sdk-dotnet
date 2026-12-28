// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway;

/// <summary>Maps to <c>gatewayEmbeddingResponseSchema</c> and <c>gatewayImageResponseSchema</c>.</summary>
internal static class GatewayResponseSchemas
{
    public static JsonElement Embedding(JsonElement response)
    {
        ZodFields.Object(response, "response");
        ZodFields.Array(response, "embeddings", static (embedding, name) =>
        {
            if (embedding.ValueKind != JsonValueKind.Array)
            {
                throw ZodFields.Expected(name, "array");
            }

            foreach (var number in embedding.EnumerateArray())
            {
                ZodFields.NumberItem(number, name);
            }
        });
        if (ZodFields.NullishObject(response, "usage") is { } usage)
        {
            ZodFields.Number(usage, "tokens");
        }

        if (response.TryGetProperty("providerMetadata", out var metadata))
        {
            Record(metadata, static _ => { });
        }

        return GatewayWarningSchema.Validate(response);
    }

    public static JsonElement Image(JsonElement response)
    {
        ZodFields.Object(response, "response");
        ZodFields.Array(response, "images", ZodFields.StringItem);
        if (response.TryGetProperty("mediaTypes", out var mediaTypes))
        {
            if (
                mediaTypes.ValueKind != JsonValueKind.Array
                || mediaTypes
                    .EnumerateArray()
                    .Any(item => item.ValueKind is not (JsonValueKind.String or JsonValueKind.Null))
            )
            {
                throw ZodFields.Expected("mediaTypes", "array");
            }
        }

        if (response.TryGetProperty("isRetryable", out _))
        {
            ZodFields.Boolean(response, "isRetryable");
        }

        if (response.TryGetProperty("providerMetadata", out var metadata))
        {
            Record(metadata, static entry =>
            {
                if (
                    entry.TryGetProperty("images", out var images)
                    && images.ValueKind != JsonValueKind.Array
                )
                {
                    throw ZodFields.Expected("images", "array");
                }
            });
        }

        if (response.TryGetProperty("usage", out _))
        {
            var usage = ZodFields.RequiredObject(response, "usage");
            ZodFields.NullishNumber(usage, "inputTokens");
            ZodFields.NullishNumber(usage, "outputTokens");
            ZodFields.NullishNumber(usage, "totalTokens");
        }

        return GatewayWarningSchema.Validate(response);
    }

    // z.record(z.string(), <object>)
    private static void Record(JsonElement record, Action<JsonElement> entry)
    {
        ZodFields.Object(record, "providerMetadata");
        foreach (var pair in record.EnumerateObject())
        {
            ZodFields.Object(pair.Value, pair.Name);
            entry(pair.Value);
        }
    }
}
