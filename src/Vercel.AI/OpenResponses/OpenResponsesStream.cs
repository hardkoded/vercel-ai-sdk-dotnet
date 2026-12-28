// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenResponses;

/// <summary>Usage and provider metadata shared by generate and stream.</summary>
internal static class OpenResponsesResults
{
    /// <summary>Converts a Responses <c>usage</c> object. Uncached input and text output are derived from the details.</summary>
    public static LanguageModelUsage Usage(JsonElement usage)
    {
        var inputTokens = OpenAIJson.Double(usage, "input_tokens");
        var cachedInputTokens = OpenAIJson.NestedDouble(
            usage,
            "input_tokens_details",
            "cached_tokens"
        );
        var cacheWriteTokens = OpenAIJson.NestedDouble(
            usage,
            "input_tokens_details",
            "cache_write_tokens"
        );
        var outputTokens = OpenAIJson.Double(usage, "output_tokens");
        var reasoningTokens = OpenAIJson.NestedDouble(
            usage,
            "output_tokens_details",
            "reasoning_tokens"
        );
        return new LanguageModelUsage(
            inputTokens,
            outputTokens,
            null,
            cacheReadTokens: cachedInputTokens,
            cacheWriteTokens: cacheWriteTokens,
            reasoningTokens: reasoningTokens,
            raw: usage.Clone(),
            noCacheInputTokens: (inputTokens ?? 0)
                - (cachedInputTokens ?? 0)
                - (cacheWriteTokens ?? 0),
            textTokens: (outputTokens ?? 0) - (reasoningTokens ?? 0)
        );
    }

    /// <summary>
    /// Metadata of a reasoning item: its id, summary, content (null when the item has none), and encrypted content.
    /// <paramref name="reasoningContent"/> replaces the item content when the caller splits the item into parts.
    /// </summary>
    public static JsonElement ReasoningMetadata(
        string providerOptionsName,
        JsonElement item,
        IEnumerable<JsonElement>? reasoningContent = null
    )
    {
        var summary = new JsonArray();
        if (OpenAIJson.Child(item, "summary") is { ValueKind: JsonValueKind.Array } summaryParts)
        {
            foreach (var part in summaryParts.EnumerateArray())
            {
                summary.Add(
                    new JsonObject
                    {
                        ["type"] = "summary_text",
                        ["text"] = OpenAIJson.String(part, "text"),
                    }
                );
            }
        }

        reasoningContent ??= OpenAIJson.Child(item, "content")
            is { ValueKind: JsonValueKind.Array } contentParts
            ? contentParts.EnumerateArray()
            : null;
        JsonArray? content = null;
        if (reasoningContent != null)
        {
            content = new JsonArray();
            foreach (var part in reasoningContent)
            {
                content.Add(
                    new JsonObject
                    {
                        ["type"] = "reasoning_text",
                        ["text"] = OpenAIJson.String(part, "text"),
                    }
                );
            }
        }

        var data = new JsonObject
        {
            ["itemId"] = OpenAIJson.String(item, "id"),
            ["reasoningSummary"] = summary,
            ["reasoningContent"] = content,
        };
        if (OpenAIJson.String(item, "encrypted_content") is { } encrypted)
        {
            data["reasoningEncryptedContent"] = encrypted;
        }

        return OpenAIJson.Element(new JsonObject { [providerOptionsName] = data });
    }

    /// <summary>Metadata of a message item, with its phase and <c>url_citation</c> annotations when it has them.</summary>
    public static JsonElement MessageMetadata(
        string providerOptionsName,
        string? itemId,
        string? phase = null,
        IReadOnlyList<OpenResponsesUrlCitationAnnotation>? annotations = null
    )
    {
        var data = new JsonObject { ["itemId"] = itemId };
        ProviderOptionsJson.Set(data, "phase", phase);
        if (annotations is { Count: > 0 })
        {
            var array = new JsonArray();
            foreach (var annotation in annotations)
            {
                var json = new JsonObject
                {
                    ["type"] = "url_citation",
                    ["start_index"] = ProviderOptionsJson.Number(annotation.StartIndex),
                    ["end_index"] = ProviderOptionsJson.Number(annotation.EndIndex),
                    ["url"] = annotation.Url,
                };
                ProviderOptionsJson.Set(json, "title", annotation.Title);
                array.Add(json);
            }

            data["annotations"] = array;
        }

        return OpenAIJson.Element(new JsonObject { [providerOptionsName] = data });
    }

