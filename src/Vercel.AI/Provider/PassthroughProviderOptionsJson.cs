// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Provider;

/// <summary>Serialization of the passthrough keys of a typed options class whose upstream schema is loose.</summary>
internal static class PassthroughProviderOptionsJson
{
    /// <summary>A JSON object holding <paramref name="additionalProperties"/>.</summary>
    internal static JsonObject Start(IReadOnlyDictionary<string, JsonElement>? additionalProperties)
    {
        var json = new JsonObject();
        if (additionalProperties is not null)
        {
            foreach (var property in additionalProperties)
            {
                json[property.Key] = property.Value.ToNode();
            }
        }

        return json;
    }

    /// <summary>A JSON object of the values.</summary>
    internal static JsonObject Object(IReadOnlyDictionary<string, JsonElement> values) =>
        Start(values);
}
