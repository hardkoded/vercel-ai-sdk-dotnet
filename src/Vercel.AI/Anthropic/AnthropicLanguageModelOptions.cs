// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Anthropic;

/// <summary>Whether a request creates or continues a server-side message thread. Maps to <c>thread.type</c>.</summary>
public enum AnthropicThreadType
{
    /// <summary><c>create</c>.</summary>
    Create,

    /// <summary><c>continue</c>.</summary>
    Continue,
}

/// <summary>How structured outputs are generated. Maps to the <c>structuredOutputMode</c> enum.</summary>
public enum AnthropicStructuredOutputMode
{
    /// <summary><c>outputFormat</c>: uses the <c>output_config.format</c> parameter.</summary>
    OutputFormat,

    /// <summary><c>jsonTool</c>: uses a special <c>json</c> tool.</summary>
    JsonTool,

    /// <summary><c>auto</c>: uses <c>outputFormat</c> when supported, otherwise <c>jsonTool</c> (the default).</summary>
    Auto,
}

/// <summary>Whether thinking content is included in the response. Maps to the <c>thinking.display</c> enum.</summary>
public enum AnthropicThinkingDisplay
{
    /// <summary><c>omitted</c>: thinking blocks are present but their text is empty.</summary>
    Omitted,

    /// <summary>
    /// <c>summarized</c>: thinking content is returned. Opus and Sonnet 5.6 return each summary at the end of its block.
    /// </summary>
    Summarized,

    /// <summary><c>updates</c>: thinking updates are returned between tool calls.</summary>
    Updates,

    /// <summary><c>titles</c>: streams short titles and estimated token counts on Opus and Sonnet 5.6.</summary>
    Titles,
}

/// <summary>What happens when a thinking block does not match the existing prefix. Maps to the <c>blockBinding.prefixMismatchBehavior</c> enum.</summary>
public enum AnthropicPrefixMismatchBehavior
{
    /// <summary><c>error</c>.</summary>
    Error,

    /// <summary><c>drop_block</c>.</summary>
    DropBlock,
}

/// <summary>Lifetime of a cache breakpoint. Maps to the <c>cacheControl.ttl</c> enum.</summary>
public enum AnthropicCacheTtl
{
    /// <summary><c>5m</c>, the default.</summary>
    Minutes5,

    /// <summary><c>1h</c>.</summary>
    Hour1,
}

/// <summary>Kind of an Agent Skill. Maps to the <c>container.skills[].type</c> enum.</summary>
public enum AnthropicSkillType
{
    /// <summary><c>anthropic</c>.</summary>
    Anthropic,

    /// <summary><c>custom</c>.</summary>
    Custom,
}

/// <summary>How much effort the model spends on thinking, text responses and tool calls. Maps to the <c>effort</c> enum.</summary>
public enum AnthropicEffort
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>xhigh</c>.</summary>
    Xhigh,

    /// <summary><c>max</c>.</summary>
    Max,
}

/// <summary>Inference speed. Maps to the <c>speed</c> enum.</summary>
public enum AnthropicSpeed
{
    /// <summary><c>fast</c>.</summary>
    Fast,

    /// <summary><c>standard</c>.</summary>
    Standard,
}

/// <summary>Request admission tier. Maps to the <c>serviceTier</c> enum.</summary>
public enum AnthropicServiceTier
{
    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>standard_only</c>.</summary>
    StandardOnly,

    /// <summary><c>standard</c>. MiniMax.</summary>
    Standard,

    /// <summary><c>priority</c>. MiniMax.</summary>
    Priority,
}

/// <summary>Where model inference runs. Maps to the <c>inferenceGeo</c> enum.</summary>
public enum AnthropicInferenceGeo
{
    /// <summary><c>us</c>: US-based infrastructure only.</summary>
    Us,

    /// <summary><c>global</c>: any available geography (the default).</summary>
    Global,
}

/// <summary>Trigger metric of a context management edit. Maps to the <c>trigger.type</c> enum.</summary>
public enum AnthropicContextTriggerType
{
    /// <summary><c>input_tokens</c>.</summary>
    InputTokens,

    /// <summary><c>tool_uses</c>.</summary>
    ToolUses,
}

/// <summary>A short-lived server-side message thread. Maps to the <c>thread</c> option.</summary>
public sealed class AnthropicThread
{
    /// <summary>Whether to create or continue a thread. On continuation, the messages hold only the new messages.</summary>
    public AnthropicThreadType Type { get; set; }

