// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vercel.AI.ProviderUtils;

/// <summary>
/// One provider option validator. <see cref="Validate"/> returns an error message, or null when the value is valid.
/// <see cref="Normalize"/> returns the parsed value with unknown object keys stripped, like Zod's parsed result.
/// </summary>
internal sealed class OptionValidator(
    Func<JsonElement, string?> validate,
    Func<JsonElement, JsonNode?>? normalize = null
)
{
    /// <summary>Checks <paramref name="value"/>. Returns an error message, or null when the value is valid.</summary>
    public string? Validate(JsonElement value) => validate(value);

    /// <summary>Returns <paramref name="value"/> as parsed by the shape. Call it only for a valid value.</summary>
    public JsonNode? Normalize(JsonElement value) =>
        normalize != null ? normalize(value) : value.ToNode();
}

/// <summary>
/// Validators for the option shapes that upstream describes with zod. A shape is a map from option name to
/// <see cref="OptionValidator"/>. Every key is optional and a null value is rejected, like <c>.optional()</c>.
/// </summary>
internal static class ProviderOptionShape
{
    /// <summary>Maps to <c>z.string()</c> with an optional <c>.min(length)</c>.</summary>
    public static OptionValidator String(int minLength = 0)
    {
        return new OptionValidator(value =>
            value.ValueKind != JsonValueKind.String ? "expected string, received " + Describe(value)
            : minLength > 0 && value.GetStringValue()!.Length < minLength
                ? "expected at least "
                    + minLength.ToString(CultureInfo.InvariantCulture)
                    + " character(s)"
            : null
        );
    }

    /// <summary>Maps to <c>z.boolean()</c>.</summary>
    public static OptionValidator Boolean()
    {
        return new OptionValidator(value =>
            value.ValueKind is JsonValueKind.True or JsonValueKind.False
                ? null
                : "expected boolean, received " + Describe(value)
        );
    }

    /// <summary>Maps to <c>z.number()</c> with optional <c>.int()</c>, <c>.positive()</c>, <c>.min()</c> and <c>.max()</c>.</summary>
    public static OptionValidator Number(
        double? min = null,
        double? max = null,
        bool integer = false,
        bool positive = false
    )
    {
        return new OptionValidator(value =>
        {
            if (value.ValueKind != JsonValueKind.Number || !value.TryGetDouble(out var number))
            {
                return "expected number, received " + Describe(value);
            }

            // Zod v4 `.int()` accepts only safe integers.
            if (integer && (number != Math.Floor(number) || Math.Abs(number) > 9007199254740991d))
            {
                return "expected integer";
            }

            if (positive && number <= 0)
            {
                return "expected a positive number";
            }

            if (min is { } lower && number < lower)
            {
                return "expected a number of at least "
                    + lower.ToString(CultureInfo.InvariantCulture);
            }

            return max is { } upper && number > upper
                ? "expected a number of at most " + upper.ToString(CultureInfo.InvariantCulture)
                : null;
        });
    }

    /// <summary>Maps to <c>z.enum([...])</c>.</summary>
    public static OptionValidator Enum(params string[] values)
    {
        return new OptionValidator(value =>
            value.ValueKind == JsonValueKind.String
            && Array.IndexOf(values, value.GetStringValue()) >= 0
                ? null
                : "expected one of " + string.Join(" | ", values)
        );
    }

    /// <summary>Maps to <c>z.literal(...)</c> for a string.</summary>
    public static OptionValidator Literal(string expected)
    {
        return new OptionValidator(value =>
            value.ValueKind == JsonValueKind.String && value.GetStringValue() == expected
                ? null
                : "expected " + expected
        );
    }

    /// <summary>Maps to <c>z.array(item)</c> with an optional <c>.length(n)</c>.</summary>
    public static OptionValidator ArrayOf(OptionValidator item, int? length = null)
    {
        return new OptionValidator(
            value =>
            {
                if (value.ValueKind != JsonValueKind.Array)
                {
                    return "expected array, received " + Describe(value);
                }

                if (length is { } expected && value.GetArrayLength() != expected)
                {
                    return "expected an array of exactly "
                        + expected.ToString(CultureInfo.InvariantCulture)
                        + " item(s)";
                }

                var index = 0;
                foreach (var element in value.EnumerateArray())
                {
                    var error = item.Validate(element);
                    if (error != null)
                    {
                        return "[" + index.ToString(CultureInfo.InvariantCulture) + "]: " + error;
                    }

                    index++;
                }

                return null;
            },
            value =>
            {
                var result = new JsonArray();
                foreach (var element in value.EnumerateArray())
                {
                    result.Add(item.Normalize(element));
                }

                return result;
            }
        );
    }

