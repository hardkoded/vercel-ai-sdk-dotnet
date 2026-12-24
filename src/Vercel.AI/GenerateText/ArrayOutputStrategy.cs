// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Anthropic;

namespace Vercel.AI.GenerateText;

/// <summary>Array output schema wrapping. Maps to the array branch of <c>getOutputStrategy</c>.</summary>
public static class OutputStrategies
{
    /// <summary>
    /// Wraps an element schema in <c>{ elements: array }</c> and lifts root <c>definitions</c> or <c>$defs</c>
    /// so root-relative references stay valid. Any other local reference, such as <c>#</c> for a recursive type, is
    /// relative to the element schema, so its target is copied into <c>definitions</c>.
    /// </summary>
    public static JsonElement WrapArrayOutputSchema(
        JsonElement elementSchema,
        int? minItems = null,
        int? maxItems = null
    )
    {
        JsonNode? definitions = null;
        JsonNode? defs = null;
        var items = new JsonObject();
        foreach (var property in elementSchema.EnumerateObject())
        {
            if (property.NameEquals("$schema"))
            {
                continue;
            }

            var clone = JsonNode.Parse(property.Value.GetRawText());
            if (property.NameEquals("definitions"))
            {
                definitions = clone;
                continue;
            }

            if (property.NameEquals("$defs"))
            {
                defs = clone;
                continue;
            }

            items[property.Name] = clone;
        }

        definitions = LiftElementReferences(elementSchema, items, definitions, defs);

        var root = new JsonObject { ["$schema"] = "http://json-schema.org/draft-07/schema#" };
        if (definitions != null)
        {
            root["definitions"] = definitions;
        }

        if (defs != null)
        {
            root["$defs"] = defs;
        }

        root["type"] = "object";
        var elements = new JsonObject { ["type"] = "array", ["items"] = items };
        if (minItems != null)
        {
            elements["minItems"] = minItems;
        }

        if (maxItems != null)
        {
            elements["maxItems"] = maxItems;
        }

        root["properties"] = new JsonObject { ["elements"] = elements };
        root["required"] = new JsonArray(JsonValue.Create("elements"));
        root["additionalProperties"] = false;
        return JsonSerializer.SerializeToElement(root);
    }

    // The element schema moves to `properties.elements.items`, so a pointer such as `#` or `#/properties/node`
    // would read the wrapper. System.Text.Json writes these for recursive types, where Zod uses `definitions`.
    private static JsonNode? LiftElementReferences(
        JsonElement elementSchema,
        JsonObject items,
        JsonNode? definitions,
        JsonNode? defs
    )
    {
        var names = new Dictionary<string, string>(StringComparer.Ordinal);
        var lifted = definitions as JsonObject;
        var existing = lifted?.Select(entry => entry.Value).ToList() ?? [];

        Visit(items);
        foreach (var definition in existing)
        {
            Visit(definition);
        }

        if (defs is JsonObject defsMap)
        {
            VisitMap(defsMap);
        }

        return lifted ?? definitions;

        void Visit(JsonNode? node)
        {
            if (node is JsonArray array)
            {
                foreach (var item in array)
                {
                    Visit(item);
                }

                return;
            }

            if (node is not JsonObject schema)
            {
                return;
            }

            foreach (var property in schema.ToList())
            {
                if (property.Key == "$ref")
                {
                    if (
                        property.Value is JsonValue value
                        && value.TryGetValue<string>(out var pointer)
                        && Lift(pointer) is { } reference
                    )
                    {
                        schema["$ref"] = reference;
                    }
                }
                else if (
                    property.Value is JsonObject map
                    && (
                        HasCircularSchemaReferenceChecker.SchemaMapKeywords.Contains(property.Key)
                        || property.Key is "definitions" or "$defs"
                    )
                )
                {
                    VisitMap(map);
                }
                else if (!HasCircularSchemaReferenceChecker.DataKeywords.Contains(property.Key))
                {
                    Visit(property.Value);
                }
            }
        }

        void VisitMap(JsonObject map)
        {
            foreach (var entry in map.ToList())
            {
                Visit(entry.Value);
            }
        }

        // Returns the new reference, or null to keep the pointer as it is.
        string? Lift(string pointer)
        {
            if (
                pointer.StartsWith("#/definitions/", StringComparison.Ordinal)
                || pointer.StartsWith("#/$defs/", StringComparison.Ordinal)
            )
            {
                return null;
            }

            if (!names.TryGetValue(pointer, out var name))
            {
                if (
                    HasCircularSchemaReferenceChecker.ResolveSchemaPointer(elementSchema, pointer)
                    is not { } target
                )
                {
                    return null;
                }

                lifted ??= [];
                var index = 0;
                do
                {
                    name = $"__schema{index++}";
                } while (lifted.ContainsKey(name));

                var copy = JsonNode.Parse(target.GetRawText());
                if (copy is JsonObject copied)
                {
                    // The root's definitions are already at the root of the wrapper.
                    copied.Remove("$schema");
                    copied.Remove("definitions");
                    copied.Remove("$defs");
                }

                // Recorded before the visit, so a copy that references itself ends the recursion.
                names[pointer] = name;
                lifted[name] = copy;
                Visit(copy);
            }

            return "#/definitions/" + name;
        }
    }
}