    /// <summary>The id of the message to continue from. Required for <see cref="AnthropicThreadType.Continue"/>.</summary>
    public string? PreviousMessageId { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = ProviderOptionsJson.Lower(Type) };
        if (Type == AnthropicThreadType.Continue)
        {
            json["previousMessageId"] = string.IsNullOrEmpty(PreviousMessageId)
                ? throw new InvalidArgumentException(
                    "providerOptions",
                    "thread",
                    "previousMessageId is required to continue a thread."
                )
                : PreviousMessageId;
        }

        return json;
    }
}

/// <summary>How thinking blocks are bound to an existing thinking prefix. Maps to the <c>thinking.blockBinding</c> object.</summary>
public sealed class AnthropicBlockBinding
{
    /// <summary>
    /// What happens when a thinking block does not match the prefix. A new instance holds <c>Error</c>, so set
    /// <c>DropBlock</c> to keep recovery. Omit the whole block binding to get the model's default.
    /// </summary>
    public AnthropicPrefixMismatchBehavior PrefixMismatchBehavior { get; set; }

    internal JsonObject ToJson() =>
        new() { ["prefixMismatchBehavior"] = ProviderOptionsJson.Lower(PrefixMismatchBehavior) };
}

/// <summary>Configuration of Claude's extended thinking. Maps to the <c>thinking</c> union of <c>AnthropicLanguageModelOptions</c>.</summary>
public abstract class AnthropicThinkingOption
{
    internal AnthropicThinkingOption() { }

    internal abstract JsonObject ToJson();
}

/// <summary>Adaptive thinking, for Sonnet 4.6, Opus 4.6 and newer models. Maps to the <c>{ type: 'adaptive' }</c> member.</summary>
public sealed class AnthropicAdaptiveThinking : AnthropicThinkingOption
{
    /// <summary>Whether thinking content is included in the response.</summary>
    public AnthropicThinkingDisplay? Display { get; set; }

    /// <summary>
    /// How thinking blocks are bound to an existing thinking prefix. Defaults to <c>drop_block</c> on Opus and
    /// Sonnet 5.6. The provider adds the required beta.
    /// </summary>
    public AnthropicBlockBinding? BlockBinding { get; set; }

    internal override JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "adaptive" };
        if (Display is { } display)
        {
            json["display"] = ProviderOptionsJson.Lower(display);
        }

        if (BlockBinding is { } blockBinding)
        {
            json["blockBinding"] = blockBinding.ToJson();
        }

        return json;
    }
}

/// <summary>Extended thinking with a token budget, for models before Opus 4.6. Maps to the <c>{ type: 'enabled' }</c> member.</summary>
public sealed class AnthropicEnabledThinking : AnthropicThinkingOption
{
    /// <summary>The thinking token budget, at least 1,024. It counts towards <c>max_tokens</c>.</summary>
    public double? BudgetTokens { get; set; }

    internal override JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "enabled" };
        if (BudgetTokens is { } budgetTokens)
        {
            json["budgetTokens"] = ProviderOptionsJson.Number(budgetTokens);
        }

        return json;
    }
}

/// <summary>Disables thinking. Maps to the <c>{ type: 'disabled' }</c> member.</summary>
public sealed class AnthropicDisabledThinking : AnthropicThinkingOption
{
    internal override JsonObject ToJson() => new() { ["type"] = "disabled" };
}

/// <summary>
/// No upfront thinking, but progress notes between tool calls, for <c>claude-sonnet-5-5</c>. Maps to the
/// <c>{ type: 'between_tools' }</c> member.
/// </summary>
public sealed class AnthropicBetweenToolsThinking : AnthropicThinkingOption
{
    internal override JsonObject ToJson() => new() { ["type"] = "between_tools" };
}

/// <summary>Controls only how thinking blocks are bound to an existing thinking prefix. Maps to the <c>{ blockBinding }</c> member of <c>thinking</c>.</summary>
public sealed class AnthropicBlockBindingThinking : AnthropicThinkingOption
{
    /// <summary>How thinking blocks are bound to an existing thinking prefix.</summary>
    public AnthropicBlockBinding BlockBinding { get; set; } = new();

    internal override JsonObject ToJson() => new() { ["blockBinding"] = BlockBinding.ToJson() };
}