    /// <summary>Maps to <c>.nullish()</c>: the value may also be null.</summary>
    public static OptionValidator Nullish(OptionValidator inner)
    {
        return new OptionValidator(
            value => value.ValueKind == JsonValueKind.Null ? null : inner.Validate(value),
            value => value.ValueKind == JsonValueKind.Null ? null : inner.Normalize(value)
        );
    }

    /// <summary>Maps to <c>z.union([...])</c>: the value is valid when one validator accepts it.</summary>
    public static OptionValidator Union(params OptionValidator[] options)
    {
        return new OptionValidator(
            value =>
            {
                foreach (var option in options)
                {
                    if (option.Validate(value) == null)
                    {
                        return null;
                    }
                }

                return "invalid value";
            },
            value =>
            {
                // Zod returns the result of the first option that accepts the value.
                foreach (var option in options)
                {
                    if (option.Validate(value) == null)
                    {
                        return option.Normalize(value);
                    }
                }

                return value.ToNode();
            }
        );
    }

    /// <summary>
    /// Maps to <c>z.object(shape)</c>, or <c>z.strictObject(shape)</c> when <paramref name="strict"/> is true. Names in
    /// <paramref name="required"/> must be present.
    /// </summary>
    public static OptionValidator ObjectOf(
        IReadOnlyDictionary<string, OptionValidator> shape,
        bool strict = false,
        params string[] required
    )
    {
        return new OptionValidator(
            value => Validate(value, shape, strict, required),
            value => NormalizeObject(value, shape)
        );
    }

    /// <summary>Validates <paramref name="value"/> against <paramref name="shape"/>. Returns the first error, or null.</summary>
    public static string? Validate(
        JsonElement value,
        IReadOnlyDictionary<string, OptionValidator> shape,
        bool strict,
        params string[] required
    )
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            return "expected object, received " + Describe(value);
        }

        foreach (var name in required)
        {
            if (!value.TryGetProperty(name, out _))
            {
                return name + ": required";
            }
        }

        foreach (var property in value.EnumerateObject())
        {
            if (!shape.TryGetValue(property.Name, out var validator))
            {
                if (strict)
                {
                    return "unrecognized key \"" + property.Name + "\"";
                }

                continue;
            }

            var error = validator.Validate(property.Value);
            if (error != null)
            {
                return property.Name + ": " + error;
            }
        }

        return null;
    }

    /// <summary>
    /// Validates <paramref name="value"/> against <paramref name="shape"/> and returns the parsed value with unknown
    /// object keys stripped, like Zod's parsed result. Maps to the value that <c>parseProviderOptions</c> returns.
    /// </summary>
    public static JsonElement? Parse(
        JsonElement value,
        IReadOnlyDictionary<string, OptionValidator> shape,
        bool strict,
        out string? error,
        params string[] required
    )
    {
        error = Validate(value, shape, strict, required);
        if (error != null)
        {
            return null;
        }

        var document = NormalizeObject(value, shape).ToElement();
        return document;
    }

    private static JsonObject NormalizeObject(
        JsonElement value,
        IReadOnlyDictionary<string, OptionValidator> shape
    )
    {
        var result = new JsonObject();
        foreach (var property in value.EnumerateObject())
        {
            if (shape.TryGetValue(property.Name, out var validator))
            {
                result[property.Name] = validator.Normalize(property.Value);
            }
        }

        return result;
    }

    /// <summary>Copies the entries of <paramref name="overrides"/> over <paramref name="target"/>, like an object spread.</summary>
    public static Dictionary<string, OptionValidator> Spread(
        Dictionary<string, OptionValidator> target,
        IReadOnlyDictionary<string, OptionValidator> overrides
    )
    {
        foreach (var pair in overrides)
        {
            target[pair.Key] = pair.Value;
        }

        return target;
    }

    private static string Describe(JsonElement value)
    {
        return value.ValueKind switch
        {
            JsonValueKind.Null => "null",
            JsonValueKind.Undefined => "undefined",
            JsonValueKind.True or JsonValueKind.False => "boolean",
            JsonValueKind.Number => "number",
            JsonValueKind.String => "string",
            JsonValueKind.Array => "array",
            _ => "object",
        };
    }
}