    /// <summary>The metadata of a response. Null when it has no id and nothing else to report.</summary>
    public static JsonElement ResponseMetadata(
        string providerOptionsName,
        string? responseId,
        string? serviceTier,
        JsonArray logprobs
    )
    {
        var data = new JsonObject();
        ProviderOptionsJson.Set(data, "responseId", responseId);
        ProviderOptionsJson.Set(data, "serviceTier", serviceTier);
        if (logprobs.Count > 0)
        {
            data["logprobs"] = logprobs.DeepClone();
        }

        return OpenAIJson.Element(new JsonObject { [providerOptionsName] = data });
    }

    /// <summary>The citations of a text part. Maps to <c>mapOpenResponsesCitations</c>.</summary>
    public static IReadOnlyList<Citation>? MapOpenResponsesCitations(
        IReadOnlyList<OpenResponsesUrlCitationAnnotation> annotations
    )
    {
        return annotations.Count == 0
            ? null
            : annotations
                .Select(annotation => new Citation(
                    new GeneratedSource(annotation.Url, annotation.Url, annotation.Title),
                    Offset(annotation.StartIndex),
                    Offset(annotation.EndIndex)
                ))
                .ToList();

        static int? Offset(double value) =>
            value >= int.MinValue && value <= int.MaxValue ? (int)value : null;
    }

    /// <summary>The non-empty <c>logprobs</c> of a content part or an event, or null.</summary>
    public static JsonArray? Logprobs(JsonElement? owner)
    {
        return
            OpenAIJson.Child(owner, "logprobs") is { ValueKind: JsonValueKind.Array } logprobs
            && logprobs.GetArrayLength() > 0
            ? logprobs.ToNode()!.AsArray()
            : null;
    }

    /// <summary>
    /// The <c>url_citation</c> annotations of a content part, or none when any annotation is not a valid citation.
    /// Maps to <c>getOutputTextAnnotations</c>.
    /// </summary>
    public static List<OpenResponsesUrlCitationAnnotation> GetOutputTextAnnotations(
        JsonElement contentPart
    )
    {
        var result = new List<OpenResponsesUrlCitationAnnotation>();
        if (
            OpenAIJson.Child(contentPart, "annotations")
            is not { ValueKind: JsonValueKind.Array } annotations
        )
        {
            return result;
        }

        foreach (var annotation in annotations.EnumerateArray())
        {
            if (Annotation(annotation) is not { Title: not null } citation)
            {
                return [];
            }

            result.Add(citation);
        }

        return result;
    }

    /// <summary>Reads one <c>url_citation</c> annotation. Returns null for another annotation or an incomplete one.</summary>
    public static OpenResponsesUrlCitationAnnotation? Annotation(JsonElement? annotation)
    {
        return
            OpenAIJson.String(annotation, "type") == "url_citation"
            && OpenAIJson.Child(annotation, "start_index")
                is { ValueKind: JsonValueKind.Number } start
            && OpenAIJson.Child(annotation, "end_index") is { ValueKind: JsonValueKind.Number } end
            && OpenAIJson.String(annotation, "url") is { } url
            ? new OpenResponsesUrlCitationAnnotation
            {
                StartIndex = start.GetDouble(),
                EndIndex = end.GetDouble(),
                Url = url,
                Title = OpenAIJson.String(annotation, "title"),
            }
            : null;
    }

    public static JsonElement ItemMetadata(string providerOptionsName, string? itemId)
    {
        return OpenAIJson.Element(
            new JsonObject { [providerOptionsName] = new JsonObject { ["itemId"] = itemId } }
        );
    }
}

