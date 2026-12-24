// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vercel.AI.GenerateText;

/// <summary>Array output schema wrapping. Maps to the array branch of <c>getOutputStrategy</c>.</summary>
public static class OutputStrategies
{
    /// <summary>
    /// Wraps an element schema in <c>{ elements: array }</c> and lifts root <c>definitions</c> or <c>$defs</c>
    /// so root-relative references stay valid. A reference to another part of the element schema, such as
    /// <c>#/properties/first</c>, is rewritten to the place the element schema moves to.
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

        // JsonSchemaExporter refers to a repeated or recursive type by its path, unlike zod, which uses definitions.
        RebaseReferences(items);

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

    private static void RebaseReferences(JsonNode? node)
    {
        if (node is JsonArray array)
        {
            foreach (var item in array)
            {
                RebaseReferences(item);
            }

            return;
        }

        if (node is not JsonObject schema)
        {
            return;
        }

        if (
            schema["$ref"] is JsonValue value
            && value.TryGetValue<string>(out var reference)
            && (reference == "#" || reference.StartsWith("#/", StringComparison.Ordinal))
            && !reference.StartsWith("#/definitions/", StringComparison.Ordinal)
            && !reference.StartsWith("#/$defs/", StringComparison.Ordinal)
        )
        {
            schema["$ref"] = "#/properties/elements/items" + reference.Substring(1);
        }

        foreach (var property in schema)
        {
            // Literal values are data, not schemas.
            if (property.Key is "const" or "enum" or "default" or "examples")
            {
                continue;
            }

            // The keys of these are names, which may be any of the keywords above.
            if (
                property.Key is "properties" or "patternProperties"
                && property.Value is JsonObject named
            )
            {
                foreach (var child in named)
                {
                    RebaseReferences(child.Value);
                }

                continue;
            }

            RebaseReferences(property.Value);
        }
    }
}
