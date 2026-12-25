// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mcp;

/// <summary>A resource the server can read. Maps to <c>Resource</c>.</summary>
public sealed class McpResource
{
    /// <summary>Creates a resource.</summary>
    public McpResource(string uri, string name)
    {
        Uri = uri ?? throw new ArgumentNullException(nameof(uri));
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>The URI of the resource.</summary>
    public string Uri { get; }

    /// <summary>The name of the resource.</summary>
    public string Name { get; }

    /// <summary>The title of the resource.</summary>
    public string? Title { get; set; }

    /// <summary>The description of the resource.</summary>
    public string? Description { get; set; }

    /// <summary>The MIME type of the resource.</summary>
    public string? MimeType { get; set; }

    /// <summary>The size of the resource in bytes.</summary>
    public long? Size { get; set; }

    internal static McpResource FromJson(JsonElement item) =>
        new(
            McpJson.RequiredString(item, "uri", "resources/list"),
            McpJson.RequiredString(item, "name", "resources/list")
        )
        {
            Title = McpJson.OptionalString(item, "title"),
            Description = McpJson.OptionalString(item, "description"),
            MimeType = McpJson.OptionalString(item, "mimeType"),
            Size =
                item.TryGetProperty("size", out var size) && size.ValueKind == JsonValueKind.Number
                    ? size.GetInt64()
                    : null,
        };
}

/// <summary>The result of <c>resources/list</c>. Maps to <c>ListResourcesResult</c>.</summary>
public sealed class McpListResourcesResult
{
    /// <summary>Creates a result.</summary>
    public McpListResourcesResult(IReadOnlyList<McpResource> resources, string? nextCursor = null)
    {
        Resources = resources ?? throw new ArgumentNullException(nameof(resources));
        NextCursor = nextCursor;
    }

    /// <summary>The resources.</summary>
    public IReadOnlyList<McpResource> Resources { get; }

    /// <summary>The cursor of the next page, if any.</summary>
    public string? NextCursor { get; }

    internal static McpListResourcesResult FromJson(JsonElement result) =>
        new(
            McpJson
                .RequiredArray(result, "resources", "resources/list")
                .Select(McpResource.FromJson)
                .ToList(),
            McpJson.OptionalString(result, "nextCursor")
        );
}

/// <summary>A resource template. Maps to <c>ResourceTemplate</c>.</summary>
public sealed class McpResourceTemplate
{
    /// <summary>Creates a resource template.</summary>
    public McpResourceTemplate(string uriTemplate, string name)
    {
        UriTemplate = uriTemplate ?? throw new ArgumentNullException(nameof(uriTemplate));
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>The RFC 6570 URI template.</summary>
    public string UriTemplate { get; }

    /// <summary>The name of the template.</summary>
    public string Name { get; }

    /// <summary>The title of the template.</summary>
    public string? Title { get; set; }

    /// <summary>The description of the template.</summary>
    public string? Description { get; set; }

    /// <summary>The MIME type of the matching resources.</summary>
    public string? MimeType { get; set; }

    internal static McpResourceTemplate FromJson(JsonElement item) =>
        new(
            McpJson.RequiredString(item, "uriTemplate", "resources/templates/list"),
            McpJson.RequiredString(item, "name", "resources/templates/list")
        )
        {
            Title = McpJson.OptionalString(item, "title"),
            Description = McpJson.OptionalString(item, "description"),
            MimeType = McpJson.OptionalString(item, "mimeType"),
        };
}

/// <summary>The result of <c>resources/templates/list</c>. Maps to <c>ListResourceTemplatesResult</c>.</summary>
public sealed class McpListResourceTemplatesResult
{
    /// <summary>Creates a result.</summary>
    public McpListResourceTemplatesResult(
        IReadOnlyList<McpResourceTemplate> resourceTemplates,
        string? nextCursor = null
    )
    {
        ResourceTemplates = resourceTemplates
            ?? throw new ArgumentNullException(nameof(resourceTemplates));
        NextCursor = nextCursor;
    }

    /// <summary>The templates.</summary>
    public IReadOnlyList<McpResourceTemplate> ResourceTemplates { get; }

