// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAICompatible;

/// <summary>Chat Completions language model.</summary>
public class OpenAICompatibleLanguageModel : ILanguageModel
{
    private static readonly string[] KnownProviderOptionNames =
    {
        "user",
        "reasoningEffort",
        "textVerbosity",
        "strictJsonSchema",
        "responseFormat",
        "responseFormatDescription",
        "structuredOutputs",
    };

    private readonly OpenAICompatibleProvider _provider;
    private readonly string _providerId;

    /// <summary>Creates a language model.</summary>
    public OpenAICompatibleLanguageModel(OpenAICompatibleProvider provider, string modelId)
        : this(provider, modelId, null) { }

    /// <summary>Creates a language model with an explicit provider id such as <c>anthropic.beta</c>.</summary>
    public OpenAICompatibleLanguageModel(
        OpenAICompatibleProvider provider,
        string modelId,
        string? providerId
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _providerId = providerId
            ?? OpenAICompatibleChat.Qualify(provider.Options.ProviderName, "chat");
        SupportsStructuredOutputs = provider.Options.SupportsStructuredOutputs;
    }

    /// <inheritdoc />
    public string SpecificationVersion => "V4";

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> SupportedUrls =>
        _provider.Options.SupportedUrls ?? UrlSupport.None;

    /// <inheritdoc />
    public string Provider => _providerId;

    /// <summary>Provider-options key. The segment before the first dot of <see cref="Provider"/>.</summary>
    public string ProviderOptionsName => OpenAICompatibleChat.BaseProviderName(Provider);

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>When true, JSON schema responses use <c>json_schema</c>.</summary>
    public bool SupportsStructuredOutputs { get; set; }

    /// <summary>When set, chat calls use this URL instead of the provider chat route.</summary>
    public Uri? Endpoint { get; set; }

    /// <summary>
    /// Builds the body and warnings <see cref="DoGenerateAsync"/> would send, without a network call or <c>stream</c>
    /// fields. Call headers and the cancellation token are not applied.
    /// </summary>
    /// <remarks>Maps to <c>prepareRequest</c>.</remarks>
    public OpenAICompatiblePreparedRequest PrepareRequest(LanguageModelCallOptions options)
    {
        var prepared = Prepare(options ?? new LanguageModelCallOptions(), stream: false);
        return new OpenAICompatiblePreparedRequest(prepared.Body, prepared.Warnings);
    }