/// <summary>Turns Open Responses stream events into language-model stream parts.</summary>
internal sealed class OpenResponsesStream
{
    internal static readonly JsonSerializerOptions RelaxedJson = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly string _providerOptionsName;
    private readonly OpenResponsesExtensionRegistry _registry;
    private readonly Func<JsonElement, OpenResponsesErrorMetadata?>? _getResponseErrorMetadata;
    private readonly Dictionary<string, object?> _extensionState = new(StringComparer.Ordinal);
    private readonly Dictionary<string, ToolCallState> _toolCallsByItemId = new(
        StringComparer.Ordinal
    );
    private readonly Dictionary<string, ToolCallState> _customToolCallsByItemId = new(
        StringComparer.Ordinal
    );
    private readonly Func<string> _generateId;
    private readonly bool _logprobsRequested;
    private readonly IReadOnlyDictionary<string, string> _extensionToolNamesById;
    private readonly JsonArray _logprobs = [];
    private readonly Dictionary<
        string,
        List<(long ContentIndex, OpenResponsesUrlCitationAnnotation Annotation)>
    > _streamedAnnotationsByItemId = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Dictionary<long, long>> _streamedTextLengthsByItemId = new(
        StringComparer.Ordinal
    );
    private readonly Dictionary<
        string,
        SortedDictionary<long, JsonArray>
    > _streamedLogprobsByItemId = new(StringComparer.Ordinal);
    private readonly HashSet<string> _streamedTextDeltaItemIds = new(StringComparer.Ordinal);
    private string? _activeReasoningId;
    private bool _hasToolCalls;
    private bool _hasRefusal;
    private string? _responseId;
    private string? _serviceTier;

    // A clean end without the provider's completion signal is interrupted.
    private FinishReason _finishReason = FinishReason.Interrupted;
    private string? _rawFinishReason;
    private LanguageModelUsage _usage = LanguageModelUsage.Null;

    public OpenResponsesStream(
        string providerOptionsName,
        OpenResponsesExtensionRegistry registry,
        Func<string> generateId,
        bool logprobsRequested,
        IReadOnlyDictionary<string, string> extensionToolNamesById,
        Func<JsonElement, OpenResponsesErrorMetadata?>? getResponseErrorMetadata = null
    )
    {
        _generateId = generateId;
        _logprobsRequested = logprobsRequested;
        _extensionToolNamesById = extensionToolNamesById;
        _providerOptionsName = providerOptionsName;
        _registry = registry;
        _getResponseErrorMetadata = getResponseErrorMetadata;
    }

    public List<LanguageModelStreamPart> Accept(string data, bool includeRaw)
    {
        var parts = new List<LanguageModelStreamPart>();
        if (includeRaw)
        {
            parts.Add(new RawStreamPart(data));
        }

        JsonDocument document;
        try
        {
            document = SecureJson.ParseDocument(data);
        }
        catch (JsonException)
        {
            _finishReason = FinishReason.Error;
            parts.Add(new ErrorStreamPart("JSON parsing failed: Text: " + data + "."));
            return parts;
        }

        using (document)
        {
            Accept(document.RootElement, parts);
        }

        return parts;
    }

    public List<LanguageModelStreamPart> Flush()
    {
        var parts = new List<LanguageModelStreamPart>();
        if (_activeReasoningId != null)
        {
            parts.Add(new ReasoningEndStreamPart(_activeReasoningId));
        }

        parts.Add(
            new FinishStreamPart(
                _finishReason,
                _usage,
                _rawFinishReason,
                _responseId != null
                    ? OpenResponsesResults.ResponseMetadata(
                        _providerOptionsName,
                        _responseId,
                        _serviceTier,
                        _logprobs
                    )
                    : null
            )
        );
        return parts;
    }