    /// <summary>The cursor of the next page, if any.</summary>
    public string? NextCursor { get; }

    internal static McpListResourceTemplatesResult FromJson(JsonElement result) =>
        new(
            McpJson
                .RequiredArray(result, "resourceTemplates", "resources/templates/list")
                .Select(McpResourceTemplate.FromJson)
                .ToList(),
            McpJson.OptionalString(result, "nextCursor")
        );
}

/// <summary>An argument of a prompt. Maps to <c>PromptArgument</c>.</summary>
public sealed class McpPromptArgument
{
    /// <summary>Creates a prompt argument.</summary>
    public McpPromptArgument(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>The name of the argument.</summary>
    public string Name { get; }

    /// <summary>The description of the argument.</summary>
    public string? Description { get; set; }

    /// <summary>Whether the argument is required.</summary>
    public bool? Required { get; set; }
}

/// <summary>A prompt the server offers. Maps to <c>Prompt</c>.</summary>
public sealed class McpPrompt
{
    /// <summary>Creates a prompt.</summary>
    public McpPrompt(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>The name of the prompt.</summary>
    public string Name { get; }

    /// <summary>The title of the prompt.</summary>
    public string? Title { get; set; }

    /// <summary>The description of the prompt.</summary>
    public string? Description { get; set; }

    /// <summary>The arguments of the prompt.</summary>
    public IReadOnlyList<McpPromptArgument>? Arguments { get; set; }

    internal static McpPrompt FromJson(JsonElement item)
    {
        var prompt = new McpPrompt(McpJson.RequiredString(item, "name", "prompts/list"))
        {
            Title = McpJson.OptionalString(item, "title"),
            Description = McpJson.OptionalString(item, "description"),
        };
        if (
            item.TryGetProperty("arguments", out var arguments)
            && arguments.ValueKind == JsonValueKind.Array
        )
        {
            prompt.Arguments = arguments
                .EnumerateArray()
                .Select(argument => new McpPromptArgument(
                    McpJson.RequiredString(argument, "name", "prompts/list")
                )
                {
                    Description = McpJson.OptionalString(argument, "description"),
                    Required =
                        argument.TryGetProperty("required", out var required)
                        && required.ValueKind is JsonValueKind.True or JsonValueKind.False
                            ? required.GetBoolean()
                            : null,
                })
                .ToList();
        }

        return prompt;
    }
}

/// <summary>The result of <c>prompts/list</c>. Maps to <c>ListPromptsResult</c>.</summary>
public sealed class McpListPromptsResult
{
    /// <summary>Creates a result.</summary>
    public McpListPromptsResult(IReadOnlyList<McpPrompt> prompts, string? nextCursor = null)
    {
        Prompts = prompts ?? throw new ArgumentNullException(nameof(prompts));
        NextCursor = nextCursor;
    }

    /// <summary>The prompts.</summary>
    public IReadOnlyList<McpPrompt> Prompts { get; }

    /// <summary>The cursor of the next page, if any.</summary>
    public string? NextCursor { get; }

    internal static McpListPromptsResult FromJson(JsonElement result) =>
        new(
            McpJson
                .RequiredArray(result, "prompts", "prompts/list")
                .Select(McpPrompt.FromJson)
                .ToList(),
            McpJson.OptionalString(result, "nextCursor")
        );
}

/// <summary>The content of a prompt message: text, image, audio, resource link or embedded resource. Maps to the content of <c>PromptMessage</c>.</summary>
public sealed class McpPromptContent
{
    /// <summary>Creates prompt content.</summary>
    public McpPromptContent(string type)
    {
        Type = type ?? throw new ArgumentNullException(nameof(type));
    }

    /// <summary>The content type: <c>text</c>, <c>image</c>, <c>audio</c>, <c>resource_link</c> or <c>resource</c>.</summary>
    public string Type { get; }

    /// <summary>The text of <c>text</c> content.</summary>
    public string? Text { get; set; }

    /// <summary>The base64 data of <c>image</c> or <c>audio</c> content.</summary>
    public string? Data { get; set; }

    /// <summary>The MIME type of the content.</summary>
    public string? MimeType { get; set; }

    /// <summary>The URI of <c>resource_link</c> content.</summary>
    public string? Uri { get; set; }

