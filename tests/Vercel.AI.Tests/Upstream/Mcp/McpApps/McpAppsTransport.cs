// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.McpApps;

/// <summary>Port of <c>MockMCPTransport</c> for the options the MCP Apps tests use.</summary>
internal sealed class McpAppsTransport : IMcpTransport
{
    public string ToolsJson { get; set; } =
        "[{\"name\":\"mock-tool\",\"description\":\"A mock tool for testing\",\"inputSchema\":{\"type\":\"object\"}}]";

    public string ResourceContents { get; set; } = "[]";

    public string ToolCallResult { get; set; } =
        "{\"content\":[{\"type\":\"text\",\"text\":\"Mock tool call result\"}]}";

    public string InitializeParameters { get; private set; } = string.Empty;

    public Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    )
    {
        if (method == "initialize")
        {
            InitializeParameters = parameters.GetRawText();
        }

        var json = method switch
        {
            "initialize" =>
                "{\"protocolVersion\":\"2025-11-25\",\"capabilities\":{\"tools\":{},\"resources\":{}},\"serverInfo\":{\"name\":\"mock\",\"version\":\"1.0.0\"}}",
            "tools/list" => "{\"tools\":" + ToolsJson + "}",
            "resources/read" => "{\"contents\":" + ResourceContents + "}",
            "tools/call" => ToolCallResult,
            _ => "{}",
        };
        using var document = JsonDocument.Parse(json);
        return Task.FromResult(document.RootElement.Clone());
    }
}
