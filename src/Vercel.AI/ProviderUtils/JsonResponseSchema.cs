// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vercel.AI.ProviderUtils;

/// <summary>A response schema written as JSON Schema, for <see cref="ResponseHandlers"/>. .NET-only: upstream passes a zod schema.</summary>
internal static class JsonResponseSchema
{
    /// <summary>Returns <paramref name="value"/> when it matches <paramref name="schema"/>.</summary>
    /// <exception cref="InvalidDataException">The value does not match the schema.</exception>
    internal static JsonElement Validate(JsonElement value, JsonNode schema) =>
        JsonSchemaValidator.TryApply(value, schema, out _, out var error)
            ? value.Clone()
            : throw new InvalidDataException(error);
}