    /// <summary>The name of <c>resource_link</c> content.</summary>
    public string? Name { get; set; }

    /// <summary>The embedded resource of <c>resource</c> content.</summary>
    public McpResourceContents? Resource { get; set; }

    internal static McpPromptContent FromJson(JsonElement item)
    {
        var content = new McpPromptContent(McpJson.RequiredString(item, "type", "prompts/get"))
        {
            Text = McpJson.OptionalString(item, "text"),
            Data = McpJson.OptionalString(item, "data"),
            MimeType = McpJson.OptionalString(item, "mimeType"),
            Uri = McpJson.OptionalString(item, "uri"),
            Name = McpJson.OptionalString(item, "name"),
        };
        if (
            item.TryGetProperty("resource", out var resource)
            && resource.ValueKind == JsonValueKind.Object
        )
        {
            content.Resource = new McpResourceContents(
                McpJson.RequiredString(resource, "uri", "prompts/get")
            )
            {
                MimeType = McpJson.OptionalString(resource, "mimeType"),
                Text = McpJson.OptionalString(resource, "text"),
                Blob = McpJson.OptionalString(resource, "blob"),
            };
        }

        return content;
    }
}

/// <summary>A message of a prompt. Maps to <c>PromptMessage</c>.</summary>
public sealed class McpPromptMessage
{
    /// <summary>Creates a prompt message.</summary>
    public McpPromptMessage(string role, McpPromptContent content)
    {
        Role = role ?? throw new ArgumentNullException(nameof(role));
        Content = content ?? throw new ArgumentNullException(nameof(content));
    }

    /// <summary>The role: <c>user</c> or <c>assistant</c>.</summary>
    public string Role { get; }

    /// <summary>The content of the message.</summary>
    public McpPromptContent Content { get; }
}

/// <summary>The result of <c>prompts/get</c>. Maps to <c>GetPromptResult</c>.</summary>
public sealed class McpGetPromptResult
{
    /// <summary>Creates a result.</summary>
    public McpGetPromptResult(IReadOnlyList<McpPromptMessage> messages, string? description = null)
    {
        Messages = messages ?? throw new ArgumentNullException(nameof(messages));
        Description = description;
    }

    /// <summary>The messages.</summary>
    public IReadOnlyList<McpPromptMessage> Messages { get; }

    /// <summary>The description of the prompt.</summary>
    public string? Description { get; }

    internal static McpGetPromptResult FromJson(JsonElement result) =>
        new(
            McpJson
                .RequiredArray(result, "messages", "prompts/get")
                .Select(message =>
                    message.TryGetProperty("content", out var content)
                    && content.ValueKind == JsonValueKind.Object
                        ? new McpPromptMessage(
                            McpJson.RequiredString(message, "role", "prompts/get"),
                            McpPromptContent.FromJson(content)
                        )
                        : throw new MCPClientError(
                            "Invalid prompts/get result: message without content"
                        )
                )
                .ToList(),
            McpJson.OptionalString(result, "description")
        );
}

/// <summary>A reference to a prompt or a resource template to complete. Maps to <c>ref</c> of <c>CompleteRequestParams</c>.</summary>
public sealed class McpCompletionReference
{
    private McpCompletionReference(string type, string? name, string? uri)
    {
        Type = type;
        Name = name;
        Uri = uri;
    }

    /// <summary>The type: <c>ref/prompt</c> or <c>ref/resource</c>.</summary>
    public string Type { get; }

    /// <summary>The prompt name of a <c>ref/prompt</c> reference.</summary>
    public string? Name { get; }

    /// <summary>The URI template of a <c>ref/resource</c> reference.</summary>
    public string? Uri { get; }

    /// <summary>Creates a <c>ref/prompt</c> reference.</summary>
    public static McpCompletionReference Prompt(string name) =>
        new("ref/prompt", name ?? throw new ArgumentNullException(nameof(name)), null);