    private void Accept(JsonElement chunk, List<LanguageModelStreamPart> parts)
    {
        var type = OpenAIJson.String(chunk, "type");
        var item = OpenAIJson.Child(chunk, "item");
        var itemType = OpenAIJson.String(item, "type");
        var itemId = OpenAIJson.String(item, "id") ?? string.Empty;
        if (type != null && AcceptExtensionEvent(type, chunk, parts))
        {
            return;
        }

        switch (type)
        {
            case "response.output_item.added" when itemType == "custom_tool_call":
                var customCallId = OpenAIJson.String(item, "call_id") ?? string.Empty;
                var customName = OpenAIJson.String(item, "name") ?? string.Empty;
                _customToolCallsByItemId[itemId] = new ToolCallState
                {
                    ToolName = customName,
                    ToolCallId = customCallId,
                    Arguments = OpenAIJson.String(item, "input"),
                };
                parts.Add(new ToolInputStartStreamPart(customCallId, customName));
                break;
            case "response.custom_tool_call_input.delta":
                var customDeltaId = OpenAIJson.String(chunk, "item_id") ?? string.Empty;
                var customDelta = OpenAIJson.String(chunk, "delta") ?? string.Empty;
                if (_customToolCallsByItemId.TryGetValue(customDeltaId, out var customDeltaState))
                {
                    customDeltaState.Arguments =
                        (customDeltaState.Arguments ?? string.Empty) + customDelta;
                }
                else
                {
                    _customToolCallsByItemId[customDeltaId] = new ToolCallState
                    {
                        Arguments = customDelta,
                    };
                }

                parts.Add(
                    new ToolInputDeltaStreamPart(
                        _customToolCallsByItemId[customDeltaId].ToolCallId ?? customDeltaId,
                        customDelta
                    )
                );
                break;
            case "response.custom_tool_call_input.done":
                var customDoneId = OpenAIJson.String(chunk, "item_id") ?? string.Empty;
                var customInput = OpenAIJson.String(chunk, "input") ?? string.Empty;
                if (_customToolCallsByItemId.TryGetValue(customDoneId, out var customDoneState))
                {
                    customDoneState.Arguments = customInput;
                }
                else
                {
                    _customToolCallsByItemId[customDoneId] = new ToolCallState
                    {
                        Arguments = customInput,
                    };
                }

                break;
            case "response.output_item.done" when itemType == "custom_tool_call":
                _customToolCallsByItemId.TryGetValue(itemId, out var customCall);
                var customDoneCallId = customCall?.ToolCallId
                    ?? OpenAIJson.String(item, "call_id")
                    ?? string.Empty;
                var itemInput = OpenAIJson.String(item, "input");
                var completeInput = !string.IsNullOrEmpty(itemInput)
                    ? itemInput
                    : customCall?.Arguments ?? string.Empty;
                parts.Add(new ToolInputEndStreamPart(customDoneCallId));
                parts.Add(
                    new ToolCallStreamPart(
                        customDoneCallId,
                        customCall?.ToolName ?? OpenAIJson.String(item, "name") ?? string.Empty,
                        JsonStrings.Serialize(completeInput, RelaxedJson),
                        OpenResponsesResults.ItemMetadata(_providerOptionsName, itemId)
                    )
                );
                _hasToolCalls = true;
                _customToolCallsByItemId.Remove(itemId);
                break;
            case "response.output_item.added" when itemType == "function_call":
                _toolCallsByItemId[itemId] = new ToolCallState
                {
                    ToolName = OpenAIJson.String(item, "name"),
                    ToolCallId = OpenAIJson.String(item, "call_id"),
                    Arguments = OpenAIJson.String(item, "arguments"),
                };
                parts.Add(
                    new ToolInputStartStreamPart(
                        OpenAIJson.String(item, "call_id") ?? string.Empty,
                        OpenAIJson.String(item, "name") ?? string.Empty
                    )
                );
                break;
            case "response.function_call_arguments.delta":
                var deltaItemId = OpenAIJson.String(chunk, "item_id") ?? string.Empty;
                var argumentsDelta = OpenAIJson.String(chunk, "delta") ?? string.Empty;
                _toolCallsByItemId.TryGetValue(deltaItemId, out var deltaToolCall);
                AppendArguments(deltaItemId, argumentsDelta, replace: false);
                parts.Add(
                    new ToolInputDeltaStreamPart(
                        deltaToolCall?.ToolCallId
                            ?? OpenAIJson.String(chunk, "call_id")
                            ?? deltaItemId,
                        argumentsDelta
                    )
                );
                break;
            case "response.function_call_arguments.done":
                AppendArguments(
                    OpenAIJson.String(chunk, "item_id") ?? string.Empty,
                    OpenAIJson.String(chunk, "arguments") ?? string.Empty,
                    replace: true
                );
                break;
            case "response.output_item.done" when itemType == "function_call":
                _toolCallsByItemId.TryGetValue(itemId, out var toolCall);
                var itemArguments = OpenAIJson.String(item, "arguments");
                var doneCallId = toolCall?.ToolCallId
                    ?? OpenAIJson.String(item, "call_id")
                    ?? string.Empty;
                parts.Add(new ToolInputEndStreamPart(doneCallId));
                parts.Add(
                    new ToolCallStreamPart(
                        doneCallId,
                        toolCall?.ToolName ?? OpenAIJson.String(item, "name") ?? string.Empty,
                        !string.IsNullOrEmpty(itemArguments)
                            ? itemArguments
                            : toolCall?.Arguments ?? string.Empty,
                        OpenResponsesResults.ItemMetadata(_providerOptionsName, itemId)
                    )
                );
                _hasToolCalls = true;
                _toolCallsByItemId.Remove(itemId);
                break;
            case "response.output_item.done"
                when itemType != null && _registry.ByItemType.ContainsKey(itemType):
                AcceptExtensionItem(item!.Value, parts);
                break;
            case "response.output_item.added" when itemType == "reasoning":
                parts.Add(new ReasoningStartStreamPart(itemId));
                _activeReasoningId = itemId;
                break;
            case "response.reasoning_summary_text.delta":
            case "response.reasoning_text.delta":
                // response.reasoning_text.delta is an LM Studio extension, not part of the Open Responses specification.
                parts.Add(
                    new ReasoningDeltaStreamPart(
                        OpenAIJson.String(chunk, "item_id") ?? string.Empty,
                        OpenAIJson.String(chunk, "delta") ?? string.Empty
                    )
                );
                break;
            case "response.output_item.done" when itemType == "reasoning":
                parts.Add(
                    new ReasoningEndStreamPart(
                        itemId,
                        OpenResponsesResults.ReasoningMetadata(_providerOptionsName, item!.Value)
                    )
                );
                if (_activeReasoningId == itemId)
                {
                    _activeReasoningId = null;
                }

                break;
            case "response.created":
                var created = OpenAIJson.Child(chunk, "response");
                if (created is not { } createdResponse)
                {
                    break;
                }

                _responseId = OpenAIJson.String(createdResponse, "id");
                _serviceTier = OpenAIJson.String(createdResponse, "service_tier") ?? _serviceTier;
                parts.Add(
                    new ResponseMetadataStreamPart(
                        OpenAIJson.String(createdResponse, "id"),
                        OpenAIJson.String(createdResponse, "model"),
                        OpenAIJson.UnixSeconds(OpenAIJson.Unix(createdResponse, "created_at"))
                    )
                );
                break;
            case "response.output_item.added" when itemType == "message":
                parts.Add(
                    new TextStartStreamPart(
                        itemId,
                        OpenAIJson.String(item, "phase") is { } startPhase
                            ? OpenResponsesResults.MessageMetadata(
                                _providerOptionsName,
                                itemId,
                                startPhase
                            )
                            : null
                    )
                );
                break;
            case "response.output_text.delta":
            case "response.refusal.delta":
                var textItemId = OpenAIJson.String(chunk, "item_id") ?? string.Empty;
                var delta = OpenAIJson.String(chunk, "delta") ?? string.Empty;
                var lengths = TextLengths(textItemId);
                var index = ContentIndex(chunk);
                lengths[index] =
                    (lengths.TryGetValue(index, out var length) ? length : 0) + delta.Length;
                if (type == "response.refusal.delta")
                {
                    _hasRefusal = true;
                }
                else if (
                    _logprobsRequested && OpenResponsesResults.Logprobs(chunk) is { } deltaLogprobs
                )
                {
                    var byContent = StreamedLogprobs(textItemId);
                    if (!byContent.TryGetValue(index, out var existing))
                    {
                        byContent[index] = existing = [];
                    }

                    foreach (var logprob in deltaLogprobs)
                    {
                        existing.Add(logprob?.DeepClone());
                    }
                }

                _streamedTextDeltaItemIds.Add(textItemId);
                parts.Add(new TextDeltaStreamPart(textItemId, delta));
                break;
            case "response.refusal.done":
                _hasRefusal = true;
                if (OpenAIJson.String(chunk, "refusal") is { } refusal)
                {
                    TextLengths(OpenAIJson.String(chunk, "item_id") ?? string.Empty)[
                        ContentIndex(chunk)
                    ] = refusal.Length;
                }

                break;
            case "response.output_text.done":
                var doneItemId = OpenAIJson.String(chunk, "item_id") ?? string.Empty;
                if (OpenAIJson.String(chunk, "text") is { } doneText)
                {
                    TextLengths(doneItemId)[ContentIndex(chunk)] = doneText.Length;
                }

                if (_logprobsRequested && OpenResponsesResults.Logprobs(chunk) is { } textLogprobs)
                {
                    StreamedLogprobs(doneItemId)[ContentIndex(chunk)] = textLogprobs;
                }

                break;
            case "response.output_text.annotation.added":
                if (
                    OpenResponsesResults.Annotation(OpenAIJson.Child(chunk, "annotation")) is
                    { } added
                )
                {
                    var addedItemId = OpenAIJson.String(chunk, "item_id") ?? string.Empty;
                    if (!_streamedAnnotationsByItemId.TryGetValue(addedItemId, out var entries))
                    {
                        _streamedAnnotationsByItemId[addedItemId] = entries = [];
                    }

                    entries.Add((ContentIndex(chunk), added));
                    parts.Add(new SourceStreamPart(_generateId(), added.Url, added.Title));
                }

                break;
            case "response.output_item.done" when itemType == "message":
                EndMessage(item!.Value, itemId, parts);
                break;
            case "response.completed":
            case "response.incomplete":
                var response = OpenAIJson.Child(chunk, "response");
                UpdateResponse(response);
                _rawFinishReason = OpenAIJson.String(
                    OpenAIJson.Child(response, "incomplete_details"),
                    "reason"
                );
                _finishReason = OpenResponsesFinishReason.Map(
                    _rawFinishReason,
                    _hasToolCalls,
                    _hasRefusal
                );
                UpdateUsage(response);
                break;
            case "response.failed":
                var failed = OpenAIJson.Child(chunk, "response");
                UpdateResponse(failed);
                var failedError = OpenAIJson.Child(failed, "error");
                _finishReason = FinishReason.Error;
                _rawFinishReason = OpenAIJson.String(failedError, "code")
                    ?? OpenAIJson.String(failed, "status");
                UpdateUsage(failed);
                if (failedError is { ValueKind: JsonValueKind.Object } responseError)
                {
                    parts.Add(
                        new ErrorStreamPart(StreamError("response.failed", responseError, chunk))
                    );
                }

                break;
            case "error":
                var error = OpenAIJson.Child(chunk, "error");
                _finishReason = FinishReason.Error;
                _rawFinishReason = OpenAIJson.String(error, "code");
                parts.Add(
                    error is { } streamError
                        ? new ErrorStreamPart(StreamError("error", streamError, chunk))
                        : new ErrorStreamPart(string.Empty)
                );
                break;
        }
    }