/// <summary>A cache breakpoint. Maps to the <c>cacheControl</c> option of <c>AnthropicLanguageModelOptions</c>.</summary>
public sealed class AnthropicCacheControl
{
    /// <summary>The lifetime of the breakpoint. The default is five minutes.</summary>
    public AnthropicCacheTtl? Ttl { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "ephemeral" };
        if (Ttl is { } ttl)
        {
            json["ttl"] = ttl == AnthropicCacheTtl.Minutes5 ? "5m" : "1h";
        }

        return json;
    }
}

/// <summary>Tool settings of an MCP server. Maps to <c>mcpServers[].toolConfiguration</c>.</summary>
public sealed class AnthropicMcpToolConfiguration
{
    /// <summary>Whether the tools of the server are enabled.</summary>
    public bool? Enabled { get; set; }

    /// <summary>The tools the model may call.</summary>
    public IReadOnlyList<string>? AllowedTools { get; set; }
}

/// <summary>An MCP server to use in a request. Maps to an entry of <c>mcpServers</c>.</summary>
public sealed class AnthropicMcpServer
{
    /// <summary>The name of the server.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The URL of the server.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>The token that authorizes calls to the server.</summary>
    public string? AuthorizationToken { get; set; }

    /// <summary>The tool settings of the server.</summary>
    public AnthropicMcpToolConfiguration? ToolConfiguration { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject
        {
            ["type"] = "url",
            ["name"] = Name,
            ["url"] = Url,
        };
        ProviderOptionsJson.Set(json, "authorizationToken", AuthorizationToken);
        if (ToolConfiguration is { } configuration)
        {
            var node = new JsonObject();
            if (configuration.Enabled is { } enabled)
            {
                node["enabled"] = enabled;
            }

            if (configuration.AllowedTools is { } allowedTools)
            {
                node["allowedTools"] = ProviderOptionsJson.Strings(allowedTools);
            }

            json["toolConfiguration"] = node;
        }

        return json;
    }
}

/// <summary>An Agent Skill of a container. Maps to an entry of <c>container.skills</c>.</summary>
public sealed class AnthropicContainerSkill
{
    /// <summary>Whether the skill is provided by Anthropic or custom.</summary>
    public AnthropicSkillType Type { get; set; }

    /// <summary>The id of an Anthropic skill, such as <c>pptx</c>. Required for <see cref="AnthropicSkillType.Anthropic"/>.</summary>
    public string? SkillId { get; set; }

    /// <summary>The provider references of a custom skill. Required for <see cref="AnthropicSkillType.Custom"/>.</summary>
    public IReadOnlyDictionary<string, string>? ProviderReference { get; set; }

    /// <summary>The version of the skill.</summary>
    public string? Version { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = ProviderOptionsJson.Lower(Type) };
        if (Type == AnthropicSkillType.Anthropic)
        {
            json["skillId"] = SkillId
                ?? throw Invalid("skillId is required for an anthropic skill.");
        }
        else
        {
            json["providerReference"] = ProviderOptionsJson.StringMap(
                ProviderReference
                    ?? throw Invalid("providerReference is required for a custom skill.")
            );
        }

        ProviderOptionsJson.Set(json, "version", Version);
        return json;
    }

    private static InvalidArgumentException Invalid(string message) =>
        new("providerOptions", "container.skills", message);
}

/// <summary>The code execution container of a request. Maps to the <c>container</c> option of <c>AnthropicLanguageModelOptions</c>.</summary>
public sealed class AnthropicContainerOptions
{
    /// <summary>The id of an existing container to reuse.</summary>
    public string? Id { get; set; }

    /// <summary>The Agent Skills to load. They require the code execution tool.</summary>
    public IReadOnlyList<AnthropicContainerSkill>? Skills { get; set; }
}

/// <summary>A token budget for agentic turns. Advisory only. Maps to the <c>taskBudget</c> option.</summary>
public sealed class AnthropicTaskBudget
{
    /// <summary>The total token budget of the task, at least 20,000.</summary>
    public int Total { get; set; }

    /// <summary>The tokens that remain of the budget.</summary>
    public int? Remaining { get; set; }
}

/// <summary>An explicit fallback model of <see cref="AnthropicFallbacks"/>. Maps to an entry of the <c>fallbacks</c> array.</summary>
public sealed class AnthropicFallbackModel
{
    /// <summary>The model of the fallback attempt.</summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>Overrides <c>max_tokens</c> for the attempt.</summary>
    public int? MaxTokens { get; set; }

