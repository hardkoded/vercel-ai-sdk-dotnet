// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Prompt;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mcp;

/// <summary>Creates tools from MCP tool definitions. Maps to <c>create-mcp-tools.ts</c>.</summary>
public static class McpTools
{
    /// <summary>
    /// Validates MCP tool definitions and creates dynamic tools without execute functions. Use it when tool calls are
    /// executed elsewhere, such as in a browser. Throws <see cref="MCPClientError"/> when the definitions are invalid or a tool
    /// name is duplicated. Maps to <c>createMCPTools</c>.
    /// </summary>
    /// <param name="definitions">The <c>tools</c> array of a <c>tools/list</c> result, as <see cref="McpListToolsResult.ToJson"/> writes it.</param>
    public static IReadOnlyList<Tool> CreateMcpTools(JsonElement definitions)
    {
        if (definitions.ValueKind != JsonValueKind.Array)
        {
            throw new MCPClientError(
                "Invalid MCP tool definitions",
                cause: new FormatException("Tool definitions must be an array.")
            );
        }

        var wrapper = new JsonObject { ["tools"] = definitions.ToNode() };
        var document = wrapper.ToElement();
        return CreateMcpTools(McpListToolsResult.FromJson(document).Tools);
    }

    /// <summary>
    /// Creates dynamic tools without execute functions from tool definitions. Throws <see cref="MCPClientError"/> when a tool
    /// name is duplicated or a definition is invalid. Maps to <c>createMCPTools</c>.
    /// </summary>
    public static IReadOnlyList<Tool> CreateMcpTools(IEnumerable<McpTool> definitions)
    {
        if (definitions is null)
        {
            throw new ArgumentNullException(nameof(definitions));
        }

        var tools = new List<Tool>();
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var definition in definitions)
        {
            if (!names.Add(definition.Name))
            {
                throw new MCPClientError("Duplicate MCP tool name \"" + definition.Name + "\"");
            }

            try
            {
                tools.Add(CreateMcpToolDefinition(definition, null, null));
            }
            catch (Exception error) when (error is MCPClientError or FormatException)
            {
                throw new MCPClientError(
                    "Invalid MCP tool definition \"" + definition.Name + "\"",
                    cause: error
                );
            }
        }

        return tools;
    }

    /// <summary>Shared conversion for connected clients and tools executed elsewhere. Maps to <c>createMCPToolDefinition</c>.</summary>
    internal static Tool CreateMcpToolDefinition(
        McpTool definition,
        string? clientName,
        Func<JsonElement, CancellationToken, Task<string>>? execute,
        string? inputSchema = null
    )
    {
        var title = definition.Title ?? definition.Annotations?.Title;
        var metadata = new JsonObject();
        if (clientName is not null)
        {
            metadata["clientName"] = clientName;
        }

        metadata["toolName"] = definition.Name;
        if (title is not null)
        {
            metadata["title"] = title;
        }

        if (definition.Annotations is not null)
        {
            metadata["annotations"] = definition.Annotations.ToJson();
        }

        var appMeta = McpApps.GetMcpAppToolMeta(definition);
        if (appMeta?.ResourceUri is not null)
        {
            var app = appMeta.ToJson();
            app["mimeType"] = McpApps.MimeType;
            metadata["app"] = app;
        }

        var schema = inputSchema ?? NormalizeInputSchema(definition.InputSchema);
        var tool = Tool.Function(definition.Name, definition.Description, schema, execute);
        tool.IsDynamic = inputSchema is null;
        tool.Title = title;
        tool.ToModelOutput = McpToModelOutput;
        var metadataDocument = metadata.ToElement();
        tool.Metadata = McpApps.ToDictionary(metadataDocument);
        tool.Meta = definition.Meta;
        return tool;
    }

    private static string NormalizeInputSchema(JsonElement inputSchema)
    {
        var schema = inputSchema.ToNode()!.AsObject();
        schema["properties"] ??= new JsonObject();
        schema["additionalProperties"] = false;
        return schema.StringifyJson();
    }

    /// <summary>
    /// Converts an MCP <c>CallToolResult</c> envelope with <c>isError: true</c> into an error output, so providers mark the
    /// tool result as failed. Returns null when the output is not an MCP result envelope. Maps to <c>mcpErrorToModelOutput</c>.
    /// </summary>
    private static ToolModelOutput? McpErrorToModelOutput(JsonElement output)
    {
        if (
            output.TryGetProperty("content", out var content)
            && content.ValueKind == JsonValueKind.Array
        )
        {
            var parts = content.EnumerateArray().ToList();
            if (
                parts.Count > 0
                && parts.All(part =>
                    part.ValueKind == JsonValueKind.Object
                    && part.TryGetProperty("type", out var type)
                    && type.ValueKind == JsonValueKind.String
                    && type.GetStringValue() == "text"
                    && part.TryGetProperty("text", out var text)
                    && text.ValueKind == JsonValueKind.String
                )
            )
            {
                return new ErrorTextToolModelOutput(
                    string.Join(
                        "\n",
                        parts.Select(part => part.GetProperty("text").GetStringValue())
                    )
                );
            }

            if (parts.Count > 0)
            {
                return new ErrorJsonToolModelOutput(content.Clone());
            }

            return new ErrorJsonToolModelOutput(
                output.TryGetProperty("structuredContent", out var structured)
                    ? structured.Clone()
                    : JsonNull
            );
        }

        if (output.TryGetProperty("structuredContent", out var structuredContent))
        {
            return new ErrorJsonToolModelOutput(structuredContent.Clone());
        }

        if (output.TryGetProperty("toolResult", out var toolResult))
        {
            return new ErrorJsonToolModelOutput(toolResult.Clone());
        }

        return null;
    }

