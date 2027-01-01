// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Ui;

/// <summary>A tool call whose input is still streaming. Maps to an entry of <c>partialToolCalls</c>.</summary>
internal sealed class PartialToolCall
{
    public string Text { get; set; } = string.Empty;

    public string? InputEncoding { get; set; }

    public string ToolName { get; set; } = string.Empty;

    public bool Dynamic { get; set; }

    public string? Title { get; set; }

    public JsonNode? ToolMetadata { get; set; }
}

/// <summary>A tool part with its position and the position of its <c>step-start</c> part. Maps to <c>IndexedToolPart</c>.</summary>
internal sealed record IndexedToolPart(JsonObject Part, int Position, int StepPosition);

/// <summary>
/// Index of the tool parts in a message, so that processing a chunk does not require scanning all message parts.
/// Maps to <c>ToolPartIndex</c>.
/// </summary>
internal sealed class ToolPartIndex
{
    private int _stepPosition = -1;

    public ToolPartIndex(IList<JsonNode?> parts)
    {
        Parts = parts;
        IndexNewParts();
    }

    public IList<JsonNode?> Parts { get; }

    /// <summary>First static and first dynamic part per tool call ID in the current step.</summary>
    public Dictionary<string, List<IndexedToolPart>> CurrentStep { get; } =
        new(StringComparer.Ordinal);

    /// <summary>Last part per tool call ID across all steps.</summary>
    public Dictionary<string, IndexedToolPart> Latest { get; } = new(StringComparer.Ordinal);

    /// <summary>First part per approval ID across all steps.</summary>
    public Dictionary<string, IndexedToolPart> ByApprovalId { get; } = new(StringComparer.Ordinal);

    public int IndexedLength { get; private set; }

    public void IndexNewParts()
    {
        for (; IndexedLength < Parts.Count; IndexedLength++)
        {
            if (Parts[IndexedLength] is not JsonObject part)
            {
                continue;
            }

            if ((string?)part["type"] == "step-start")
            {
                CurrentStep.Clear();
                _stepPosition = IndexedLength;
            }
            else if (UIMessageJson.IsToolPart(part))
            {
                var toolPart = new IndexedToolPart(part, IndexedLength, _stepPosition);

                // a stored message can have a tool part without a toolCallId, which only an approval ID finds
                if ((string?)part["toolCallId"] is { } toolCallId)
                {
                    if (!CurrentStep.TryGetValue(toolCallId, out var stepParts))
                    {
                        CurrentStep[toolCallId] = stepParts = [];
                    }

                    var isDynamic = (string?)part["type"] == "dynamic-tool";
                    if (
                        !stepParts.Exists(other =>
                            (string?)other.Part["type"] == "dynamic-tool" == isDynamic
                        )
                    )
                    {
                        stepParts.Add(toolPart);
                    }

                    Latest[toolCallId] = toolPart;
                }

                IndexApproval(toolPart);
            }
        }
    }

    /// <summary>Call after removing the parts of the current step from the message.</summary>
    public void DiscardCurrentStep()
    {
        CurrentStep.Clear();
        IndexedLength = Math.Min(IndexedLength, Parts.Count);
    }

    public void IndexApproval(IndexedToolPart toolPart)
    {
        if ((string?)(toolPart.Part["approval"] as JsonObject)?["id"] is not { } approvalId)
        {
            return;
        }

        if (
            !ByApprovalId.TryGetValue(approvalId, out var existing)
            || toolPart.Position < existing.Position
        )
        {
            ByApprovalId[approvalId] = toolPart;
        }
    }
}

/// <summary>The state of a UI message while its chunks stream in. Maps to <c>StreamingUIMessageState</c>.</summary>
internal sealed class StreamingUIMessageState
{
    private readonly Func<JsonArray, IList<JsonNode?>>? _viewParts;
    private JsonArray? _viewedParts;
    private IList<JsonNode?>? _partsView;

    public StreamingUIMessageState(
        JsonObject message,
        Func<JsonArray, IList<JsonNode?>>? viewParts = null
    )
    {
        Message = message;
        _viewParts = viewParts;
    }

    /// <summary>The message in its JSON form.</summary>
    public JsonObject Message { get; set; }

    /// <summary>
    /// The parts of <see cref="Message"/>, which the stream processing reads and changes. Maps to <c>message.parts</c>.
    /// <c>JsonArray</c> is sealed, so a test passes <c>viewParts</c> to observe the element reads, as upstream's test does with a <c>Proxy</c>.
    /// </summary>
    public IList<JsonNode?> Parts
    {
        get
        {
            var parts = (JsonArray)Message["parts"]!;
            if (_viewParts == null)
            {
                return parts;
            }

            // one view per array: the tool part index is rebuilt when this instance changes
            if (!ReferenceEquals(parts, _viewedParts))
            {
                _viewedParts = parts;
                _partsView = _viewParts(parts);
            }

            return _partsView!;
        }
    }

