// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vercel.AI.Google;

/// <summary>
/// The outcome of <see cref="GoogleSchema.SafeParse"/>. Mirrors zod's <c>safeParse</c> result.
/// </summary>
internal readonly record struct GoogleSchemaResult(bool Success, JsonNode? Data);

/// <summary>
/// A small structural validator for Google response metadata and language model options. Mirrors the zod schemas of
/// <c>google-language-model.ts</c> and <c>google-language-model-options.ts</c>:
/// objects drop keys they do not know, <c>nullish</c> accepts a missing key or <c>null</c>, and unions try each member in order.
/// </summary>
internal sealed class GoogleSchema
{
    private readonly Func<JsonElement, (bool Ok, JsonNode? Value)> _parse;

    private GoogleSchema(Func<JsonElement, (bool Ok, JsonNode? Value)> parse) => _parse = parse;

    internal static GoogleSchema String { get; } =
        new(value =>
            value.ValueKind == JsonValueKind.String
                ? (true, JsonValue.Create(value.GetString()))
                : (false, null)
        );

    internal static GoogleSchema Number { get; } =
        new(value =>
            value.ValueKind == JsonValueKind.Number
                ? (true, JsonNode.Parse(value.GetRawText()))
                : (false, null)
        );

    internal static GoogleSchema Boolean { get; } =
        new(value =>
            value.ValueKind is JsonValueKind.True or JsonValueKind.False
                ? (true, JsonValue.Create(value.GetBoolean()))
                : (false, null)
        );

    // z.number() rejects infinity. 1e999 reads as infinity, or does not read at all on .NET Framework.
    internal static GoogleSchema FiniteNumber { get; } =
        new(value =>
            value.ValueKind == JsonValueKind.Number
            && value.TryGetDouble(out var number)
            && !double.IsInfinity(number)
                ? (true, JsonNode.Parse(value.GetRawText()))
                : (false, null)
        );

    /// <summary>Mirrors <c>z.enum(values)</c>.</summary>
    internal static GoogleSchema Enum(params string[] values) =>
        new(value =>
            value.ValueKind == JsonValueKind.String && values.Contains(value.GetString())
                ? (true, JsonValue.Create(value.GetString()))
                : (false, null)
        );

    /// <summary>Mirrors <c>z.record(z.string(), item)</c>.</summary>
    internal static GoogleSchema Record(GoogleSchema item) =>
        new(value =>
        {
            if (value.ValueKind != JsonValueKind.Object)
            {
                return (false, null);
            }

            var result = new JsonObject();
            foreach (var property in value.EnumerateObject())
            {
                var (ok, parsed) = item._parse(property.Value);
                if (!ok)
                {
                    return (false, null);
                }

                result[property.Name] = parsed;
            }

            return (true, result);
        });

    /// <summary>Mirrors <c>z.array(item)</c>.</summary>
    internal static GoogleSchema Array(GoogleSchema item) =>
        new(value =>
        {
            if (value.ValueKind != JsonValueKind.Array)
            {
                return (false, null);
            }

            var result = new JsonArray();
            foreach (var element in value.EnumerateArray())
            {
                var (ok, parsed) = item._parse(element);
                if (!ok)
                {
                    return (false, null);
                }

                result.Add(parsed);
            }

            return (true, result);
        });

    /// <summary>
    /// Mirrors <c>z.object(shape)</c>. A property marked nullish may be missing or <c>null</c>.
    /// </summary>
    internal static GoogleSchema Object(
        params (string Key, GoogleSchema Schema, bool Nullish)[] shape
    ) =>
        new(value =>
        {
            if (value.ValueKind != JsonValueKind.Object)
            {
                return (false, null);
            }

            var result = new JsonObject();
            foreach (var (key, schema, nullish) in shape)
            {
                if (!value.TryGetProperty(key, out var property))
                {
                    if (nullish)
                    {
                        continue;
                    }

                    return (false, null);
                }

                if (property.ValueKind == JsonValueKind.Null && nullish)
                {
                    result[key] = null;
                    continue;
                }

                var (ok, parsed) = schema._parse(property);
                if (!ok)
                {
                    return (false, null);
                }

                result[key] = parsed;
            }

            return (true, result);
        });

    /// <summary>Mirrors <c>z.union(members)</c>.</summary>
    internal static GoogleSchema Union(params GoogleSchema[] members) =>
        new(value =>
        {
            foreach (var member in members)
            {
                var (ok, parsed) = member._parse(value);
                if (ok)
                {
                    return (true, parsed);
                }
            }

            return (false, null);
        });

    /// <summary>Mirrors <c>schema.safeParse(value)</c>.</summary>
    internal GoogleSchemaResult SafeParse(JsonElement value)
    {
        var (ok, parsed) = _parse(value);
        return new GoogleSchemaResult(ok, ok ? parsed : null);
    }

    /// <summary>Mirrors <c>schema.parse(value)</c>.</summary>
    /// <exception cref="JsonException">The value does not match the schema.</exception>
    internal JsonNode? Parse(JsonElement value)
    {
        var result = SafeParse(value);
        return result.Success
            ? result.Data
            : throw new JsonException("The value does not match the schema.");
    }
}
