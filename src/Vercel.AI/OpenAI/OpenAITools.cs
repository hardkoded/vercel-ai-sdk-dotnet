// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.GenerateText;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>Options of <see cref="OpenAITools.ImageGeneration"/>. Maps to the upstream <c>imageGeneration</c> args.</summary>
public sealed class OpenAIImageGenerationToolOptions
{
    /// <summary>Whether to generate a new image or edit an existing one: <c>generate</c>, <c>edit</c>, or <c>auto</c>.</summary>
    public string? Action { get; set; }

    /// <summary>Background type: <c>auto</c>, <c>opaque</c>, or <c>transparent</c>.</summary>
    public string? Background { get; set; }

    /// <summary>Input fidelity: <c>low</c> or <c>high</c>.</summary>
    public string? InputFidelity { get; set; }

    /// <summary>File id of the inpainting mask.</summary>
    public string? InputImageMaskFileId { get; set; }

    /// <summary>Base64-encoded inpainting mask.</summary>
    public string? InputImageMaskImageUrl { get; set; }

    /// <summary>The image generation model. Default: <c>gpt-image-1</c>.</summary>
    public string? Model { get; set; }

    /// <summary>Moderation level: <c>auto</c> or <c>low</c>.</summary>
    public string? Moderation { get; set; }

    /// <summary>Compression level of the output image, 0 to 100.</summary>
    public int? OutputCompression { get; set; }

    /// <summary>Output format: <c>png</c>, <c>jpeg</c>, or <c>webp</c>.</summary>
    public string? OutputFormat { get; set; }

    /// <summary>Number of partial images in streaming mode, 0 to 3.</summary>
    public int? PartialImages { get; set; }

    /// <summary>Quality: <c>auto</c>, <c>low</c>, <c>medium</c>, <c>high</c>, <c>xhigh</c>, or <c>max</c>.</summary>
    public string? Quality { get; set; }

    /// <summary>Size: <c>auto</c>, <c>1024x1024</c>, <c>1024x1536</c>, <c>1536x1024</c>, or <c>WIDTHxHEIGHT</c>.</summary>
    public string? Size { get; set; }
}

/// <summary>Options of <see cref="OpenAITools.WebSearch"/>.</summary>
public sealed class OpenAIWebSearchToolOptions
{
    /// <summary>Whether the tool may reach the live web.</summary>
    public bool? ExternalWebAccess { get; set; }

    /// <summary>Domains the search may use.</summary>
    public IReadOnlyList<string>? AllowedDomains { get; set; }

    /// <summary>Domains the search must not use.</summary>
    public IReadOnlyList<string>? BlockedDomains { get; set; }

    /// <summary>Image-specific settings applied when searching for image results.</summary>
    public OpenAIWebSearchImageSettings? ImageSettings { get; set; }

    /// <summary>
    /// Content types to include in web search results: <c>text</c>, <c>image</c>, or both. With <c>image</c>, the request
    /// includes <c>web_search_call.results</c> and the tool output has them in <c>results</c>.
    /// Add <c>text</c> alongside <c>image</c> for supporting text results.
    /// </summary>
    public IReadOnlyList<string>? SearchContentTypes { get; set; }

    /// <summary>Search context size: <c>low</c>, <c>medium</c>, or <c>high</c>.</summary>
    public string? SearchContextSize { get; set; }

    /// <summary>Approximate user location.</summary>
    public OpenAIApproximateLocation? UserLocation { get; set; }
}

/// <summary>Image settings of <see cref="OpenAIWebSearchToolOptions"/>. Maps to the upstream <c>imageSettings</c> arg.</summary>
public sealed class OpenAIWebSearchImageSettings
{
    /// <summary>Whether to include short captions or descriptions for image results when available.</summary>
    public bool? Caption { get; set; }

    /// <summary>Maximum number of image results to return (must be at least 1).</summary>
    public int? MaxResults { get; set; }
}

/// <summary>An approximate user location for the OpenAI web search tools.</summary>
public sealed class OpenAIApproximateLocation
{
    /// <summary>Country.</summary>
    public string? Country { get; set; }

    /// <summary>City.</summary>
    public string? City { get; set; }

    /// <summary>Region.</summary>
    public string? Region { get; set; }

    /// <summary>IANA timezone.</summary>
    public string? Timezone { get; set; }
}

/// <summary>A file search filter: a comparison (<see cref="Key"/>, <see cref="Type"/>, one value) or a compound (<c>and</c>/<c>or</c> over <see cref="Filters"/>).</summary>
public sealed class OpenAIFileSearchFilter
{
    /// <summary>Operator: <c>eq</c>, <c>ne</c>, <c>gt</c>, <c>gte</c>, <c>lt</c>, <c>lte</c>, <c>in</c>, <c>nin</c>, <c>and</c>, or <c>or</c>.</summary>
    public string Type { get; set; } = "";

    /// <summary>Attribute key of a comparison filter.</summary>
    public string? Key { get; set; }

    /// <summary>String value of a comparison filter.</summary>
    public string? StringValue { get; set; }

    /// <summary>Number value of a comparison filter.</summary>
    public double? NumberValue { get; set; }

    /// <summary>Boolean value of a comparison filter.</summary>
    public bool? BooleanValue { get; set; }

    /// <summary>String values of an <c>in</c>/<c>nin</c> comparison filter.</summary>
    public IReadOnlyList<string>? StringValues { get; set; }

