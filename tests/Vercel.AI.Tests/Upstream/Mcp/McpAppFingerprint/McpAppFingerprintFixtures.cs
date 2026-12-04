// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.McpAppFingerprint;

/// <summary>Port of the <c>resource()</c> helper of <c>mcp-app-fingerprint.test.ts</c>.</summary>
internal static class McpAppFingerprintFixtures
{
    public static McpAppResource Resource(
        string html = "<!doctype html><html></html>",
        McpAppResourceMeta? meta = null
    ) =>
        new(
            "ui://app/dashboard",
            html,
            meta
                ?? new McpAppResourceMeta
                {
                    Csp = new McpAppResourceCsp { ConnectDomains = ["https://api.example"] },
                    Permissions = Permissions("microphone"),
                }
        );

    public static IReadOnlyDictionary<string, JsonElement> Permissions(params string[] names)
    {
        var result = new Dictionary<string, JsonElement>();
        foreach (var name in names)
        {
            result[name] = JsonDocument.Parse("{}").RootElement.Clone();
        }

        return result;
    }
}