#pragma warning disable RS0030 // An SDK constant.
    private static readonly JsonElement JsonNull = JsonDocument.Parse("null").RootElement.Clone();
#pragma warning restore RS0030

    /// <summary>Converts a tool output to the result sent to the model. Maps to <c>mcpToModelOutput</c>.</summary>
    internal static ToolModelOutput McpToModelOutput(ToolModelOutputCall call)
    {
        var json = call.Output switch
        {
            null => "null",
            string text => text,
            JsonElement element => element.GetRawText(),
            var other => JsonStrings.Serialize(other),
        };
        if (string.IsNullOrWhiteSpace(json))
        {
            json = "null";
        }

        JsonDocument document;
        try
        {
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
            document = JsonStrings.ParseDocument(json);
#pragma warning restore RS0030
        }
        catch (JsonException) when (call.Output is string plain)
        {
            // A wrapper that returns a plain string, not JSON text, returns a string upstream.
            return new TextToolModelOutput(plain);
        }

        using var parsed = document;
        var root = document.RootElement;

        // The output is JSON text, so a JSON string is a string output upstream.
        if (root.ValueKind == JsonValueKind.String)
        {
            return new TextToolModelOutput(root.GetStringValue()!);
        }

        if (
            root.ValueKind == JsonValueKind.Object
            && root.TryGetProperty("isError", out var isError)
            && isError.ValueKind == JsonValueKind.True
            && McpErrorToModelOutput(root) is { } errorOutput
        )
        {
            return errorOutput;
        }

        if (
            root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("content", out var content)
            || content.ValueKind != JsonValueKind.Array
        )
        {
            return new JsonToolModelOutput(root.Clone());
        }

        var parts = new List<ToolModelContentPart>();
        foreach (var part in content.EnumerateArray())
        {
            JsonElement type = default;
            var hasType =
                part.ValueKind == JsonValueKind.Object
                && part.TryGetProperty("type", out type)
                && type.ValueKind == JsonValueKind.String;
            if (
                part.ValueKind == JsonValueKind.Object
                && hasType
                && type.GetStringValue() == "text"
                && part.TryGetProperty("text", out var textValue)
                && textValue.ValueKind == JsonValueKind.String
            )
            {
                parts.Add(new ToolModelContentPart("text", textValue.GetStringValue()!));
            }
            else if (
                part.ValueKind == JsonValueKind.Object
                && hasType
                && type.GetStringValue() == "image"
                && part.TryGetProperty("data", out var data)
                && data.ValueKind == JsonValueKind.String
                && part.TryGetProperty("mimeType", out var mimeType)
                && mimeType.ValueKind == JsonValueKind.String
            )
            {
                parts.Add(
                    new FileToolModelContentPart(mimeType.GetStringValue()!, data.GetStringValue()!)
                );
            }
            else
            {
                parts.Add(new ToolModelContentPart("text", part.StringifyJson()));
            }
        }

        return new ContentToolModelOutput(parts);
    }
}