    /// <summary>Overrides <c>thinking</c> for the attempt.</summary>
    public AnthropicThinkingOption? Thinking { get; set; }

    /// <summary>Overrides <c>speed</c> for the attempt. It requires the speed beta.</summary>
    public AnthropicSpeed? Speed { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject { ["model"] = Model };
        if (MaxTokens is { } maxTokens)
        {
            json["max_tokens"] = maxTokens;
        }

        if (Thinking is { } thinking)
        {
            json["thinking"] = thinking.ToJson();
        }

        if (Speed is { } speed)
        {
            json["speed"] = ProviderOptionsJson.Lower(speed);
        }

        return json;
    }
}

/// <summary>
/// Server-side fallback configuration: when the safety classifiers of the primary model block a turn, the API retries
/// it on a fallback model. Maps to the <c>fallbacks</c> option. Set either <see cref="UseDefault"/> or <see cref="Models"/>.
/// </summary>
public sealed class AnthropicFallbacks
{
    /// <summary>Lets the API route the retry to the fallback model that Anthropic recommends (<c>'default'</c>).</summary>
    public bool UseDefault { get; set; }

    /// <summary>An explicit fallback chain.</summary>
    public IReadOnlyList<AnthropicFallbackModel>? Models { get; set; }

    internal JsonNode ToJson()
    {
        if (UseDefault == (Models is not null))
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "fallbacks",
                "Set either UseDefault or Models."
            );
        }

        return UseDefault ? "default" : ProviderOptionsJson.Array(Models!, model => model.ToJson());
    }
}

/// <summary>A server-side safeguard that classifies every <c>tool_use</c> block for dangerous actions. Maps to an entry of <c>safeguards</c> with the type <c>dangerous_tool_use</c>.</summary>
public sealed class AnthropicDangerousToolUseSafeguard
{
    /// <summary>Context that the API passes through as <c>classifier_context</c>.</summary>
    public IReadOnlyDictionary<string, string>? ClassifierContext { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "dangerous_tool_use" };
        if (ClassifierContext is { } context)
        {
            json["classifierContext"] = ProviderOptionsJson.StringMap(context);
        }

        return json;
    }
}

/// <summary>An on-demand summary of the conversation. Maps to the <c>compaction</c> option.</summary>
public sealed class AnthropicCompaction
{
    /// <summary>Instructions for the summary.</summary>
    public string? Instructions { get; set; }
}

/// <summary>A trigger of a context management edit. Maps to the <c>trigger</c> object.</summary>
public sealed class AnthropicContextTrigger
{
    /// <summary>The metric that triggers the edit.</summary>
    public AnthropicContextTriggerType Type { get; set; }

    /// <summary>The value of the metric.</summary>
    public double Value { get; set; }

    internal JsonObject ToJson() =>
        new()
        {
            ["type"] = ProviderOptionsJson.Lower(Type),
            ["value"] = ProviderOptionsJson.Number(Value),
        };
}

/// <summary>An edit of the context of a request. Maps to an entry of <c>contextManagement.edits</c>.</summary>
public abstract class AnthropicContextEdit
{
    internal AnthropicContextEdit() { }

    internal abstract JsonObject ToJson();
}

/// <summary>Clears old tool uses. Maps to the <c>clear_tool_uses_20250919</c> edit.</summary>
public sealed class AnthropicClearToolUsesEdit : AnthropicContextEdit
{
    /// <summary>When to clear.</summary>
    public AnthropicContextTrigger? Trigger { get; set; }

    /// <summary>The number of most recent tool uses to keep.</summary>
    public double? Keep { get; set; }

    /// <summary>The input tokens that clearing must free at least.</summary>
    public double? ClearAtLeast { get; set; }

    /// <summary>Whether to clear the inputs of the tool uses as well.</summary>
    public bool? ClearToolInputs { get; set; }

    /// <summary>Tools whose uses are never cleared.</summary>
    public IReadOnlyList<string>? ExcludeTools { get; set; }