    /// <summary>Nested filters of a compound filter.</summary>
    public IReadOnlyList<OpenAIFileSearchFilter>? Filters { get; set; }
}

/// <summary>Options of <see cref="OpenAITools.FileSearch"/>.</summary>
public sealed class OpenAIFileSearchToolOptions
{
    /// <summary>Ids of the vector stores to search.</summary>
    public IReadOnlyList<string> VectorStoreIds { get; set; } = [];

    /// <summary>Maximum number of results to return.</summary>
    public int? MaxNumResults { get; set; }

    /// <summary>Ranker used for the search.</summary>
    public string? Ranker { get; set; }

    /// <summary>Score threshold between 0 and 1.</summary>
    public double? ScoreThreshold { get; set; }

    /// <summary>A filter applied to the search.</summary>
    public OpenAIFileSearchFilter? Filters { get; set; }
}

/// <summary>Options of <see cref="OpenAITools.CodeInterpreter"/>. <see cref="ContainerId"/> and <see cref="FileIds"/> are alternatives; with neither the container is created automatically.</summary>
public sealed class OpenAICodeInterpreterToolOptions
{
    /// <summary>Id of an existing container.</summary>
    public string? ContainerId { get; set; }

    /// <summary>File ids made available to an automatically created container.</summary>
    public IReadOnlyList<string>? FileIds { get; set; }

    /// <summary>Memory limit of an automatically created container, such as <c>4g</c>. Maps to <c>container.memoryLimit</c>.</summary>
    public string? MemoryLimit { get; set; }

    /// <summary>Disables network access of an automatically created container. Maps to a <c>disabled</c> <c>container.networkPolicy</c>.</summary>
    public bool NetworkDisabled { get; set; }

    /// <summary>Domains an automatically created container may reach. Maps to <c>container.networkPolicy.allowedDomains</c>.</summary>
    public IReadOnlyList<string>? AllowedDomains { get; set; }

    /// <summary>Secrets injected for allowed domains. Maps to <c>container.networkPolicy.domainSecrets</c>.</summary>
    public IReadOnlyList<OpenAIShellDomainSecret>? DomainSecrets { get; set; }
}

/// <summary>A skill available in a local shell environment.</summary>
public sealed class OpenAIShellLocalSkill
{
    /// <summary>Skill name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Skill description.</summary>
    public string Description { get; set; } = "";

    /// <summary>Path of the skill directory.</summary>
    public string Path { get; set; } = "";
}

/// <summary>A skill of a <c>containerAuto</c> shell environment: <see cref="OpenAIShellSkillReference"/> or <see cref="OpenAIShellInlineSkill"/>.</summary>
public abstract class OpenAIShellContainerSkill
{
    internal OpenAIShellContainerSkill() { }
}

/// <summary>A <c>skillReference</c> skill of a <c>containerAuto</c> shell environment.</summary>
public sealed class OpenAIShellSkillReference : OpenAIShellContainerSkill
{
    /// <summary>Provider reference of the skill, keyed by provider name. The <c>openai</c> entry is the skill id.</summary>
    public IReadOnlyDictionary<string, string> ProviderReference { get; set; } =
        new Dictionary<string, string>();

    /// <summary>Skill version. Defaults to <c>latest</c>.</summary>
    public string? Version { get; set; }
}

/// <summary>An <c>inline</c> skill of a <c>containerAuto</c> shell environment: a base64 encoded zip archive.</summary>
public sealed class OpenAIShellInlineSkill : OpenAIShellContainerSkill
{
    /// <summary>Skill name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Skill description.</summary>
    public string Description { get; set; } = "";

    /// <summary>Base64 encoded content of the <c>application/zip</c> archive that holds the skill.</summary>
    public string Data { get; set; } = "";
}

/// <summary>A domain secret of an allowlist network policy.</summary>
public sealed class OpenAIShellDomainSecret
{
    /// <summary>Domain the secret applies to.</summary>
    public string Domain { get; set; } = "";

    /// <summary>Secret name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Secret value.</summary>
    public string Value { get; set; } = "";
}

/// <summary>
/// Environment of <see cref="OpenAITools.Shell"/>: <c>containerAuto</c>, <c>containerReference</c>, or <c>local</c>.
/// </summary>
public sealed class OpenAIShellEnvironment
{
    /// <summary><c>containerAuto</c>, <c>containerReference</c>, or <c>local</c>.</summary>
    public string Type { get; set; } = "local";

    /// <summary>Container id of a <c>containerReference</c> environment.</summary>
    public string? ContainerId { get; set; }

    /// <summary>File ids of a <c>containerAuto</c> environment.</summary>
    public IReadOnlyList<string>? FileIds { get; set; }

    /// <summary>Memory limit of a <c>containerAuto</c> environment: <c>1g</c>, <c>4g</c>, <c>16g</c>, or <c>64g</c>.</summary>
    public string? MemoryLimit { get; set; }

    /// <summary>Disable network access of a <c>containerAuto</c> environment.</summary>
    public bool NetworkDisabled { get; set; }

    /// <summary>Allowed domains of a <c>containerAuto</c> environment network allowlist.</summary>
    public IReadOnlyList<string>? AllowedDomains { get; set; }

    /// <summary>Domain secrets of a network allowlist.</summary>
    public IReadOnlyList<OpenAIShellDomainSecret>? DomainSecrets { get; set; }

