// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Anthropic;

/// <summary>A Messages request body plus the betas and warnings that go with it.</summary>
public sealed class AnthropicPreparedRequest
{
    /// <summary>Creates a prepared request.</summary>
    public AnthropicPreparedRequest(
        JsonObject body,
        IReadOnlyList<AnthropicWarning> warnings,
        IReadOnlyList<string> betas,
        bool usesJsonResponseTool,
        string providerOptionsName,
        bool usedCustomProviderKey,
        bool markCodeExecutionDynamic = false,
        JsonArray? preparedTools = null,
        string? computerToolsetName = null,
        bool includePings = false
    )
    {
        IncludePings = includePings;
        MarkCodeExecutionDynamic = markCodeExecutionDynamic;
        PreparedTools = preparedTools;
        ComputerToolsetName = computerToolsetName;
        Body = body;
        Warnings = warnings;
        Betas = betas;
        UsesJsonResponseTool = usesJsonResponseTool;
        ProviderOptionsName = providerOptionsName;
        UsedCustomProviderKey = usedCustomProviderKey;
    }

    /// <summary>True when typed <c>ping</c> stream parts are emitted. Only set for streaming requests. Never sent to the API.</summary>
    public bool IncludePings { get; }

    /// <summary>JSON body.</summary>
    public JsonObject Body { get; }

    /// <summary>
    /// The effective prepared tool definitions, kept when the body omits them (message thread continuation).
    /// Computer toolset member calls are checked against them.
    /// </summary>
    public JsonArray? PreparedTools { get; }

    /// <summary>The caller's name for the declared computer toolset, or null when none is declared.</summary>
    public string? ComputerToolsetName { get; }

    /// <summary>Preparation warnings.</summary>
    public IReadOnlyList<AnthropicWarning> Warnings { get; }

    /// <summary>Beta names for the <c>anthropic-beta</c> header.</summary>
    public IReadOnlyList<string> Betas { get; }

    /// <summary>True when structured output is sent as the <c>json</c> tool.</summary>
    public bool UsesJsonResponseTool { get; }

    /// <summary>Provider-options key derived from the provider name.</summary>
    public string ProviderOptionsName { get; }

    /// <summary>
    /// True when streamed client tool calls wait for the stop reason, which can report that a strict schema failed.
    /// </summary>
    internal bool DeferToolCalls { get; set; }

    /// <summary>True when a custom provider-options key was present.</summary>
    public bool UsedCustomProviderKey { get; }

    /// <summary>Maps API names of provider tools back to the caller's tool names.</summary>
    internal IReadOnlyDictionary<string, string> ToolNames { get; set; } =
        new Dictionary<string, string>();

    /// <summary>
    /// True when a web tool that dynamic filtering runs through code execution is sent without the code execution tool.
    /// The API then allows <c>code_execution</c> calls implicitly, so the response marks them dynamic.
    /// </summary>
    public bool MarkCodeExecutionDynamic { get; }
}

