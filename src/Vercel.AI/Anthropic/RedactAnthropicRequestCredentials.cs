// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Anthropic;

/// <summary>
/// Anthropic Messages and Message Batches request bodies can carry MCP server credentials in <c>mcp_servers[].authorization_token</c>
/// (or nested under <c>requests[].params.mcp_servers[].authorization_token</c> for batches). The credentials must reach Anthropic and
/// stay on application-facing errors, but telemetry-only copies must not expose them. Maps to <c>redact-anthropic-request-credentials.ts</c>.
/// </summary>
internal static class RedactAnthropicRequestCredentials
{
    private const string Redacted = "[redacted]";

    /// <summary>
    /// Annotates an Anthropic request body with a telemetry view that replaces every non-null MCP <c>authorization_token</c> with
    /// <c>[redacted]</c>. A body without MCP tokens needs no redaction. Maps to <c>withAnthropicRequestTelemetryRedaction</c>.
    /// </summary>
    internal static TelemetryRedactedValue WithAnthropicRequestTelemetryRedaction(JsonElement value)
    {
        if (
            value.ValueKind != JsonValueKind.Object
            || (
                !HasMcpServerAuthorizationToken(Property(value, "mcp_servers"))
                && !HasBatchRequestMcpToken(Property(value, "requests"))
            )
        )
        {
            return new TelemetryRedactedValue(value, null);
        }

        return TelemetryRedaction.WithTelemetryRedaction(value, RedactBody);
    }

    /// <summary>The same annotation for a body kept as a <see cref="JsonObject"/>.</summary>
    internal static TelemetryRedactedValue WithAnthropicRequestTelemetryRedaction(
        JsonObject body
    ) => WithAnthropicRequestTelemetryRedaction(JsonSerializer.SerializeToElement(body));

    /// <summary>The telemetry view of an Anthropic request body. Maps to the redactor of <c>withAnthropicRequestTelemetryRedaction</c>.</summary>
    internal static JsonElement RedactBody(JsonElement body)
    {
        if (
            body.ValueKind != JsonValueKind.Object
            || JsonNode.Parse(body.GetRawText()) is not JsonObject copy
        )
        {
            return body;
        }

        RedactMcpServers(copy["mcp_servers"]);
        if (copy["requests"] is JsonArray requests)
        {
            foreach (var request in requests)
            {
                // Message Batches nest per-request Messages params under requests[].params.
                if (request is JsonObject entry && entry["params"] is JsonObject parameters)
                {
                    RedactMcpServers(parameters["mcp_servers"]);
                }
            }
        }

        return JsonSerializer.SerializeToElement(copy);
    }

    private static void RedactMcpServers(JsonNode? mcpServers)
    {
        if (mcpServers is not JsonArray servers)
        {
            return;
        }

        foreach (var server in servers)
        {
            if (server is JsonObject entry && entry["authorization_token"] is not null)
            {
                entry["authorization_token"] = Redacted;
            }
        }
    }

    private static JsonElement? Property(JsonElement value, string name) =>
        value.TryGetProperty(name, out var property) ? property : null;

    private static bool HasMcpServerAuthorizationToken(JsonElement? mcpServers) =>
        mcpServers is { ValueKind: JsonValueKind.Array } array
        && array
            .EnumerateArray()
            .Any(server =>
                server.ValueKind == JsonValueKind.Object
                && server.TryGetProperty("authorization_token", out var token)
                && token.ValueKind != JsonValueKind.Null
            );

    private static bool HasBatchRequestMcpToken(JsonElement? requests) =>
        requests is { ValueKind: JsonValueKind.Array } array
        && array
            .EnumerateArray()
            .Any(request =>
                request.ValueKind == JsonValueKind.Object
                && request.TryGetProperty("params", out var parameters)
                && parameters.ValueKind == JsonValueKind.Object
                && HasMcpServerAuthorizationToken(Property(parameters, "mcp_servers"))
            );
}