    /// <summary>Skills of a <c>local</c> environment.</summary>
    public IReadOnlyList<OpenAIShellLocalSkill>? Skills { get; set; }

    /// <summary>Skills of a <c>containerAuto</c> environment: skill references and inline (base64 zip) skills.</summary>
    public IReadOnlyList<OpenAIShellContainerSkill>? ContainerSkills { get; set; }
}

/// <summary>Options of <see cref="OpenAITools.Shell"/>.</summary>
public sealed class OpenAIShellToolOptions
{
    /// <summary>The shell environment.</summary>
    public OpenAIShellEnvironment? Environment { get; set; }

    /// <summary>Executes the shell commands of a local call and returns their output. Maps to <c>execute</c>.</summary>
    public Func<
        OpenAIShellInput,
        ToolExecutionOptions,
        Task<OpenAIShellOutput>
    >? Execute { get; set; }

    /// <summary>
    /// Like <see cref="Execute"/>, but streams its outputs. <c>streamText</c> emits each one as a preliminary tool result, and the
    /// last one is the final result. When it is set, it is used instead of <see cref="Execute"/>. Maps to an async-iterable
    /// <c>execute</c>.
    /// </summary>
    public Func<
        OpenAIShellInput,
        ToolExecutionOptions,
        IAsyncEnumerable<OpenAIShellOutput>
    >? ExecuteStream { get; set; }

    /// <summary>When true, a call needs approval before it runs. Maps to <c>needsApproval: true</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public bool NeedsApproval { get; set; }

    /// <summary>Decides for each call whether it needs approval. Used instead of <see cref="NeedsApproval"/>. Maps to the function form of <c>needsApproval</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public Func<
        OpenAIShellInput,
        ToolNeedsApprovalOptions,
        Task<bool>
    >? NeedsApprovalFunction { get; set; }
}

/// <summary>Options of <see cref="OpenAITools.ApplyPatch"/>.</summary>
public sealed class OpenAIApplyPatchToolOptions
{
    /// <summary>Applies the patch operation of a call and returns its status. Maps to <c>execute</c>.</summary>
    public Func<
        OpenAIApplyPatchInput,
        ToolExecutionOptions,
        Task<OpenAIApplyPatchOutput>
    >? Execute { get; set; }

    /// <summary>
    /// Like <see cref="Execute"/>, but streams its outputs. <c>streamText</c> emits each one as a preliminary tool result, and the
    /// last one is the final result. When it is set, it is used instead of <see cref="Execute"/>. Maps to an async-iterable
    /// <c>execute</c>.
    /// </summary>
    public Func<
        OpenAIApplyPatchInput,
        ToolExecutionOptions,
        IAsyncEnumerable<OpenAIApplyPatchOutput>
    >? ExecuteStream { get; set; }

    /// <summary>When true, a call needs approval before it runs. Maps to <c>needsApproval: true</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public bool NeedsApproval { get; set; }

    /// <summary>Decides for each call whether it needs approval. Used instead of <see cref="NeedsApproval"/>. Maps to the function form of <c>needsApproval</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public Func<
        OpenAIApplyPatchInput,
        ToolNeedsApprovalOptions,
        Task<bool>
    >? NeedsApprovalFunction { get; set; }
}

/// <summary>Options of <see cref="OpenAITools.LocalShell"/>.</summary>
public sealed class OpenAILocalShellToolOptions
{
    /// <summary>Runs the command of a call and returns its output. Maps to <c>execute</c>.</summary>
    public Func<
        OpenAILocalShellInput,
        ToolExecutionOptions,
        Task<OpenAILocalShellOutput>
    >? Execute { get; set; }

    /// <summary>
    /// Like <see cref="Execute"/>, but streams its outputs. <c>streamText</c> emits each one as a preliminary tool result, and the
    /// last one is the final result. When it is set, it is used instead of <see cref="Execute"/>. Maps to an async-iterable
    /// <c>execute</c>.
    /// </summary>
    public Func<
        OpenAILocalShellInput,
        ToolExecutionOptions,
        IAsyncEnumerable<OpenAILocalShellOutput>
    >? ExecuteStream { get; set; }

    /// <summary>When true, a call needs approval before it runs. Maps to <c>needsApproval: true</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public bool NeedsApproval { get; set; }

    /// <summary>Decides for each call whether it needs approval. Used instead of <see cref="NeedsApproval"/>. Maps to the function form of <c>needsApproval</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public Func<
        OpenAILocalShellInput,
        ToolNeedsApprovalOptions,
        Task<bool>
    >? NeedsApprovalFunction { get; set; }
}

/// <summary>Options of <see cref="OpenAITools.Computer"/>.</summary>
public sealed class OpenAIComputerToolOptions
{
    /// <summary>Runs the actions of a call and returns a screenshot. Maps to <c>execute</c>.</summary>
    public Func<
        OpenAIComputerInput,
        ToolExecutionOptions,
        Task<OpenAIComputerOutput>
    >? Execute { get; set; }

    /// <summary>
    /// Like <see cref="Execute"/>, but streams its outputs. <c>streamText</c> emits each one as a preliminary tool result, and the
    /// last one is the final result. When it is set, it is used instead of <see cref="Execute"/>. Maps to an async-iterable
    /// <c>execute</c>.
    /// </summary>
    public Func<
        OpenAIComputerInput,
        ToolExecutionOptions,
        IAsyncEnumerable<OpenAIComputerOutput>
    >? ExecuteStream { get; set; }

