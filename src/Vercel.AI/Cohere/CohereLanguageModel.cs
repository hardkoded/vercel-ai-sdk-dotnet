// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Cohere;

/// <summary>Cohere v2 chat model.</summary>
public sealed class CohereLanguageModel : ILanguageModel
{
    private const int MaxThinkingBudget = 32768;

    private static readonly string[] s_safetyModes = ["CONTEXTUAL", "STRICT", "OFF"];

    private static readonly string[] s_citationModes =
    [
        "ENABLED",
        "DISABLED",
        "FAST",
        "ACCURATE",
        "OFF",
    ];

    private readonly CohereProvider _provider;

    /// <summary>Creates a model.</summary>
    public CohereLanguageModel(CohereProvider provider, string modelId)
    {
        _provider = provider;
        ModelId = modelId;
    }

    // The parts of cohereChatResponseSchema that DoGenerateAsync does not check as it reads.
    private static readonly JsonNode ResponseSchema = JsonStrings.ParseLiteral(
        """{"type":"object","required":["message","finish_reason"],"properties":{"id":{"type":["string","null"]},"generation_id":{"type":["string","null"]},"finish_reason":{"type":"string"},"message":{"type":"object","required":["role"],"properties":{"role":{"type":"string"},"tool_plan":{"type":["string","null"]},"content":{"type":["array","null"],"items":{"anyOf":[{"type":"object","required":["type","text"],"properties":{"type":{"const":"text"},"text":{"type":"string"}}},{"type":"object","required":["type","thinking"],"properties":{"type":{"const":"thinking"},"thinking":{"type":"string"}}}]}},"tool_calls":{"type":["array","null"],"items":{"type":"object","required":["id","type","function"],"properties":{"id":{"type":"string"},"type":{"const":"function"},"function":{"type":"object","required":["name","arguments"],"properties":{"name":{"type":"string"},"arguments":{"type":"string"}}}}}}}}}}"""
    )!;

    /// <inheritdoc />
    public string SpecificationVersion => "V4";

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> SupportedUrls { get; } =
        new Dictionary<string, string> { ["image/*"] = "^https?://.*\\z" };

    /// <inheritdoc />
    public string Provider => CohereProvider.ProviderName;

    /// <inheritdoc />
    public string ModelId { get; }

    private Func<string> GenerateId =>
        _provider.Options.GenerateId ?? (() => JsonValues.GenerateId(string.Empty));