    /// <summary>The provider stream error of an <c>error</c> or <c>response.failed</c> event. Maps to <c>createOpenResponsesStreamError</c>.</summary>
    private ProviderStreamError StreamError(string type, JsonElement error, JsonElement chunk)
    {
        var metadata = _getResponseErrorMetadata?.Invoke(error);
        return new ProviderStreamError(
            OpenAIJson.String(error, "message") ?? string.Empty,
            chunk.Clone(),
            type,
            ErrorCode(error),
            metadata?.StatusCode,
            metadata?.IsRetryable
        );
    }

    private static object? ErrorCode(JsonElement error)
    {
        return OpenAIJson.Child(error, "code") is { } code
            ? code.ValueKind switch
            {
                JsonValueKind.String => code.GetStringValue(),
                JsonValueKind.Number => code.TryGetInt64(out var number)
                    ? (object)number
                    : code.GetDouble(),
                _ => null,
            }
            : null;
    }

    private bool AcceptExtensionEvent(
        string type,
        JsonElement chunk,
        List<LanguageModelStreamPart> parts
    )
    {
        if (
            OpenAIJson.Node(chunk) is not JsonObject @event
            || !OpenResponsesJson.IsExtensionEvent(@event)
            || !_registry.ByEventType.TryGetValue(type, out var extension)
            || extension.DecodeEvent == null
        )
        {
            return false;
        }

        IReadOnlyList<LanguageModelStreamPart>? decoded;
        try
        {
            decoded = extension.DecodeEvent(
                new OpenResponsesDecodeEventContext(
                    @event,
                    _extensionState,
                    ToolName(extension),
                    _generateId
                )
            );
        }
        catch (Exception exception)
        {
            _finishReason = FinishReason.Error;
            parts.Add(new ErrorStreamPart(exception.Message));
            return true;
        }

        foreach (var part in decoded ?? Array.Empty<LanguageModelStreamPart>())
        {
            parts.Add(part);
            _hasToolCalls |=
                part
                    is ToolCallStreamPart { ProviderExecuted: not true }
                        or ToolInputStartStreamPart { ProviderExecuted: not true };
        }

        return true;
    }