    /// <summary>When true, a call needs approval before it runs. Maps to <c>needsApproval: true</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public bool NeedsApproval { get; set; }

    /// <summary>Decides for each call whether it needs approval. Used instead of <see cref="NeedsApproval"/>. Maps to the function form of <c>needsApproval</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public Func<
        OpenAIComputerInput,
        ToolNeedsApprovalOptions,
        Task<bool>
    >? NeedsApprovalFunction { get; set; }
}

/// <summary>Options of <see cref="OpenAITools.CustomTool"/>.</summary>
public sealed class OpenAICustomToolOptions
{
    /// <summary>The tool name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Description of the tool.</summary>
    public string? Description { get; set; }

    /// <summary>
    /// The format of the input: <see cref="OpenAIResponsesCustomToolFormat.Text"/> or
    /// <see cref="OpenAIResponsesCustomToolFormat.Grammar"/>. Without it the input is unconstrained text. Maps to <c>format</c>.
    /// </summary>
    public OpenAIResponsesCustomToolFormat? Format { get; set; }

    /// <summary>Whether the model can continue generating after calling this tool without waiting for its result. Maps to <c>async</c>.</summary>
    public bool? Async { get; set; }

    /// <summary>Runs a call with the raw string input and returns its output. Maps to <c>execute</c>.</summary>
    public Func<string, ToolExecutionOptions, Task<string>>? Execute { get; set; }

    /// <summary>
    /// Like <see cref="Execute"/>, but streams its outputs. <c>streamText</c> emits each one as a preliminary tool result, and the
    /// last one is the final result. When it is set, it is used instead of <see cref="Execute"/>. Maps to an async-iterable
    /// <c>execute</c>.
    /// </summary>
    public Func<string, ToolExecutionOptions, IAsyncEnumerable<string>>? ExecuteStream { get; set; }

    /// <summary>When true, a call needs approval before it runs. Maps to <c>needsApproval: true</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public bool NeedsApproval { get; set; }

    /// <summary>Decides for each call whether it needs approval. Used instead of <see cref="NeedsApproval"/>. Maps to the function form of <c>needsApproval</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public Func<string, ToolNeedsApprovalOptions, Task<bool>>? NeedsApprovalFunction { get; set; }
}

/// <summary>Options of <see cref="OpenAITools.ToolSearch"/>.</summary>
public sealed class OpenAIToolSearchToolOptions
{
    /// <summary>Where the search runs: <c>server</c> or <c>client</c>.</summary>
    public string? Execution { get; set; }

    /// <summary>Description of the tool.</summary>
    public string? Description { get; set; }

    /// <summary>JSON schema of the search arguments.</summary>
    public JsonObject? Parameters { get; set; }

    /// <summary>Looks up the tools of a client-executed search (<see cref="Execution"/> is <c>client</c>). Maps to <c>execute</c>.</summary>
    public Func<
        OpenAIToolSearchInput,
        ToolExecutionOptions,
        Task<OpenAIToolSearchOutput>
    >? Execute { get; set; }

    /// <summary>
    /// Like <see cref="Execute"/>, but streams its outputs. <c>streamText</c> emits each one as a preliminary tool result, and the
    /// last one is the final result. When it is set, it is used instead of <see cref="Execute"/>. Maps to an async-iterable
    /// <c>execute</c>.
    /// </summary>
    public Func<
        OpenAIToolSearchInput,
        ToolExecutionOptions,
        IAsyncEnumerable<OpenAIToolSearchOutput>
    >? ExecuteStream { get; set; }

    /// <summary>When true, a call needs approval before it runs. Maps to <c>needsApproval: true</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public bool NeedsApproval { get; set; }

    /// <summary>Decides for each call whether it needs approval. Used instead of <see cref="NeedsApproval"/>. Maps to the function form of <c>needsApproval</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public Func<
        OpenAIToolSearchInput,
        ToolNeedsApprovalOptions,
        Task<bool>
    >? NeedsApprovalFunction { get; set; }
}

/// <summary>Options of <see cref="OpenAITools.WebSearchPreview"/>.</summary>
public sealed class OpenAIWebSearchPreviewToolOptions
{
    /// <summary>Search context size: <c>low</c>, <c>medium</c>, or <c>high</c>.</summary>
    public string? SearchContextSize { get; set; }

    /// <summary>Approximate user location.</summary>
    public OpenAIApproximateLocation? UserLocation { get; set; }
}

/// <summary>
/// Options of <see cref="OpenAITools.Mcp"/>. One of <see cref="ServerUrl"/>, <see cref="ConnectorId"/>, or <see cref="TunnelId"/>
/// must be set. <see cref="TunnelId"/> cannot be combined with <see cref="ServerUrl"/> or <see cref="ConnectorId"/>.
/// </summary>
public sealed class OpenAIMcpToolOptions
{
    /// <summary>A label for this MCP server, used to identify it in tool calls.</summary>
    public string ServerLabel { get; set; } = "";

    /// <summary>Allowed tool names.</summary>
    public IReadOnlyList<string>? AllowedToolNames { get; set; }

    /// <summary>Allow only read-only tools.</summary>
    public bool? AllowedToolsReadOnly { get; set; }

    /// <summary>OAuth access token usable with the remote MCP server or connector (including tunneled servers).</summary>
    public string? Authorization { get; set; }

    /// <summary>Identifier of a service connector.</summary>
    public string? ConnectorId { get; set; }

