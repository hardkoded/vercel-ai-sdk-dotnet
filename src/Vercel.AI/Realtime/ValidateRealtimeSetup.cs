// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI;

/// <summary>Validates the realtime setup response. Maps to <c>validate-realtime-setup.ts</c>.</summary>
public static class RealtimeSetupValidator
{
    private const string Invalid =
        "Invalid realtime setup: expected a nonempty token, a ws(s) URL, and valid optional expiresAt/tools";

    /// <summary>Validates and converts a setup payload. Maps to <c>validateRealtimeSetup</c>.</summary>
    public static RealtimeSetupResponse ValidateRealtimeSetup(JsonElement payload)
    {
        if (payload.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidOperationException(Invalid);
        }

        var token = String(payload, "token");
        var url = String(payload, "url");
        if (
            token == null
            || token.Trim().Length == 0
            || url == null
            || !Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || (uri.Scheme != "ws" && uri.Scheme != "wss")
            || uri.Host.Length == 0
        )
        {
            throw new InvalidOperationException(Invalid);
        }

        double? expiresAt = null;
        if (
            payload.TryGetProperty("expiresAt", out var expires)
            && expires.ValueKind != JsonValueKind.Undefined
        )
        {
            if (
                expires.ValueKind != JsonValueKind.Number
                || !expires.TryGetDouble(out var value)
                || value <= 0
                || value > 9007199254740991d
            )
            {
                throw new InvalidOperationException(Invalid);
            }

            expiresAt = value;
        }

        List<RealtimeModelV4ToolDefinition>? tools = null;
        if (
            payload.TryGetProperty("tools", out var toolsElement)
            && toolsElement.ValueKind != JsonValueKind.Undefined
        )
        {
            if (toolsElement.ValueKind != JsonValueKind.Array)
            {
                throw new InvalidOperationException(Invalid);
            }

            tools = [];
            foreach (var tool in toolsElement.EnumerateArray())
            {
                if (
                    tool.ValueKind != JsonValueKind.Object
                    || String(tool, "type") != "function"
                    || String(tool, "name") is not { Length: > 0 } name
                    || !tool.TryGetProperty("parameters", out var parameters)
                    || parameters.ValueKind != JsonValueKind.Object
                )
                {
                    throw new InvalidOperationException(Invalid);
                }

                string? description = null;
                if (
                    tool.TryGetProperty("description", out var d)
                    && d.ValueKind != JsonValueKind.Undefined
                )
                {
                    if (d.ValueKind != JsonValueKind.String)
                    {
                        throw new InvalidOperationException(Invalid);
                    }

                    description = d.GetStringValue();
                }

                tools.Add(new RealtimeModelV4ToolDefinition(name, description, parameters.Clone()));
            }
        }

        return new RealtimeSetupResponse(token, url) { ExpiresAt = expiresAt, Tools = tools };
    }

    private static string? String(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;
}