    public Dictionary<string, JsonObject> ActiveTextParts { get; set; } =
        new(StringComparer.Ordinal);

    public Dictionary<string, JsonObject> ActiveReasoningParts { get; set; } =
        new(StringComparer.Ordinal);

    public Dictionary<string, PartialToolCall> PartialToolCalls { get; set; } =
        new(StringComparer.Ordinal);

    public string? FinishReason { get; set; }
}

/// <summary>Options of <see cref="UpdateMessageJobContext"/>. Maps to <c>UIMessageStreamWriteOptions</c>.</summary>
internal sealed class UIMessageStreamWriteOptions
{
    public bool? UpdateStatus { get; init; }
}

/// <summary>The state and the write callback that an update job receives.</summary>
internal sealed class UpdateMessageJobContext
{
    public UpdateMessageJobContext(
        StreamingUIMessageState state,
        Action<UIMessageStreamWriteOptions?> write
    )
    {
        State = state;
        Write = write;
    }

    public StreamingUIMessageState State { get; }

    public Action<UIMessageStreamWriteOptions?> Write { get; }
}

/// <summary>Options of <see cref="UIMessageStreamProcessing.ProcessUIMessageStream"/>.</summary>
internal sealed class ProcessUIMessageStreamOptions
{
    public ProcessUIMessageStreamOptions(
        Func<Func<UpdateMessageJobContext, Task>, Task> runUpdateMessageJob,
        Action<Exception>? onError
    )
    {
        RunUpdateMessageJob = runUpdateMessageJob;
        OnError = onError;
    }

    public Func<Func<UpdateMessageJobContext, Task>, Task> RunUpdateMessageJob { get; }

    public Action<Exception>? OnError { get; }

    /// <summary>A JSON Schema that the merged message metadata must match. Maps to <c>messageMetadataSchema</c>.</summary>
    public JsonNode? MessageMetadataSchema { get; init; }

    /// <summary>JSON Schemas of data parts, keyed by the part name without the <c>data-</c> prefix. Maps to <c>dataPartSchemas</c>.</summary>
    public IReadOnlyDictionary<string, JsonNode>? DataPartSchemas { get; init; }

    /// <summary>Called for a tool call with an available input, unless the provider executed the tool.</summary>
    public Func<JsonObject, Task>? OnToolCall { get; init; }

    /// <summary>Called for every data chunk, including transient ones.</summary>
    public Action<JsonObject>? OnData { get; init; }

    /// <summary>During resume, a different message id identifies a separate response.</summary>
    public bool ResetStateOnMessageIdChange { get; init; }

    /// <summary>A transport can replay a response from the beginning using the same id.</summary>
    public bool ResetStateOnFirstMessageStart { get; init; }
}

/// <summary>Builds a UI message from a stream of UI message chunks. Maps to <c>process-ui-message-stream.ts</c>.</summary>
internal static class UIMessageStreamProcessing
{
    /// <summary>Maps to <c>createStreamingUIMessageState</c>.</summary>
    public static StreamingUIMessageState CreateStreamingUIMessageState(
        JsonObject? lastMessage,
        string messageId,
        Func<JsonArray, IList<JsonNode?>>? viewParts = null
    )
    {
        var message =
            (string?)lastMessage?["role"] == "assistant"
                ? lastMessage!
                : new JsonObject
                {
                    ["id"] = messageId,
                    ["role"] = "assistant",
                    ["parts"] = new JsonArray(),
                };
        var state = new StreamingUIMessageState(message, viewParts);
        var parts = state.Parts;

        var lastStepStartIndex = FindLastStepStart(parts);

        for (var i = lastStepStartIndex + 1; i < parts.Count; i++)
        {
            if (
                parts[i] is not JsonObject part
                || !UIMessageJson.IsToolPart(part)
                || (string?)part["state"] != "input-streaming"
            )
            {
                continue;
            }

            var isDynamic = (string?)part["type"] == "dynamic-tool";
            state.PartialToolCalls[(string)part["toolCallId"]!] = new PartialToolCall
            {
                Text =
                    part["rawInput"] is JsonValue raw && raw.TryGetValue<string>(out var rawText)
                        ? rawText
                        : string.Empty,
                InputEncoding = (string?)part["inputEncoding"],
                ToolName = isDynamic
                    ? (string?)part["toolName"] ?? string.Empty
                    : ((string?)part["type"] ?? string.Empty).Substring(5),
                Dynamic = isDynamic,
                Title = (string?)part["title"],
                ToolMetadata = part["toolMetadata"]?.DeepClone(),
            };
        }

        return state;
    }