    internal override JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "clear_tool_uses_20250919" };
        if (Trigger is { } trigger)
        {
            json["trigger"] = trigger.ToJson();
        }

        if (Keep is { } keep)
        {
            json["keep"] = new JsonObject
            {
                ["type"] = "tool_uses",
                ["value"] = ProviderOptionsJson.Number(keep),
            };
        }

        if (ClearAtLeast is { } clearAtLeast)
        {
            json["clearAtLeast"] = new JsonObject
            {
                ["type"] = "input_tokens",
                ["value"] = ProviderOptionsJson.Number(clearAtLeast),
            };
        }

        if (ClearToolInputs is { } clearToolInputs)
        {
            json["clearToolInputs"] = clearToolInputs;
        }

        if (ExcludeTools is { } excludeTools)
        {
            json["excludeTools"] = ProviderOptionsJson.Strings(excludeTools);
        }

        return json;
    }
}

/// <summary>Clears old thinking blocks. Maps to the <c>clear_thinking_20251015</c> edit.</summary>
public sealed class AnthropicClearThinkingEdit : AnthropicContextEdit
{
    /// <summary>Keeps all thinking blocks. Set either this or <see cref="KeepThinkingTurns"/>.</summary>
    public bool KeepAll { get; set; }

    /// <summary>The number of most recent thinking turns to keep.</summary>
    public double? KeepThinkingTurns { get; set; }

    internal override JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "clear_thinking_20251015" };
        if (KeepAll && KeepThinkingTurns is not null)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "contextManagement",
                "Set either KeepAll or KeepThinkingTurns."
            );
        }

        if (KeepAll)
        {
            json["keep"] = "all";
        }
        else if (KeepThinkingTurns is { } turns)
        {
            json["keep"] = new JsonObject
            {
                ["type"] = "thinking_turns",
                ["value"] = ProviderOptionsJson.Number(turns),
            };
        }

        return json;
    }
}

/// <summary>Compacts the conversation. Maps to the <c>compact_20260112</c> edit.</summary>
public sealed class AnthropicCompactEdit : AnthropicContextEdit
{
    /// <summary>The input token count from which the conversation is compacted.</summary>
    public double? TriggerInputTokens { get; set; }

    /// <summary>Whether the response pauses after the compaction.</summary>
    public bool? PauseAfterCompaction { get; set; }

    /// <summary>Instructions for the summary.</summary>
    public string? Instructions { get; set; }

    internal override JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "compact_20260112" };
        if (TriggerInputTokens is { } tokens)
        {
            json["trigger"] = new JsonObject
            {
                ["type"] = "input_tokens",
                ["value"] = ProviderOptionsJson.Number(tokens),
            };
        }

        if (PauseAfterCompaction is { } pause)
        {
            json["pauseAfterCompaction"] = pause;
        }

        ProviderOptionsJson.Set(json, "instructions", Instructions);
        return json;
    }
}

/// <summary>State of a client tool call. Maps to the <c>status</c> enum of a tool result.</summary>
public enum AnthropicToolResultStatus
{
    /// <summary><c>running</c>: the call has not finished. The request must declare the wait tool.</summary>
    Running,

    /// <summary><c>completed</c>.</summary>
    Completed,

    /// <summary><c>failed</c>. An error output is always sent as failed.</summary>
    Failed,
}

/// <summary>
/// Provider options of a tool result. Assign it to <c>ProviderOptions</c> of a tool result part as it is. Maps to
/// <c>AnthropicToolResultProviderOptions</c>.
/// </summary>
public sealed class AnthropicToolResultProviderOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            if (Status is { } status)
            {
                json["status"] = ProviderOptionsJson.Camel(status);
            }

            return new Dictionary<string, JsonElement>(StringComparer.Ordinal)
            {
                ["anthropic"] = JsonSerializer.SerializeToElement(json),
            };
        }
    }

    /// <summary>State of the call. A result without a status is final.</summary>
    public AnthropicToolResultStatus? Status { get; set; }
}

/// <summary>Citation settings of a document. Maps to <c>citations</c>.</summary>
public sealed class AnthropicCitationsOptions
{
    /// <summary>Whether the document generates citations in the response.</summary>
    public bool Enabled { get; set; }
}