    private Uri ChatUri => ApiKeys.Combine(_provider.Options.BaseUrl, "chat");

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var warnings = new List<CallWarning>();
        var body = Build(options, warnings);
        var response = await PostToApi
            .PostJsonToApiAsync(
                ChatUri.ToString(),
                body,
                ResponseHandlers.CreateJsonResponseHandler<bool>(_ => true),
                CohereError.CohereFailedResponseHandler,
                await _provider
                    .HeadersAsync(options.Headers, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken,
                _provider.Http.ToFetchFunction()
            )
            .ConfigureAwait(false);
        try
        {
            var root = ResponseHandlers.ParseJsonResponse(
                response.RawValue.SourceText(),
                200,
                ChatUri.ToString(),
                response.ResponseHeaders,
                value => JsonResponseSchema.Validate(value, ResponseSchema),
                body
            );
            var content = new List<GeneratedContent>();
            if (
                root.TryGetProperty("message", out var message)
                && message.ValueKind == JsonValueKind.Object
            )
            {
                if (
                    message.TryGetProperty("content", out var parts)
                    && parts.ValueKind == JsonValueKind.Array
                )
                {
                    foreach (var part in parts.EnumerateArray())
                    {
                        var type = String(part, "type");
                        if (type == "text" && String(part, "text") is { Length: > 0 } text)
                        {
                            content.Add(new GeneratedText(text));
                        }
                        else if (
                            type == "thinking"
                            && String(part, "thinking") is { Length: > 0 } thinking
                        )
                        {
                            content.Add(new GeneratedReasoning(thinking));
                        }
                    }
                }

                // Tool-sourced citations have no document to point at, so they are not emitted as sources.
                if (
                    message.TryGetProperty("citations", out var citations)
                    && citations.ValueKind != JsonValueKind.Null
                )
                {
                    if (citations.ValueKind != JsonValueKind.Array)
                    {
                        throw new TypeValidationException(
                            "Cohere message citations must be an array.",
                            citations.Clone()
                        );
                    }

                    foreach (var citation in citations.EnumerateArray())
                    {
                        if (CohereCitation.Parse(citation).ToSource(GenerateId) is { } source)
                        {
                            content.Add(source);
                        }
                    }
                }

                if (
                    message.TryGetProperty("tool_calls", out var toolCalls)
                    && toolCalls.ValueKind == JsonValueKind.Array
                )
                {
                    foreach (var call in toolCalls.EnumerateArray())
                    {
                        var function = call.GetProperty("function");
                        var arguments = String(function, "arguments") ?? string.Empty;

                        // Cohere returns "null" arguments for tools that take no arguments.
                        content.Add(
                            new GeneratedToolCall(
                                String(call, "id") ?? string.Empty,
                                String(function, "name") ?? string.Empty,
                                arguments == "null" ? "{}" : arguments
                            )
                        );
                    }
                }
            }

            var finishReason = String(root, "finish_reason");
            var usage = root.TryGetProperty("usage", out var usageElement)
                ? Usage(usageElement)
                : new LanguageModelUsage(null, null, null);

            // Logprobs are returned when `logprobs` is requested.
            IEnumerable<JsonElement>? logprobs = null;
            if (
                root.TryGetProperty("logprobs", out var logprobsElement)
                && logprobsElement.ValueKind != JsonValueKind.Null
            )
            {
                logprobs = ValidateLogprobs(logprobsElement).EnumerateArray().ToList();
            }

            var providerMetadata = CohereChatProviderMetadata.GetCohereChatProviderMetadata(
                logprobs,
                usage.Raw
            );

            return new LanguageModelGenerateResult(
                content,
                MapFinishReason(finishReason),
                usage,
                finishReason,
                warnings,
                String(root, "id") ?? String(root, "generation_id"),
                providerMetadata,
                rawResponse: response.RawValue.SourceText(),
                responseHeaders: response.ResponseHeaders,
                request: LanguageModelStreamRequest.FromJson(body.StringifyJson())
            );
        }
        catch (TypeValidationException error)
        {
            throw ResponseHandlers.InvalidJsonResponse(
                response.RawValue.SourceText(),
                200,
                ChatUri.ToString(),
                response.ResponseHeaders,
                body,
                error
            );
        }
    }