    /// <summary>Applies every chunk of <paramref name="stream"/> to the message state and passes the chunk on. Maps to <c>processUIMessageStream</c>.</summary>
    public static async IAsyncEnumerable<JsonObject> ProcessUIMessageStream(
        IAsyncEnumerable<JsonObject> stream,
        ProcessUIMessageStreamOptions options,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        var isFirstMessageStart = true;
        var toolPartIndex = new StrongBox<ToolPartIndex>(new ToolPartIndex([]));

        await foreach (
            var chunk in stream.WithCancellation(cancellationToken).ConfigureAwait(false)
        )
        {
            await options
                .RunUpdateMessageJob(async context =>
                {
                    var isStart = (string?)chunk["type"] == "start";
                    var wasFirstMessageStart = isFirstMessageStart;
                    if (isStart)
                    {
                        isFirstMessageStart = false;
                    }

                    await ProcessChunkAsync(
                            chunk,
                            context.State,
                            context.Write,
                            options,
                            toolPartIndex,
                            wasFirstMessageStart
                        )
                        .ConfigureAwait(false);
                })
                .ConfigureAwait(false);

            yield return chunk;
        }
    }

    // Maps to findToolPart. The index is rebuilt when the parts were replaced, moved, or changed since they were indexed.
    private static IndexedToolPart? FindToolPart(
        StreamingUIMessageState state,
        StrongBox<ToolPartIndex> toolPartIndex,
        Func<ToolPartIndex, IndexedToolPart?> select,
        Func<JsonObject, bool>? matches = null
    )
    {
        var parts = state.Parts;
        var index = toolPartIndex.Value!;

        if (!ReferenceEquals(index.Parts, parts) || index.IndexedLength > parts.Count)
        {
            toolPartIndex.Value = index = new ToolPartIndex(parts);
        }

        index.IndexNewParts();

        var toolPart = select(index);
        if (
            toolPart == null
            || (
                toolPart.Position < parts.Count
                && ReferenceEquals(parts[toolPart.Position], toolPart.Part)
                && (matches == null || matches(toolPart.Part))
            )
        )
        {
            return toolPart;
        }

        toolPartIndex.Value = index = new ToolPartIndex(parts);
        return select(index);
    }

    private static int FindLastStepStart(IList<JsonNode?> parts)
    {
        var index = parts.Count - 1;
        while (index >= 0 && (string?)(parts[index] as JsonObject)?["type"] != "step-start")
        {
            index--;
        }

        return index;
    }

    // Merged streams can start another step before this one finishes. Keep each acknowledgement with its own call.
    private static void AddAsyncToolStep(
        StreamingUIMessageState state,
        StrongBox<ToolPartIndex> toolPartIndex,
        JsonArray? runningToolResults,
        JsonArray? lateToolCallIds
    )
    {
        var parts = state.Parts;

        static void Append(JsonObject step, string key, JsonNode? value)
        {
            if (step[key] is not JsonArray array)
            {
                array = new JsonArray();
                step[key] = array;
            }

            array.Add(value?.DeepClone());
        }

        foreach (var result in runningToolResults ?? [])
        {
            var toolCallId = (string?)result?["toolCallId"] ?? string.Empty;
            var toolPart = FindToolPart(state, toolPartIndex, index =>
                index.Latest.TryGetValue(toolCallId, out var latest) ? latest : null
            );

            if (
                toolPart is { StepPosition: >= 0 }
                && parts[toolPart.StepPosition] is JsonObject step
                && (string?)step["type"] == "step-start"
            )
            {
                Append(step, "runningToolResults", result);
            }
        }

        if (lateToolCallIds != null && FindLastStepStart(parts) is var last and >= 0)
        {
            foreach (var id in lateToolCallIds)
            {
                Append((JsonObject)parts[last]!, "lateToolCallIds", id);
            }
        }
    }

    private static IndexedToolPart GetToolInvocation(
        StreamingUIMessageState state,
        StrongBox<ToolPartIndex> toolPartIndex,
        string toolCallId
    )
    {
        var invocation = FindToolPart(state, toolPartIndex, index =>
        {
            if (index.CurrentStep.TryGetValue(toolCallId, out var stepParts))
            {
                return stepParts[0];
            }

            return index.Latest.TryGetValue(toolCallId, out var latest) ? latest : null;
        });

        return invocation
            ?? throw new UIMessageStreamError(
                "tool-invocation",
                toolCallId,
                $"No tool invocation found for tool call ID \"{toolCallId}\"."
            );
    }

    private static JsonObject GetToolInvocationByApprovalId(
        StreamingUIMessageState state,
        StrongBox<ToolPartIndex> toolPartIndex,
        string approvalId
    ) =>
        FindToolPart(
            state,
            toolPartIndex,
            index => index.ByApprovalId.TryGetValue(approvalId, out var found) ? found : null,
            part => (string?)(part["approval"] as JsonObject)?["id"] == approvalId
        )?.Part
        ?? throw new UIMessageStreamError(
            "tool-approval-response",
            approvalId,
            $"No tool invocation found for approval ID \"{approvalId}\"."
        );

    // Copies the listed fields of a chunk that are defined (a JSON null counts as defined).
    private static JsonObject Pick(JsonObject chunk, params string[] keys)
    {
        var picked = new JsonObject();
        foreach (var key in keys)
        {
            if (chunk.ContainsKey(key))
            {
                picked[key] = chunk[key]?.DeepClone();
            }
        }

        return picked;
    }