    /// <summary>
    /// Converts a Chat Completions response body into a generate result, without a network call. The result has no
    /// warnings, raw response or response headers. Throws <see cref="TypeValidationException"/> when the body is not a
    /// response object and <see cref="InvalidResponseDataException"/> when it has no choices.
    /// </summary>
    /// <param name="body">The unvalidated response body.</param>
    /// <param name="providerOptions">The request's provider options, so the provider metadata key matches <see cref="DoGenerateAsync"/>. Null uses the provider name.</param>
    /// <remarks>Maps to <c>convertResponse</c>.</remarks>
    public LanguageModelGenerateResult ConvertResponse(
        JsonElement body,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
    {
        if (
            body.ValueKind != JsonValueKind.Object
            || !body.TryGetProperty("choices", out var choices)
            || choices.ValueKind != JsonValueKind.Array
        )
        {
            throw new TypeValidationException(
                "Type validation failed: the response body is not a valid chat completion.",
                body
            );
        }

        return ConvertGenerateResponse(
            body,
            OpenAICompatibleChat.ResolveProviderOptionsKey(ProviderOptionsName, providerOptions),
            null,
            false,
            Array.Empty<CallWarning>(),
            null,
            null
        );
    }

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = options ?? new LanguageModelCallOptions();
        var prepared = Prepare(options, stream: false);
        var headers = await _provider
            .CreateHeadersAsync(
                _provider.Options.PrepareCallHeaders?.Invoke(options) ?? options.Headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        var response = await _provider
            .PostJsonAsync(RequestUri(), prepared.Json, headers, cancellationToken)
            .ConfigureAwait(false);
        using var document = JsonDocument.Parse(
            string.IsNullOrWhiteSpace(response.Body) ? "{}" : response.Body
        );
        return ConvertGenerateResponse(
                document.RootElement,
                prepared.MetadataKey,
                prepared.JsonResponseToolName,
                prepared.JsonTextOverridesToolCalls,
                prepared.Warnings,
                response.Body,
                response.Headers
            )
            .WithRequest(LanguageModelStreamRequest.FromJson(prepared.Json));
    }

    private LanguageModelGenerateResult ConvertGenerateResponse(
        JsonElement root,
        string metadataKey,
        string? jsonResponseToolName,
        bool jsonTextOverridesToolCalls,
        IReadOnlyList<CallWarning> warnings,
        string? rawResponse,
        IReadOnlyDictionary<string, string>? responseHeaders
    )
    {
        _provider.Options.ValidateChatResponse?.Invoke(root);
        if (
            !root.TryGetProperty("choices", out var choices)
            || choices.ValueKind != JsonValueKind.Array
            || choices.GetArrayLength() == 0
        )
        {
            throw new InvalidResponseDataException(
                root.Clone(),
                "Response did not contain any choices."
            );
        }

        var choice = choices[0];
        if (
            !choice.TryGetProperty("message", out var message)
            || message.ValueKind != JsonValueKind.Object
        )
        {
            throw new InvalidResponseDataException(
                root.Clone(),
                "Response did not contain any choices."
            );
        }

        var content = new List<GeneratedContent>();
        var reasoning = PreferredString(message, "reasoning_content", "reasoning");
        if (!string.IsNullOrEmpty(reasoning))
        {
            content.Add(new GeneratedReasoning(reasoning!));
        }

        if (message.TryGetProperty("content", out var contentElement))
        {
            foreach (var part in OpenAICompatibleChat.ConvertContent(contentElement))
            {
                if (jsonResponseToolName != null && !part.Reasoning)
                {
                    // The response tool supplies the output. Omit conversational text.
                    continue;
                }

                content.Add(
                    part.Reasoning
                        ? (GeneratedContent)new GeneratedReasoning(part.Text)
                        : new GeneratedText(part.Text)
                );
            }
        }

        // When the model refuses to answer, the API returns the refusal in `refusal` and sets `content` to null,
        // so surface it as text instead of dropping it. A non-string refusal, such as `false`, is ignored.
        var hasRefusal =
            message.TryGetProperty("refusal", out var refusalElement)
            && refusalElement.ValueKind == JsonValueKind.String
            && refusalElement.GetString() is { Length: > 0 };
        if (hasRefusal && jsonResponseToolName == null)
        {
            content.Add(new GeneratedText(refusalElement.GetString()!));
        }

        if (
            message.TryGetProperty("tool_calls", out var toolCalls)
            && toolCalls.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var call in toolCalls.EnumerateArray())
            {
                if (
                    call.ValueKind != JsonValueKind.Object
                    || !call.TryGetProperty("function", out var function)
                )
                {
                    continue;
                }

                var id =
                    call.TryGetProperty("id", out var idElement)
                    && idElement.ValueKind == JsonValueKind.String
                        ? idElement.GetString()
                        : null;
                if (string.IsNullOrEmpty(id))
                {
                    id = JsonValues.GenerateId("call_");
                }

                var toolName = function.TryGetProperty("name", out var name)
                    ? name.GetString() ?? string.Empty
                    : string.Empty;
                var toolArguments =
                    function.TryGetProperty("arguments", out var arguments)
                    && arguments.ValueKind == JsonValueKind.String
                        ? arguments.GetString() ?? "{}"
                        : "{}";
                if (toolName == jsonResponseToolName)
                {
                    content.Add(new GeneratedText(toolArguments));
                    continue;
                }

                var signature = ReadWireSignature(call);
                JsonElement? metadata = string.IsNullOrEmpty(signature)
                    ? null
                    : OpenAICompatibleChat.ThoughtSignatureMetadata(metadataKey, signature!);
                content.Add(new GeneratedToolCall(id!, toolName, toolArguments, metadata));
            }
        }

        var raw =
            choice.TryGetProperty("finish_reason", out var finish)
            && finish.ValueKind == JsonValueKind.String
                ? finish.GetString()
                : null;
        var usage = root.TryGetProperty("usage", out var usageElement)
            ? OpenAICompatibleChat.ConvertUsage(usageElement)
            : OpenAICompatibleUsage.Missing;
        var extracted = _provider.Options.MetadataExtractor?.ExtractMetadata(root);
        var metadataElement = OpenAICompatibleChat.ProviderMetadata(
            metadataKey,
            extracted,
            usage.AcceptedPredictionTokens,
            usage.RejectedPredictionTokens,
            _provider.Options.ExtractResponseHeaderMetadata?.Invoke(responseHeaders)
        );
        var finishReason = MapFinish(raw, hasRefusal);
        if (
            jsonResponseToolName != null
            && raw == "tool_calls"
            && content.Any(part => part is GeneratedText)
            && !content.Any(part => part is GeneratedToolCall)
        )
        {
            finishReason = FinishReason.Stop;
        }

        if (
            jsonTextOverridesToolCalls
            && raw == "tool_calls"
            && content.Any(part => part is GeneratedText { Text.Length: > 0 })
        )
        {
            // The model can repeat a tool call after valid JSON text. The text is the final answer.
            content.RemoveAll(part => part is GeneratedToolCall);
            finishReason = FinishReason.Stop;
        }

        return new LanguageModelGenerateResult(
            content,
            finishReason,
            ModelUsage(usageElement, usage),
            raw,
            warnings,
            ResponseString(root, "id"),
            metadataElement,
            rawResponse,
            ResponseString(root, "model"),
            ResponseTimestamp(root),
            responseHeaders
        );
    }

