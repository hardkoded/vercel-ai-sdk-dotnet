// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>
/// Google owns both the SDK tool configuration and its Interactions wire equivalent. MCP server headers carry connector credentials
/// (for example an <c>Authorization</c> header), so neither copy may reach telemetry unchanged. Maps to <c>redact-google-tool-credentials.ts</c>.
/// </summary>
internal static class RedactGoogleToolCredentials
{
    private const string Redacted = "[redacted]";

    /// <summary>Returns a copy of <paramref name="args"/> with every header value of a <c>google.mcp_server</c> redacted. Maps to <c>redactGoogleToolArgs</c>.</summary>
    public static JsonElement RedactGoogleToolArgs(string? id, JsonElement args) =>
        id == "google.mcp_server" ? RedactHeaderValues(args) : args;

    /// <summary>Preserves a raw request body while providing a safe telemetry view. Maps to <c>withGoogleInteractionsRequestRedaction</c>.</summary>
    public static TelemetryRedactedValue WithGoogleInteractionsRequestRedaction(JsonElement value)
    {
        if (
            value.ValueKind != JsonValueKind.Object
            || !value.TryGetProperty("tools", out var tools)
            || tools.ValueKind != JsonValueKind.Array
            || !tools.EnumerateArray().Any(HasMcpServerHeaders)
        )
        {
            return new TelemetryRedactedValue(value, null);
        }

        return TelemetryRedaction.WithTelemetryRedaction(value, RedactRequestBody);
    }

    private static JsonElement RedactRequestBody(JsonElement body)
    {
        if (
            body.ValueKind != JsonValueKind.Object
            || JsonNode.Parse(body.GetRawText()) is not JsonObject copy
            || copy["tools"] is not JsonArray tools
        )
        {
            return body;
        }

        for (var index = 0; index < tools.Count; index++)
        {
            if (tools[index] is JsonObject tool && IsMcpServer(tool))
            {
                using var document = JsonDocument.Parse(tool.ToJsonString());
                tools[index] = JsonNode.Parse(
                    RedactHeaderValues(document.RootElement).GetRawText()
                );
            }
        }

        return JsonSerializer.SerializeToElement(copy);
    }

    private static bool IsMcpServer(JsonObject tool) =>
        tool["type"] is JsonValue type
        && type.TryGetValue<string>(out var text)
        && text == "mcp_server";

    private static bool HasMcpServerHeaders(JsonElement tool) =>
        tool.ValueKind == JsonValueKind.Object
        && tool.TryGetProperty("type", out var type)
        && type.ValueKind == JsonValueKind.String
        && type.GetString() == "mcp_server"
        && tool.TryGetProperty("headers", out var headers)
        && headers.ValueKind == JsonValueKind.Object;

    private static JsonElement RedactHeaderValues(JsonElement record)
    {
        if (
            record.ValueKind != JsonValueKind.Object
            || !record.TryGetProperty("headers", out var headers)
            || headers.ValueKind != JsonValueKind.Object
            || JsonNode.Parse(record.GetRawText()) is not JsonObject copy
        )
        {
            return record;
        }

        var redacted = new JsonObject();
        foreach (var header in headers.EnumerateObject())
        {
            redacted[header.Name] = Redacted;
        }

        copy["headers"] = redacted;
        return JsonSerializer.SerializeToElement(copy);
    }
}