/// <summary>Builds an Anthropic Messages request from SDK call options.</summary>
public static class AnthropicMessagesRequest
{
    /// <summary>
    /// Prepares the request. <paramref name="stream"/> adds <c>stream: true</c> and eager tool streaming.
    /// Hosts without the output format or strict tools turn them off with the last two flags.
    /// </summary>
    public static AnthropicPreparedRequest Prepare(
        string modelId,
        LanguageModelCallOptions options,
        bool stream,
        string providerName,
        bool supportsNativeStructuredOutput = true,
        bool supportsStrictTools = true,
        AnthropicModelSettings? settings = null,
        IReadOnlyDictionary<string, string?>? configHeaders = null,
        IReadOnlyList<string>? userSuppliedBetas = null
    )
    {
        var warnings = new List<AnthropicWarning>();
        var betas = new List<string>();
        var capabilities = AnthropicModelCapabilities.Get(modelId);
        var temperature = options.Temperature;
        var topP = options.TopP;
        double? topK = options.TopK;
        if (options.FrequencyPenalty != null)
        {
            warnings.Add(new AnthropicWarning("unsupported", "frequencyPenalty"));
        }

        if (options.PresencePenalty != null)
        {
            warnings.Add(new AnthropicWarning("unsupported", "presencePenalty"));
        }

        if (options.Seed != null)
        {
            warnings.Add(new AnthropicWarning("unsupported", "seed"));
        }

        var maxTemperature = settings?.MaxTemperature ?? 1;
        var temperatureProvider =
            settings?.MaxTemperature == null ? "anthropic" : ProviderOptionsName(providerName);
        if (temperature != null && temperature > maxTemperature)
        {
            var maxText = maxTemperature.ToString("0.0", CultureInfo.InvariantCulture);
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "temperature",
                    temperature.Value.ToString(CultureInfo.InvariantCulture)
                        + " exceeds "
                        + temperatureProvider
                        + " maximum of "
                        + maxText
                        + ". clamped to "
                        + maxText
                )
            );
            temperature = maxTemperature;
        }
        else if (temperature != null && temperature < 0)
        {
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "temperature",
                    temperature.Value.ToString(CultureInfo.InvariantCulture)
                        + " is below "
                        + temperatureProvider
                        + " minimum of 0. clamped to 0"
                )
            );
            temperature = 0;
        }

        if (options.JsonSchema == null && (options.JsonResponse || options.JsonSchemaName != null))
        {
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "responseFormat",
                    "JSON response format requires a schema. The response format is ignored."
                )
            );
        }

        var providerOptionsName = ProviderOptionsName(providerName);
        var canonical = ReadProvider(options, "anthropic");
        // The custom key and its legacy aliases are alternatives: the first present one is used.
        var customNamespaces =
            providerOptionsName == "anthropic" ? Array.Empty<string>()
            : LegacyProviderOptionsNames.TryGetValue(providerOptionsName, out var legacy)
                ? new[] { providerOptionsName }.Concat(legacy).ToArray()
            : new[] { providerOptionsName };
        var resolvedCustom = ProviderOptionsResolver.Resolve<JsonElement>(
            ObjectProviderOptions(options),
            customNamespaces,
            ProviderOptionsResolution.First,
            element => element
        );
        JsonElement? custom = resolvedCustom.Namespaces.Count == 0 ? null : resolvedCustom.Options;
        // Provider metadata is written under the custom key only when that key itself was used.
        var usedCustom =
            resolvedCustom.Namespaces.Count > 0
            && resolvedCustom.Namespaces[0] == providerOptionsName;
        var anthropic = Merge(canonical, custom);
        var serviceTier = ResolveServiceTier(
            anthropic,
            canonical,
            custom,
            providerOptionsName,
            warnings
        );
        var mode = String(anthropic, "structuredOutputMode") ?? "auto";
        var supportsStructured =
            supportsNativeStructuredOutput && capabilities.SupportsStructuredOutput;
        var supportsResponseSchema =
            options.JsonSchema is not { } responseSchema
            || SupportsNativeStructuredOutputSchemaChecker.SupportsNativeStructuredOutputSchema(
                responseSchema
            );
        var useStructured =
            mode == "outputFormat"
            || (mode == "auto" && supportsStructured && supportsResponseSchema);

        // The JSON response tool relies on forced tool use, which some models reject (e.g. Opus 5.5,
        // Fable 5.1). Fall back to native structured outputs even when the provider disables them by
        // default (Bedrock, Vertex), unless they would reject the schema or lose data from it.
        if (
            !useStructured
            && capabilities.RejectsForcedToolUse
            && capabilities.SupportsStructuredOutput
            && options.JsonSchema is { } fallbackSchema
            && SupportsNativeStructuredOutputSchemaChecker.SupportsNativeStructuredOutputSchema(
                fallbackSchema
            )
        )
        {
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "providerOptions.anthropic.structuredOutputMode",
                    "structuredOutputMode 'jsonTool' is not supported by "
                        + modelId
                        + " because it rejects forced tool use. Using 'outputFormat' instead."
                )
            );
            useStructured = true;
        }

        var usesJsonTool = options.JsonSchema != null && !useStructured;
        if (usesJsonTool && Bool(anthropic, "disableParallelToolUse") == false)
        {
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "providerOptions.anthropic.disableParallelToolUse",
                    "`disableParallelToolUse: false` is ignored when using the JSON response tool. Parallel tool use is disabled to ensure a single coherent JSON tool call."
                )
            );
        }

        if (capabilities.RejectsSamplingParameters)
        {
            if (temperature != null)
            {
                warnings.Add(
                    new AnthropicWarning(
                        "unsupported",
                        "temperature",
                        "temperature is not supported by " + modelId + " and will be ignored"
                    )
                );
                temperature = null;
            }

            if (topK != null)
            {
                warnings.Add(
                    new AnthropicWarning(
                        "unsupported",
                        "topK",
                        "topK is not supported by " + modelId + " and will be ignored"
                    )
                );
                topK = null;
            }

            if (topP != null)
            {
                warnings.Add(
                    new AnthropicWarning(
                        "unsupported",
                        "topP",
                        "topP is not supported by " + modelId + " and will be ignored"
                    )
                );
                topP = null;
            }
        }

        if (!capabilities.IsKnownModel && options.MaxOutputTokens == null)
        {
            warnings.Add(
                new AnthropicWarning(
                    "compatibility",
                    "maxOutputTokens",
                    "The model \""
                        + modelId
                        + "\" is unknown. The max output tokens have been limited to "
                        + capabilities.MaxOutputTokens
                        + ". Set maxOutputTokens explicitly to override this limit."
                )
            );
        }

        var thread = ReadThread(anthropic, providerName, settings);
        var hasThread = thread != null;
        var continuesThread = thread?.PreviousMessageId != null;
        var validator = new AnthropicCacheControlValidator(
            settings?.CacheControlProviderOptionsName ?? "anthropic",
            hasThread
            && AnthropicCacheControlValidator.Read(anthropic == null ? null : Wrap(anthropic.Value))
                != null
                ? 1
                : 0
        );
        var sendReasoning = Bool(anthropic, "sendReasoning") ?? true;
        var promptJson = PromptOverride(options) ?? AnthropicPrompt.PromptJson(options.Prompt);

        // Tools that tool changes add by value are only known from the prompt.
        var inlineTools = AnthropicPrompt.GetInlineTools(promptJson);
        var toolNames = ProviderToolNames(options, inlineTools);
        var toolsets = ToolsetNames(options);
        foreach (var definition in ToTools(options))
        {
            if (
                definition.Id == "anthropic.computer_toolset_20260801"
                && !string.IsNullOrEmpty(definition.Name)
            )
            {
                toolsets[definition.Name] = "computer";
            }
        }

        var inlineToolDefinitions = new List<KeyValuePair<string, JsonObject>>();
        var converted = AnthropicPrompt.ConvertJson(
            promptJson,
            sendReasoning,
            validator,
            toolNames,
            toolsets,
            settings?.ConvertMediaPart,
            inlineTool =>
            {
                var prepared = AnthropicToolPreparer.Prepare(
                    new[] { ToDefinition(inlineTool) },
                    null,
                    null,
                    null,
                    validator,
                    usesJsonTool ? false : supportsStructured,
                    supportsStrictTools && capabilities.SupportsStructuredOutput,
                    false,
                    false,
                    false,
                    capabilities.StrictSchemaEnforcement
                );
                // No stream-dependent defaults (eager input streaming): the definition is replayed on
                // every request and has to stay identical between streaming and non-streaming calls to keep the cache.
                var definition =
                    prepared.Tools != null && prepared.Tools.Count > 0
                        ? prepared.Tools[0]?.DeepClone() as JsonObject
                        : null;
                if (definition != null)
                {
                    inlineToolDefinitions.Add(
                        new KeyValuePair<string, JsonObject>(
                            AnthropicJson.String(inlineTool, "name") ?? string.Empty,
                            definition
                        )
                    );
                }

                return new AnthropicInlineToolResult(definition, prepared.Warnings, prepared.Betas);
            },
            Bool(anthropic, "midConversationSystemMessages") ?? false
        );
        warnings.AddRange(converted.Warnings);
        betas.AddRange(converted.Betas);

        var headerBetas = new HashSet<string>(
            userSuppliedBetas ?? HeaderBetas(configHeaders).Concat(HeaderBetas(options.Headers)),
            StringComparer.Ordinal
        );
        var tools = ToTools(options);
        if (hasThread)
        {
            var pinned = new HashSet<string>(headerBetas, StringComparer.Ordinal);
            if (
                anthropic != null
                && anthropic.Value.TryGetProperty("anthropicBeta", out var pinnedBetas)
                && pinnedBetas.ValueKind == JsonValueKind.Array
            )
            {
                foreach (var pinnedBeta in pinnedBetas.EnumerateArray())
                {
                    if (pinnedBeta.ValueKind == JsonValueKind.String)
                    {
                        pinned.Add(pinnedBeta.GetStringValue()!);
                    }
                }
            }

            var unpinned = betas.Where(beta => !pinned.Contains(beta)).Distinct().ToList();
            if (unpinned.Count > 0)
            {
                warnings.Add(
                    new AnthropicWarning(
                        "compatibility",
                        "providerOptions.anthropic.thread",
                        "Message content enabled beta headers: "
                            + string.Join(", ", unpinned)
                            + ". Thread requests require the same beta set on every turn. Pin these values with anthropicBeta on every request, or start a new thread when the set changes."
                    )
                );
            }

            if (
                continuesThread
                && ((converted.System != null && converted.System.Count > 0) || tools.Count > 0)
            )
            {
                warnings.Add(
                    new AnthropicWarning(
                        "compatibility",
                        "providerOptions.anthropic.thread",
                        "Continuation uses the system prompt and tool definitions stored by the create request; supplied definitions are omitted from the wire request. Supply identical tools for local tool handling and fixed request settings. To change system instructions or tools, start a new thread."
                    )
                );
            }
        }

        string? thinkingType = null;
        int? budget = null;
        string? display = null;
        string? effort = String(anthropic, "effort");
        JsonElement? blockBinding = anthropic == null ? null : BlockBinding(anthropic.Value);
        if (AnthropicReasoning.IsCustom(options.Reasoning) && effort == null)
        {
            var mapped = AnthropicReasoning.Resolve(
                options.Reasoning,
                modelId,
                capabilities,
                warnings
            );
            if (mapped != null)
            {
                if (
                    thinkingType == null
                    && String(anthropic, "thinkingType") == null
                    && !HasThinking(anthropic)
                )
                {
                    thinkingType = mapped.ThinkingType;
                    budget = mapped.BudgetTokens;
                    display = mapped.Display;
                }

                var effectiveThinkingType = HasThinking(anthropic)
                    ? ThinkingType(anthropic)
                    : thinkingType;
                if (
                    mapped.Effort != null
                    && effectiveThinkingType != "disabled"
                    && String(anthropic, "thinkingType") != "disabled"
                )
                {
                    effort = mapped.Effort;
                }
            }
        }

        if (HasThinking(anthropic))
        {
            thinkingType = ThinkingType(anthropic);
            budget = ThinkingBudget(anthropic);
            display = ThinkingDisplay(anthropic);
            blockBinding = BlockBinding(anthropic!.Value);
        }

        var thinkingRemoved = false;
        if (
            capabilities.RejectsThinkingDisabled
            && capabilities.SupportsBetweenToolsThinking
            && thinkingType == "disabled"
        )
        {
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "providerOptions.anthropic.thinking",
                    "thinking cannot be disabled for "
                        + modelId
                        + ". Using 'between_tools' thinking, the lowest thinking setting, instead."
                )
            );
            thinkingType = "between_tools";
            budget = null;
        }
        else if (
            capabilities.RejectsThinkingDisabled
            && !capabilities.SupportsBetweenToolsThinking
            && thinkingType == "between_tools"
        )
        {
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "providerOptions.anthropic.thinking",
                    "'between_tools' thinking is not supported by "
                        + modelId
                        + ". Using adaptive thinking instead."
                )
            );
            thinkingType = "adaptive";
            budget = null;
        }
        else if (capabilities.RejectsThinkingDisabled && thinkingType == "disabled")
        {
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "providerOptions.anthropic.thinking",
                    "thinking cannot be disabled for "
                        + modelId
                        + "; it always uses adaptive thinking. The thinking setting has been removed. Lower 'effort' to reduce thinking."
                )
            );
            thinkingType = null;
            budget = null;
            thinkingRemoved = true;
        }
        else if (capabilities.RejectsBudgetThinking && thinkingType == "enabled")
        {
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "providerOptions.anthropic.thinking",
                    "budget-based thinking is not supported by "
                        + modelId
                        + (
                            capabilities.RejectsThinkingDisabled
                                ? "; it always uses adaptive thinking. "
                                : ". "
                        )
                        + "Using adaptive thinking instead. Use 'effort' to control how much the model thinks."
                )
            );
            thinkingType = "adaptive";
            budget = null;
        }

        if (
            capabilities.RejectsThinkingDisabledAboveHighEffort
            && thinkingType == "disabled"
            && (effort == "xhigh" || effort == "max")
        )
        {
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "providerOptions.anthropic.effort",
                    "effort '"
                        + effort
                        + "' is not supported by "
                        + modelId
                        + " when thinking is disabled. The effort has been lowered to 'high'."
                )
            );
            effort = "high";
        }

        if (thinkingType == "between_tools" && (effort == "xhigh" || effort == "max"))
        {
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "providerOptions.anthropic.effort",
                    "effort '"
                        + effort
                        + "' is not supported with 'between_tools' thinking. The effort has been lowered to 'high'."
                )
            );
            effort = "high";
        }

        // Apply prefix recovery even when the caller relies on default thinking.
        var defaultPrefixMismatch = capabilities.DefaultPrefixMismatchBehavior;
        if (
            defaultPrefixMismatch != null
            && thinkingType == null
            && (thinkingRemoved || !HasThinking(anthropic))
        )
        {
            thinkingType = "adaptive";
        }

        var prefixMismatchBehavior = (
            blockBinding == null
                ? null
                : AnthropicJson.String(blockBinding.Value, "prefixMismatchBehavior")
        ) ?? (defaultPrefixMismatch is { } fallback ? ProviderOptionsJson.Lower(fallback) : null);
        var isThinking =
            thinkingType == "enabled"
            || thinkingType == "adaptive"
            || thinkingType == "between_tools";
        var sendThinking =
            isThinking || thinkingType == "disabled" || prefixMismatchBehavior != null;
        var maxTokens = options.MaxOutputTokens ?? capabilities.MaxOutputTokens;
        if (isThinking && thinkingType == "enabled" && budget == null)
        {
            warnings.Add(
                new AnthropicWarning(
                    "compatibility",
                    "extended thinking",
                    "thinking budget is required when thinking is enabled. using default budget of 1024 tokens."
                )
            );
            budget = 1024;
        }

        if (isThinking)
        {
            if (temperature != null && settings?.SupportsTemperatureAndTopPWithThinking != true)
            {
                temperature = null;
                warnings.Add(
                    new AnthropicWarning(
                        "unsupported",
                        "temperature",
                        "temperature is not supported when thinking is enabled"
                    )
                );
            }

            if (topK != null)
            {
                topK = null;
                warnings.Add(
                    new AnthropicWarning(
                        "unsupported",
                        "topK",
                        "topK is not supported when thinking is enabled"
                    )
                );
            }

            if (topP != null && settings?.SupportsTemperatureAndTopPWithThinking != true)
            {
                topP = null;
                warnings.Add(
                    new AnthropicWarning(
                        "unsupported",
                        "topP",
                        "topP is not supported when thinking is enabled"
                    )
                );
            }

            maxTokens += budget ?? 0;
        }
        else if (
            (capabilities.IsKnownModel || modelId.IndexOf("claude-", StringComparison.Ordinal) >= 0)
            && topP != null
            && temperature != null
        )
        {
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "topP",
                    "topP is not supported when temperature is set. topP is ignored."
                )
            );
            topP = null;
        }

        if (capabilities.IsKnownModel && maxTokens > capabilities.MaxOutputTokens)
        {
            if (options.MaxOutputTokens != null)
            {
                warnings.Add(
                    new AnthropicWarning(
                        "unsupported",
                        "maxOutputTokens",
                        maxTokens
                            + " (maxOutputTokens + thinkingBudget) is greater than "
                            + modelId
                            + " "
                            + capabilities.MaxOutputTokens
                            + " max output tokens. The max output tokens have been limited to "
                            + capabilities.MaxOutputTokens
                            + "."
                    )
                );
            }

            maxTokens = capabilities.MaxOutputTokens;
        }

        var declaredTools = tools.ToList();
        var toolsToPrepare = tools;
        if (usesJsonTool)
        {
            // The JSON-tool fallback limits which application tools are available:
            // `none` sends only the JSON response tool, a named choice only that application tool.
            var jsonChoice = options.ToolChoice;
            toolsToPrepare = tools
                .Where(tool =>
                    jsonChoice?.Type != "none"
                    && (
                        !(jsonChoice is ToolChoice.NamedChoice selected)
                        || tool.Name == selected.ToolName
                        || (tool.Type == "provider" && tool.Id == "anthropic.wait_20261101")
                    )
                )
                .ToList();
            toolsToPrepare.Add(
                new AnthropicToolDefinition
                {
                    Name = "json",
                    Description = "Respond with a JSON object.",
                    InputSchema = options.JsonSchema,
                }
            );
        }

        var choiceType =
            usesJsonTool ? "required"
            : options.ToolChoice == null ? null
            : options.ToolChoice.Type;
        var choiceName = options.ToolChoice is ToolChoice.NamedChoice named ? named.ToolName : null;
        var disableParallel = usesJsonTool ? true : Bool(anthropic, "disableParallelToolUse");
        var eagerDefault = stream && (Bool(anthropic, "toolStreaming") ?? true);
        var preparedTools = AnthropicToolPreparer.Prepare(
            toolsToPrepare,
            choiceType,
            choiceName,
            disableParallel,
            validator,
            usesJsonTool ? false : supportsStructured,
            supportsStrictTools && capabilities.SupportsStructuredOutput,
            eagerDefault,
            capabilities.RejectsForcedToolUse || thinkingType == "enabled",
            // tool changes can add tools when `tools` is empty, so the tool choice and parallel tool use settings still apply
            inlineTools.Count > 0,
            capabilities.StrictSchemaEnforcement
        );
        warnings.AddRange(preparedTools.Warnings);
        betas.AddRange(preparedTools.Betas);
        EnsureWaitToolSupport(modelId, preparedTools.Tools, converted.Messages, continuesThread);
        EnsureAsyncToolsHaveWait(tools, preparedTools.Tools);
        var fallsBack = RestrictsDeclaredTools(options.ToolChoice, usesJsonTool, preparedTools);
        EnsureInlineToolsRespectChoice(
            options.ToolChoice,
            usesJsonTool,
            fallsBack,
            declaredTools,
            toolNames,
            inlineToolDefinitions,
            converted.InlineToolDefinitions
        );
        warnings.AddRange(validator.Warnings);

        var hasCompaction =
            anthropic != null
            && anthropic.Value.TryGetProperty("compaction", out var compactionOption)
            && compactionOption.ValueKind == JsonValueKind.Object;
        if (
            hasCompaction
            && anthropic!.Value.TryGetProperty("contextManagement", out var conflicting)
            && conflicting.ValueKind == JsonValueKind.Object
        )
        {
            throw new InvalidArgumentException(
                "providerOptions",
                null,
                "Anthropic provider options `compaction` and `contextManagement` cannot be used together."
            );
        }

        if (hasCompaction)
        {
            betas.Add("compact-2026-09-04");
        }

        AddContextBetas(anthropic, betas, warnings);
        AddContainerBetas(anthropic, tools, betas, warnings);
        var explicitBetas = ExplicitBetas(headerBetas, anthropic);
        var mcpBetas = explicitBetas
            .Where(beta => beta.StartsWith("mcp-client-", StringComparison.Ordinal))
            .ToList();
        if (mcpBetas.Count > 1)
        {
            throw new InvalidArgumentException(
                "anthropic-beta",
                null,
                "Select only one MCP connector beta across headers and anthropicBeta."
            );
        }

        var mcpServers =
            anthropic != null
            && anthropic.Value.TryGetProperty("mcpServers", out var servers)
            && servers.ValueKind == JsonValueKind.Array
            && servers.GetArrayLength() > 0
                ? MapMcp(servers)
                : null;
        // MCP connectors must not restore tools that a forced-choice or JSON-tool fallback removed.
        if (fallsBack && mcpServers != null)
        {
            DisableMcpServers(mcpServers);
        }

        if (mcpServers != null && mcpBetas.Count == 0)
        {
            betas.Add("mcp-client-2025-04-04");
        }

        if (
            anthropic != null
            && anthropic.Value.TryGetProperty("safeguards", out var safeguards)
            && safeguards.ValueKind == JsonValueKind.Array
            && safeguards.GetArrayLength() > 0
        )
        {
            betas.Add("dangerous-tool-use-2026-09-03");
        }

        if (anthropic != null && anthropic.Value.TryGetProperty("taskBudget", out _))
        {
            betas.Add("task-budgets-2026-03-13");
        }

        if (String(anthropic, "speed") == "fast")
        {
            betas.Add("fast-mode-2026-02-01");
        }

        if (display == "updates")
        {
            betas.Add("thinking-display-updates-2026-08-18");
        }

        if (thinkingType == "adaptive" && display == "titles")
        {
            betas.Add("thinking-display-titles-2026-12-01");
            // Titles can pause while thinking continues.
            betas.Add("thinking-token-count-2026-05-13");
        }

        if (prefixMismatchBehavior != null)
        {
            betas.Add("thinking-binding-controls-2026-08-01");
        }

        var fallbacks =
            anthropic == null ? null : AnthropicJson.Property(anthropic.Value, "fallbacks");
        if (
            fallbacks != null
            && fallbacks.Value.ValueKind == JsonValueKind.String
            && fallbacks.Value.GetStringValue() == "default"
        )
        {
            betas.Add("server-side-fallback-2026-07-01");
        }
        else if (
            fallbacks != null
            && fallbacks.Value.ValueKind == JsonValueKind.Array
            && fallbacks.Value.GetArrayLength() > 0
        )
        {
            betas.Add("server-side-fallback-2026-06-01");
        }

        foreach (var beta in explicitBetas)
        {
            if (!betas.Contains(beta))
            {
                betas.Add(beta);
            }
        }

        if (hasThread)
        {
            betas.Insert(0, ThreadBeta);
        }

        var body = new JsonObject
        {
            ["model"] = modelId,
            ["max_tokens"] = maxTokens,
            ["messages"] = converted.Messages,
        };
        AnthropicJson.Set(body, "temperature", temperature);
        AnthropicJson.Set(body, "top_k", topK);
        AnthropicJson.Set(body, "top_p", topP);
        if (options.StopSequences != null && options.StopSequences.Count > 0)
        {
            var stops = new JsonArray();
            foreach (var stop in options.StopSequences)
            {
                stops.Add(stop);
            }

            body["stop_sequences"] = stops;
        }

        if (sendThinking)
        {
            var thinking = new JsonObject();
            AnthropicJson.Set(thinking, "type", thinkingType);
            if (thinkingType == "enabled" && budget != null)
            {
                thinking["budget_tokens"] = budget.Value;
            }

            if (thinkingType == "adaptive")
            {
                AnthropicJson.Set(thinking, "display", display);
            }

            if (prefixMismatchBehavior != null)
            {
                thinking["block_binding"] = new JsonObject
                {
                    ["prefix_mismatch_behavior"] = prefixMismatchBehavior,
                };
            }

            body["thinking"] = thinking;
        }

        var outputConfig = new JsonObject();
        AnthropicJson.Set(outputConfig, "effort", effort);
        if (
            anthropic != null
            && anthropic.Value.TryGetProperty("taskBudget", out var taskBudget)
            && taskBudget.ValueKind == JsonValueKind.Object
        )
        {
            var budgetNode = new JsonObject
            {
                ["type"] = AnthropicJson.String(taskBudget, "type") ?? "tokens",
                ["total"] = AnthropicJson.Int(taskBudget, "total") ?? 0,
            };
            AnthropicJson.Set(budgetNode, "remaining", AnthropicJson.Int(taskBudget, "remaining"));
            outputConfig["task_budget"] = budgetNode;
        }

        if (useStructured && options.JsonSchema is { } schema)
        {
            outputConfig["format"] = new JsonObject
            {
                ["type"] = "json_schema",
                ["schema"] = AnthropicJsonSchema.Sanitize(schema),
            };
        }

        if (outputConfig.Count > 0)
        {
            body["output_config"] = outputConfig;
        }

        AnthropicJson.Set(body, "speed", String(anthropic, "speed"));
        AnthropicJson.Set(body, "service_tier", serviceTier);
        AnthropicJson.Set(body, "inference_geo", String(anthropic, "inferenceGeo"));
        if (
            fallbacks != null
            && (
                fallbacks.Value.ValueKind == JsonValueKind.String
                || (
                    fallbacks.Value.ValueKind == JsonValueKind.Array
                    && fallbacks.Value.GetArrayLength() > 0
                )
            )
        )
        {
            body["fallbacks"] = AnthropicJson.Node(fallbacks.Value);
        }

        var cacheControl = AnthropicCacheControlValidator.Read(
            anthropic == null ? null : Wrap(anthropic.Value)
        );
        AnthropicJson.Set(body, "cache_control", cacheControl);
        var userId = anthropic == null ? null : UserId(anthropic.Value);
        if (userId != null)
        {
            body["metadata"] = new JsonObject { ["user_id"] = userId };
        }

        if (mcpServers != null)
        {
            body["mcp_servers"] = mcpServers;
        }

        if (
            anthropic != null
            && anthropic.Value.TryGetProperty("container", out var container)
            && container.ValueKind == JsonValueKind.Object
        )
        {
            body["container"] = MapContainer(container);
        }

        if (!continuesThread && converted.System != null && converted.System.Count > 0)
        {
            body["system"] = converted.System;
        }

        if (thread != null)
        {
            var threadBody = new JsonObject
            {
                ["type"] = thread.PreviousMessageId == null ? "create" : "continue",
            };
            if (thread.PreviousMessageId != null)
            {
                threadBody["previous_message_id"] = thread.PreviousMessageId;
            }

            body["thread"] = threadBody;
        }

        if (
            anthropic != null
            && anthropic.Value.TryGetProperty("safeguards", out var safeguardValue)
            && safeguardValue.ValueKind == JsonValueKind.Array
            && safeguardValue.GetArrayLength() > 0
        )
        {
            body["safeguards"] = MapSafeguards(safeguardValue);
        }

        if (hasCompaction)
        {
            anthropic!.Value.TryGetProperty("compaction", out var compaction);
            var compactionBody = new JsonObject
            {
                ["type"] = AnthropicJson.String(compaction, "type"),
            };
            if (AnthropicJson.Property(compaction, "instructions") is { } instructions)
            {
                compactionBody["instructions"] = AnthropicJson.Node(instructions);
            }

            body["compaction"] = compactionBody;
        }

        if (
            anthropic != null
            && anthropic.Value.TryGetProperty("contextManagement", out var context)
            && context.ValueKind == JsonValueKind.Object
        )
        {
            body["context_management"] = MapContext(context, warnings);
        }

        // Translate only after forced-choice and JSON fallbacks have restricted MCP.
        // New connectors separate server credentials from tool permissions.
        var mcpToolsets =
            mcpServers != null
            && mcpBetas.Count == 1
            && string.CompareOrdinal(mcpBetas[0], "mcp-client-2025-11-20") >= 0
                ? McpToolsets(mcpServers, options.ToolChoice, continuesThread)
                : null;
        if (!continuesThread && mcpToolsets != null)
        {
            var allTools = preparedTools.Tools?.DeepClone().AsArray() ?? new JsonArray();
            foreach (var toolset in mcpToolsets)
            {
                allTools.Add(toolset);
            }

            body["tools"] = allTools;
        }
        else if (preparedTools.Tools != null && !continuesThread)
        {
            body["tools"] = preparedTools.Tools;
        }

        if (preparedTools.ToolChoice != null)
        {
            body["tool_choice"] = preparedTools.ToolChoice;
        }

        if (stream)
        {
            body["stream"] = true;
        }

        return new AnthropicPreparedRequest(
            body,
            warnings,
            betas.Distinct().ToList(),
            usesJsonTool,
            providerOptionsName,
            usedCustom,
            HasDynamicFilteringWebToolWithoutCodeExecution(tools),
            preparedTools.Tools,
            ComputerToolsetName(tools),
            stream && Bool(anthropic, "includePings") == true
        )
        {
            ToolNames = ResponseToolNames(options, inlineTools),
            DeferToolCalls =
                capabilities.StrictSchemaEnforcement
                && (
                    options.JsonResponse
                    || options.JsonSchema != null
                    || options.JsonSchemaName != null
                    || declaredTools.Any(tool => tool.Strict == true)
                    || inlineTools.Any(IsStrictTool)
                ),
        };
    }

    private static void EnsureWaitToolSupport(
        string modelId,
        JsonArray? tools,
        JsonArray messages,
        bool continuesThread
    )
    {
        var hasWaitTool =
            tools?.Any(tool => tool?["type"]?.GetValue<string>() == "wait_20261101") == true;
        if (
            hasWaitTool
            && AnthropicModelCatalog
                .GetAnthropicLanguageModelEntry(modelId)
                .Capabilities.Tools.Async == ModelCapability.Unsupported
        )
        {
            throw new UnsupportedFunctionalityException(
                "async tools",
                "Model " + modelId + " does not support async tools."
            );
        }

        // A continued thread keeps the tools of the request that created it.
        if (
            !hasWaitTool
            && !continuesThread
            && messages.Any(message =>
                message?["role"]?.GetValue<string>() == "user"
                && message["content"] is JsonArray content
                && content.Any(part =>
                    part?["type"]?.GetValue<string>() == "tool_result"
                    && part["status"]?.GetValue<string>() == "running"
                )
            )
        )
        {
            throw new InvalidArgumentException(
                "tools",
                null,
                "Running tool results require anthropic.tools.wait_20261101() in tools."
            );
        }
    }

    // Only functions sent to Claude require the wait tool.
    private static void EnsureAsyncToolsHaveWait(
        IReadOnlyList<AnthropicToolDefinition> tools,
        JsonArray? preparedTools
    )
    {
        if (
            preparedTools?.Any(tool => tool?["type"]?.GetValue<string>() == "wait_20261101") == true
        )
        {
            return;
        }

        if (
            tools.Any(tool =>
                tool.Type == "function"
                && AnthropicJson.Anthropic(tool.ProviderOptionsElement) is { } options
                && AnthropicJson.Bool(options, "async") == true
                && preparedTools?.Any(prepared =>
                    prepared?["input_schema"] != null
                    && prepared["name"]?.GetValue<string>() == tool.Name
                ) == true
            )
        )
        {
            throw new InvalidArgumentException(
                "tools",
                null,
                "Async tools require anthropic.tools.wait_20261101() in tools."
            );
        }
    }

    // Forced-choice and JSON-tool fallbacks restrict the declared tools. Inline definitions, including those
    // replayed from history, must not restore other tools before the provider executes the request.
    private static void EnsureInlineToolsRespectChoice(
        ToolChoice? toolChoice,
        bool usesJsonTool,
        bool fallsBack,
        IReadOnlyList<AnthropicToolDefinition> declaredTools,
        IReadOnlyDictionary<string, string> toolNames,
        IReadOnlyList<KeyValuePair<string, JsonObject>> inlineToolDefinitions,
        IReadOnlyList<JsonObject> emittedDefinitions
    )
    {
        if (toolChoice == null || !fallsBack || inlineToolDefinitions.Count == 0)
        {
            return;
        }

        var named = toolChoice as ToolChoice.NamedChoice;

        // Initial system tool changes are ignored by the prompt converter.
        // Validate only definitions that remain in the outgoing messages.
        var selectedSdkName = named?.ToolName;
        var selectedTool = declaredTools.FirstOrDefault(tool => tool.Name == selectedSdkName);
        var selectedProviderName =
            usesJsonTool && selectedSdkName != null && selectedTool?.Type != "function"
                ? (
                    toolNames.TryGetValue(selectedSdkName, out var mapped)
                        ? mapped
                        : selectedSdkName
                )
                : selectedSdkName;
        foreach (var pair in inlineToolDefinitions)
        {
            var definition = pair.Value;
            if (!emittedDefinitions.Contains(definition))
            {
                continue;
            }

            var definitionName = definition["name"]?.GetValue<string>();
            // The JSON-tool path filters application tools by SDK name before conversion;
            // the forced-choice fallback filters by provider name.
            var conflicts =
                toolChoice.Type == "none"
                || (usesJsonTool && pair.Key != selectedSdkName)
                || definitionName == null
                || definitionName != selectedProviderName;
            if (!conflicts)
            {
                continue;
            }

            var toolName = definitionName ?? definition["type"]?.GetValue<string>() ?? string.Empty;
            var choice =
                named != null ? "named tool choice '" + named.ToolName + "'" : "tool choice 'none'";
            throw new InvalidArgumentException(
                "toolChoice",
                null,
                "Inline tool '"
                    + toolName
                    + "' conflicts with "
                    + choice
                    + ". Inline definitions must respect the tool choice when forced tool use falls back or the JSON response tool is used."
            );
        }
    }

    // Whether a forced-choice or JSON-tool fallback limits the tools the model may call.
    private static bool RestrictsDeclaredTools(
        ToolChoice? toolChoice,
        bool usesJsonTool,
        AnthropicPreparedTools preparedTools
    ) =>
        (
            toolChoice is ToolChoice.NamedChoice
            && (preparedTools.ToolChoice?["type"]?.GetValue<string>() == "auto" || usesJsonTool)
        ) || (toolChoice?.Type == "none" && usesJsonTool);

    private static void DisableMcpServers(JsonArray servers)
    {
        foreach (var server in servers.OfType<JsonObject>())
        {
            var configuration = new JsonObject();
            if (server["tool_configuration"]?["allowed_tools"] is { } allowed)
            {
                configuration["allowed_tools"] = allowed.DeepClone();
            }

            configuration["enabled"] = false;
            server["tool_configuration"] = configuration;
        }
    }

    // Moves the tool restrictions of each server into the mcp_toolset that newer connectors require.
    private static List<JsonObject> McpToolsets(
        JsonArray servers,
        ToolChoice? toolChoice,
        bool continuesThread
    )
    {
        var toolsets = new List<JsonObject>();
        foreach (var server in servers.OfType<JsonObject>())
        {
            var configuration = server["tool_configuration"] as JsonObject;
            server.Remove("tool_configuration");
            var disabled =
                (
                    configuration?["enabled"] is JsonValue enabled
                    && enabled.TryGetValue<bool>(out var flag)
                    && !flag
                )
                || toolChoice?.Type == "none";
            var allowed = configuration?["allowed_tools"] as JsonArray;

            // A continuation reuses stored tool definitions and omits tools.
            // Never silently drop restrictions that only a toolset can carry.
            if (continuesThread && (disabled || allowed != null))
            {
                throw new InvalidArgumentException(
                    "providerOptions.anthropic.mcpServers",
                    null,
                    "Cannot send MCP tool restrictions on a thread continuation. Start a new thread with the full history."
                );
            }

            var toolset = new JsonObject
            {
                ["type"] = "mcp_toolset",
                ["mcp_server_name"] = server["name"]?.DeepClone(),
            };
            if (disabled || allowed != null)
            {
                toolset["default_config"] = new JsonObject { ["enabled"] = false };
            }

            if (!disabled && allowed is { Count: > 0 })
            {
                var configs = new JsonObject();
                foreach (var name in allowed)
                {
                    configs[name!.GetValue<string>()] = new JsonObject { ["enabled"] = true };
                }

                toolset["configs"] = configs;
            }

            toolsets.Add(toolset);
        }

        return toolsets;
    }

    // The betas the caller selected, from the headers and from anthropicBeta.
    private static List<string> ExplicitBetas(
        IEnumerable<string> headerBetas,
        JsonElement? anthropic
    )
    {
        var values = headerBetas.ToList();
        if (
            anthropic != null
            && anthropic.Value.TryGetProperty("anthropicBeta", out var extra)
            && extra.ValueKind == JsonValueKind.Array
        )
        {
            values.AddRange(
                extra.EnumerateArray().Select(beta => beta.GetStringValue() ?? string.Empty)
            );
        }

        return values
            .SelectMany(value => value.Split(','))
            .Select(beta => beta.Trim())
            .Where(beta => beta.Length > 0)
            .Distinct(StringComparer.Ordinal)
            .ToList();
    }

    // Maps API names of provider tools back to the caller's tool names. Declared tools go last so that an
    // inline tool cannot take over their mapping.
    private static Dictionary<string, string> ResponseToolNames(
        LanguageModelCallOptions options,
        IReadOnlyList<JsonElement> inlineTools
    )
    {
        var names = new Dictionary<string, string>();
        foreach (var tool in inlineTools.Concat(DeclaredProviderTools(options)))
        {
            var name = AnthropicJson.String(tool, "name");
            var api = ApiName(AnthropicJson.String(tool, "id"));
            if (name != null && api != null)
            {
                names[api] = name;
            }
        }

        return names;
    }

    private static JsonElement ProviderToolJson(LanguageModelTool tool)
    {
        var node = new JsonObject
        {
            ["type"] = "provider",
            ["id"] = tool.ProviderToolId,
            ["name"] = tool.Name,
            ["args"] =
                tool.Args.ValueKind == JsonValueKind.Object
                    ? AnthropicJson.Node(tool.Args)
                    : new JsonObject(),
        };
        using var document = JsonStrings.ParseDocument(node.StringifyJson());
        return document.RootElement.Clone();
    }

    private static IEnumerable<JsonElement> ProviderOptionTools(LanguageModelCallOptions options)
    {
        var provider = ReadProvider(options, "anthropic");
        if (
            provider != null
            && provider.Value.TryGetProperty("providerTools", out var tools)
            && tools.ValueKind == JsonValueKind.Array
        )
        {
            return tools.EnumerateArray().ToList();
        }

        return Array.Empty<JsonElement>();
    }

    // Provider tools come from the tools option (LanguageModelTool.ProviderDefined) and from providerOptions.anthropic.providerTools.
    private static IEnumerable<JsonElement> DeclaredProviderTools(LanguageModelCallOptions options)
    {
        var declared = new List<JsonElement>();
        if (options.Tools != null)
        {
            declared.AddRange(
                options.Tools.Where(tool => tool.ProviderToolId != null).Select(ProviderToolJson)
            );
        }

        declared.AddRange(ProviderOptionTools(options));
        return declared;
    }

    private static string? ComputerToolsetName(IReadOnlyList<AnthropicToolDefinition> tools)
    {
        foreach (var tool in tools)
        {
            if (tool.Id == "anthropic.computer_toolset_20260801")
            {
                return string.IsNullOrEmpty(tool.Name) ? "computer" : tool.Name;
            }
        }

        return null;
    }

    private static bool HasDynamicFilteringWebToolWithoutCodeExecution(
        IReadOnlyList<AnthropicToolDefinition> tools
    )
    {
        var hasDynamicFilteringWebTool = false;
        foreach (var tool in tools)
        {
            switch (tool.Id)
            {
                case "anthropic.web_fetch_20260209":
                case "anthropic.web_fetch_20260318":
                case "anthropic.web_search_20260209":
                case "anthropic.web_search_20260318":
                    hasDynamicFilteringWebTool = true;
                    break;
                case "anthropic.code_execution_20250522":
                case "anthropic.code_execution_20250825":
                case "anthropic.code_execution_20260120":
                    return false;
            }
        }

        return hasDynamicFilteringWebTool;
    }

    private const string ThreadBeta = "message-threads-2026-08-12";

    private sealed class ThreadOption
    {
        public string? PreviousMessageId { get; init; }
    }

    private static ThreadOption? ReadThread(
        JsonElement? anthropic,
        string providerName,
        AnthropicModelSettings? settings
    )
    {
        if (
            anthropic == null
            || !anthropic.Value.TryGetProperty("thread", out var thread)
            || thread.ValueKind == JsonValueKind.Undefined
        )
        {
            return null;
        }

        var type =
            thread.ValueKind == JsonValueKind.Object ? AnthropicJson.String(thread, "type") : null;
        var previous =
            type == "continue" ? AnthropicJson.String(thread, "previousMessageId") : null;
        if (
            (type != "create" && type != "continue")
            || (type == "continue" && string.IsNullOrEmpty(previous))
        )
        {
            throw new InvalidArgumentException(
                "providerOptions.anthropic.thread",
                thread.GetRawText(),
                "thread must be { type: 'create' } or { type: 'continue', previousMessageId: string }."
            );
        }

        if (settings?.SupportsMessageThreads != true)
        {
            throw new UnsupportedFunctionalityException(
                "Anthropic message threads",
                providerName + " does not support Anthropic message threads."
            );
        }

        var hasCompaction =
            anthropic.Value.TryGetProperty("compaction", out var compaction)
            && compaction.ValueKind == JsonValueKind.Object;
        var unsupportedEdit = false;
        if (
            anthropic.Value.TryGetProperty("contextManagement", out var context)
            && context.ValueKind == JsonValueKind.Object
            && context.TryGetProperty("edits", out var edits)
            && edits.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var edit in edits.EnumerateArray())
            {
                if (
                    AnthropicJson.String(edit, "type") != "clear_thinking_20251015"
                    || edit.ValueKind != JsonValueKind.Object
                    || !edit.TryGetProperty("keep", out var keep)
                    || keep.ValueKind != JsonValueKind.String
                    || keep.GetStringValue() != "all"
                )
                {
                    unsupportedEdit = true;
                }
            }
        }

        if (hasCompaction || unsupportedEdit)
        {
            throw new InvalidArgumentException(
                "providerOptions.anthropic.thread",
                null,
                "Anthropic message threads do not support compaction or context editing, except clear_thinking_20251015 with keep: \"all\"."
            );
        }

        return new ThreadOption { PreviousMessageId = previous };
    }

    private static void AddContextBetas(
        JsonElement? anthropic,
        List<string> betas,
        List<AnthropicWarning> warnings
    )
    {
        if (
            anthropic == null
            || !anthropic.Value.TryGetProperty("contextManagement", out var context)
        )
        {
            return;
        }

        betas.Add("context-management-2025-06-27");
        if (
            context.TryGetProperty("edits", out var edits)
            && edits.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var edit in edits.EnumerateArray())
            {
                if (AnthropicJson.String(edit, "type") == "compact_20260112")
                {
                    betas.Add("compact-2026-01-12");
                    break;
                }
            }
        }
    }

    private static void AddContainerBetas(
        JsonElement? anthropic,
        List<AnthropicToolDefinition> tools,
        List<string> betas,
        List<AnthropicWarning> warnings
    )
    {
        if (
            anthropic == null
            || !anthropic.Value.TryGetProperty("container", out var container)
            || container.ValueKind != JsonValueKind.Object
        )
        {
            return;
        }

        if (
            !container.TryGetProperty("skills", out var skills)
            || skills.ValueKind != JsonValueKind.Array
            || skills.GetArrayLength() == 0
        )
        {
            return;
        }

        betas.Add("code-execution-2025-08-25");
        betas.Add("skills-2025-10-02");
        betas.Add("files-api-2025-04-14");
        var hasCode = false;
        foreach (var tool in tools)
        {
            if (
                tool.Id == "anthropic.code_execution_20250825"
                || tool.Id == "anthropic.code_execution_20260120"
            )
            {
                hasCode = true;
            }
        }

        if (!hasCode)
        {
            warnings.Add(
                new AnthropicWarning(
                    "other",
                    message: "code execution tool is required when using skills"
                )
            );
        }
    }

    private static JsonNode MapContainer(JsonElement container)
    {
        if (
            !container.TryGetProperty("skills", out var skills)
            || skills.ValueKind != JsonValueKind.Array
            || skills.GetArrayLength() == 0
        )
        {
            return JsonValue.Create(AnthropicJson.String(container, "id") ?? string.Empty)!;
        }

        var mapped = new JsonArray();
        foreach (var skill in skills.EnumerateArray())
        {
            var type = AnthropicJson.String(skill, "type");
            var node = new JsonObject { ["type"] = type };
            if (type == "custom")
            {
                var providerReference = new Dictionary<string, string>();
                if (
                    skill.TryGetProperty("providerReference", out var reference)
                    && reference.ValueKind == JsonValueKind.Object
                )
                {
                    foreach (var entry in reference.EnumerateObject())
                    {
                        if (entry.Value.ValueKind == JsonValueKind.String)
                        {
                            providerReference[entry.Name] = entry.Value.GetStringValue()!;
                        }
                    }
                }

                node["skill_id"] = ProviderReferences.ResolveProviderReference(
                    providerReference,
                    "anthropic"
                );
            }
            else
            {
                node["skill_id"] = AnthropicJson.String(skill, "skillId");
            }

            AnthropicJson.Set(node, "version", AnthropicJson.String(skill, "version"));
            mapped.Add(node);
        }

        var result = new JsonObject { ["skills"] = mapped };
        AnthropicJson.Set(result, "id", AnthropicJson.String(container, "id"));
        return result;
    }

    // The toolConfiguration checks of upstream's options schema. A value of another type must not read as "no restriction".
    private static void ValidateToolConfiguration(JsonElement configuration)
    {
        var validEnabled =
            !configuration.TryGetProperty("enabled", out var enabled)
            || enabled.ValueKind is JsonValueKind.True or JsonValueKind.False or JsonValueKind.Null;
        var validAllowed =
            !configuration.TryGetProperty("allowedTools", out var allowed)
            || allowed.ValueKind == JsonValueKind.Null
            || (
                allowed.ValueKind == JsonValueKind.Array
                && allowed.EnumerateArray().All(name => name.ValueKind == JsonValueKind.String)
            );
        if (!validEnabled || !validAllowed)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                null,
                "invalid anthropic provider options"
            );
        }
    }

    private static JsonArray MapMcp(JsonElement servers)
    {
        var result = new JsonArray();
        foreach (var server in servers.EnumerateArray())
        {
            var node = new JsonObject
            {
                ["type"] = AnthropicJson.String(server, "type") ?? "url",
                ["name"] = AnthropicJson.String(server, "name"),
                ["url"] = AnthropicJson.String(server, "url"),
            };
            AnthropicJson.Set(
                node,
                "authorization_token",
                AnthropicJson.String(server, "authorizationToken")
            );
            if (
                server.TryGetProperty("toolConfiguration", out var configuration)
                && configuration.ValueKind == JsonValueKind.Object
            )
            {
                ValidateToolConfiguration(configuration);
                var mapped = new JsonObject();
                if (configuration.TryGetProperty("allowedTools", out var allowed))
                {
                    mapped["allowed_tools"] = allowed.ToNode();
                }

                var enabled = AnthropicJson.Bool(configuration, "enabled");
                if (enabled != null)
                {
                    mapped["enabled"] = enabled.Value;
                }

                node["tool_configuration"] = mapped;
            }

            result.Add(node);
        }

        return result;
    }

    private static JsonArray MapSafeguards(JsonElement safeguards)
    {
        var result = new JsonArray();
        foreach (var safeguard in safeguards.EnumerateArray())
        {
            var node = new JsonObject { ["type"] = AnthropicJson.String(safeguard, "type") };
            if (safeguard.TryGetProperty("classifierContext", out var context))
            {
                node["classifier_context"] = AnthropicJson.Node(context);
            }

            result.Add(node);
        }

        return result;
    }

    private static JsonObject MapContext(JsonElement context, List<AnthropicWarning> warnings)
    {
        var edits = new JsonArray();
        if (
            context.TryGetProperty("edits", out var source)
            && source.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var edit in source.EnumerateArray())
            {
                var type = AnthropicJson.String(edit, "type");
                if (type == "clear_tool_uses_20250919")
                {
                    var node = new JsonObject { ["type"] = type };
                    Copy(node, edit, "trigger");
                    Copy(node, edit, "keep");
                    CopyRenamed(node, edit, "clearAtLeast", "clear_at_least");
                    CopyBool(node, edit, "clearToolInputs", "clear_tool_inputs");
                    CopyRenamed(node, edit, "excludeTools", "exclude_tools");
                    edits.Add(node);
                }
                else if (type == "clear_thinking_20251015")
                {
                    var node = new JsonObject { ["type"] = type };
                    Copy(node, edit, "keep");
                    edits.Add(node);
                }
                else if (type == "compact_20260112")
                {
                    var node = new JsonObject { ["type"] = type };
                    Copy(node, edit, "trigger");
                    CopyBool(node, edit, "pauseAfterCompaction", "pause_after_compaction");
                    CopyString(node, edit, "instructions", "instructions");
                    edits.Add(node);
                }
                else
                {
                    warnings.Add(
                        new AnthropicWarning(
                            "other",
                            message: "Unknown context management strategy: " + type
                        )
                    );
                }
            }
        }

        return new JsonObject { ["edits"] = edits };
    }

    private static void Copy(JsonObject target, JsonElement source, string name)
    {
        if (source.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null)
        {
            target[name] = AnthropicJson.Node(value);
        }
    }

    private static void CopyRenamed(JsonObject target, JsonElement source, string from, string to)
    {
        if (source.TryGetProperty(from, out var value) && value.ValueKind != JsonValueKind.Null)
        {
            target[to] = AnthropicJson.Node(value);
        }
    }

    private static void CopyBool(JsonObject target, JsonElement source, string from, string to)
    {
        var value = AnthropicJson.Bool(source, from);
        if (value != null)
        {
            target[to] = value.Value;
        }
    }

    private static void CopyString(JsonObject target, JsonElement source, string from, string to)
    {
        var value = AnthropicJson.String(source, from);
        if (value != null)
        {
            target[to] = value;
        }
    }

    private static List<AnthropicToolDefinition> ToTools(LanguageModelCallOptions options)
    {
        var tools = new List<AnthropicToolDefinition>();
        if (options.Tools != null)
        {
            foreach (var tool in options.Tools)
            {
                if (tool.IsProviderDefined)
                {
                    tools.Add(
                        new AnthropicToolDefinition
                        {
                            Type = "provider",
                            Name = tool.Name,
                            Id = tool.ProviderToolId,
                            Args =
                                tool.Args.ValueKind == JsonValueKind.Undefined ? null : tool.Args,
                            ProviderOptions = tool.ProviderOptions,
                        }
                    );
                    continue;
                }

                tools.Add(
                    new AnthropicToolDefinition
                    {
                        Name = tool.Name,
                        Description = tool.Description,
                        InputSchema = tool.InputSchema,
                        Strict = tool.Strict,
                        InputExamples = tool.InputExamples is { Count: > 0 } examples
                            ? JsonStrings.SerializeToElement(
                                examples.Select(example => new { input = example.Input })
                            )
                            : null,
                        ProviderOptions = tool.ProviderOptions,
                    }
                );
            }
        }

        foreach (var tool in ProviderOptionTools(options))
        {
            tools.Add(ToDefinition(tool));
        }

        return tools;
    }

    private static AnthropicToolDefinition ToDefinition(JsonElement tool)
    {
        return new AnthropicToolDefinition
        {
            Type = AnthropicJson.String(tool, "type") ?? "provider",
            Name = AnthropicJson.String(tool, "name") ?? string.Empty,
            Description = AnthropicJson.String(tool, "description"),
            Id = AnthropicJson.String(tool, "id"),
            InputSchema = tool.TryGetProperty("inputSchema", out var schema) ? schema : null,
            Args = tool.TryGetProperty("args", out var args) ? args : null,
            ProviderOptions = tool.TryGetProperty("providerOptions", out var providerOptions)
                ? OperationJson.ToDictionary(providerOptions)
                : null,
            Strict = AnthropicJson.Bool(tool, "strict"),
            InputExamples = tool.TryGetProperty("inputExamples", out var examples)
                ? examples
                : null,
        };
    }

    private static Dictionary<string, string> ProviderToolNames(
        LanguageModelCallOptions options,
        IReadOnlyList<JsonElement> inlineTools
    )
    {
        // Declared tools win when provider tool names collide, so an inline tool cannot take over their mapping.
        var names = new Dictionary<string, string>();
        foreach (var tool in DeclaredProviderTools(options).Concat(inlineTools))
        {
            var name = AnthropicJson.String(tool, "name");
            var api = ApiName(AnthropicJson.String(tool, "id"));
            if (name != null && api != null && !names.ContainsKey(name))
            {
                names[name] = api;
            }
        }

        return names;
    }

    private static Dictionary<string, string> ToolsetNames(LanguageModelCallOptions options)
    {
        var names = new Dictionary<string, string>();
        foreach (var tool in DeclaredProviderTools(options))
        {
            if (AnthropicJson.String(tool, "id") == "anthropic.computer_toolset_20260801")
            {
                var name = AnthropicJson.String(tool, "name");
                if (name != null)
                {
                    names[name] = "computer";
                }
            }
        }

        return names;
    }

    private static string? ApiName(string? id)
    {
        switch (id)
        {
            case "anthropic.wait_20261101":
                return "wait";
            case "anthropic.code_execution_20250522":
            case "anthropic.code_execution_20250825":
            case "anthropic.code_execution_20260120":
                return "code_execution";
            case "anthropic.computer_20241022":
            case "anthropic.computer_20250124":
            case "anthropic.computer_20251124":
            case "anthropic.computer_toolset_20260801":
                return "computer";
            case "anthropic.text_editor_20241022":
            case "anthropic.text_editor_20250124":
                return "str_replace_editor";
            case "anthropic.text_editor_20250429":
            case "anthropic.text_editor_20250728":
                return "str_replace_based_edit_tool";
            case "anthropic.bash_20241022":
            case "anthropic.bash_20250124":
                return "bash";
            case "anthropic.memory_20250818":
                return "memory";
            case "anthropic.web_search_20250305":
            case "anthropic.web_search_20260209":
            case "anthropic.web_search_20260318":
                return "web_search";
            case "anthropic.web_fetch_20250910":
            case "anthropic.web_fetch_20260209":
            case "anthropic.web_fetch_20260318":
                return "web_fetch";
            case "anthropic.tool_search_regex_20251119":
                return "tool_search_tool_regex";
            case "anthropic.tool_search_bm25_20251119":
                return "tool_search_tool_bm25";
            case "anthropic.advisor_20260301":
                return "advisor";
            default:
                return null;
        }
    }

    private static JsonElement? PromptOverride(LanguageModelCallOptions options)
    {
        var provider = ReadProvider(options, "anthropic");
        if (
            provider != null
            && provider.Value.TryGetProperty("prompt", out var prompt)
            && prompt.ValueKind == JsonValueKind.Array
        )
        {
            return prompt;
        }

        return null;
    }

    private static IEnumerable<string> HeaderBetas(IReadOnlyDictionary<string, string?>? headers) =>
        headers == null
            ? []
            : headers
                .Where(pair =>
                    pair.Key.Equals("anthropic-beta", StringComparison.OrdinalIgnoreCase)
                )
                .SelectMany(pair => pair.Value?.ToLowerInvariant().Split(',') ?? [])
                .Select(beta => beta.Trim())
                .Where(beta => beta.Length > 0);

    private static string ProviderOptionsName(string provider)
    {
        var dot = provider.IndexOf('.');
        return dot < 0 ? provider : provider.Substring(0, dot);
    }

    /// <summary>
    /// Legacy names of custom providerOptions keys, read when the current key is absent. The Google Vertex
    /// Anthropic provider was renamed from <c>vertex</c> to <c>googleVertex</c>, which silently changed its
    /// custom providerOptions key.
    /// </summary>
    private static readonly IReadOnlyDictionary<string, string[]> LegacyProviderOptionsNames =
        new Dictionary<string, string[]> { ["googleVertex"] = new[] { "vertex" } };

    private static IReadOnlyDictionary<string, JsonElement>? ObjectProviderOptions(
        LanguageModelCallOptions options
    )
    {
        return options
            .ProviderOptions?.Where(pair => pair.Value.ValueKind == JsonValueKind.Object)
            .ToDictionary(pair => pair.Key, pair => pair.Value);
    }

    private static string? ResolveServiceTier(
        JsonElement? merged,
        JsonElement? canonical,
        JsonElement? custom,
        string providerOptionsName,
        IList<AnthropicWarning> warnings
    )
    {
        // The schema accepts every known tier; the custom namespace of MiniMax only accepts its own.
        ValidateServiceTier(
            canonical,
            "anthropic",
            new[] { "auto", "standard_only", "standard", "priority" }
        );
        ValidateServiceTier(
            custom,
            providerOptionsName,
            providerOptionsName == "minimax"
                ? new[] { "standard", "priority" }
                : new[] { "auto", "standard_only", "standard", "priority" }
        );
        var tier = String(merged, "serviceTier");
        if (tier == null)
        {
            return null;
        }

        var supported =
            providerOptionsName == "anthropic" ? new[] { "auto", "standard_only" }
            : providerOptionsName == "minimax" ? new[] { "standard", "priority" }
            : null;
        if (supported != null && Array.IndexOf(supported, tier) < 0)
        {
            warnings.Add(
                new AnthropicWarning(
                    "unsupported",
                    "serviceTier",
                    "serviceTier \""
                        + tier
                        + "\" is not supported by "
                        + providerOptionsName
                        + ". Use "
                        + string.Join(" or ", supported.Select(value => "\"" + value + "\""))
                        + "."
                )
            );
            return null;
        }

        return tier;
    }

    private static void ValidateServiceTier(
        JsonElement? options,
        string namespaceName,
        string[] allowed
    )
    {
        if (options == null || !options.Value.TryGetProperty("serviceTier", out var value))
        {
            return;
        }

        if (
            value.ValueKind != JsonValueKind.String
            || Array.IndexOf(allowed, value.GetStringValue()) < 0
        )
        {
            throw new InvalidArgumentException(
                "providerOptions." + namespaceName + ".serviceTier",
                value.GetRawText(),
                "serviceTier must be one of " + string.Join(", ", allowed) + "."
            );
        }
    }

    private static JsonElement? ReadProvider(LanguageModelCallOptions options, string name)
    {
        if (
            options.ProviderOptions == null
            || !options.ProviderOptions.TryGetValue(name, out var value)
            || value.ValueKind != JsonValueKind.Object
        )
        {
            return null;
        }

        return value;
    }

    private static JsonElement? Merge(JsonElement? canonical, JsonElement? custom)
    {
        if (canonical == null)
        {
            return custom;
        }

        if (custom == null)
        {
            return canonical;
        }

        var merged = canonical.Value.ToNode() as JsonObject ?? new JsonObject();
        var extra = custom.Value.ToNode() as JsonObject;
        if (extra != null)
        {
            foreach (var pair in extra)
            {
                merged[pair.Key] = pair.Value?.DeepClone();
            }
        }

        using var document = JsonStrings.ParseDocument(merged.StringifyJson());
        return document.RootElement.Clone();
    }

    private static bool IsStrictTool(JsonElement tool) =>
        tool.TryGetProperty("strict", out var strict) && strict.ValueKind == JsonValueKind.True;

    private static bool HasThinking(JsonElement? anthropic)
    {
        return anthropic != null
            && anthropic.Value.TryGetProperty("thinking", out var thinking)
            && thinking.ValueKind == JsonValueKind.Object;
    }

    private static string? ThinkingType(JsonElement? anthropic)
    {
        if (!HasThinking(anthropic))
        {
            return null;
        }

        return AnthropicJson.String(anthropic!.Value.GetProperty("thinking"), "type");
    }

    private static int? ThinkingBudget(JsonElement? anthropic)
    {
        if (!HasThinking(anthropic))
        {
            return null;
        }

        return AnthropicJson.Int(anthropic!.Value.GetProperty("thinking"), "budgetTokens");
    }

    private static string? ThinkingDisplay(JsonElement? anthropic)
    {
        if (!HasThinking(anthropic))
        {
            return null;
        }

        return AnthropicJson.String(anthropic!.Value.GetProperty("thinking"), "display");
    }

    private static JsonElement? BlockBinding(JsonElement anthropic)
    {
        if (
            !anthropic.TryGetProperty("thinking", out var thinking)
            || thinking.ValueKind != JsonValueKind.Object
        )
        {
            return null;
        }

        return
            thinking.TryGetProperty("blockBinding", out var binding)
            && binding.ValueKind == JsonValueKind.Object
            ? binding
            : (JsonElement?)null;
    }

    private static string? UserId(JsonElement anthropic)
    {
        if (
            !anthropic.TryGetProperty("metadata", out var metadata)
            || metadata.ValueKind != JsonValueKind.Object
        )
        {
            return null;
        }

        return AnthropicJson.String(metadata, "userId");
    }

    private static JsonElement Wrap(JsonElement anthropic)
    {
        using var document = JsonDocument.Parse("{\"anthropic\":" + anthropic.GetRawText() + "}");
        return document.RootElement.Clone();
    }

    private static string? String(JsonElement? element, string name)
    {
        return element == null ? null : AnthropicJson.String(element.Value, name);
    }

    private static bool? Bool(JsonElement? element, string name)
    {
        return element == null ? null : AnthropicJson.Bool(element.Value, name);
    }
}