/// <summary>
/// Provider options of a file part. Assign it to <c>ProviderOptions</c> of a file part as it is. Maps to
/// <c>AnthropicFilePartProviderOptions</c>.
/// </summary>
public sealed class AnthropicFilePartProviderOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            if (ContainerUpload is { } containerUpload)
            {
                json["containerUpload"] = containerUpload;
            }

            if (Citations is { } citations)
            {
                json["citations"] = new JsonObject { ["enabled"] = citations.Enabled };
            }

            ProviderOptionsJson.Set(json, "title", Title);
            ProviderOptionsJson.Set(json, "context", Context);
            return ProviderOptionsJson.Wrap("anthropic", json);
        }
    }

    /// <summary>Uploads the file into the code execution container instead of sending it as a document or image block.</summary>
    public bool? ContainerUpload { get; set; }

    /// <summary>Citation configuration of the document.</summary>
    public AnthropicCitationsOptions? Citations { get; set; }

    /// <summary>Title of the document. The file name is used when it is not set.</summary>
    public string? Title { get; set; }

    /// <summary>Context about the document that the model reads but does not cite.</summary>
    public string? Context { get; set; }
}

/// <summary>When an ephemeral system message is cleared. Maps to the <c>clearAt</c> enum.</summary>
public enum AnthropicSystemMessageClearAt
{
    /// <summary><c>next_user_message</c>.</summary>
    NextUserMessage,
}

/// <summary>Effort set by a system message. Maps to the <c>effort</c> enum.</summary>
public enum AnthropicSystemMessageEffort
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>xhigh</c>.</summary>
    XHigh,

    /// <summary><c>max</c>.</summary>
    Max,
}

/// <summary>
/// A change of the conversation's tool set: <see cref="Add(string)"/>, <see cref="Add(Tool)"/> or <see cref="Remove"/>.
/// Maps to an entry of <c>toolChanges</c>.
/// </summary>
public sealed class AnthropicToolChange
{
    private AnthropicToolChange(string type, string? toolName, Tool? tool)
    {
        Type = type;
        ToolName = toolName;
        Tool = tool;
    }

    /// <summary><c>tool_addition</c> or <c>tool_removal</c>.</summary>
    public string Type { get; }

    /// <summary>Name of the tool, for a change by reference.</summary>
    public string? ToolName { get; }

    /// <summary>The tool, for an addition by value.</summary>
    public Tool? Tool { get; }

    /// <summary>Adds a tool that is declared in the tools of the call.</summary>
    public static AnthropicToolChange Add(string toolName) =>
        new("tool_addition", toolName ?? throw new ArgumentNullException(nameof(toolName)), null);

    /// <summary>Adds a tool by value. It does not need to be declared in the tools of the call.</summary>
    public static AnthropicToolChange Add(Tool tool) =>
        new("tool_addition", null, tool ?? throw new ArgumentNullException(nameof(tool)));

    /// <summary>Removes a tool.</summary>
    public static AnthropicToolChange Remove(string toolName) =>
        new("tool_removal", toolName ?? throw new ArgumentNullException(nameof(toolName)), null);

    internal JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = Type };
        if (Tool is null)
        {
            json["toolName"] = ToolName;
        }
        else
        {
            json["tool"] = ToolJson(Tool);
        }

        return json;
    }

    private static JsonObject ToolJson(Tool tool)
    {
        if (tool.IsProviderDefined)
        {
            return new JsonObject
            {
                ["type"] = "provider",
                ["id"] = tool.ProviderToolId,
                ["name"] = tool.Name,
                ["args"] = JsonNode.Parse(tool.ProviderToolArgs.GetRawText()),
            };
        }

        var json = new JsonObject
        {
            ["type"] = "function",
            ["name"] = tool.Name,
            ["inputSchema"] = JsonNode.Parse(tool.InputSchema.GetRawText()),
        };
        ProviderOptionsJson.Set(json, "description", tool.Description);
        if (tool.Strict is { } strict)
        {
            json["strict"] = strict;
        }

        if (tool.InputExamples is { } examples)
        {
            json["inputExamples"] = ProviderOptionsJson.Array(examples, example => new JsonObject
            {
                ["input"] = JsonNode.Parse(example.Input.GetRawText()),
            });
        }

        if (tool.ProviderOptions is { Count: > 0 } providerOptions)
        {
            var providers = new JsonObject();
            foreach (var pair in providerOptions)
            {
                providers[pair.Key] = JsonNode.Parse(pair.Value.GetRawText());
            }

            json["providerOptions"] = providers;
        }

        return json;
    }
}