    /// <inheritdoc />
    public async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = options ?? new LanguageModelCallOptions();
        var prepared = Prepare(options, stream: true);
        var headers = await _provider
            .CreateHeadersAsync(
                _provider.Options.PrepareCallHeaders?.Invoke(options) ?? options.Headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        var sse = await _provider
            .PostSseAsync(RequestUri(), prepared.Json, headers, cancellationToken)
            .ConfigureAwait(false);
        try
        {
            var stream = StreamAsync(options, prepared, sse, cancellationToken);
            if (prepared.JsonResponseToolName != null)
            {
                stream = JsonResponseTools.ConvertJsonResponseToolStream(
                    stream,
                    prepared.JsonResponseToolName,
                    cancellationToken
                );
            }

            return new LanguageModelStreamResult(
                new ReleasingAsyncEnumerable<LanguageModelStreamPart>(stream, sse),
                LanguageModelStreamRequest.FromJson(prepared.Json),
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

    private async IAsyncEnumerable<LanguageModelStreamPart> StreamAsync(
        LanguageModelCallOptions options,
        PreparedRequest prepared,
        OpenAICompatibleSseResponse sse,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        using var disposable = sse;
        yield return new StreamStartStreamPart(prepared.Warnings);

        var toolCalls = new StreamingToolCallTracker();
        var pending = new Dictionary<int, PendingTool>();
        var forwarded = new HashSet<int>();
        var signatures = new Dictionary<string, string>(StringComparer.Ordinal);
        string? finishRaw = null;
        var sawFinish = false;
        JsonElement? usageElement = null;
        JsonElement? choiceUsageElement = null;
        var metadataSent = false;
        var textOpen = false;
        var textBlockId = _provider.Options.TextBlockId;
        var streamToolInput = _provider.Options.StreamToolInput;
        var reasoningBlockId = _provider.Options.ReasoningBlockId ?? (static () => "reasoning-0");
        var sawText = false;
        string? reasoningId = null;
        var failed = false;
        var hasRefusal = false;
        var metadataExtractor = _provider.Options.MetadataExtractor?.CreateStreamExtractor();

        await foreach (var data in sse.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            if (options.IncludeRawChunks)
            {
                yield return new RawStreamPart(data);
            }

            JsonNode? node = null;
            JsonException? parseError = null;
            try
            {
                node = JsonNode.Parse(data);
            }
            catch (JsonException exception)
            {
                parseError = exception;
            }

            if (parseError != null)
            {
                failed = true;
                sawFinish = true;
                finishRaw = null;
                yield return new ErrorStreamPart(new JsonParseException(data, parseError));
                continue;
            }

            if (node is not JsonObject root)
            {
                failed = true;
                sawFinish = true;
                finishRaw = null;
                yield return new ErrorStreamPart("The provider stream chunk could not be parsed.");
                continue;
            }

            if (root["error"] != null)
            {
                failed = true;
                sawFinish = true;
                finishRaw = null;
                // The error object is kept as sent, like upstream `error: chunk.value.error`.
                yield return new ErrorStreamPart(
                    _provider.Options.CreateStreamError?.Invoke(root)
                        ?? new ProviderStreamError(
                            ErrorText(root["error"]),
                            root["error"]!.DeepClone()
                        )
                );
                continue;
            }

            if (_provider.Options.ValidateChatChunk?.Invoke(root) is { } chunkError)
            {
                failed = true;
                sawFinish = true;
                finishRaw = null;
                yield return new ErrorStreamPart(chunkError);
                continue;
            }

            metadataExtractor?.ProcessChunk(JsonSerializer.SerializeToElement(root));

            if (!metadataSent)
            {
                var id = AsString(root["id"]);
                var model = AsString(root["model"]);
                var created = ReadInt(root, "created");
                if (created == 0)
                {
                    created = null;
                }

                if (!string.IsNullOrEmpty(id) || !string.IsNullOrEmpty(model) || created != null)
                {
                    metadataSent = true;
                    DateTimeOffset? timestamp =
                        created == null ? null : DateTimeOffset.FromUnixTimeSeconds(created.Value);
                    yield return new ResponseMetadataStreamPart(id, model, timestamp);
                }
            }

            if (
                (
                    _provider.Options.StreamUsageFromXGroqOnly
                        ? (root["x_groq"] as JsonObject)?["usage"]
                        : root["usage"] ?? (root["x_groq"] as JsonObject)?["usage"]
                )
                is JsonObject usageObject
            )
            {
                using var usageDocument = JsonDocument.Parse(usageObject.ToJsonString());
                usageElement = usageDocument.RootElement.Clone();
            }

            var choice = root["choices"] is JsonArray { Count: > 0 } choices
                ? choices[0] as JsonObject
                : null;
            if (choice == null)
            {
                continue;
            }

            if (
                _provider.Options.StreamToolIndexAndChoiceUsage
                && choice["usage"] is JsonObject choiceUsageObject
            )
            {
                using var choiceUsageDocument = JsonDocument.Parse(
                    choiceUsageObject.ToJsonString()
                );
                choiceUsageElement = choiceUsageDocument.RootElement.Clone();
            }

            var finishText = AsString(choice["finish_reason"]);
            if (!string.IsNullOrEmpty(finishText))
            {
                finishRaw = finishText;
                sawFinish = true;
            }

            if (choice["delta"] is not JsonObject delta)
            {
                continue;
            }

            var reasoning = PreferredString(delta, "reasoning_content", "reasoning");
            if (!string.IsNullOrEmpty(reasoning))
            {
                foreach (
                    var part in OpenReasoning(
                        textBlockId,
                        reasoningBlockId,
                        ref textOpen,
                        ref reasoningId,
                        reasoning!
                    )
                )
                {
                    yield return part;
                }
            }

            if (delta["content"] != null)
            {
                JsonElement contentElement;
                using (var contentDocument = JsonDocument.Parse(delta["content"]!.ToJsonString()))
                {
                    contentElement = contentDocument.RootElement.Clone();
                }

                foreach (var fragment in OpenAICompatibleChat.ConvertContent(contentElement))
                {
                    if (fragment.Reasoning)
                    {
                        foreach (
                            var part in OpenReasoning(
                                textBlockId,
                                reasoningBlockId,
                                ref textOpen,
                                ref reasoningId,
                                fragment.Text
                            )
                        )
                        {
                            yield return part;
                        }
                    }
                    else
                    {
                        sawText |= fragment.Text.Length > 0;
                        foreach (
                            var part in OpenText(
                                textBlockId,
                                reasoningBlockId,
                                ref textOpen,
                                ref reasoningId,
                                fragment.Text
                            )
                        )
                        {
                            yield return part;
                        }
                    }
                }
            }

            // When the model refuses to answer, the API streams the refusal in `refusal` instead of `content`.
            // Content and refusal deltas can both occur, so each is appended to the same text part.
            if (
                delta["refusal"] is JsonValue refusalValue
                && refusalValue.TryGetValue<string>(out var refusal)
                && refusal.Length > 0
            )
            {
                hasRefusal = true;
                foreach (
                    var part in OpenText(
                        textBlockId,
                        reasoningBlockId,
                        ref textOpen,
                        ref reasoningId,
                        refusal
                    )
                )
                {
                    yield return part;
                }
            }

            if (delta["tool_calls"] is JsonArray toolDeltas && toolDeltas.Count > 0)
            {
                if (reasoningId != null)
                {
                    yield return new ReasoningEndStreamPart(reasoningId);
                    reasoningId = null;
                }

                if (_provider.Options.EndTextAtToolCall && textOpen)
                {
                    textOpen = false;
                    yield return new TextEndStreamPart(textBlockId);
                }

                var toolPosition = -1;
                foreach (var item in toolDeltas)
                {
                    toolPosition++;
                    if (item is JsonObject tool)
                    {
                        var input = HandleToolDelta(
                            tool,
                            toolCalls,
                            pending,
                            forwarded,
                            signatures,
                            _provider.Options.StreamToolIndexAndChoiceUsage ? toolPosition : null
                        );
                        foreach (
                            var part in ToolInput(
                                input,
                                prepared.JsonResponseToolName,
                                streamToolInput
                            )
                        )
                        {
                            yield return part;
                        }
                    }
                }
            }
        }

        if (reasoningId != null)
        {
            yield return new ReasoningEndStreamPart(reasoningId);
        }

        if (textOpen)
        {
            yield return new TextEndStreamPart(textBlockId);
        }

        foreach (var pair in pending)
        {
            var input = toolCalls.ProcessDelta(
                new StreamingToolCallDelta(
                    pair.Key,
                    pair.Value.Id,
                    null,
                    pair.Value.Arguments.ToString()
                )
            );
            foreach (var part in ToolInput(input, prepared.JsonResponseToolName, streamToolInput))
            {
                yield return part;
            }
        }

        pending.Clear();
        var dropToolCalls = prepared.JsonTextOverridesToolCalls && sawText;
        foreach (var call in toolCalls.Flush())
        {
            if (dropToolCalls)
            {
                if (streamToolInput)
                {
                    yield return new ToolInputEndStreamPart(call.ToolCallId);
                }

                continue;
            }

            if (streamToolInput || call.ToolName == prepared.JsonResponseToolName)
            {
                yield return new ToolInputEndStreamPart(call.ToolCallId);
            }

            if (signatures.TryGetValue(call.ToolCallId, out var signature))
            {
                yield return new ToolCallStreamPart(
                    call.ToolCallId,
                    call.ToolName,
                    call.ArgumentsJson,
                    OpenAICompatibleChat.ThoughtSignatureMetadata(prepared.MetadataKey, signature)
                );
            }
            else
            {
                yield return call;
            }
        }

        var interrupted = !sawFinish && _provider.Options.InterruptedWithoutFinish;
        if (!sawFinish && !interrupted)
        {
            failed = true;
            yield return new ErrorStreamPart(
                new InvalidResponseDataException(
                    null,
                    "Response stream ended without a finish reason."
                )
            );
        }

        usageElement ??= choiceUsageElement;
        var converted = OpenAICompatibleChat.ConvertUsage(usageElement);
        var finishReason =
            interrupted ? FinishReason.Interrupted
            : !sawFinish || (failed && finishRaw == null) ? FinishReason.Error
            : MapFinish(finishRaw, hasRefusal);
        if (dropToolCalls && finishRaw == "tool_calls")
        {
            finishReason = FinishReason.Stop;
        }

        yield return new FinishStreamPart(
            finishReason,
            ModelUsage(usageElement, converted),
            sawFinish ? finishRaw : null,
            OpenAICompatibleChat.ProviderMetadata(
                prepared.MetadataKey,
                metadataExtractor?.BuildMetadata(),
                converted.AcceptedPredictionTokens,
                converted.RejectedPredictionTokens,
                _provider.Options.ExtractResponseHeaderMetadata?.Invoke(sse.Headers)
            )
        );
    }

    private PreparedRequest Prepare(LanguageModelCallOptions options, bool stream)
    {
        var warnings = new List<CallWarning>();
        var rawName = ProviderOptionsName;
        if (OpenAICompatibleChat.HasOptions(options.ProviderOptions, "openai-compatible"))
        {
            warnings.Add(
                CallWarning.Deprecated(
                    "providerOptions key \'openai-compatible\'",
                    "Use \'openaiCompatible\' instead."
                )
            );
        }

        var camel = OpenAICompatibleChat.ToCamelCase(rawName);
        if (
            !string.Equals(camel, rawName, StringComparison.Ordinal)
            && OpenAICompatibleChat.HasOptions(options.ProviderOptions, rawName)
        )
        {
            warnings.Add(
                CallWarning.Deprecated(
                    "providerOptions key \'" + rawName + "\'",
                    "Use \'" + camel + "\' instead."
                )
            );
        }

        var settings = new ChatSettings();
        ApplyOptions(settings, options.ProviderOptions, "openai-compatible");
        ApplyOptions(settings, options.ProviderOptions, "openaiCompatible");
        ApplyOptions(settings, options.ProviderOptions, rawName);
        if (!string.Equals(camel, rawName, StringComparison.Ordinal))
        {
            ApplyOptions(settings, options.ProviderOptions, camel);
        }

        if (options.TopK != null)
        {
            warnings.Add(new CallWarning("unsupported", "topK", null));
        }

        var body = new JsonObject { ["model"] = ModelId };
        if (!string.IsNullOrEmpty(settings.User))
        {
            body["user"] = settings.User;
        }

        var responseTool = _provider.Options.UsesJsonResponseToolWithTools
            ? JsonResponseToolFor(options)
            : null;
        AddSampling(body, options);
        if (responseTool == null)
        {
            AddResponseFormat(body, options, settings, warnings);
        }

        var jsonResponse = body.ContainsKey("response_format");
        if (options.StopSequences is { Count: > 0 })
        {
            var stop = new JsonArray();
            foreach (var sequence in options.StopSequences)
            {
                stop.Add(sequence);
            }

            body["stop"] = stop;
        }

        if (options.Seed is { } seed)
        {
            body["seed"] = seed;
        }

        foreach (var pair in settings.Extras)
        {
            body[pair.Key] = pair.Value?.DeepClone();
        }

        string? reasoningEffort;
        if (settings.ReasoningEffortIsNull)
        {
            // An explicit null is sent as "reasoning_effort": null and wins over the top-level reasoning.
            body["reasoning_effort"] = null;
            reasoningEffort = null;
        }
        else if (_provider.Options.ResolveReasoningEffort != null)
        {
            reasoningEffort = _provider.Options.ResolveReasoningEffort(
                ModelId,
                options.Reasoning,
                settings.ReasoningEffort,
                warnings
            );
        }
        else
        {
            reasoningEffort = settings.ReasoningEffort;
            if (
                reasoningEffort == null
                && OpenAICompatibleChat.IsCustomReasoning(options.Reasoning)
            )
            {
                reasoningEffort = _provider.Options.MapReasoning is { } mapReasoning
                    ? mapReasoning(ModelId, options.Reasoning!, warnings)
                    : options.Reasoning;
            }
        }

        if (reasoningEffort != null)
        {
            body["reasoning_effort"] = reasoningEffort;
        }

        if (settings.TextVerbosity != null)
        {
            body["verbosity"] = settings.TextVerbosity;
        }

        var metadataKey = OpenAICompatibleChat.ResolveProviderOptionsKey(
            rawName,
            options.ProviderOptions
        );
        body["messages"] =
            _provider.Options.ConvertChatMessages != null
                ? _provider.Options.ConvertChatMessages(
                    ModelId,
                    options,
                    metadataKey,
                    (body["response_format"] as JsonObject)?["type"]?.GetValue<string>(),
                    warnings
                )
                : OpenAICompatibleChat.ConvertMessages(
                    options.Prompt,
                    metadataKey,
                    rawName,
                    _provider.Options.SupportsMultiPartToolContent
                );
        if (responseTool == null)
        {
            if (!_provider.Options.PreparesOwnTools)
            {
                AddTools(
                    body,
                    options.Tools,
                    options.ToolChoice,
                    _provider.Options.NormalizeRequestSchema
                );
            }
        }
        else
        {
            AddTools(
                body,
                options.Tools!.Concat(new[] { responseTool }).ToList(),
                JsonResponseTools.ChoiceFor(options.ToolChoice, responseTool.Name),
                _provider.Options.NormalizeRequestSchema
            );
            body["parallel_tool_calls"] = false;
        }

        if (stream)
        {
            body["stream"] = true;
            if (_provider.Options.IncludeUsage)
            {
                body["stream_options"] = new JsonObject { ["include_usage"] = true };
            }
        }

        if (_provider.Options.TransformChatRequest != null)
        {
            body = _provider.Options.TransformChatRequest(ModelId, options, body, warnings) ?? body;
        }

        if (_provider.Options.TransformRequestBody != null)
        {
            body = _provider.Options.TransformRequestBody(body, warnings) ?? body;
        }

        return new PreparedRequest(
            body,
            warnings,
            metadataKey,
            jsonResponse && _provider.Options.JsonTextOverridesToolCalls,
            responseTool?.Name
        );
    }

    // Groq rejects JSON response formatting together with function tools.
    private static LanguageModelTool? JsonResponseToolFor(LanguageModelCallOptions options)
    {
        return
            options.JsonSchema is { } schema
            && schema.ValueKind != JsonValueKind.Undefined
            && schema.ValueKind != JsonValueKind.Null
            && options.Tools is { Count: > 0 } tools
            ? JsonResponseTools.CreateTool(tools, schema, options.JsonSchemaDescription)
            : null;
    }

    private void AddResponseFormat(
        JsonObject body,
        LanguageModelCallOptions options,
        ChatSettings settings,
        List<CallWarning> warnings
    )
    {
        var wantsJson =
            options.JsonResponse
            || string.Equals(settings.ResponseFormat, "json", StringComparison.OrdinalIgnoreCase);
        var hasSchema =
            options.JsonSchema is { } schema
            && schema.ValueKind != JsonValueKind.Undefined
            && schema.ValueKind != JsonValueKind.Null;
        if (!wantsJson && !hasSchema)
        {
            return;
        }

        var structured = settings.StructuredOutputs ?? SupportsStructuredOutputs;
        if (hasSchema && structured)
        {
            var strict = settings.StrictJsonSchema ?? true;
            var normalizeResponseSchema = _provider.Options.NormalizeResponseSchema
                ?? _provider.Options.NormalizeRequestSchema;
            var schemaObject = new JsonObject
            {
                ["schema"] = NormalizeSchema(
                    JsonNode.Parse(options.JsonSchema!.Value.GetRawText()),
                    normalizeResponseSchema
                ),
                ["strict"] = strict,
                ["name"] = options.JsonSchemaName ?? "response",
            };
            var description = (
                _provider.Options.SendsCallSchemaDescription ? options.JsonSchemaDescription : null
            ) ?? settings.ResponseFormatDescription;
            if (!string.IsNullOrEmpty(description))
            {
                schemaObject["description"] = description;
            }

            body["response_format"] = new JsonObject
            {
                ["type"] = "json_schema",
                ["json_schema"] = schemaObject,
            };
            return;
        }

        if (hasSchema)
        {
            warnings.Add(
                new CallWarning(
                    "unsupported",
                    "responseFormat",
                    "JSON response format schema is only supported with structuredOutputs"
                )
            );
        }

        body["response_format"] = new JsonObject { ["type"] = "json_object" };
    }

    private static JsonNode? NormalizeSchema(
        JsonNode? schema,
        Func<JsonNode?, JsonNode?>? normalizeSchema
    )
    {
        return normalizeSchema == null ? schema : normalizeSchema(schema);
    }

    private static void AddTools(
        JsonObject body,
        IReadOnlyList<LanguageModelTool>? callTools,
        ToolChoice? toolChoice,
        Func<JsonNode?, JsonNode?>? normalizeSchema
    )
    {
        if (callTools == null || callTools.Count == 0)
        {
            return;
        }

        var tools = new JsonArray();
        foreach (var tool in callTools)
        {
            var function = new JsonObject
            {
                ["name"] = tool.Name,
                ["parameters"] = NormalizeSchema(
                    JsonNode.Parse(tool.InputSchema.GetRawText()),
                    normalizeSchema
                ),
            };
            if (tool.Description != null)
            {
                function["description"] = tool.Description;
            }

            if (tool.Strict is { } strict)
            {
                function["strict"] = strict;
            }

            tools.Add(new JsonObject { ["type"] = "function", ["function"] = function });
        }

        body["tools"] = tools;
        if (toolChoice != null)
        {
            body["tool_choice"] = MapToolChoice(toolChoice);
        }
    }

    private static void AddSampling(JsonObject body, LanguageModelCallOptions options)
    {
        if (options.Temperature is { } temperature)
        {
            body["temperature"] = temperature;
        }

        if (options.TopP is { } topP)
        {
            body["top_p"] = topP;
        }

        if (options.MaxOutputTokens is { } maxTokens)
        {
            body["max_tokens"] = maxTokens;
        }

        if (options.PresencePenalty is { } presence)
        {
            body["presence_penalty"] = presence;
        }

        if (options.FrequencyPenalty is { } frequency)
        {
            body["frequency_penalty"] = frequency;
        }
    }

    private static void ApplyOptions(
        ChatSettings settings,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string key
    )
    {
        if (!OpenAICompatibleChat.HasOptions(providerOptions, key))
        {
            return;
        }

        var bag = providerOptions![key];
        if (bag.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        foreach (var property in bag.EnumerateObject())
        {
            switch (property.Name)
            {
                case "user":
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        settings.User = property.Value.GetString();
                    }

                    break;
                case "reasoningEffort":
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        settings.ReasoningEffort = property.Value.GetString();
                    }
                    else if (property.Value.ValueKind == JsonValueKind.Null)
                    {
                        settings.ReasoningEffortIsNull = true;
                    }

                    break;
                case "textVerbosity":
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        settings.TextVerbosity = property.Value.GetString();
                    }

                    break;
                case "strictJsonSchema":
                    if (
                        property.Value.ValueKind == JsonValueKind.True
                        || property.Value.ValueKind == JsonValueKind.False
                    )
                    {
                        settings.StrictJsonSchema = property.Value.GetBoolean();
                    }

                    break;
                case "responseFormat":
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        settings.ResponseFormat = property.Value.GetString();
                    }

                    break;
                case "responseFormatDescription":
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        settings.ResponseFormatDescription = property.Value.GetString();
                    }

                    break;
                case "structuredOutputs":
                    if (
                        property.Value.ValueKind == JsonValueKind.True
                        || property.Value.ValueKind == JsonValueKind.False
                    )
                    {
                        settings.StructuredOutputs = property.Value.GetBoolean();
                    }

                    break;
                default:
                    if (Array.IndexOf(KnownProviderOptionNames, property.Name) < 0)
                    {
                        settings.Extras[property.Name] = JsonNode.Parse(
                            property.Value.GetRawText()
                        );
                    }

                    break;
            }
        }
    }

    private static JsonNode MapToolChoice(ToolChoice toolChoice)
    {
        if (toolChoice.Type == "none")
        {
            return "none";
        }

        if (toolChoice.Type == "required")
        {
            return "required";
        }

        if (toolChoice is ToolChoice.NamedChoice named)
        {
            return new JsonObject
            {
                ["type"] = "function",
                ["function"] = new JsonObject { ["name"] = named.ToolName },
            };
        }

        return "auto";
    }

    private Uri RequestUri()
    {
        return Endpoint ?? _provider.ChatUri(ModelId);
    }

    private LanguageModelUsage ModelUsage(JsonElement? usage, OpenAICompatibleUsage converted)
    {
        var convert = _provider.Options.ConvertUsage;
        return convert != null && usage is { ValueKind: JsonValueKind.Object } element
            ? convert(element)
            : converted.Usage;
    }

    // Maps to `mapOpenAICompatibleFinishReason`: OpenAI reports a completed response for refusals, so the refusal is the reason the response ended.
    private FinishReason MapFinish(string? raw, bool hasRefusal = false)
    {
        var mapped = _provider.Options.MapFinishReason?.Invoke(raw);
        if (mapped == null && hasRefusal && raw == "stop")
        {
            return FinishReason.ContentFilter;
        }

        return mapped ?? FinishReasons.Parse(raw);
    }

    private static List<LanguageModelStreamPart> OpenReasoning(
        string textBlockId,
        Func<string> reasoningBlockId,
        ref bool textOpen,
        ref string? reasoningId,
        string delta
    )
    {
        var parts = new List<LanguageModelStreamPart>();
        if (textOpen)
        {
            textOpen = false;
            parts.Add(new TextEndStreamPart(textBlockId));
        }

        if (reasoningId == null)
        {
            reasoningId = reasoningBlockId();
            parts.Add(new ReasoningStartStreamPart(reasoningId));
        }

        parts.Add(new ReasoningDeltaStreamPart(reasoningId, delta));
        return parts;
    }

    private static List<LanguageModelStreamPart> OpenText(
        string textBlockId,
        Func<string> reasoningBlockId,
        ref bool textOpen,
        ref string? reasoningId,
        string delta
    )
    {
        var parts = new List<LanguageModelStreamPart>();
        if (reasoningId != null)
        {
            parts.Add(new ReasoningEndStreamPart(reasoningId));
            reasoningId = null;
        }

        if (!textOpen)
        {
            textOpen = true;
            parts.Add(new TextStartStreamPart(textBlockId));
        }

        parts.Add(new TextDeltaStreamPart(textBlockId, delta));
        return parts;
    }

    // The response-tool converter turns these input parts into text deltas while the call streams.
    // Providers that stream every tool input, such as Alibaba, get them for all calls.
    private static IEnumerable<LanguageModelStreamPart> ToolInput(
        StreamingToolCallInput? input,
        string? responseToolName,
        bool streamToolInput
    )
    {
        if (input == null || (!streamToolInput && input.Name != responseToolName))
        {
            yield break;
        }

        if (input.Started)
        {
            yield return new ToolInputStartStreamPart(input.Id, input.Name);
        }

        if (input.ArgumentsDelta != null)
        {
            yield return new ToolInputDeltaStreamPart(input.Id, input.ArgumentsDelta);
        }
    }

    private static StreamingToolCallInput? HandleToolDelta(
        JsonObject tool,
        StreamingToolCallTracker tracker,
        Dictionary<int, PendingTool> pending,
        HashSet<int> forwarded,
        Dictionary<string, string> signatures,
        int? positionalIndex = null
    )
    {
        var delta = ReadToolDelta(tool, positionalIndex);
        var signature = ReadWireSignature(tool);
        if (delta.Index == null || forwarded.Contains(delta.Index.Value))
        {
            Remember(signatures, delta.Id, signature);
            return tracker.ProcessDelta(delta);
        }

        var index = delta.Index.Value;
        if (!pending.TryGetValue(index, out var item))
        {
            item = new PendingTool { Id = delta.Id, Signature = signature };
            pending[index] = item;
        }
        else
        {
            if (item.Id == null && delta.Id != null)
            {
                item.Id = delta.Id;
            }

            if (item.Signature == null && signature != null)
            {
                item.Signature = signature;
            }
        }

        if (delta.HasArguments && delta.Arguments != null)
        {
            item.Arguments.Append(delta.Arguments);
        }

        if (!delta.NameIsString)
        {
            return null;
        }

        var input = tracker.ProcessDelta(
            new StreamingToolCallDelta(index, item.Id, delta.Name, item.Arguments.ToString())
        );
        Remember(signatures, item.Id, item.Signature);
        pending.Remove(index);
        forwarded.Add(index);
        return input;
    }

    private static void Remember(
        Dictionary<string, string> signatures,
        string? id,
        string? signature
    )
    {
        if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(signature))
        {
            signatures[id!] = signature!;
        }
    }

    private static string? ReadWireSignature(JsonObject tool)
    {
        if (tool["extra_content"] is JsonObject extra && extra["google"] is JsonObject google)
        {
            return AsString(google["thought_signature"]);
        }

        return null;
    }

    private static string? ReadWireSignature(JsonElement call)
    {
        if (
            call.TryGetProperty("extra_content", out var extra)
            && extra.ValueKind == JsonValueKind.Object
            && extra.TryGetProperty("google", out var google)
            && google.ValueKind == JsonValueKind.Object
            && google.TryGetProperty("thought_signature", out var signature)
            && signature.ValueKind == JsonValueKind.String
        )
        {
            return signature.GetString();
        }

        return null;
    }

    private static string? PreferredString(JsonObject obj, string preferred, string fallback)
    {
        if (obj.ContainsKey(preferred) && !IsNullNode(obj[preferred]))
        {
            return AsString(obj[preferred]);
        }

        return AsString(obj[fallback]);
    }

    private static string? PreferredString(JsonElement obj, string preferred, string fallback)
    {
        if (
            obj.TryGetProperty(preferred, out var preferredValue)
            && preferredValue.ValueKind != JsonValueKind.Null
            && preferredValue.ValueKind != JsonValueKind.Undefined
        )
        {
            return preferredValue.ValueKind == JsonValueKind.String
                ? preferredValue.GetString()
                : null;
        }

        if (
            obj.TryGetProperty(fallback, out var fallbackValue)
            && fallbackValue.ValueKind == JsonValueKind.String
        )
        {
            return fallbackValue.GetString();
        }

        return null;
    }

    private static bool IsNullNode(JsonNode? node)
    {
        return node == null || node.GetValueKind() == JsonValueKind.Null;
    }

    private static string ErrorText(JsonNode? error)
    {
        if (
            error is JsonValue value
            && value.TryGetValue<string>(out var text)
            && !string.IsNullOrEmpty(text)
        )
        {
            return text!;
        }

        if (error is JsonObject obj)
        {
            var message = AsString(obj["message"]);
            if (!string.IsNullOrEmpty(message))
            {
                return message!;
            }
        }

        return "Unknown provider error.";
    }

    private static string? ResponseString(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        var text = value.GetString();
        return string.IsNullOrEmpty(text) ? null : text;
    }

    private static DateTimeOffset? ResponseTimestamp(JsonElement root)
    {
        if (
            !root.TryGetProperty("created", out var created)
            || created.ValueKind != JsonValueKind.Number
            || !created.TryGetInt64(out var seconds)
            || seconds == 0
        )
        {
            return null;
        }

        return DateTimeOffset.FromUnixTimeSeconds(seconds);
    }

    private static string? AsString(JsonNode? node)
    {
        if (node is JsonValue value && value.TryGetValue<string>(out var text))
        {
            return text;
        }

        return null;
    }

    private static int? ReadInt(JsonObject obj, string name)
    {
        if (obj[name] is JsonValue value && value.TryGetValue<int>(out var number))
        {
            return number;
        }

        return null;
    }

    private static StreamingToolCallDelta ReadToolDelta(
        JsonObject tool,
        int? positionalIndex = null
    )
    {
        int? index = tool["index"] is null ? positionalIndex : null;
        if (
            tool["index"] is JsonValue indexValue
            && indexValue.TryGetValue<int>(out var parsedIndex)
        )
        {
            index = parsedIndex;
        }

        string? name = null;
        string? arguments = null;
        if (tool["function"] is JsonObject function)
        {
            name = AsString(function["name"]);
            if (
                function["arguments"] is JsonValue argumentValue
                && argumentValue.TryGetValue<string>(out var argumentText)
            )
            {
                arguments = argumentText;
            }
        }

        return new StreamingToolCallDelta(index, AsString(tool["id"]), name, arguments);
    }

    private sealed class ChatSettings
    {
        public string? User { get; set; }

        public string? ReasoningEffort { get; set; }

        public bool ReasoningEffortIsNull { get; set; }

        public string? TextVerbosity { get; set; }

        public bool? StrictJsonSchema { get; set; }

        public string? ResponseFormat { get; set; }

        public string? ResponseFormatDescription { get; set; }

        public bool? StructuredOutputs { get; set; }

        public JsonObject Extras { get; } = new();
    }

    private sealed class PendingTool
    {
        public string? Id { get; set; }

        public string? Signature { get; set; }

        public StringBuilder Arguments { get; } = new();
    }

    private sealed class PreparedRequest
    {
        public PreparedRequest(
            JsonObject body,
            List<CallWarning> warnings,
            string metadataKey,
            bool jsonTextOverridesToolCalls,
            string? jsonResponseToolName
        )
        {
            JsonResponseToolName = jsonResponseToolName;
            Body = body;
            Json = body.ToJsonString();
            Warnings = warnings;
            MetadataKey = metadataKey;
            JsonTextOverridesToolCalls = jsonTextOverridesToolCalls;
        }

        public JsonObject Body { get; }

        public string Json { get; }

        public List<CallWarning> Warnings { get; }

        public string MetadataKey { get; }

        public bool JsonTextOverridesToolCalls { get; }

        public string? JsonResponseToolName { get; }
    }
}

/// <summary>The request body and warnings <see cref="OpenAICompatibleLanguageModel.PrepareRequest"/> builds.</summary>
public sealed class OpenAICompatiblePreparedRequest
{
    /// <summary>Creates a prepared request.</summary>
    public OpenAICompatiblePreparedRequest(JsonObject body, IReadOnlyList<CallWarning> warnings)
    {
        Body = body ?? throw new ArgumentNullException(nameof(body));
        Warnings = warnings ?? Array.Empty<CallWarning>();
    }

    /// <summary>The Chat Completions body, with the request body transform applied.</summary>
    public JsonObject Body { get; }

    /// <summary>Warnings raised while building the body.</summary>
    public IReadOnlyList<CallWarning> Warnings { get; }
}