    private static JsonObject With(JsonObject target, params (string Key, JsonNode? Value)[] values)
    {
        foreach (var (key, value) in values)
        {
            target[key] = value?.DeepClone();
        }

        return target;
    }

    // Maps to updateToolPart. The options carry the defined fields only.
    private static void UpdateToolPart(
        StreamingUIMessageState state,
        StrongBox<ToolPartIndex> toolPartIndex,
        bool dynamic,
        JsonObject options,
        JsonObject? existingPart = null
    )
    {
        var toolCallId = (string)options["toolCallId"]!;
        var toolName = (string)options["toolName"]!;
        var toolState = (string)options["state"]!;
        var part = existingPart
            ?? FindToolPart(state, toolPartIndex, index =>
                index.CurrentStep.TryGetValue(toolCallId, out var stepParts)
                    ? stepParts.Find(p => (string?)p.Part["type"] == "dynamic-tool" == dynamic)
                    : null
            )?.Part;

        var isResultState = toolState is "output-available" or "output-error";

        if (part != null)
        {
            part["state"] = toolState;
            if (dynamic)
            {
                part["toolName"] = toolName;
            }
            else
            {
                part["type"] = "tool-" + toolName;
            }

            foreach (var key in new[] { "input", "output", "errorText", "rawInput", "preliminary" })
            {
                part.Remove(key);
                if (options.ContainsKey(key))
                {
                    part[key] = options[key]?.DeepClone();
                }
            }

            part.Remove("inputEncoding");
            if (options["inputEncoding"] != null)
            {
                part["inputEncoding"] = options["inputEncoding"]!.DeepClone();
            }

            if (options.ContainsKey("title"))
            {
                part["title"] = options["title"]?.DeepClone();
            }

            if (options.ContainsKey("toolMetadata"))
            {
                part["toolMetadata"] = options["toolMetadata"]?.DeepClone();
            }

            // once providerExecuted is set, it stays for streaming
            if (options["providerExecuted"] != null)
            {
                part["providerExecuted"] = options["providerExecuted"]!.DeepClone();
            }

            if (options["providerMetadata"] is { } providerMetadata)
            {
                part[isResultState ? "resultProviderMetadata" : "callProviderMetadata"] =
                    providerMetadata.DeepClone();
            }

            return;
        }

        var created = new JsonObject { ["type"] = dynamic ? "dynamic-tool" : "tool-" + toolName };
        if (dynamic)
        {
            created["toolName"] = toolName;
        }

        created["toolCallId"] = toolCallId;
        created["state"] = toolState;

        foreach (
            var key in new[]
            {
                "title",
                "toolMetadata",
                "input",
                "inputEncoding",
                "output",
                "rawInput",
                "errorText",
                "providerExecuted",
                "preliminary",
            }
        )
        {
            if (
                options.ContainsKey(key)
                && (options[key] != null || key is "input" or "output" or "rawInput")
            )
            {
                created[key] = options[key]?.DeepClone();
            }
        }

        if (options["providerMetadata"] is { } metadata)
        {
            created[isResultState ? "resultProviderMetadata" : "callProviderMetadata"] =
                metadata.DeepClone();
        }

        state.Parts.Add(created);
        toolPartIndex.Value!.IndexNewParts();
    }

    private static JsonNode? MergeObjects(JsonNode? target, JsonNode? source)
    {
        if (target is JsonObject targetObject && source is JsonObject sourceObject)
        {
            var merged = (JsonObject)targetObject.DeepClone();
            foreach (var pair in sourceObject)
            {
                merged[pair.Key] =
                    merged.TryGetPropertyValue(pair.Key, out var existing)
                    && existing is JsonObject
                    && pair.Value is JsonObject
                        ? MergeObjects(existing, pair.Value)
                        : pair.Value?.DeepClone();
            }

            return merged;
        }

        return source?.DeepClone();
    }

    private static void UpdateMessageMetadata(
        StreamingUIMessageState state,
        JsonNode? metadata,
        JsonNode? messageMetadataSchema
    )
    {
        if (metadata == null)
        {
            return;
        }

        var mergedMetadata =
            state.Message["metadata"] != null
                ? MergeObjects(state.Message["metadata"], metadata)
                : metadata.DeepClone();

        if (messageMetadataSchema != null)
        {
            JsonParsing.ValidateTypes(
                JsonStrings.SerializeToElement(mergedMetadata),
                messageMetadataSchema,
                new TypeValidationContext
                {
                    Field = "message.metadata",
                    EntityId = (string?)state.Message["id"],
                }
            );
        }

        state.Message["metadata"] = mergedMetadata;
    }

    private static UIMessageStreamError Missing(
        string chunkType,
        string id,
        string what,
        string startType
    ) =>
        new UIMessageStreamError(
            chunkType,
            id,
            $"Received {chunkType} for missing {what} with ID \"{id}\". Ensure a \"{startType}\" chunk is sent before any \"{chunkType}\" chunks."
        );