    private void AcceptExtensionItem(JsonElement item, List<LanguageModelStreamPart> parts)
    {
        if (
            OpenAIJson.Node(item) is not JsonObject extensionItem
            || !OpenResponsesJson.IsExtensionItem(extensionItem)
        )
        {
            return;
        }

        List<GeneratedContent>? decoded;
        try
        {
            decoded = OpenResponsesExtensionItems.Decode(
                _registry,
                _providerOptionsName,
                extensionItem,
                OpenResponsesItemMode.Stream,
                _registry.ByItemType.TryGetValue((string)extensionItem["type"]!, out var owner)
                    ? ToolName(owner)
                    : null,
                _generateId
            );
        }
        catch (Exception exception)
        {
            _finishReason = FinishReason.Error;
            parts.Add(new ErrorStreamPart(exception.Message));
            return;
        }

        foreach (var part in decoded ?? new List<GeneratedContent>())
        {
            parts.Add(OpenResponsesExtensionItems.ToStreamPart(part));
            _hasToolCalls |= part is GeneratedToolCall { ProviderExecuted: not true };
        }
    }

    private void EndMessage(JsonElement item, string itemId, List<LanguageModelStreamPart> parts)
    {
        var doneAnnotations = new List<OpenResponsesUrlCitationAnnotation>();
        var contentOffsets = new Dictionary<long, long>();
        var cumulativeOffset = 0L;
        var hadStreamedTextDelta = _streamedTextDeltaItemIds.Remove(itemId);
        var content = OpenAIJson.Child(item, "content") is { ValueKind: JsonValueKind.Array } array
            ? array.EnumerateArray().ToList()
            : [];

        for (var index = 0; index < content.Count; index++)
        {
            var contentPart = content[index];
            contentOffsets[index] = cumulativeOffset;
            if (OpenAIJson.String(contentPart, "type") == "refusal")
            {
                _hasRefusal = true;
                var refusal = OpenAIJson.String(contentPart, "refusal") ?? string.Empty;
                if (!hadStreamedTextDelta && refusal.Length > 0)
                {
                    parts.Add(new TextDeltaStreamPart(itemId, refusal));
                }

                cumulativeOffset += refusal.Length;
                continue;
            }

            foreach (var annotation in OpenResponsesResults.GetOutputTextAnnotations(contentPart))
            {
                doneAnnotations.Add(Shift(annotation, cumulativeOffset));
            }

            cumulativeOffset += OpenAIJson.String(contentPart, "text")?.Length ?? 0;
        }

        _streamedAnnotationsByItemId.TryGetValue(itemId, out var streamedEntries);
        var annotations = doneAnnotations;
        if (annotations.Count == 0 && streamedEntries != null)
        {
            _streamedTextLengthsByItemId.TryGetValue(itemId, out var lengths);
            annotations = streamedEntries
                .Select(entry =>
                    Shift(
                        entry.Annotation,
                        contentOffsets.TryGetValue(entry.ContentIndex, out var offset)
                            ? offset
                            : lengths
                                ?.Where(pair => pair.Key < entry.ContentIndex)
                                .Sum(pair => pair.Value)
                                ?? 0
                    )
                )
                .ToList();
        }

        _streamedAnnotationsByItemId.Remove(itemId);
        _streamedTextLengthsByItemId.Remove(itemId);

        if (_logprobsRequested)
        {
            var doneLogprobs = content
                .Select(contentPart => OpenResponsesResults.Logprobs(contentPart))
                .OfType<JsonArray>()
                .ToList();
            if (
                doneLogprobs.Count == 0
                && _streamedLogprobsByItemId.TryGetValue(itemId, out var streamed)
            )
            {
                doneLogprobs = streamed.Values.Where(logprobs => logprobs.Count > 0).ToList();
            }

            foreach (var logprobs in doneLogprobs)
            {
                _logprobs.Add((JsonNode)logprobs.DeepClone());
            }
        }

        _streamedLogprobsByItemId.Remove(itemId);
        parts.Add(
            new TextEndStreamPart(
                itemId,
                OpenResponsesResults.MapOpenResponsesCitations(annotations),
                OpenResponsesResults.MessageMetadata(
                    _providerOptionsName,
                    itemId,
                    OpenAIJson.String(item, "phase"),
                    annotations
                )
            )
        );

        // Annotations that were streamed already have their source parts.
        if (streamedEntries == null)
        {
            foreach (var annotation in annotations)
            {
                parts.Add(new SourceStreamPart(_generateId(), annotation.Url, annotation.Title));
            }
        }
    }