    /// <summary>HTTP headers to send to the MCP server.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; set; }

    /// <summary>Approval policy: <c>always</c> or <c>never</c>.</summary>
    public string? RequireApproval { get; set; }

    /// <summary>Tool names that never require approval.</summary>
    public IReadOnlyList<string>? NeverRequireApprovalToolNames { get; set; }

    /// <summary>Description of the server.</summary>
    public string? ServerDescription { get; set; }

    /// <summary>URL of the MCP server.</summary>
    public string? ServerUrl { get; set; }

    /// <summary>Identifier for an OpenAI Secure MCP tunnel.</summary>
    public string? TunnelId { get; set; }
}

/// <summary>
/// Factories for the OpenAI provider-defined tools, the port of upstream <c>openaiTools</c>. Each builds the
/// <see cref="Tool"/> that OpenAI Responses maps to a hosted or client tool, with the input and output schemas of the
/// upstream factory.
/// </summary>
public static class OpenAITools
{
    /// <summary>The image generation tool (<c>openai.image_generation</c>).</summary>
    public static Tool ImageGeneration(OpenAIImageGenerationToolOptions? options = null)
    {
        var args = new JsonObject();
        if (options != null)
        {
            Set(args, "action", options.Action);
            Set(args, "background", options.Background);
            Set(args, "inputFidelity", options.InputFidelity);
            if (options.InputImageMaskFileId != null || options.InputImageMaskImageUrl != null)
            {
                var mask = new JsonObject();
                Set(mask, "fileId", options.InputImageMaskFileId);
                Set(mask, "imageUrl", options.InputImageMaskImageUrl);
                args["inputImageMask"] = mask;
            }

            Set(args, "model", options.Model);
            Set(args, "moderation", options.Moderation);
            if (options.OutputCompression is { } compression)
            {
                args["outputCompression"] = compression;
            }

            Set(args, "outputFormat", options.OutputFormat);
            if (options.PartialImages is { } partialImages)
            {
                args["partialImages"] = partialImages;
            }

            Set(args, "quality", options.Quality);
            Set(args, "size", options.Size);
        }

        return ProviderExecuted(
            "openai.image_generation",
            "image_generation",
            args,
            OpenAIToolSchemas.EmptyInput,
            OpenAIToolSchemas.ImageGenerationOutput
        );
    }

    /// <summary>The web search tool (<c>openai.web_search</c>).</summary>
    public static Tool WebSearch(OpenAIWebSearchToolOptions? options = null)
    {
        var args = new JsonObject();
        if (options != null)
        {
            if (options.ExternalWebAccess is { } access)
            {
                args["externalWebAccess"] = access;
            }

            if (options.AllowedDomains != null || options.BlockedDomains != null)
            {
                var filters = new JsonObject();
                SetList(filters, "allowedDomains", options.AllowedDomains);
                SetList(filters, "blockedDomains", options.BlockedDomains);
                args["filters"] = filters;
            }

            if (options.ImageSettings is { } imageSettings)
            {
                var settings = new JsonObject();
                if (imageSettings.Caption is { } caption)
                {
                    settings["caption"] = caption;
                }

                if (imageSettings.MaxResults is { } maxResults)
                {
                    settings["maxResults"] = maxResults;
                }

                args["imageSettings"] = settings;
            }

            SetList(args, "searchContentTypes", options.SearchContentTypes);
            Set(args, "searchContextSize", options.SearchContextSize);
            if (options.UserLocation is { } location)
            {
                var userLocation = new JsonObject { ["type"] = "approximate" };
                Set(userLocation, "country", location.Country);
                Set(userLocation, "city", location.City);
                Set(userLocation, "region", location.Region);
                Set(userLocation, "timezone", location.Timezone);
                args["userLocation"] = userLocation;
            }
        }

        return ProviderExecuted(
            "openai.web_search",
            "web_search",
            args,
            OpenAIToolSchemas.EmptyInput,
            OpenAIToolSchemas.WebSearchOutput
        );
    }

    /// <summary>The MCP tool (<c>openai.mcp</c>).</summary>
    public static Tool Mcp(OpenAIMcpToolOptions options)
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        if (options.ServerUrl == null && options.ConnectorId == null && options.TunnelId == null)
        {
            throw new ArgumentException(
                "One of serverUrl, connectorId, or tunnelId must be provided.",
                nameof(options)
            );
        }

        if (options.TunnelId != null && (options.ServerUrl != null || options.ConnectorId != null))
        {
            throw new ArgumentException(
                "tunnelId cannot be combined with serverUrl or connectorId.",
                nameof(options)
            );
        }

        var args = new JsonObject { ["serverLabel"] = options.ServerLabel };
        if (options.AllowedToolsReadOnly != null)
        {
            var allowed = new JsonObject { ["readOnly"] = options.AllowedToolsReadOnly };
            SetList(allowed, "toolNames", options.AllowedToolNames);
            args["allowedTools"] = allowed;
        }
        else
        {
            SetList(args, "allowedTools", options.AllowedToolNames);
        }

        Set(args, "authorization", options.Authorization);
        Set(args, "connectorId", options.ConnectorId);
        if (options.Headers != null)
        {
            var headers = new JsonObject();
            foreach (var header in options.Headers)
            {
                headers[header.Key] = header.Value;
            }

            args["headers"] = headers;
        }