    private static string? String(JsonObject chunk, string key) =>
        chunk[key] is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    private static bool IsTrue(JsonObject chunk, string key) =>
        chunk[key] is JsonValue value && value.TryGetValue<bool>(out var flag) && flag;

    private static async Task ProcessChunkAsync(
        JsonObject chunk,
        StreamingUIMessageState state,
        Action<UIMessageStreamWriteOptions?> write,
        ProcessUIMessageStreamOptions options,
        StrongBox<ToolPartIndex> toolPartIndex,
        bool isFirstMessageStart
    )
    {
        var type = (string?)chunk["type"] ?? string.Empty;
        var parts = state.Parts;
        var id = String(chunk, "id") ?? string.Empty;
        var toolCallId = String(chunk, "toolCallId") ?? string.Empty;

        switch (type)
        {
            case "text-start":
            {
                var textPart = new JsonObject
                {
                    ["type"] = "text",
                    ["text"] = string.Empty,
                    ["state"] = "streaming",
                };
                if (chunk["providerMetadata"] != null)
                {
                    textPart["providerMetadata"] = chunk["providerMetadata"]!.DeepClone();
                }

                state.ActiveTextParts[id] = textPart;
                parts.Add(textPart);
                write(null);
                break;
            }

            case "text-delta":
            {
                if (!state.ActiveTextParts.TryGetValue(id, out var textPart))
                {
                    throw Missing("text-delta", id, "text part", "text-start");
                }

                textPart["text"] =
                    ((string?)textPart["text"] ?? string.Empty) + String(chunk, "delta");
                if (chunk["providerMetadata"] != null)
                {
                    textPart["providerMetadata"] = chunk["providerMetadata"]!.DeepClone();
                }

                write(null);
                break;
            }

            case "text-end":
            {
                if (!state.ActiveTextParts.TryGetValue(id, out var textPart))
                {
                    throw Missing("text-end", id, "text part", "text-start");
                }

                textPart["state"] = "done";
                if (chunk["citations"] != null)
                {
                    textPart["citations"] = chunk["citations"]!.DeepClone();
                }

                if (chunk["providerMetadata"] != null)
                {
                    textPart["providerMetadata"] = chunk["providerMetadata"]!.DeepClone();
                }

                state.ActiveTextParts.Remove(id);
                write(null);
                break;
            }

            case "custom":
            {
                var customPart = new JsonObject
                {
                    ["type"] = "custom",
                    ["kind"] = String(chunk, "kind"),
                };
                if (chunk["providerMetadata"] != null)
                {
                    customPart["providerMetadata"] = chunk["providerMetadata"]!.DeepClone();
                }

                parts.Add(customPart);
                write(null);
                break;
            }

            case "reasoning-start":
            {
                var reasoningPart = new JsonObject
                {
                    ["type"] = "reasoning",
                    ["id"] = id,
                    ["text"] = string.Empty,
                    ["state"] = "streaming",
                };
                if (chunk["providerMetadata"] != null)
                {
                    reasoningPart["providerMetadata"] = chunk["providerMetadata"]!.DeepClone();
                }

                state.ActiveReasoningParts[id] = reasoningPart;
                parts.Add(reasoningPart);
                write(null);
                break;
            }

            case "reasoning-delta":
            {
                if (!state.ActiveReasoningParts.TryGetValue(id, out var reasoningPart))
                {
                    throw Missing("reasoning-delta", id, "reasoning part", "reasoning-start");
                }

                reasoningPart["text"] =
                    ((string?)reasoningPart["text"] ?? string.Empty) + String(chunk, "delta");
                if (chunk["providerMetadata"] != null)
                {
                    reasoningPart["providerMetadata"] = chunk["providerMetadata"]!.DeepClone();
                }

                write(null);
                break;
            }

            case "reasoning-end":
            {
                if (!state.ActiveReasoningParts.TryGetValue(id, out var reasoningPart))
                {
                    throw Missing("reasoning-end", id, "reasoning part", "reasoning-start");
                }

                if (chunk["providerMetadata"] != null)
                {
                    reasoningPart["providerMetadata"] = chunk["providerMetadata"]!.DeepClone();
                }

                reasoningPart["state"] = "done";
                state.ActiveReasoningParts.Remove(id);
                write(null);
                break;
            }

            case "file":
            case "reasoning-file":
            {
                var filePart = new JsonObject
                {
                    ["type"] = type,
                    ["mediaType"] = String(chunk, "mediaType"),
                    ["url"] = String(chunk, "url"),
                };
                if (type == "file" && String(chunk, "filename") is { } filename)
                {
                    filePart["filename"] = filename;
                }

                if (chunk["providerMetadata"] != null)
                {
                    filePart["providerMetadata"] = chunk["providerMetadata"]!.DeepClone();
                }

                parts.Add(filePart);
                write(null);
                break;
            }

            case "source-url":
            {
                parts.Add(
                    With(
                        new JsonObject { ["type"] = "source-url" },
                        ("sourceId", chunk["sourceId"]),
                        ("url", chunk["url"]),
                        ("title", chunk["title"]),
                        ("providerMetadata", chunk["providerMetadata"])
                    )
                );
                write(null);
                break;
            }

            case "source-document":
            {
                parts.Add(
                    With(
                        new JsonObject { ["type"] = "source-document" },
                        ("sourceId", chunk["sourceId"]),
                        ("mediaType", chunk["mediaType"]),
                        ("title", chunk["title"]),
                        ("filename", chunk["filename"]),
                        ("providerMetadata", chunk["providerMetadata"])
                    )
                );
                write(null);
                break;
            }

            case "tool-input-start":
            {
                var dynamic = IsTrue(chunk, "dynamic");
                var toolName = String(chunk, "toolName") ?? string.Empty;
                state.PartialToolCalls[toolCallId] = new PartialToolCall
                {
                    Text = string.Empty,
                    InputEncoding = String(chunk, "inputEncoding"),
                    ToolName = toolName,
                    Dynamic = dynamic,
                    Title = String(chunk, "title"),
                    ToolMetadata = chunk["toolMetadata"]?.DeepClone(),
                };

                var update = Pick(
                    chunk,
                    "toolCallId",
                    "toolName",
                    "inputEncoding",
                    "providerExecuted",
                    "title",
                    "toolMetadata",
                    "providerMetadata"
                );
                update["state"] = "input-streaming";
                UpdateToolPart(state, toolPartIndex, dynamic, update);
                write(null);
                break;
            }

            case "tool-input-delta":
            {
                if (!state.PartialToolCalls.TryGetValue(toolCallId, out var partialToolCall))
                {
                    throw Missing("tool-input-delta", toolCallId, "tool call", "tool-input-start");
                }

                partialToolCall.Text += String(chunk, "inputTextDelta");

                JsonNode? partialArgs;
                if (partialToolCall.InputEncoding == "text")
                {
                    partialArgs = partialToolCall.Text;
                }
                else
                {
                    partialArgs = (
                        await PartialJson.ParseAsync(partialToolCall.Text).ConfigureAwait(false)
                    ).Value;
                }

                var update = new JsonObject
                {
                    ["toolCallId"] = toolCallId,
                    ["toolName"] = partialToolCall.ToolName,
                    ["state"] = "input-streaming",
                    ["input"] = partialArgs?.DeepClone(),
                    ["rawInput"] = partialToolCall.Text,
                };
                if (partialToolCall.InputEncoding != null)
                {
                    update["inputEncoding"] = partialToolCall.InputEncoding;
                }

                if (partialToolCall.Title != null)
                {
                    update["title"] = partialToolCall.Title;
                }

                if (partialToolCall.ToolMetadata != null)
                {
                    update["toolMetadata"] = partialToolCall.ToolMetadata.DeepClone();
                }

                UpdateToolPart(state, toolPartIndex, partialToolCall.Dynamic, update);
                write(null);
                break;
            }

            case "tool-input-available":
            {
                var update = Pick(
                    chunk,
                    "toolCallId",
                    "toolName",
                    "input",
                    "providerExecuted",
                    "providerMetadata",
                    "title",
                    "toolMetadata"
                );
                update["state"] = "input-available";
                UpdateToolPart(state, toolPartIndex, IsTrue(chunk, "dynamic"), update);
                write(null);

                // The callback is blocking. Tools that the provider executed are skipped because they already ran.
                if (options.OnToolCall != null && !IsTrue(chunk, "providerExecuted"))
                {
                    await options.OnToolCall(chunk).ConfigureAwait(false);
                }

                break;
            }

            case "tool-input-error":
            {
                // When a part already exists for this toolCallId (for example from tool-input-start), honour its type
                // so the part updates in place instead of creating a duplicate with a mismatched type.
                var existingPart = FindToolPart(state, toolPartIndex, index =>
                    index.CurrentStep.TryGetValue(toolCallId, out var stepParts)
                        ? stepParts[0]
                        : null
                )?.Part;
                var isDynamic =
                    existingPart != null
                        ? (string?)existingPart["type"] == "dynamic-tool"
                        : IsTrue(chunk, "dynamic");

                var update = Pick(
                    chunk,
                    "toolCallId",
                    "toolName",
                    "input",
                    "errorText",
                    "providerExecuted",
                    "providerMetadata",
                    "toolMetadata"
                );
                update["state"] = "output-error";
                UpdateToolPart(state, toolPartIndex, isDynamic, update);
                write(null);
                break;
            }

            case "tool-approval-request":
            {
                var indexed = GetToolInvocation(state, toolPartIndex, toolCallId);
                var toolInvocation = indexed.Part;
                toolInvocation["state"] = "approval-requested";
                var approval = new JsonObject { ["id"] = chunk["approvalId"]?.DeepClone() };
                if (chunk["approvalDescriptor"] != null)
                {
                    approval["descriptor"] = chunk["approvalDescriptor"]!.DeepClone();
                }

                if (chunk.ContainsKey("inputSchemaInput"))
                {
                    approval["inputSchemaInput"] = chunk["inputSchemaInput"]?.DeepClone();
                }

                if (chunk["reason"] != null)
                {
                    approval["requestReason"] = chunk["reason"]!.DeepClone();
                }

                if (IsTrue(chunk, "isAutomatic"))
                {
                    approval["isAutomatic"] = true;
                }

                if (chunk["signature"] != null)
                {
                    approval["signature"] = chunk["signature"]!.DeepClone();
                }

                toolInvocation["approval"] = approval;
                toolPartIndex.Value!.IndexApproval(indexed);
                write(null);
                break;
            }

            case "tool-approval-response":
            {
                var approvalId = String(chunk, "approvalId") ?? string.Empty;
                var toolInvocation = GetToolInvocationByApprovalId(
                    state,
                    toolPartIndex,
                    approvalId
                );
                var approval = toolInvocation["approval"] is JsonObject existing
                    ? (JsonObject)existing.DeepClone()
                    : new JsonObject { ["id"] = approvalId };

                toolInvocation["state"] = "approval-responded";
                approval["id"] = approvalId;
                approval["approved"] = chunk["approved"]?.DeepClone();
                if (chunk["reason"] != null)
                {
                    approval["reason"] = chunk["reason"]!.DeepClone();
                }

                toolInvocation["approval"] = approval;
                if (chunk["providerExecuted"] != null)
                {
                    toolInvocation["providerExecuted"] = chunk["providerExecuted"]!.DeepClone();
                }

                if (chunk["providerMetadata"] != null)
                {
                    toolInvocation["callProviderMetadata"] = chunk["providerMetadata"]!.DeepClone();
                }

                write(null);
                break;
            }

            case "tool-output-denied":
            {
                GetToolInvocation(state, toolPartIndex, toolCallId).Part["state"] = "output-denied";
                write(null);
                break;
            }

            case "tool-output-available":
            case "tool-output-error":
            {
                var toolInvocation = GetToolInvocation(state, toolPartIndex, toolCallId).Part;
                var isDynamic = (string?)toolInvocation["type"] == "dynamic-tool";
                var isOutput = type == "tool-output-available";

                var update = new JsonObject
                {
                    ["toolCallId"] = toolCallId,
                    ["toolName"] = isDynamic
                        ? (string?)toolInvocation["toolName"]
                        : ((string?)toolInvocation["type"] ?? string.Empty).Substring(5),
                    ["state"] = isOutput ? "output-available" : "output-error",
                };

                if (toolInvocation.ContainsKey("input"))
                {
                    update["input"] = toolInvocation["input"]?.DeepClone();
                }

                if (isOutput)
                {
                    if (chunk.ContainsKey("output"))
                    {
                        update["output"] = chunk["output"]?.DeepClone();
                    }

                    if (chunk.ContainsKey("preliminary"))
                    {
                        update["preliminary"] = chunk["preliminary"]?.DeepClone();
                    }
                }
                else
                {
                    update["errorText"] = chunk["errorText"]?.DeepClone();
                    if (!isDynamic && toolInvocation.ContainsKey("rawInput"))
                    {
                        update["rawInput"] = toolInvocation["rawInput"]?.DeepClone();
                    }
                }

                if (chunk["providerExecuted"] != null)
                {
                    update["providerExecuted"] = chunk["providerExecuted"]!.DeepClone();
                }

                if (chunk["providerMetadata"] != null)
                {
                    update["providerMetadata"] = chunk["providerMetadata"]!.DeepClone();
                }

                if (toolInvocation["title"] != null)
                {
                    update["title"] = toolInvocation["title"]!.DeepClone();
                }

                var toolMetadata = chunk["toolMetadata"] ?? toolInvocation["toolMetadata"];
                if (toolMetadata != null)
                {
                    update["toolMetadata"] = toolMetadata.DeepClone();
                }

                UpdateToolPart(state, toolPartIndex, isDynamic, update, toolInvocation);
                write(null);
                break;
            }

            case "steering-message":
            {
                parts.Add(
                    With(
                        new JsonObject { ["type"] = "steering-message" },
                        ("id", chunk["id"]),
                        ("parts", chunk["parts"])
                    )
                );
                write(null);
                break;
            }

            case "start-step":
                // add a step boundary part to the message
                parts.Add(new JsonObject { ["type"] = "step-start" });
                break;

            case "finish-step":
                if (chunk["runningToolResults"] != null || chunk["lateToolCallIds"] != null)
                {
                    AddAsyncToolStep(
                        state,
                        toolPartIndex,
                        chunk["runningToolResults"] as JsonArray,
                        chunk["lateToolCallIds"] as JsonArray
                    );
                    write(null);
                }

                // Active parts are closed by their explicit end chunks. A merged stream's step can finish while another stream's part is active.
                break;

            case "reset-step":
            {
                var currentStepStart = FindLastStepStart(parts) + 1;

                state.ActiveTextParts = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
                state.ActiveReasoningParts = new Dictionary<string, JsonObject>(
                    StringComparer.Ordinal
                );
                state.PartialToolCalls = new Dictionary<string, PartialToolCall>(
                    StringComparer.Ordinal
                );

                if (currentStepStart < parts.Count)
                {
                    while (parts.Count > currentStepStart)
                    {
                        parts.RemoveAt(parts.Count - 1);
                    }

                    toolPartIndex.Value!.DiscardCurrentStep();

                    write(null);
                }

                break;
            }

            case "start":
            {
                var messageId = String(chunk, "messageId");
                var shouldReset =
                    (options.ResetStateOnFirstMessageStart && isFirstMessageStart)
                    || (
                        options.ResetStateOnMessageIdChange
                        && messageId != null
                        && messageId != (string?)state.Message["id"]
                    );

                if (shouldReset)
                {
                    // Rebuild a replay or separate response from empty state. Only reset a replay once: merged streams can emit more starts.
                    // Keep the state object for its callers and preserve the id when the replay does not include one.
                    var fresh = CreateStreamingUIMessageState(
                        null,
                        messageId ?? (string?)state.Message["id"] ?? string.Empty
                    );
                    state.Message = fresh.Message;
                    state.ActiveTextParts = fresh.ActiveTextParts;
                    state.ActiveReasoningParts = fresh.ActiveReasoningParts;
                    state.PartialToolCalls = fresh.PartialToolCalls;
                    state.FinishReason = null;
                }

                if (messageId != null)
                {
                    state.Message["id"] = messageId;
                }

                UpdateMessageMetadata(
                    state,
                    chunk["messageMetadata"],
                    options.MessageMetadataSchema
                );

                if (shouldReset || messageId != null || chunk["messageMetadata"] != null)
                {
                    write(new UIMessageStreamWriteOptions { UpdateStatus = false });
                }

                break;
            }

            case "finish":
            {
                if (String(chunk, "finishReason") is { } finishReason)
                {
                    state.FinishReason = finishReason;
                }

                UpdateMessageMetadata(
                    state,
                    chunk["messageMetadata"],
                    options.MessageMetadataSchema
                );
                if (chunk["messageMetadata"] != null)
                {
                    write(null);
                }

                break;
            }

            case "message-metadata":
            {
                UpdateMessageMetadata(
                    state,
                    chunk["messageMetadata"],
                    options.MessageMetadataSchema
                );
                if (chunk["messageMetadata"] != null)
                {
                    write(null);
                }

                break;
            }

            case "error":
                options.OnError?.Invoke(new Exception(String(chunk, "errorText")));
                break;

            default:
            {
                if (!type.StartsWith("data-", StringComparison.Ordinal))
                {
                    break;
                }

                // validate data chunk if dataPartSchemas is provided
                // (schemas are keyed by the part name without the 'data-' prefix)
                if (
                    options.DataPartSchemas != null
                    && options.DataPartSchemas.TryGetValue(
                        type.Substring(5),
                        out var dataPartSchema
                    )
                )
                {
                    var partIndex = -1;
                    for (var i = 0; i < parts.Count; i++)
                    {
                        if (
                            parts[i] is JsonObject candidate
                            && candidate.ContainsKey("id")
                            && candidate.ContainsKey("data")
                            && (string?)candidate["id"] == String(chunk, "id")
                            && (string?)candidate["type"] == type
                        )
                        {
                            partIndex = i;
                            break;
                        }
                    }

                    JsonParsing.ValidateTypes(
                        JsonStrings.SerializeToElement(chunk["data"]),
                        dataPartSchema,
                        new TypeValidationContext
                        {
                            Field =
                                $"message.parts[{(partIndex >= 0 ? partIndex : parts.Count)}].data",
                            EntityName = type,
                            EntityId = String(chunk, "id"),
                        }
                    );
                }

                // transient parts are not added to the message state
                if (IsTrue(chunk, "transient"))
                {
                    options.OnData?.Invoke(chunk);
                    break;
                }

                var dataId = String(chunk, "id");
                JsonObject? existingUiPart = null;
                if (dataId != null)
                {
                    foreach (var node in parts)
                    {
                        if (
                            node is JsonObject candidate
                            && (string?)candidate["type"] == type
                            && (string?)candidate["id"] == dataId
                        )
                        {
                            existingUiPart = candidate;
                            break;
                        }
                    }
                }

                if (existingUiPart != null)
                {
                    existingUiPart["data"] = chunk["data"]?.DeepClone();
                }
                else
                {
                    parts.Add(chunk.DeepClone());
                }

                options.OnData?.Invoke(chunk);
                write(null);
                break;
            }
        }
    }
}