/// <summary>
/// Provider options of a system message. Assign it to <c>ProviderOptions</c> of a system message as it is. Maps to
/// <c>AnthropicSystemMessageProviderOptions</c>.
/// </summary>
public sealed class AnthropicSystemMessageProviderOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            if (ClearAt is not null)
            {
                json["clearAt"] = "next_user_message";
            }

            if (Effort is { } effort)
            {
                json["effort"] = effort.ToString().ToLowerInvariant();
            }

            if (ToolChanges is { } toolChanges)
            {
                json["toolChanges"] = ProviderOptionsJson.Array(toolChanges, change =>
                    change.ToJson()
                );
            }

            return ProviderOptionsJson.Wrap("anthropic", json);
        }
    }

    /// <summary>When the ephemeral system message is cleared. Only for a system message in the middle of a conversation.</summary>
    public AnthropicSystemMessageClearAt? ClearAt { get; set; }

    /// <summary>Model effort from the next user turn until a later message changes it.</summary>
    public AnthropicSystemMessageEffort? Effort { get; set; }

    /// <summary>Tools added to or removed from the conversation between turns.</summary>
    public IReadOnlyList<AnthropicToolChange>? ToolChanges { get; set; }
}

/// <summary>
/// Provider options of Anthropic messages. Assign it to <c>ProviderOptions</c> of a call, a message or a message part
/// as it is. Maps to <c>AnthropicLanguageModelOptions</c> of <c>anthropic-language-model-options.ts</c>.
/// </summary>
public sealed class AnthropicLanguageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Creates or continues a short-lived server-side message thread.</summary>
    public AnthropicThread? Thread { get; set; }

    /// <summary>Whether to send reasoning to the model. Set it to false for models that do not support reasoning inputs.</summary>
    public bool? SendReasoning { get; set; }

    /// <summary>How structured outputs are generated.</summary>
    public AnthropicStructuredOutputMode? StructuredOutputMode { get; set; }

    /// <summary>Emits typed streaming heartbeat parts. Disabled by default.</summary>
    public bool? IncludePings { get; set; }

    /// <summary>Keeps a system message that follows user or assistant messages in the <c>messages</c> array.</summary>
    public bool? MidConversationSystemMessages { get; set; }

    /// <summary>Configures Claude's extended thinking.</summary>
    public AnthropicThinkingOption? Thinking { get; set; }

    /// <summary>Whether to disable parallel function calling during tool use. When true, Claude uses at most one tool per response.</summary>
    public bool? DisableParallelToolUse { get; set; }

    /// <summary>The cache breakpoint of this message.</summary>
    public AnthropicCacheControl? CacheControl { get; set; }

    /// <summary>The <c>user_id</c> of the request metadata: an opaque identifier of the user, such as a UUID or a hash, without PII.</summary>
    public string? MetadataUserId { get; set; }

    /// <summary>The MCP servers to use in this request.</summary>
    public IReadOnlyList<AnthropicMcpServer>? McpServers { get; set; }

    /// <summary>The code execution container, including its Agent Skills.</summary>
    public AnthropicContainerOptions? Container { get; set; }

    /// <summary>Whether to stream the inputs of function tool calls eagerly. The default is true.</summary>
    public bool? ToolStreaming { get; set; }

    /// <summary>
    /// How much effort the model spends on thinking, text responses and tool calls. The API default is <c>high</c>
    /// for most models and <c>medium</c> for <c>claude-opus-5-5</c> and <c>claude-sonnet-5-6</c>.
    /// </summary>
    public AnthropicEffort? Effort { get; set; }

    /// <summary>The token budget for agentic turns.</summary>
    public AnthropicTaskBudget? TaskBudget { get; set; }

    /// <summary>
    /// Enables fast mode for faster inference. Supported with <c>claude-opus-4-6</c>, <c>claude-opus-4-8</c>,
    /// <c>claude-opus-5</c>, <c>claude-opus-5-5</c>, <c>claude-opus-5-6</c>, and <c>claude-fable-5-2</c>.
    /// </summary>
    public AnthropicSpeed? Speed { get; set; }

    /// <summary>The request admission tier.</summary>
    public AnthropicServiceTier? ServiceTier { get; set; }

    /// <summary>Where model inference runs.</summary>
    public AnthropicInferenceGeo? InferenceGeo { get; set; }

    /// <summary>Server-side fallback configuration.</summary>
    public AnthropicFallbacks? Fallbacks { get; set; }

    /// <summary>The beta features to enable.</summary>
    public IReadOnlyList<string>? AnthropicBeta { get; set; }

    /// <summary>The server-side safeguards to run as part of the request.</summary>
    public IReadOnlyList<AnthropicDangerousToolUseSafeguard>? Safeguards { get; set; }

    /// <summary>Requests an on-demand summary of the conversation. It cannot be combined with <see cref="ContextManagement"/>.</summary>
    public AnthropicCompaction? Compaction { get; set; }

    /// <summary>The edits of the context of the request.</summary>
    public IReadOnlyList<AnthropicContextEdit>? ContextManagement { get; set; }

    /// <summary>
    /// Validates the options and builds the provider options entry under <paramref name="providerOptionsName"/>
    /// (<c>anthropic</c> by default). Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has a value Anthropic does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(
        string providerOptionsName = "anthropic"
    )
    {
        var json = new JsonObject();
        if (Thread is { } thread)
        {
            json["thread"] = thread.ToJson();
        }

        if (SendReasoning is { } sendReasoning)
        {
            json["sendReasoning"] = sendReasoning;
        }

        if (StructuredOutputMode is { } structuredOutputMode)
        {
            json["structuredOutputMode"] = ProviderOptionsJson.Camel(structuredOutputMode);
        }

        if (IncludePings is { } includePings)
        {
            json["includePings"] = includePings;
        }

        if (MidConversationSystemMessages is { } midConversationSystemMessages)
        {
            json["midConversationSystemMessages"] = midConversationSystemMessages;
        }

        if (Thinking is { } thinking)
        {
            json["thinking"] = thinking.ToJson();
        }

        if (DisableParallelToolUse is { } disableParallelToolUse)
        {
            json["disableParallelToolUse"] = disableParallelToolUse;
        }

        if (CacheControl is { } cacheControl)
        {
            json["cacheControl"] = cacheControl.ToJson();
        }

        if (MetadataUserId is not null)
        {
            json["metadata"] = new JsonObject { ["userId"] = MetadataUserId };
        }

        if (McpServers is { } mcpServers)
        {
            json["mcpServers"] = ProviderOptionsJson.Array(mcpServers, server => server.ToJson());
        }

        if (Container is { } container)
        {
            var node = new JsonObject();
            ProviderOptionsJson.Set(node, "id", container.Id);
            if (container.Skills is { } skills)
            {
                node["skills"] = ProviderOptionsJson.Array(skills, skill => skill.ToJson());
            }

            json["container"] = node;
        }

        if (ToolStreaming is { } toolStreaming)
        {
            json["toolStreaming"] = toolStreaming;
        }

        if (Effort is { } effort)
        {
            json["effort"] = ProviderOptionsJson.Lower(effort);
        }

        if (TaskBudget is { } taskBudget)
        {
            if (taskBudget.Total < 20000 || taskBudget.Remaining < 0)
            {
                throw new InvalidArgumentException(
                    "providerOptions",
                    "taskBudget",
                    "taskBudget.total must be at least 20000 and taskBudget.remaining must not be negative."
                );
            }

            var node = new JsonObject { ["type"] = "tokens", ["total"] = taskBudget.Total };
            if (taskBudget.Remaining is { } remaining)
            {
                node["remaining"] = remaining;
            }

            json["taskBudget"] = node;
        }

        if (Speed is { } speed)
        {
            json["speed"] = ProviderOptionsJson.Lower(speed);
        }

        if (ServiceTier is { } serviceTier)
        {
            json["serviceTier"] = ProviderOptionsJson.Lower(serviceTier);
        }

        if (InferenceGeo is { } inferenceGeo)
        {
            json["inferenceGeo"] = ProviderOptionsJson.Lower(inferenceGeo);
        }

        if (Fallbacks is { } fallbacks)
        {
            json["fallbacks"] = fallbacks.ToJson();
        }

        if (AnthropicBeta is { } anthropicBeta)
        {
            json["anthropicBeta"] = ProviderOptionsJson.Strings(anthropicBeta);
        }

        if (Safeguards is { } safeguards)
        {
            json["safeguards"] = ProviderOptionsJson.Array(safeguards, safeguard =>
                safeguard.ToJson()
            );
        }

        if (Compaction is { } compaction)
        {
            var node = new JsonObject { ["type"] = "summarize" };
            ProviderOptionsJson.Set(node, "instructions", compaction.Instructions);
            json["compaction"] = node;
        }

        if (ContextManagement is { } contextManagement)
        {
            json["contextManagement"] = new JsonObject
            {
                ["edits"] = ProviderOptionsJson.Array(contextManagement, edit => edit.ToJson()),
            };
        }

        return ProviderOptionsJson.Wrap(providerOptionsName, json);
    }
}