        if (options.NeverRequireApprovalToolNames != null)
        {
            var never = new JsonObject();
            SetList(never, "toolNames", options.NeverRequireApprovalToolNames);
            args["requireApproval"] = new JsonObject { ["never"] = never };
        }
        else
        {
            Set(args, "requireApproval", options.RequireApproval);
        }

        Set(args, "serverDescription", options.ServerDescription);
        Set(args, "serverUrl", options.ServerUrl);
        Set(args, "tunnelId", options.TunnelId);
        var tool = ProviderExecuted(
            "openai.mcp",
            "mcp",
            args,
            OpenAIToolSchemas.EmptyInput,
            OpenAIToolSchemas.McpOutput
        );
        tool.RedactArgs = toolArgs =>
            RedactOpenAIToolCredentials.RedactOpenAIToolArgs("mcp", toolArgs);
        return tool;
    }

    /// <summary>The local shell tool (<c>openai.local_shell</c>). The application executes it, so the options take the execute callback.</summary>
    public static Tool LocalShell(OpenAILocalShellToolOptions? options = null) =>
        OpenAIClientTools.Build(
            ProviderDefined(
                "openai.local_shell",
                "local_shell",
                new JsonObject(),
                OpenAIToolSchemas.LocalShellInput,
                OpenAIToolSchemas.LocalShellOutput
            ),
            options?.Execute,
            options?.ExecuteStream,
            options?.NeedsApproval ?? false,
            options?.NeedsApprovalFunction
        );

    /// <summary>The apply patch tool (<c>openai.apply_patch</c>). The application executes it, so the options take the execute callback.</summary>
    public static Tool ApplyPatch(OpenAIApplyPatchToolOptions? options = null)
    {
        var tool = Tool.ProviderDefined(
            "openai.apply_patch",
            "apply_patch",
            JsonStrings.SerializeToElement(new JsonObject()),
            OpenAIClientTools.ParseSchema(OpenAIClientTools.ApplyPatchInputSchema)
        );
        tool.OutputSchema = OpenAIClientTools.ParseSchema(OpenAIToolSchemas.ApplyPatchOutput);
        return OpenAIClientTools.Build(
            tool,
            options?.Execute,
            options?.ExecuteStream,
            options?.NeedsApproval ?? false,
            options?.NeedsApprovalFunction
        );
    }

    /// <summary>The computer tool (<c>openai.computer</c>). The application executes it, so the options take the execute callback.</summary>
    public static Tool Computer(OpenAIComputerToolOptions? options = null) =>
        OpenAIClientTools.Build(
            ProviderDefined(
                "openai.computer",
                "computer",
                new JsonObject(),
                OpenAIToolSchemas.ComputerInput,
                OpenAIToolSchemas.ComputerOutput
            ),
            options?.Execute,
            options?.ExecuteStream,
            options?.NeedsApproval ?? false,
            options?.NeedsApprovalFunction
        );

    /// <summary>The file search tool (<c>openai.file_search</c>).</summary>
    public static Tool FileSearch(OpenAIFileSearchToolOptions options)
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var args = new JsonObject();
        SetList(args, "vectorStoreIds", options.VectorStoreIds);
        if (options.MaxNumResults is { } max)
        {
            args["maxNumResults"] = max;
        }

        if (options.Ranker != null || options.ScoreThreshold != null)
        {
            var ranking = new JsonObject();
            Set(ranking, "ranker", options.Ranker);
            if (options.ScoreThreshold is { } threshold)
            {
                ranking["scoreThreshold"] = threshold;
            }

            args["ranking"] = ranking;
        }

        if (options.Filters != null)
        {
            args["filters"] = FilterToJson(options.Filters);
        }

        return ProviderExecuted(
            "openai.file_search",
            "file_search",
            args,
            OpenAIToolSchemas.EmptyInput,
            OpenAIToolSchemas.FileSearchOutput
        );
    }

    /// <summary>The code interpreter tool (<c>openai.code_interpreter</c>).</summary>
    public static Tool CodeInterpreter(OpenAICodeInterpreterToolOptions? options = null)
    {
        var args = new JsonObject();
        if (options?.ContainerId != null)
        {
            args["container"] = options.ContainerId;
        }
        else if (
            options?.FileIds != null
            || options?.MemoryLimit != null
            || options?.NetworkDisabled == true
            || options?.AllowedDomains != null
        )
        {
            var container = new JsonObject();
            SetList(container, "fileIds", options.FileIds);
            Set(container, "memoryLimit", options.MemoryLimit);
            SetNetworkPolicy(
                container,
                options.NetworkDisabled,
                options.AllowedDomains,
                options.DomainSecrets
            );
            args["container"] = container;
        }

        var tool = ProviderExecuted(
            "openai.code_interpreter",
            "code_interpreter",
            args,
            OpenAIToolSchemas.CodeInterpreterInput,
            OpenAIToolSchemas.CodeInterpreterOutput
        );
        tool.RedactArgs = toolArgs =>
            RedactOpenAIToolCredentials.RedactOpenAIToolArgs("code_interpreter", toolArgs);
        return tool;
    }

    /// <summary>The shell tool (<c>openai.shell</c>). A local call is executed by the application, so the options take the execute callback.</summary>
    public static Tool Shell(OpenAIShellToolOptions? options = null)
    {
        var args = new JsonObject();
        if (options?.Environment is { } environment)
        {
            var mapped = new JsonObject { ["type"] = environment.Type };
            Set(mapped, "containerId", environment.ContainerId);
            SetList(mapped, "fileIds", environment.FileIds);
            Set(mapped, "memoryLimit", environment.MemoryLimit);
            SetNetworkPolicy(
                mapped,
                environment.NetworkDisabled,
                environment.AllowedDomains,
                environment.DomainSecrets
            );

            if (environment.Skills != null)
            {
                var skills = new JsonArray();
                foreach (var skill in environment.Skills)
                {
                    skills.Add(
                        new JsonObject
                        {
                            ["name"] = skill.Name,
                            ["description"] = skill.Description,
                            ["path"] = skill.Path,
                        }
                    );
                }

                mapped["skills"] = skills;
            }

            if (environment.ContainerSkills != null)
            {
                var containerSkills = new JsonArray();
                foreach (var skill in environment.ContainerSkills)
                {
                    containerSkills.Add(MapContainerSkill(skill));
                }

                mapped["skills"] = containerSkills;
            }

            args["environment"] = mapped;
        }

        var tool = Tool.ProviderDefined(
            "openai.shell",
            "shell",
            JsonStrings.SerializeToElement(args),
            OpenAIClientTools.ParseSchema(OpenAIClientTools.ShellInputSchema)
        );
        tool.OutputSchema = OpenAIClientTools.ParseSchema(OpenAIToolSchemas.ShellOutput);
        tool.RedactArgs = toolArgs =>
            RedactOpenAIToolCredentials.RedactOpenAIToolArgs("shell", toolArgs);
        return OpenAIClientTools.Build(
            tool,
            options?.Execute,
            options?.ExecuteStream,
            options?.NeedsApproval ?? false,
            options?.NeedsApprovalFunction
        );
    }

    /// <summary>A custom tool (<c>openai.custom</c>) with the name given in <paramref name="options"/>.</summary>
    public static Tool CustomTool(OpenAICustomToolOptions options)
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var args = new JsonObject();
        Set(args, "description", options.Description);
        if (options.Format != null)
        {
            args["format"] = options.Format.ToJson();
        }

        if (options.Async is { } isAsync)
        {
            args["async"] = isAsync;
        }

        var tool = Tool.ProviderDefined(
            "openai.custom",
            options.Name,
            JsonStrings.SerializeToElement(args),
            OpenAIClientTools.ParseSchema(OpenAIToolSchemas.CustomInput)
        );
        return OpenAIClientTools.Build(
            tool,
            options.Execute,
            options.ExecuteStream,
            options.NeedsApproval,
            options.NeedsApprovalFunction
        );
    }

    /// <summary>The tool search tool (<c>openai.tool_search</c>).</summary>
    public static Tool ToolSearch(OpenAIToolSearchToolOptions? options = null)
    {
        var args = new JsonObject();
        Set(args, "execution", options?.Execution);
        Set(args, "description", options?.Description);
        if (options?.Parameters != null)
        {
            args["parameters"] = options.Parameters.DeepClone();
        }

        var tool = ProviderDefined(
            "openai.tool_search",
            "tool_search",
            args,
            OpenAIToolSchemas.ToolSearchInput,
            OpenAIToolSchemas.ToolSearchOutput
        );
        return OpenAIClientTools.Build(
            tool,
            options?.Execute,
            options?.ExecuteStream,
            options?.NeedsApproval ?? false,
            options?.NeedsApprovalFunction
        );
    }

    /// <summary>
    /// The video read tool (<c>openai.video_read</c>). It lets <c>gpt-6.3-astra</c> inspect video files agentically in the
    /// Responses API, either through OpenAI-hosted reads (<c>server</c>, the default) or client-side reads (<c>client</c>),
    /// which the application fulfills with <see cref="OpenAIVideoReadToolOptions.Execute"/>.
    /// </summary>
    public static Tool VideoRead(OpenAIVideoReadToolOptions? options = null)
    {
        var args = new JsonObject();
        Set(args, "execution", options?.Execution);
        var tool = Tool.ProviderDefined(
            "openai.video_read",
            "video_read",
            JsonStrings.SerializeToElement(args),
            OpenAIClientTools.ParseSchema(OpenAIVideoRead.InputSchema)
        );
        tool.OutputSchema = OpenAIClientTools.ParseSchema(OpenAIVideoRead.OutputSchema);
        return OpenAIClientTools.Build(
            tool,
            options?.Execute,
            options?.ExecuteStream,
            options?.NeedsApproval ?? false,
            options?.NeedsApprovalFunction
        );
    }

    /// <summary>The web search preview tool (<c>openai.web_search_preview</c>).</summary>
    public static Tool WebSearchPreview(OpenAIWebSearchPreviewToolOptions? options = null)
    {
        var args = new JsonObject();
        Set(args, "searchContextSize", options?.SearchContextSize);
        if (options?.UserLocation is { } location)
        {
            var userLocation = new JsonObject { ["type"] = "approximate" };
            Set(userLocation, "country", location.Country);
            Set(userLocation, "city", location.City);
            Set(userLocation, "region", location.Region);
            Set(userLocation, "timezone", location.Timezone);
            args["userLocation"] = userLocation;
        }

        return ProviderExecuted(
            "openai.web_search_preview",
            "web_search_preview",
            args,
            OpenAIToolSchemas.EmptyInput,
            OpenAIToolSchemas.WebSearchPreviewOutput
        );
    }

    /// <summary>The programmatic tool calling tool (<c>openai.programmatic_tool_calling</c>).</summary>
    public static Tool ProgrammaticToolCalling()
    {
        var tool = ProviderExecuted(
            "openai.programmatic_tool_calling",
            "programmatic_tool_calling",
            new JsonObject(),
            OpenAIToolSchemas.ProgrammaticToolCallingInput,
            OpenAIToolSchemas.ProgrammaticToolCallingOutput
        );
        tool.SupportsDeferredResults = true;
        return ToolCallerUtils.ToolCaller(
            tool,
            ToolCallerDefinition.CreateProvider(AllowProgrammaticCaller)
        );
    }

    private static JsonObject MapContainerSkill(OpenAIShellContainerSkill skill)
    {
        switch (skill)
        {
            case OpenAIShellSkillReference reference:
                var providerReference = new JsonObject();
                foreach (var entry in reference.ProviderReference)
                {
                    providerReference[entry.Key] = entry.Value;
                }

                var mappedReference = new JsonObject
                {
                    ["type"] = "skillReference",
                    ["providerReference"] = providerReference,
                };
                Set(mappedReference, "version", reference.Version);
                return mappedReference;
            case OpenAIShellInlineSkill inline:
                return new JsonObject
                {
                    ["type"] = "inline",
                    ["name"] = inline.Name,
                    ["description"] = inline.Description,
                    ["source"] = new JsonObject
                    {
                        ["type"] = "base64",
                        ["mediaType"] = "application/zip",
                        ["data"] = inline.Data,
                    },
                };
            default:
                throw new ArgumentException("Unsupported shell container skill.", nameof(skill));
        }
    }

    private static JsonObject FilterToJson(OpenAIFileSearchFilter filter)
    {
        var result = new JsonObject { ["type"] = filter.Type };
        if (filter.Filters != null)
        {
            var nested = new JsonArray();
            foreach (var child in filter.Filters)
            {
                nested.Add(FilterToJson(child));
            }

            result["filters"] = nested;
            return result;
        }

        Set(result, "key", filter.Key);
        if (filter.StringValues != null)
        {
            SetList(result, "value", filter.StringValues);
        }
        else if (filter.StringValue != null)
        {
            result["value"] = filter.StringValue;
        }
        else if (filter.NumberValue is { } number)
        {
            result["value"] = number;
        }
        else if (filter.BooleanValue is { } boolean)
        {
            result["value"] = boolean;
        }

        return result;
    }

    private static void SetNetworkPolicy(
        JsonObject target,
        bool disabled,
        IReadOnlyList<string>? allowedDomains,
        IReadOnlyList<OpenAIShellDomainSecret>? domainSecrets
    )
    {
        if (disabled)
        {
            target["networkPolicy"] = new JsonObject { ["type"] = "disabled" };
        }
        else if (allowedDomains != null)
        {
            var policy = new JsonObject { ["type"] = "allowlist" };
            SetList(policy, "allowedDomains", allowedDomains);
            if (domainSecrets != null)
            {
                var secrets = new JsonArray();
                foreach (var secret in domainSecrets)
                {
                    secrets.Add(
                        new JsonObject
                        {
                            ["domain"] = secret.Domain,
                            ["name"] = secret.Name,
                            ["value"] = secret.Value,
                        }
                    );
                }

                policy["domainSecrets"] = secrets;
            }

            target["networkPolicy"] = policy;
        }
    }

    // Maps to the `prepareProviderOptions` of the `programmaticToolCalling` tool caller.
    private static JsonElement AllowProgrammaticCaller(JsonElement? providerOptions)
    {
        var options = providerOptions is { ValueKind: JsonValueKind.Object } element
            ? JsonObject.Create(element)!
            : new JsonObject();
        var openai = options["openai"] as JsonObject;
        if (openai == null)
        {
            openai = new JsonObject();
            options["openai"] = openai;
        }

        var callers = new List<string>();
        if (openai["allowedCallers"] is JsonArray allowed)
        {
            foreach (var caller in allowed)
            {
                callers.Add(caller!.GetValue<string>());
            }
        }

        callers.Add("programmatic");
        SetList(openai, "allowedCallers", callers.Distinct(StringComparer.Ordinal).ToList());
        return JsonStrings.SerializeToElement(options);
    }

    // Maps to `createProviderDefinedToolFactoryWithOutputSchema`.
    private static Tool ProviderDefined(
        string id,
        string name,
        JsonObject args,
        string inputSchema,
        string outputSchema
    )
    {
        var tool = Tool.ProviderDefined(
            id,
            name,
            JsonStrings.SerializeToElement(args),
            OpenAIClientTools.ParseSchema(inputSchema)
        );
        tool.OutputSchema = OpenAIClientTools.ParseSchema(outputSchema);
        return tool;
    }

    // Maps to `createProviderExecutedToolFactory`.
    private static Tool ProviderExecuted(
        string id,
        string name,
        JsonObject args,
        string inputSchema,
        string outputSchema
    )
    {
        var tool = ProviderDefined(id, name, args, inputSchema, outputSchema);
        tool.IsProviderExecuted = true;
        return tool;
    }

    private static void Set(JsonObject target, string name, string? value)
    {
        if (value != null)
        {
            target[name] = value;
        }
    }

    private static void SetList(JsonObject target, string name, IReadOnlyList<string>? values)
    {
        if (values == null)
        {
            return;
        }

        var array = new JsonArray();
        foreach (var value in values)
        {
            array.Add(value);
        }

        target[name] = array;
    }
}
