// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.OpenTelemetry;

/// <summary>Maps to <c>get-base-telemetry-attributes.ts</c>. The class name has a suffix because a member cannot share the name of its type.</summary>
internal static class GetBaseTelemetryAttributesHelpers
{
    /// <summary>Maps to <c>getBaseTelemetryAttributes</c>.</summary>
    public static Dictionary<string, object?> GetBaseTelemetryAttributes(
        string provider,
        string modelId,
        IReadOnlyDictionary<string, object?> settings,
        IEnumerable<KeyValuePair<string, string?>>? headers,
        IReadOnlyDictionary<string, object?>? context
    )
    {
        var attributes = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["ai.model.provider"] = provider,
            ["ai.model.id"] = modelId,
        };

        // settings:
        foreach (var pair in settings)
        {
            attributes["ai.settings." + pair.Key] = pair.Value;
        }

        // add context as attributes:
        foreach (var pair in SupplementalAttributeHelpers.GetRuntimeContextAttributes(context))
        {
            attributes[pair.Key] = pair.Value;
        }

        // request headers
        foreach (var pair in headers ?? [])
        {
            if (pair.Value is not null)
            {
                attributes["ai.request.headers." + pair.Key] = pair.Value;
            }
        }

        return attributes;
    }
}
