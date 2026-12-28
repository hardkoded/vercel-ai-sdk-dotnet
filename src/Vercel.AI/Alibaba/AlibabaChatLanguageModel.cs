// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Alibaba;

/// <summary>
/// Alibaba language model for Qwen models on the OpenAI-compatible Chat Completions API, with Alibaba reasoning
/// (<c>enable_thinking</c>, <c>reasoning_content</c>), thinking budget and prompt caching.
/// Maps to <c>AlibabaChatLanguageModel</c> in <c>alibaba-chat-language-model.ts</c>.
/// </summary>
public sealed class AlibabaChatLanguageModel : ILanguageModel
{
    private const int MaxThinkingBudget = 16384;
    private const string TextId = "0";

    private static readonly JsonSerializerOptions CompactOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private static readonly IReadOnlyDictionary<string, string> MediaUrls =
        new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(
            new Dictionary<string, string>
            {
                ["audio/*"] = "^https?://.*\\z",
                ["image/*"] = "^https?://.*\\z",
                ["video/*"] = "^https?://.*\\z",
            }
        );

    private readonly OpenAICompatibleProvider _provider;
    private readonly Func<string> _generateId;

    /// <summary>Creates a model.</summary>
    public AlibabaChatLanguageModel(AlibabaProvider provider, string modelId)
        : this((provider ?? throw new ArgumentNullException(nameof(provider))).Core, modelId) { }