    /// <summary>Creates a <c>ref/resource</c> reference.</summary>
    public static McpCompletionReference Resource(string uri) =>
        new("ref/resource", null, uri ?? throw new ArgumentNullException(nameof(uri)));
}

/// <summary>The parameters of <c>completion/complete</c>. Maps to <c>CompleteRequestParams</c>.</summary>
public sealed class McpCompleteParams
{
    /// <summary>Creates the parameters.</summary>
    public McpCompleteParams(
        McpCompletionReference reference,
        string argumentName,
        string argumentValue
    )
    {
        Reference = reference ?? throw new ArgumentNullException(nameof(reference));
        ArgumentName = argumentName ?? throw new ArgumentNullException(nameof(argumentName));
        ArgumentValue = argumentValue ?? throw new ArgumentNullException(nameof(argumentValue));
    }

    /// <summary>The prompt or resource template. Maps to <c>ref</c>.</summary>
    public McpCompletionReference Reference { get; }

    /// <summary>The name of the argument. Maps to <c>argument.name</c>.</summary>
    public string ArgumentName { get; }

    /// <summary>The value typed so far. Maps to <c>argument.value</c>.</summary>
    public string ArgumentValue { get; }

    /// <summary>Already resolved arguments. Maps to <c>context.arguments</c>.</summary>
    public IReadOnlyDictionary<string, string>? ContextArguments { get; set; }

    internal JsonObject ToJson()
    {
        var reference = new JsonObject { ["type"] = Reference.Type };
        if (Reference.Name is not null)
        {
            reference["name"] = Reference.Name;
        }

        if (Reference.Uri is not null)
        {
            reference["uri"] = Reference.Uri;
        }

        var result = new JsonObject
        {
            ["ref"] = reference,
            ["argument"] = new JsonObject { ["name"] = ArgumentName, ["value"] = ArgumentValue },
        };
        if (ContextArguments is not null)
        {
            var arguments = new JsonObject();
            foreach (var pair in ContextArguments)
            {
                arguments[pair.Key] = pair.Value;
            }

            result["context"] = new JsonObject { ["arguments"] = arguments };
        }

        return result;
    }
}

/// <summary>The result of <c>completion/complete</c>. Maps to <c>CompleteResult</c>.</summary>
public sealed class McpCompleteResult
{
    /// <summary>Creates a result.</summary>
    public McpCompleteResult(IReadOnlyList<string> values, int? total = null, bool? hasMore = null)
    {
        Values = values ?? throw new ArgumentNullException(nameof(values));
        Total = total;
        HasMore = hasMore;
    }

    /// <summary>The completion values. Maps to <c>completion.values</c>.</summary>
    public IReadOnlyList<string> Values { get; }

    /// <summary>The total number of options. Maps to <c>completion.total</c>.</summary>
    public int? Total { get; }

    /// <summary>Whether more options exist. Maps to <c>completion.hasMore</c>.</summary>
    public bool? HasMore { get; }

    internal static McpCompleteResult FromJson(JsonElement result)
    {
        if (
            !result.TryGetProperty("completion", out var completion)
            || completion.ValueKind != JsonValueKind.Object
        )
        {
            throw new MCPClientError(
                "Invalid completion/complete result: completion must be an object"
            );
        }

        return new McpCompleteResult(
            McpJson
                .RequiredArray(completion, "values", "completion/complete")
                .Select(value => value.GetStringValue() ?? string.Empty)
                .ToList(),
            completion.TryGetProperty("total", out var total)
            && total.ValueKind == JsonValueKind.Number
                ? total.GetInt32()
                : null,
            completion.TryGetProperty("hasMore", out var hasMore)
            && hasMore.ValueKind is JsonValueKind.True or JsonValueKind.False
                ? hasMore.GetBoolean()
                : null
        );
    }
}

internal static class McpJson
{
    internal static string RequiredString(JsonElement element, string name, string method) =>
        element.ValueKind == JsonValueKind.Object
        && element.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()!
            : throw new MCPClientError($"Invalid {method} result: {name} must be a string");

    internal static string? OptionalString(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object
        && element.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;

    internal static IEnumerable<JsonElement> RequiredArray(
        JsonElement element,
        string name,
        string method
    ) =>
        element.ValueKind == JsonValueKind.Object
        && element.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.Array
            ? value.EnumerateArray()
            : throw new MCPClientError($"Invalid {method} result: {name} must be an array");
}