    /// <inheritdoc />
    public async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var warnings = new List<CallWarning>();
        var body = Build(options, warnings);
        body["stream"] = true;
        var json = body.StringifyJson();
        var response = await PostToApi
            .PostJsonToApiAsync(
                ChatUri.ToString(),
                body,
                (response, url, requestBodyValues, token) =>
                    ResponseHandlers.CreateEventSourceResponseAsync(
                        response,
                        url,
                        requestBodyValues,
                        null,
                        token
                    ),
                CohereError.CohereFailedResponseHandler,
                await _provider
                    .HeadersAsync(options.Headers, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken,
                _provider.Http.ToFetchFunction(HttpCompletionOption.ResponseHeadersRead)
            )
            .ConfigureAwait(false);
        return new LanguageModelStreamResult(
            StreamAsync(options, warnings, response.Value, GenerateId, cancellationToken),
            LanguageModelStreamRequest.FromJson(json),
            new LanguageModelStreamResponse(response.ResponseHeaders)
        );
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> StreamAsync(
        LanguageModelCallOptions options,
        List<CallWarning> warnings,
        IAsyncEnumerable<JsonParseResult> source,
        Func<string> generateId,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var events = source.GetAsyncEnumerator(cancellationToken);
        try
        {
            var hasEvent = await events.MoveNextAsync().ConfigureAwait(false);
            yield return new StreamStartStreamPart(warnings);
            var state = new StreamState(options.IncludeRawChunks, generateId);
            while (hasEvent)
            {
                foreach (var part in state.Read(events.Current))
                {
                    yield return part;
                }

                hasEvent = await events.MoveNextAsync().ConfigureAwait(false);
            }

            yield return new FinishStreamPart(
                state.FinishReason,
                state.Usage,
                state.RawFinishReason,
                CohereChatProviderMetadata.GetCohereChatProviderMetadata(
                    state.Logprobs.Count > 0 ? state.Logprobs : null,
                    state.Usage.Raw
                )
            );
        }
        finally
        {
            await events.DisposeAsync().ConfigureAwait(false);
        }
    }

    private JsonObject Build(LanguageModelCallOptions options, List<CallWarning> warnings)
    {
        var (messages, documents, promptWarnings) = ConvertToCohereChatPrompt.Convert(
            options.Prompt
        );
        warnings.AddRange(promptWarnings);
        var body = new JsonObject
        {
            ["model"] = ModelId,
            ["frequency_penalty"] = options.FrequencyPenalty,
            ["presence_penalty"] = options.PresencePenalty,
            ["max_tokens"] = options.MaxOutputTokens,
            ["temperature"] = options.Temperature,
            ["p"] = options.TopP,
            ["k"] = options.TopK,
            ["seed"] = options.Seed,
            ["stop_sequences"] =
                options.StopSequences == null
                    ? null
                    : new JsonArray(
                        options.StopSequences.Select(stop => (JsonNode?)stop).ToArray()
                    ),
            ["response_format"] =
                options.JsonSchema is { } schema
                    ? new JsonObject { ["type"] = "json_object", ["json_schema"] = schema.ToNode() }
                : options.JsonResponse ? new JsonObject { ["type"] = "json_object" }
                : null,
            ["messages"] = messages,
        };
        AddTools(body, options, warnings);
        if (documents.Count > 0)
        {
            body["documents"] = documents;
        }

        AddProviderOptions(body, options);
        if (Thinking(options, warnings) is { } thinking)
        {
            body["thinking"] = thinking;
        }

        // Unset settings are left out of the request.
        foreach (
            var name in body.Where(pair => pair.Value is null).Select(pair => pair.Key).ToList()
        )
        {
            body.Remove(name);
        }

        return body;
    }

    private static void AddTools(
        JsonObject body,
        LanguageModelCallOptions options,
        List<CallWarning> warnings
    )
    {
        var prepared = CoherePrepareTools.Prepare(options.Tools, options.ToolChoice);
        warnings.AddRange(prepared.ToolWarnings);
        if (prepared.Tools is null)
        {
            return;
        }

        body["tools"] = prepared.Tools;
        body["tool_choice"] = prepared.ToolChoice;
    }

    // Provider options win over the top-level reasoning setting.
    private static JsonObject? Thinking(
        LanguageModelCallOptions options,
        List<CallWarning> warnings
    )
    {
        if (
            options.ProviderOptions != null
            && options.ProviderOptions.TryGetValue(CohereProvider.ProviderName, out var cohere)
            && cohere.ValueKind == JsonValueKind.Object
            && cohere.TryGetProperty("thinking", out var thinking)
            && thinking.ValueKind == JsonValueKind.Object
        )
        {
            var result = new JsonObject { ["type"] = String(thinking, "type") ?? "enabled" };
            if (
                thinking.TryGetProperty("tokenBudget", out var budget)
                && budget.ValueKind == JsonValueKind.Number
            )
            {
                result["token_budget"] = budget.GetInt32();
            }

            return result;
        }

        if (!ReasoningMap.IsCustomReasoning(options.Reasoning))
        {
            return null;
        }

        if (options.Reasoning == "none")
        {
            return new JsonObject { ["type"] = "disabled" };
        }

        var modelWarnings = new List<ModelWarning>();
        var tokenBudget = ReasoningMap.MapReasoningToProviderBudget(
            options.Reasoning!,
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

        return new JsonObject { ["type"] = "enabled", ["token_budget"] = tokenBudget };
    }

    // Upstream cohereLanguageModelChatOptions: a parameter is only added to the request when its option is set.
    private static void AddProviderOptions(JsonObject body, LanguageModelCallOptions options)
    {
        if (
            options.ProviderOptions is null
            || !options.ProviderOptions.TryGetValue(CohereProvider.ProviderName, out var cohere)
            || cohere.ValueKind != JsonValueKind.Object
        )
        {
            return;
        }

        if (OptionValue(cohere, "safetyMode") is { } safetyMode)
        {
            body["safety_mode"] = EnumOption(safetyMode, "safetyMode", s_safetyModes);
        }

        if (OptionValue(cohere, "citationOptions") is { } citationOptions)
        {
            if (citationOptions.ValueKind != JsonValueKind.Object)
            {
                throw InvalidOption("citationOptions", citationOptions);
            }

            var citationMode = OptionValue(citationOptions, "mode");
            body["citation_options"] = new JsonObject
            {
                ["mode"] = citationMode is { } mode
                    ? EnumOption(mode, "citationOptions.mode", s_citationModes)
                    : null,
            };
        }

        if (OptionValue(cohere, "strictTools") is { } strictTools)
        {
            body["strict_tools"] = BooleanOption(strictTools, "strictTools");
        }

        if (OptionValue(cohere, "logprobs") is { } logprobs)
        {
            body["logprobs"] = BooleanOption(logprobs, "logprobs");
        }

        if (OptionValue(cohere, "priority") is { } priority)
        {
            if (priority.ValueKind != JsonValueKind.Number)
            {
                throw InvalidOption("priority", priority);
            }

            body["priority"] = priority.ToNode();
        }
    }

    private static JsonElement? OptionValue(JsonElement options, string name) =>
        options.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null
            ? value
            : null;

    private static string EnumOption(JsonElement value, string name, string[] allowed) =>
        value.ValueKind == JsonValueKind.String
        && value.GetStringValue() is { } text
        && Array.IndexOf(allowed, text) >= 0
            ? text
            : throw InvalidOption(name, value);

    private static bool BooleanOption(JsonElement value, string name) =>
        value.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? value.GetBoolean()
            : throw InvalidOption(name, value);

    private static TypeValidationException InvalidOption(string name, JsonElement value) =>
        new("Invalid Cohere provider option " + name + ".", value.Clone());

    // The log probabilities of the tokens of one text chunk: { text, token_ids, logprobs }.
    private static JsonElement ValidateLogprobs(JsonElement logprobs)
    {
        if (logprobs.ValueKind != JsonValueKind.Array)
        {
            throw new TypeValidationException(
                "Cohere logprobs must be an array.",
                logprobs.Clone()
            );
        }

        foreach (var item in logprobs.EnumerateArray())
        {
            ValidateLogprobsItem(item);
        }

        return logprobs;
    }

    private static void ValidateLogprobsItem(JsonElement item)
    {
        if (item.ValueKind != JsonValueKind.Object)
        {
            throw new TypeValidationException(
                "Cohere logprobs entry must be an object.",
                item.Clone()
            );
        }

        if (
            item.TryGetProperty("text", out var text)
            && text.ValueKind is not (JsonValueKind.String or JsonValueKind.Null)
        )
        {
            throw new TypeValidationException(
                "Cohere logprobs text must be a string.",
                item.Clone()
            );
        }

        foreach (var name in new[] { "token_ids", "logprobs" })
        {
            if (
                !item.TryGetProperty(name, out var numbers)
                || numbers.ValueKind == JsonValueKind.Null
            )
            {
                continue;
            }

            if (
                numbers.ValueKind != JsonValueKind.Array
                || numbers.EnumerateArray().Any(number => number.ValueKind != JsonValueKind.Number)
            )
            {
                throw new TypeValidationException(
                    "Cohere logprobs " + name + " must be an array of numbers.",
                    item.Clone()
                );
            }
        }
    }

    private static FinishReason MapFinishReason(string? finishReason)
    {
        return finishReason switch
        {
            "COMPLETE" or "STOP_SEQUENCE" => FinishReason.Stop,
            "MAX_TOKENS" => FinishReason.Length,
            "ERROR" => FinishReason.Error,
            "TOOL_CALL" => FinishReason.ToolCalls,
            _ => FinishReason.Other,
        };
    }

    // Input and output come from usage.tokens, which Cohere may leave out. Billed units are a different measure
    // than tokens, so they are never used as token counts. They are returned in providerMetadata.cohere.billedUnits.
    // The usage object is kept unchanged as raw usage.
    private static LanguageModelUsage Usage(JsonElement usage)
    {
        if (usage.ValueKind == JsonValueKind.Null)
        {
            return new LanguageModelUsage(null, null, null);
        }

        if (usage.ValueKind != JsonValueKind.Object)
        {
            throw new TypeValidationException("Cohere usage must be an object.", usage.Clone());
        }

        double? input = null;
        double? output = null;
        double? reasoning = null;
        if (
            usage.TryGetProperty("tokens", out var tokens)
            && tokens.ValueKind != JsonValueKind.Null
        )
        {
            input = Count(tokens, "input_tokens", usage);
            output = Count(tokens, "output_tokens", usage);

            // Only reported when the model reasoned. Included in output_tokens.
            reasoning = Count(tokens, "reasoning_tokens", usage);
        }

        if (
            usage.TryGetProperty("billed_units", out var billed)
            && billed.ValueKind != JsonValueKind.Null
        )
        {
            Count(billed, "input_tokens", usage);
            Count(billed, "output_tokens", usage);
            Count(billed, "search_units", usage);
            Count(billed, "classifications", usage);
        }

        double? cacheRead = null;
        if (
            usage.TryGetProperty("cached_tokens", out var cached)
            && cached.ValueKind != JsonValueKind.Null
        )
        {
            cacheRead =
                cached.ValueKind == JsonValueKind.Number
                    ? cached.GetDouble()
                    : throw new TypeValidationException(
                        "Cohere usage.cached_tokens must be a number.",
                        usage.Clone()
                    );
        }

        var noCache = input is not null && cacheRead is not null ? input - cacheRead : input;
        return new LanguageModelUsage(
            input,
            output,
            null,
            cacheRead,
            reasoningTokens: reasoning,
            raw: usage.Clone(),
            noCacheInputTokens: noCache,
            textTokens: output is not null && reasoning is not null
                ? Math.Max(0, output.Value - reasoning.Value)
                : output
        );
    }

    internal static double? Count(JsonElement owner, string name, JsonElement usage)
    {
        if (owner.ValueKind != JsonValueKind.Object)
        {
            throw new TypeValidationException(
                "Cohere usage " + name + " must be a number.",
                usage.Clone()
            );
        }

        if (!owner.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.Number
            ? value.GetDouble()
            : throw new TypeValidationException(
                "Cohere usage " + name + " must be a number.",
                usage.Clone()
            );
    }

    private static string? String(JsonElement element, string name)
    {
        return
            element.ValueKind == JsonValueKind.Object
            && element.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;
    }

    private sealed class StreamState
    {
        // The tool call members of cohereChatChunkSchema.
        private static readonly JsonNode ToolCallStartChunkSchema = JsonStrings.ParseLiteral(
            """{"type":"object","required":["delta"],"properties":{"delta":{"type":"object","required":["message"],"properties":{"message":{"type":"object","required":["tool_calls"],"properties":{"tool_calls":{"type":"object","required":["id","type","function"],"properties":{"id":{"type":"string"},"type":{"const":"function"},"function":{"type":"object","required":["name","arguments"],"properties":{"name":{"type":"string"},"arguments":{"type":"string"}}}}}}}}}}}"""
        )!;

        private static readonly JsonNode ToolCallDeltaChunkSchema = JsonStrings.ParseLiteral(
            """{"type":"object","required":["delta"],"properties":{"delta":{"type":"object","required":["message"],"properties":{"message":{"type":"object","required":["tool_calls"],"properties":{"tool_calls":{"type":"object","required":["function"],"properties":{"function":{"type":"object","required":["arguments"],"properties":{"arguments":{"type":"string"}}}}}}}}}}}"""
        )!;

        private readonly bool _includeRawChunks;
        private readonly Func<string> _generateId;
        private string? _toolCallId;
        private string? _toolName;
        private StringBuilder? _toolArguments;
        private bool _reasoningOpen;

        public StreamState(bool includeRawChunks, Func<string> generateId)
        {
            _includeRawChunks = includeRawChunks;
            _generateId = generateId;
        }

        public FinishReason FinishReason { get; private set; } = FinishReason.Interrupted;

        public string? RawFinishReason { get; private set; }

        public LanguageModelUsage Usage { get; private set; } = new(null, null, null);

        // The log probabilities of the content-delta events, for text and for reasoning.
        public List<JsonElement> Logprobs { get; } = [];

        public List<LanguageModelStreamPart> Read(JsonParseResult parsed)
        {
            var parts = new List<LanguageModelStreamPart>();
            if (_includeRawChunks)
            {
                parts.Add(new RawStreamPart(parsed.RawValue?.SourceText() ?? string.Empty));
            }

            if (!parsed.Success)
            {
                Fail(parts, parsed.Error!);
                return parts;
            }

            var chunk = parsed.Value!.Value;
            var id = chunk.TryGetProperty("index", out var index)
                ? index.GetRawText()
                : string.Empty;
            switch (String(chunk, "type"))
            {
                case "message-start":
                    parts.Add(new ResponseMetadataStreamPart(String(chunk, "id"), null, null));
                    break;
                case "content-start":
                    if (String(Content(chunk), "type") == "thinking")
                    {
                        _reasoningOpen = true;
                        parts.Add(new ReasoningStartStreamPart(id));
                    }
                    else
                    {
                        parts.Add(new TextStartStreamPart(id));
                    }

                    break;
                case "content-delta":
                    if (
                        chunk.TryGetProperty("logprobs", out var chunkLogprobs)
                        && chunkLogprobs.ValueKind != JsonValueKind.Null
                    )
                    {
                        try
                        {
                            ValidateLogprobsItem(chunkLogprobs);
                            Logprobs.Add(chunkLogprobs.Clone());
                        }
                        catch (TypeValidationException error)
                        {
                            Fail(parts, error);
                            break;
                        }
                    }

                    var content = Content(chunk);
                    if (String(content, "thinking") is { } thinking)
                    {
                        parts.Add(new ReasoningDeltaStreamPart(id, thinking));
                    }
                    else
                    {
                        parts.Add(
                            new TextDeltaStreamPart(id, String(content, "text") ?? string.Empty)
                        );
                    }

                    break;
                case "content-end":
                    parts.Add(
                        _reasoningOpen ? new ReasoningEndStreamPart(id) : new TextEndStreamPart(id)
                    );
                    _reasoningOpen = false;
                    break;
                case "citation-start":
                    // The event can arrive without citations, and a single citation may be sent instead of an array.
                    // Tool-only citations have no document, so they are not emitted as sources (matching DoGenerate).
                    try
                    {
                        if (CitationsOf(chunk) is { } citationValue)
                        {
                            foreach (var citation in CohereCitation.ParseMany(citationValue))
                            {
                                if (citation.ToSource(_generateId) is { } source)
                                {
                                    parts.Add(
                                        new DocumentSourceStreamPart(
                                            source.Id,
                                            source.MediaType,
                                            source.Title,
                                            source.Filename,
                                            source.ProviderMetadata
                                        )
                                    );
                                }
                            }
                        }
                    }
                    catch (TypeValidationException error)
                    {
                        Fail(parts, error);
                    }

                    break;
                case "tool-call-start":
                    if (!IsValidChunk(chunk, ToolCallStartChunkSchema, parts))
                    {
                        break;
                    }

                    var call = ToolCall(chunk);
                    _toolCallId = String(call, "id");
                    _toolName = String(call.GetProperty("function"), "name");
                    var initialArguments = String(call.GetProperty("function"), "arguments");
                    _toolArguments = new StringBuilder(initialArguments);
                    parts.Add(
                        new ToolInputStartStreamPart(
                            _toolCallId ?? string.Empty,
                            _toolName ?? string.Empty
                        )
                    );
                    if (!string.IsNullOrEmpty(initialArguments))
                    {
                        parts.Add(
                            new ToolInputDeltaStreamPart(
                                _toolCallId ?? string.Empty,
                                initialArguments!
                            )
                        );
                    }

                    break;
                case "tool-call-delta":
                    if (!IsValidChunk(chunk, ToolCallDeltaChunkSchema, parts))
                    {
                        break;
                    }

                    if (_toolArguments != null)
                    {
                        var argumentsDelta = String(
                            ToolCall(chunk).GetProperty("function"),
                            "arguments"
                        ) ?? string.Empty;
                        _toolArguments.Append(argumentsDelta);
                        parts.Add(
                            new ToolInputDeltaStreamPart(
                                _toolCallId ?? string.Empty,
                                argumentsDelta
                            )
                        );
                    }

                    break;
                case "tool-call-end":
                    if (_toolArguments != null)
                    {
                        var arguments = _toolArguments.ToString().Trim();
                        parts.Add(new ToolInputEndStreamPart(_toolCallId ?? string.Empty));
                        var input = SecureJson.Parse(arguments.Length == 0 ? "{}" : arguments);

                        // Cohere returns "null" arguments for tools that take no arguments.
                        parts.Add(
                            new ToolCallStreamPart(
                                _toolCallId ?? string.Empty,
                                _toolName ?? string.Empty,
                                input.ValueKind == JsonValueKind.Null
                                    ? "{}"
                                    : JsonStrings.Serialize(input)
                            )
                        );
                        _toolArguments = null;
                    }

                    break;
                case "message-end":
                    var delta = chunk.GetProperty("delta");
                    LanguageModelUsage usage;
                    try
                    {
                        usage = CohereLanguageModel.Usage(delta.GetProperty("usage"));
                    }
                    catch (TypeValidationException error)
                    {
                        Fail(parts, error);
                        break;
                    }

                    RawFinishReason = String(delta, "finish_reason");
                    FinishReason = MapFinishReason(RawFinishReason);
                    Usage = usage;
                    break;
            }

            return parts;
        }

        private bool IsValidChunk(
            JsonElement chunk,
            JsonNode schema,
            List<LanguageModelStreamPart> parts
        )
        {
            if (JsonSchemaValidator.TryApply(chunk, schema, out _, out var error))
            {
                return true;
            }

            Fail(parts, new TypeValidationException(error!, chunk.Clone()));
            return false;
        }

        private static JsonElement? CitationsOf(JsonElement chunk)
        {
            if (
                !chunk.TryGetProperty("delta", out var delta)
                || delta.ValueKind != JsonValueKind.Object
                || !delta.TryGetProperty("message", out var message)
                || message.ValueKind != JsonValueKind.Object
                || !message.TryGetProperty("citations", out var citations)
                || citations.ValueKind == JsonValueKind.Null
            )
            {
                return null;
            }

            return citations;
        }

        private static JsonElement Content(JsonElement chunk)
        {
            return chunk.GetProperty("delta").GetProperty("message").GetProperty("content");
        }

        private static JsonElement ToolCall(JsonElement chunk)
        {
            return chunk.GetProperty("delta").GetProperty("message").GetProperty("tool_calls");
        }

        private void Fail(List<LanguageModelStreamPart> parts, Exception error)
        {
            FinishReason = FinishReason.Error;
            RawFinishReason = null;
            parts.Add(new ErrorStreamPart(error.Message));
        }
    }
}