    private static OpenResponsesUrlCitationAnnotation Shift(
        OpenResponsesUrlCitationAnnotation annotation,
        long offset
    ) =>
        new()
        {
            StartIndex = annotation.StartIndex + offset,
            EndIndex = annotation.EndIndex + offset,
            Url = annotation.Url,
            Title = annotation.Title,
        };

    private static long ContentIndex(JsonElement chunk) =>
        OpenAIJson.Child(chunk, "content_index") is { ValueKind: JsonValueKind.Number } index
        && index.TryGetInt64(out var value)
            ? value
            : 0;

    private Dictionary<long, long> TextLengths(string itemId)
    {
        if (!_streamedTextLengthsByItemId.TryGetValue(itemId, out var lengths))
        {
            _streamedTextLengthsByItemId[itemId] = lengths = [];
        }

        return lengths;
    }

    private SortedDictionary<long, JsonArray> StreamedLogprobs(string itemId)
    {
        if (!_streamedLogprobsByItemId.TryGetValue(itemId, out var byContent))
        {
            _streamedLogprobsByItemId[itemId] = byContent = [];
        }

        return byContent;
    }

    private string? ToolName(OpenResponsesExtension extension) =>
        _extensionToolNamesById.TryGetValue(extension.Id, out var name) ? name : null;

    private void UpdateResponse(JsonElement? response)
    {
        _responseId = OpenAIJson.String(response, "id") ?? _responseId;
        _serviceTier = OpenAIJson.String(response, "service_tier") ?? _serviceTier;
    }

    private void AppendArguments(string itemId, string arguments, bool replace)
    {
        if (!_toolCallsByItemId.TryGetValue(itemId, out var toolCall))
        {
            _toolCallsByItemId[itemId] = new ToolCallState { Arguments = arguments };
            return;
        }

        toolCall.Arguments = replace ? arguments : (toolCall.Arguments ?? string.Empty) + arguments;
    }

    private void UpdateUsage(JsonElement? response)
    {
        if (OpenAIJson.Child(response, "usage") is { ValueKind: JsonValueKind.Object } usage)
        {
            _usage = OpenResponsesResults.Usage(usage);
        }
    }

    private sealed class ToolCallState
    {
        public string? ToolName { get; set; }

        public string? ToolCallId { get; set; }

        public string? Arguments { get; set; }
    }
}