    internal AlibabaChatLanguageModel(OpenAICompatibleProvider provider, string modelId)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _generateId = provider.Options.GenerateId ?? (() => JsonValues.GenerateId(string.Empty));
    }

    /// <inheritdoc />
    public string SpecificationVersion => "V4";

    /// <inheritdoc />
    public string Provider => _provider.Options.ProviderName + ".chat";

    /// <inheritdoc />
    public string ModelId { get; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> SupportedUrls => MediaUrls;

    private Uri ChatCompletionsUri => _provider.ChatUri(ModelId);

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options ??= new LanguageModelCallOptions();
        var (body, warnings) = GetArgs(options);
        var requestJson = body.StringifyJson(CompactOptions);
        var response = await _provider
            .PostJsonAsync(
                ChatCompletionsUri,
                requestJson,
                await _provider
                    .CreateHeadersAsync(options.Headers, cancellationToken)
                    .ConfigureAwait(false),
                AlibabaError.AlibabaFailedResponseHandler,
                cancellationToken
            )
            .ConfigureAwait(false);

        try
        {
            using var document = ParseResponse(response);
            var root = document.RootElement;
            var choices = Require(root, "choices", JsonValueKind.Array);
            if (choices.GetArrayLength() == 0)
            {
                throw Invalid("The response has no choices.", root);
            }

            var choice = choices[0];
            var message = Require(choice, "message", JsonValueKind.Object);
            var usage = ReadUsage(root);
            var content = new List<GeneratedContent>();

            // Reasoning content (Alibaba uses the reasoning_content field).
            var reasoning = NullishString(message, "reasoning_content");
            if (!string.IsNullOrEmpty(reasoning))
            {
                content.Add(new GeneratedReasoning(reasoning!));
            }

            var text = NullishString(message, "content");
            if (!string.IsNullOrEmpty(text))
            {
                content.Add(new GeneratedText(text!));
            }

            if (
                message.TryGetProperty("tool_calls", out var toolCalls)
                && toolCalls.ValueKind == JsonValueKind.Array
            )
            {
                foreach (var toolCall in toolCalls.EnumerateArray())
                {
                    var function = Require(toolCall, "function", JsonValueKind.Object);
                    var id = RequireString(toolCall, "id");
                    content.Add(
                        new GeneratedToolCall(
                            id.Length > 0 ? id : _generateId(),
                            RequireString(function, "name"),
                            RequireString(function, "arguments")
                        )
                    );
                }
            }

            var rawFinishReason = NullishString(choice, "finish_reason");
            return new LanguageModelGenerateResult(
                content,
                MapAlibabaFinishReason(rawFinishReason),
                ConvertAlibabaUsage.Convert(usage),
                rawFinishReason,
                warnings,
                NullishString(root, "id"),
                null,
                response.Body,
                NullishString(root, "model"),
                Created(root),
                response.Headers,
                null,
                LanguageModelStreamRequest.FromJson(requestJson)
            );
        }
        catch (TypeValidationException error)
        {
            throw ResponseHandlers.InvalidJsonResponse(response, error);
        }
    }

    /// <inheritdoc />
    public async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options ??= new LanguageModelCallOptions();
        var (args, warnings) = GetArgs(options);
        args["stream"] = true;
        if (_provider.Options.IncludeUsage)
        {
            args["stream_options"] = new JsonObject { ["include_usage"] = true };
        }

        var json = args.StringifyJson(CompactOptions);
        var sse = await _provider
            .PostSseAsync(
                ChatCompletionsUri,
                json,
                await _provider
                    .CreateHeadersAsync(options.Headers, cancellationToken)
                    .ConfigureAwait(false),
                AlibabaError.AlibabaFailedResponseHandler,
                cancellationToken
            )
            .ConfigureAwait(false);
        try
        {
            return new LanguageModelStreamResult(
                new ReleasingAsyncEnumerable<LanguageModelStreamPart>(
                    StreamAsync(options, warnings, sse, cancellationToken),
                    sse
                ),
                LanguageModelStreamRequest.FromJson(json),
                new LanguageModelStreamResponse(sse.Headers),
                sse
            );
        }
        catch
        {
            sse.Dispose();
            throw;
        }
    }

    /// <summary>Maps to <c>mapAlibabaFinishReason</c>.</summary>
    private static FinishReason MapAlibabaFinishReason(string? finishReason) =>
        finishReason switch
        {
            "stop" => FinishReason.Stop,
            "length" => FinishReason.Length,
            "content_filter" => FinishReason.ContentFilter,
            "function_call" or "tool_calls" => FinishReason.ToolCalls,
            _ => FinishReason.Other,
        };

    private static JsonElement? ReadUsage(JsonElement owner) =>
        owner.TryGetProperty("usage", out var usage) && usage.ValueKind != JsonValueKind.Null
            ? Require(owner, "usage", JsonValueKind.Object)
            : null;

    private static DateTimeOffset? Created(JsonElement root) =>
        root.TryGetProperty("created", out var created)
        && created.ValueKind == JsonValueKind.Number
        && created.TryGetDouble(out var seconds)
            ? UnixTime.FromSeconds(seconds)
            : null;

    private static TypeValidationException Invalid(string message, JsonElement value) =>
        new("Invalid Alibaba chat response: " + message, value.Clone());

    private static JsonElement Require(JsonElement owner, string name, JsonValueKind kind)
    {
        if (
            owner.ValueKind == JsonValueKind.Object
            && owner.TryGetProperty(name, out var value)
            && value.ValueKind == kind
        )
        {
            return value;
        }

        throw Invalid("'" + name + "' is missing or has the wrong type.", owner);
    }

    private static string RequireString(JsonElement owner, string name) =>
        Require(owner, name, JsonValueKind.String).GetStringValue()!;

    private static string? NullishString(JsonElement owner, string name)
    {
        if (
            owner.ValueKind == JsonValueKind.Object
            && owner.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null
        )
        {
            return value.ValueKind == JsonValueKind.String
                ? value.GetStringValue()
                : throw Invalid("'" + name + "' must be a string.", owner);
        }

        return null;
    }

    private static JsonDocument ParseResponse(ProviderTextResponse response)
    {
        var document = ResponseHandlers.ParseJsonResponseDocument(response);
        if (document.RootElement.ValueKind != JsonValueKind.Object)
        {
            var root = document.RootElement.Clone();
            document.Dispose();
            throw Invalid("The response must be an object.", root);
        }

        return document;
    }

    private static IReadOnlyList<ModelMessage> InjectJsonInstructionIntoMessages(
        IReadOnlyList<ModelMessage> messages,
        JsonElement? schema
    )
    {
        var first = messages.Count > 0 ? messages[0] as SystemModelMessage : null;
        var instruction = Vercel.AI.GenerateText.JsonInstructions.InjectJsonInstruction(
            first?.Content,
            schema
        );
        var result = new List<ModelMessage>
        {
            new SystemModelMessage(instruction, first?.ProviderOptions),
        };
        for (var i = first != null ? 1 : 0; i < messages.Count; i++)
        {
            result.Add(messages[i]);
        }

        return result;
    }

    /// <summary>Builds the request body for the Alibaba API call. Maps to <c>getArgs</c>.</summary>
    private (JsonObject Args, List<CallWarning> Warnings) GetArgs(LanguageModelCallOptions options)
    {
        var warnings = new List<CallWarning>();
        var cacheControlValidator = new AlibabaCacheControlValidator();
        var alibaba =
            options.ProviderOptions != null
            && options.ProviderOptions.TryGetValue(AlibabaProvider.ProviderId, out var bag)
            && bag.ValueKind == JsonValueKind.Object
                ? bag
                : (JsonElement?)null;

        // Warn about unsupported features.
        if (options.FrequencyPenalty != null)
        {
            warnings.Add(new CallWarning("unsupported", "frequencyPenalty", null));
        }

        // Preserved thinking defaults to on for models that support it. An explicit option always passes through.
        // Unsupported models without an explicit option omit the wire field.
        var preserveThinking = ReadBool(alibaba, "preserveThinking")
            ?? (
                SupportsPreservedThinkingChecker.SupportsPreservedThinking(ModelId)
                    ? true
                    : (bool?)null
            );

        var hasJson = options.JsonResponse || options.JsonSchema != null;
        var hasSchema =
            options.JsonSchema is
            { ValueKind: not (JsonValueKind.Undefined or JsonValueKind.Null) };
        var useJsonSchema =
            hasJson
            && hasSchema
            && SupportsJsonSchemaOutputChecker.SupportsJsonSchemaOutput(ModelId);
        var useJsonObject = hasJson && !useJsonSchema;

        if (useJsonObject && hasSchema)
        {
            warnings.Add(
                new CallWarning(
                    "compatibility",
                    "responseFormat JSON schema",
                    "Alibaba does not support JSON Schema output for model "
                        + ModelId
                        + ". "
                        + "JSON Object mode is used instead. The schema was injected into the system message and will only be validated locally."
                )
            );
        }

        var prompt = useJsonObject
            ? InjectJsonInstructionIntoMessages(
                options.Prompt,
                hasSchema ? options.JsonSchema : null
            )
            : options.Prompt;

        var args = new JsonObject { ["model"] = ModelId };
        Set(args, "max_tokens", options.MaxOutputTokens);
        Set(args, "temperature", options.Temperature);
        Set(args, "top_p", options.TopP);
        Set(args, "top_k", options.TopK);
        Set(args, "presence_penalty", options.PresencePenalty);
        if (options.StopSequences != null)
        {
            args["stop"] = new JsonArray(
                options.StopSequences.Select(stop => (JsonNode?)stop).ToArray()
            );
        }

        Set(args, "seed", options.Seed);

        if (hasJson)
        {
            if (useJsonSchema)
            {
                var schema = new JsonObject
                {
                    ["schema"] = options.JsonSchema!.Value.ToNode(),
                    ["name"] = options.JsonSchemaName ?? "response",
                };
                if (options.JsonSchemaDescription != null)
                {
                    schema["description"] = options.JsonSchemaDescription;
                }

                args["response_format"] = new JsonObject
                {
                    ["type"] = "json_schema",
                    ["json_schema"] = schema,
                };
            }
            else
            {
                args["response_format"] = new JsonObject { ["type"] = "json_object" };
            }
        }

        foreach (
            var pair in ResolveAlibabaThinking(
                options.Reasoning,
                AlibabaModelCatalog.GetAlibabaLanguageModelEntry(ModelId).PortableEfforts,
                alibaba,
                warnings
            )
        )
        {
            args[pair.Key] = pair.Value;
        }

        if (preserveThinking is { } preserve)
        {
            args["preserve_thinking"] = preserve;
        }

        if (
            alibaba is { } alibabaForCache
            && alibabaForCache.TryGetProperty("promptCacheOptions", out var promptCacheOptions)
            && promptCacheOptions.ValueKind == JsonValueKind.Object
        )
        {
            args["prompt_cache_options"] = promptCacheOptions.ToNode();
        }

        // Convert messages with cache control support.
        args["messages"] = AlibabaChatMessages.Convert(
            prompt,
            preserveThinking ?? false,
            cacheControlValidator
        );

        var prepared = AlibabaPrepareTools.Prepare(options.Tools, options.ToolChoice);
        warnings.AddRange(cacheControlValidator.Warnings);

        if (prepared.Tools != null)
        {
            args["tools"] = prepared.Tools;
        }

        if (prepared.ToolChoice != null)
        {
            args["tool_choice"] = prepared.ToolChoice;
        }

        if (prepared.Tools != null && ReadBool(alibaba, "parallelToolCalls") is { } parallel)
        {
            args["parallel_tool_calls"] = parallel;
        }

        warnings.AddRange(prepared.ToolWarnings);
        return (args, warnings);
    }

    private static void Set(JsonObject target, string name, int? value)
    {
        if (value != null)
        {
            target[name] = value;
        }
    }

    private static void Set(JsonObject target, string name, double? value)
    {
        if (value != null)
        {
            target[name] = value;
        }
    }

    private static List<KeyValuePair<string, JsonNode?>> ResolveAlibabaThinking(
        string? reasoning,
        IReadOnlyList<string>? portableEfforts,
        JsonElement? alibaba,
        List<CallWarning> warnings
    )
    {
        var result = new List<KeyValuePair<string, JsonNode?>>();
        var reasoningEffort = ReadString(alibaba, "reasoningEffort");
        var enableThinking = ReadBool(alibaba, "enableThinking");
        var budget =
            alibaba is { } alibabaOptions
            && alibabaOptions.TryGetProperty("thinkingBudget", out var budgetElement)
            && budgetElement.ValueKind == JsonValueKind.Number
                ? budgetElement.ToNode()
                : null;
        if (enableThinking != null || budget != null || reasoningEffort != null)
        {
            if (enableThinking != null)
            {
                result.Add(new KeyValuePair<string, JsonNode?>("enable_thinking", enableThinking));
            }

            if (budget != null)
            {
                result.Add(new KeyValuePair<string, JsonNode?>("thinking_budget", budget));
            }

            if (reasoningEffort != null)
            {
                result.Add(
                    new KeyValuePair<string, JsonNode?>("reasoning_effort", reasoningEffort)
                );
            }

            return result;
        }

        if (!ReasoningMap.IsCustomReasoning(reasoning))
        {
            return result;
        }

        if (portableEfforts == null)
        {
            result.Add(new KeyValuePair<string, JsonNode?>("reasoning_effort", reasoning));
            return result;
        }

        if (portableEfforts.Count > 0)
        {
            var effortWarnings = new List<ModelWarning>();
            var effortMap = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var effort in portableEfforts)
            {
                effortMap[effort] = effort;
            }

            var mappedEffort = ReasoningMap.MapReasoningToProviderEffort(
                reasoning,
                effortMap,
                effortWarnings
            );
            foreach (var warning in effortWarnings)
            {
                if (ReasoningMap.ToCallWarning(warning) is { } effortCallWarning)
                {
                    warnings.Add(effortCallWarning);
                }
            }

            if (mappedEffort != null)
            {
                result.Add(new KeyValuePair<string, JsonNode?>("reasoning_effort", mappedEffort));
            }

            return result;
        }

        if (reasoning == "none")
        {
            result.Add(new KeyValuePair<string, JsonNode?>("enable_thinking", false));
            return result;
        }

        var modelWarnings = new List<ModelWarning>();
        var thinkingBudget = ReasoningMap.MapReasoningToProviderBudget(
            reasoning!,
            MaxThinkingBudget,
            MaxThinkingBudget,
            modelWarnings
        );
        foreach (var warning in modelWarnings)
        {
            if (ReasoningMap.ToCallWarning(warning) is { } callWarning)
            {
                warnings.Add(callWarning);
            }
        }

        result.Add(new KeyValuePair<string, JsonNode?>("enable_thinking", true));
        result.Add(new KeyValuePair<string, JsonNode?>("thinking_budget", thinkingBudget));
        return result;
    }

    private static string? ReadString(JsonElement? bag, string name)
    {
        return
            bag is { } options
            && options.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;
    }

    private static bool? ReadBool(JsonElement? bag, string name)
    {
        return
            bag is { } options
            && options.TryGetProperty(name, out var value)
            && (value.ValueKind == JsonValueKind.True || value.ValueKind == JsonValueKind.False)
            ? value.GetBoolean()
            : null;
    }

    private async IAsyncEnumerable<LanguageModelStreamPart> StreamAsync(
        LanguageModelCallOptions options,
        List<CallWarning> warnings,
        OpenAICompatibleSseResponse sse,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        using var disposable = sse;
        var toolCalls = new StreamingToolCallTracker(_generateId);

        // A clean end without the provider's completion signal is interrupted.
        var finishReason = FinishReason.Interrupted;
        string? rawFinishReason = null;
        JsonElement? usage = null;
        var isFirstChunk = true;
        var activeText = false;
        string? activeReasoningId = null;

        yield return new StreamStartStreamPart(warnings);

        await foreach (var data in sse.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            if (options.IncludeRawChunks)
            {
                yield return new RawStreamPart(data);
            }

            var parsed = JsonParsing.SafeParse(data);
            if (!parsed.Success)
            {
                finishReason = FinishReason.Error;
                rawFinishReason = null;
                yield return new ErrorStreamPart(parsed.Error!);
                continue;
            }

            var parts = new List<LanguageModelStreamPart>();
            try
            {
                Handle(parsed.Value!.Value);
            }
            catch (TypeValidationException error)
            {
                finishReason = FinishReason.Error;
                rawFinishReason = null;
                parts.Add(new ErrorStreamPart(error.Message));
            }

            foreach (var part in parts)
            {
                yield return part;
            }

            void Handle(JsonElement value)
            {
                if (value.ValueKind != JsonValueKind.Object)
                {
                    throw Invalid("The chunk must be an object.", value);
                }

                // Validate the whole chunk before it changes any stream state.
                var choices = Require(value, "choices", JsonValueKind.Array);
                var chunkId = NullishString(value, "id");
                var chunkModel = NullishString(value, "model");
                var chunkUsage = ReadUsage(value);

                JsonElement choice = default;
                string? reasoningContent = null;
                string? textContent = null;
                string? finish = null;
                var toolDeltas = new List<StreamingToolCallDelta>();
                if (choices.GetArrayLength() > 0)
                {
                    choice = choices[0];
                    var delta = Require(choice, "delta", JsonValueKind.Object);
                    finish = NullishString(choice, "finish_reason");
                    reasoningContent = NullishString(delta, "reasoning_content");
                    textContent = NullishString(delta, "content");
                    if (
                        delta.TryGetProperty("tool_calls", out var deltaToolCalls)
                        && deltaToolCalls.ValueKind == JsonValueKind.Array
                    )
                    {
                        foreach (var toolCall in deltaToolCalls.EnumerateArray())
                        {
                            JsonElement function = default;
                            if (
                                toolCall.TryGetProperty("function", out var functionValue)
                                && functionValue.ValueKind != JsonValueKind.Null
                            )
                            {
                                function = Require(toolCall, "function", JsonValueKind.Object);
                            }

                            int? index =
                                toolCall.TryGetProperty("index", out var indexValue)
                                && indexValue.ValueKind == JsonValueKind.Number
                                && indexValue.TryGetInt32(out var indexNumber)
                                    ? indexNumber
                                    : null;
                            toolDeltas.Add(
                                new StreamingToolCallDelta(
                                    index,
                                    NullishString(toolCall, "id"),
                                    function.ValueKind == JsonValueKind.Object
                                        ? NullishString(function, "name")
                                        : null,
                                    function.ValueKind == JsonValueKind.Object
                                        ? NullishString(function, "arguments")
                                        : null
                                )
                            );
                        }
                    }
                }

                // Emit response metadata on the first chunk.
                if (isFirstChunk)
                {
                    isFirstChunk = false;
                    parts.Add(new ResponseMetadataStreamPart(chunkId, chunkModel, Created(value)));
                }

                // Track usage (appears in the final chunk).
                if (chunkUsage != null)
                {
                    usage = chunkUsage;
                }

                // Skip processing if there are no choices (usage-only chunk).
                if (choices.GetArrayLength() == 0)
                {
                    return;
                }

                // Reasoning content streaming (Alibaba thinking mode).
                if (!string.IsNullOrEmpty(reasoningContent))
                {
                    if (activeReasoningId == null)
                    {
                        // End any active text before starting reasoning.
                        if (activeText)
                        {
                            parts.Add(new TextEndStreamPart(TextId));
                            activeText = false;
                        }

                        activeReasoningId = _generateId();
                        parts.Add(new ReasoningStartStreamPart(activeReasoningId));
                    }

                    parts.Add(new ReasoningDeltaStreamPart(activeReasoningId, reasoningContent!));
                }

                // Text content streaming.
                if (!string.IsNullOrEmpty(textContent))
                {
                    // End any active reasoning before starting text.
                    if (activeReasoningId != null)
                    {
                        parts.Add(new ReasoningEndStreamPart(activeReasoningId));
                        activeReasoningId = null;
                    }

                    if (!activeText)
                    {
                        parts.Add(new TextStartStreamPart(TextId));
                        activeText = true;
                    }

                    parts.Add(new TextDeltaStreamPart(TextId, textContent!));
                }

                // Tool call streaming.
                if (toolDeltas.Count > 0)
                {
                    // End any active reasoning or text before tool calls.
                    if (activeReasoningId != null)
                    {
                        parts.Add(new ReasoningEndStreamPart(activeReasoningId));
                        activeReasoningId = null;
                    }

                    if (activeText)
                    {
                        parts.Add(new TextEndStreamPart(TextId));
                        activeText = false;
                    }

                    foreach (var toolDelta in toolDeltas)
                    {
                        var input = toolCalls.ProcessDelta(toolDelta);
                        if (input == null)
                        {
                            continue;
                        }

                        if (input.Started)
                        {
                            parts.Add(new ToolInputStartStreamPart(input.Id, input.Name));
                        }

                        if (input.ArgumentsDelta != null)
                        {
                            parts.Add(new ToolInputDeltaStreamPart(input.Id, input.ArgumentsDelta));
                        }
                    }
                }

                if (finish != null)
                {
                    finishReason = MapAlibabaFinishReason(finish);
                    rawFinishReason = finish;
                }
            }
        }

        if (activeReasoningId != null)
        {
            yield return new ReasoningEndStreamPart(activeReasoningId);
        }

        if (activeText)
        {
            yield return new TextEndStreamPart(TextId);
        }

        foreach (var call in toolCalls.Flush())
        {
            yield return new ToolInputEndStreamPart(call.ToolCallId);
            yield return call;
        }

        yield return new FinishStreamPart(
            finishReason,
            ConvertAlibabaUsage.Convert(usage),
            rawFinishReason
        );
    }
}
