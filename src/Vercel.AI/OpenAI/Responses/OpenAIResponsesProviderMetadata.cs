// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>A token of a log probability entry. Maps to the items of <c>OpenAIResponsesLogprobs</c>.</summary>
public sealed class OpenAIResponsesTokenLogprob
{
    /// <summary>The token.</summary>
    public string Token { get; init; } = "";

    /// <summary>The log probability of the token.</summary>
    public double Logprob { get; init; }

    /// <summary>The most likely alternatives of the token (<c>top_logprobs</c>).</summary>
    public IReadOnlyList<OpenAIResponsesTopLogprob> TopLogprobs { get; init; } = [];
}

/// <summary>An alternative of a <see cref="OpenAIResponsesTokenLogprob"/>.</summary>
public sealed class OpenAIResponsesTopLogprob
{
    /// <summary>The token.</summary>
    public string Token { get; init; } = "";

    /// <summary>The log probability of the token.</summary>
    public double Logprob { get; init; }
}

/// <summary>Maps to <c>OpenAIResponsesInputTransformation</c>.</summary>
public sealed class OpenAIResponsesInputTransformation
{
    /// <summary>The id of the transformed item.</summary>
    public string? Id { get; init; }

    /// <summary>The type of the transformed item.</summary>
    public string Type { get; init; } = "";

    /// <summary>What OpenAI did to the item.</summary>
    public string Action { get; init; } = "";

    /// <summary>Why OpenAI did it.</summary>
    public string Reason { get; init; } = "";
}

/// <summary>Maps to <c>OpenAIResponsesPromptCacheDiagnostics</c>.</summary>
public sealed class OpenAIResponsesPromptCacheDiagnostics
{
    /// <summary>The diagnostics type.</summary>
    public string Type { get; init; } = "";

    /// <summary>Why the cache missed.</summary>
    public string? Reason { get; init; }

    /// <summary>The tokens that missed the cache (<c>cache_missed_tokens</c>).</summary>
    public double? CacheMissedTokens { get; init; }

    /// <summary>The tokens that could be reused (<c>comparison_reusable_tokens</c>).</summary>
    public double? ComparisonReusableTokens { get; init; }
}

/// <summary>
/// The <c>openai</c> entry of the provider metadata of a Responses result. Maps to <c>ResponsesProviderMetadata</c>
/// in <c>openai-responses-provider-metadata.ts</c>.
/// </summary>
public sealed class ResponsesProviderMetadata
{
    /// <summary>The id of the response (<c>responseId</c>).</summary>
    public string? ResponseId { get; init; }

    /// <summary>The log probabilities, one list per output text. An entry is null when OpenAI returned none for it.</summary>
    public IReadOnlyList<IReadOnlyList<OpenAIResponsesTokenLogprob>?>? Logprobs { get; init; }

    /// <summary>The service tier that handled the request.</summary>
    public string? ServiceTier { get; init; }

    /// <summary>The reasoning context.</summary>
    public string? ReasoningContext { get; init; }

    /// <summary>The prompt cache diagnostics.</summary>
    public OpenAIResponsesPromptCacheDiagnostics? PromptCacheDiagnostics { get; init; }

    /// <summary>The input transformations OpenAI applied.</summary>
    public IReadOnlyList<OpenAIResponsesInputTransformation>? InputTransformations { get; init; }

    internal static ResponsesProviderMetadata Read(JsonElement entry)
    {
        IReadOnlyList<IReadOnlyList<OpenAIResponsesTokenLogprob>?>? logprobs = null;
        if (Array(entry, "logprobs") is { } rawLogprobs)
        {
            logprobs = rawLogprobs
                .Select(item =>
                    item.ValueKind == JsonValueKind.Array
                        ? (IReadOnlyList<OpenAIResponsesTokenLogprob>?)
                            item.EnumerateArray().Select(ReadTokenLogprob).ToList()
                        : null
                )
                .ToList();
        }

        OpenAIResponsesPromptCacheDiagnostics? diagnostics = null;
        if (
            entry.TryGetProperty("promptCacheDiagnostics", out var rawDiagnostics)
            && rawDiagnostics.ValueKind == JsonValueKind.Object
        )
        {
            diagnostics = new OpenAIResponsesPromptCacheDiagnostics
            {
                Type = String(rawDiagnostics, "type") ?? "",
                Reason = String(rawDiagnostics, "reason"),
                CacheMissedTokens = Double(rawDiagnostics, "cache_missed_tokens"),
                ComparisonReusableTokens = Double(rawDiagnostics, "comparison_reusable_tokens"),
            };
        }

        return new ResponsesProviderMetadata
        {
            ResponseId = String(entry, "responseId"),
            Logprobs = logprobs,
            ServiceTier = String(entry, "serviceTier"),
            ReasoningContext = String(entry, "reasoningContext"),
            PromptCacheDiagnostics = diagnostics,
            InputTransformations = Array(entry, "inputTransformations")
                ?.Select(item => new OpenAIResponsesInputTransformation
                {
                    Id = String(item, "id"),
                    Type = String(item, "type") ?? "",
                    Action = String(item, "action") ?? "",
                    Reason = String(item, "reason") ?? "",
                })
                .ToList(),
        };
    }

    internal static JsonElement? Entry(JsonElement? providerMetadata, string providerName) =>
        providerMetadata is { ValueKind: JsonValueKind.Object } root
        && root.TryGetProperty(providerName, out var entry)
        && entry.ValueKind == JsonValueKind.Object
            ? entry
            : null;

    internal static string? String(JsonElement owner, string name) =>
        owner.ValueKind == JsonValueKind.Object
        && owner.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;

    internal static double? Double(JsonElement owner, string name) =>
        owner.ValueKind == JsonValueKind.Object
        && owner.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.Number
            ? value.GetDouble()
            : null;

    internal static int Int(JsonElement owner, string name) =>
        owner.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.GetInt32()
            : 0;

    internal static List<JsonElement>? Array(JsonElement owner, string name) =>
        owner.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Array
            ? value.EnumerateArray().ToList()
            : null;

    private static OpenAIResponsesTokenLogprob ReadTokenLogprob(JsonElement item) =>
        new()
        {
            Token = String(item, "token") ?? "",
            Logprob = Double(item, "logprob") ?? 0,
            TopLogprobs = Array(item, "top_logprobs")
                ?.Select(top => new OpenAIResponsesTopLogprob
                {
                    Token = String(top, "token") ?? "",
                    Logprob = Double(top, "logprob") ?? 0,
                })
                .ToList()
                ?? [],
        };
}

/// <summary>
/// The <c>openai</c> entry of the provider metadata of a reasoning part. Maps to <c>ResponsesReasoningProviderMetadata</c>.
/// </summary>
public sealed class ResponsesReasoningProviderMetadata
{
    /// <summary>The id of the reasoning item.</summary>
    public string ItemId { get; init; } = "";

    /// <summary>The encrypted reasoning content (<c>reasoningEncryptedContent</c>).</summary>
    public string? ReasoningEncryptedContent { get; init; }

    internal static ResponsesReasoningProviderMetadata Read(JsonElement entry) =>
        new()
        {
            ItemId = ResponsesProviderMetadata.String(entry, "itemId") ?? "",
            ReasoningEncryptedContent = ResponsesProviderMetadata.String(
                entry,
                "reasoningEncryptedContent"
            ),
        };
}

/// <summary>The <c>caller</c> of a tool call. Maps to the <c>caller</c> of <c>ResponsesToolCallProviderMetadata</c>.</summary>
public abstract class ResponsesToolCallCaller
{
    internal static ResponsesToolCallCaller? Read(JsonElement entry) =>
        entry.TryGetProperty("caller", out var caller) && caller.ValueKind == JsonValueKind.Object
            ? ResponsesProviderMetadata.String(caller, "type") switch
            {
                "direct" => new ResponsesDirectToolCallCaller(),
                "program" => new ResponsesProgramToolCallCaller
                {
                    CallerId = ResponsesProviderMetadata.String(caller, "callerId") ?? "",
                },
                _ => null,
            }
            : null;
}

/// <summary>A tool call the model made directly (<c>{ type: 'direct' }</c>).</summary>
public sealed class ResponsesDirectToolCallCaller : ResponsesToolCallCaller;

/// <summary>A tool call a program made (<c>{ type: 'program', callerId }</c>).</summary>
public sealed class ResponsesProgramToolCallCaller : ResponsesToolCallCaller
{
    /// <summary>The id of the calling program.</summary>
    public string CallerId { get; init; } = "";
}

/// <summary>The <c>openai</c> entry of the provider metadata of a tool call. Maps to <c>ResponsesToolCallProviderMetadata</c>.</summary>
public sealed class ResponsesToolCallProviderMetadata
{
    /// <summary>The id of the tool call item.</summary>
    public string ItemId { get; init; } = "";

    /// <summary>Whether the call runs asynchronously (<c>async</c>).</summary>
    public bool? Async { get; init; }

    /// <summary>The namespace of the tool.</summary>
    public string? Namespace { get; init; }

    /// <summary>Who made the call.</summary>
    public ResponsesToolCallCaller? Caller { get; init; }

    internal static ResponsesToolCallProviderMetadata Read(JsonElement entry) =>
        new()
        {
            ItemId = ResponsesProviderMetadata.String(entry, "itemId") ?? "",
            Async =
                entry.TryGetProperty("async", out var isAsync)
                && isAsync.ValueKind is JsonValueKind.True or JsonValueKind.False
                    ? isAsync.GetBoolean()
                    : null,
            Namespace = ResponsesProviderMetadata.String(entry, "namespace"),
            Caller = ResponsesToolCallCaller.Read(entry),
        };
}

/// <summary>
/// The <c>openai</c> entry of the provider metadata of a compaction part. Maps to <c>ResponsesCompactionProviderMetadata</c>.
/// </summary>
public sealed class ResponsesCompactionProviderMetadata
{
    /// <summary>The type, always <c>compaction</c>.</summary>
    public string Type { get; init; } = "compaction";

    /// <summary>The id of the compaction item.</summary>
    public string ItemId { get; init; } = "";

    /// <summary>The encrypted content (<c>encryptedContent</c>).</summary>
    public string? EncryptedContent { get; init; }

    internal static ResponsesCompactionProviderMetadata Read(JsonElement entry) =>
        new()
        {
            ItemId = ResponsesProviderMetadata.String(entry, "itemId") ?? "",
            EncryptedContent = ResponsesProviderMetadata.String(entry, "encryptedContent"),
        };
}

/// <summary>An annotation of an output text. Maps to the <c>annotation</c> of <c>response.output_text.annotation.added</c>.</summary>
public abstract class ResponsesOutputTextAnnotationProviderMetadata
{
    internal static ResponsesOutputTextAnnotationProviderMetadata? Read(JsonElement item)
    {
        string S(string name) => ResponsesProviderMetadata.String(item, name) ?? "";
        int I(string name) => ResponsesProviderMetadata.Int(item, name);
        return ResponsesProviderMetadata.String(item, "type") switch
        {
            "url_citation" => new ResponsesUrlCitationAnnotation
            {
                StartIndex = I("start_index"),
                EndIndex = I("end_index"),
                Url = S("url"),
                Title = S("title"),
            },
            "file_citation" => new ResponsesFileCitationAnnotation
            {
                FileId = S("file_id"),
                Filename = S("filename"),
                Index = I("index"),
            },
            "container_file_citation" => new ResponsesContainerFileCitationAnnotation
            {
                ContainerId = S("container_id"),
                FileId = S("file_id"),
                Filename = S("filename"),
                StartIndex = I("start_index"),
                EndIndex = I("end_index"),
            },
            "file_path" => new ResponsesFilePathAnnotation
            {
                FileId = S("file_id"),
                Index = I("index"),
            },
            _ => null,
        };
    }
}

/// <summary><c>url_citation</c>.</summary>
public sealed class ResponsesUrlCitationAnnotation : ResponsesOutputTextAnnotationProviderMetadata
{
    /// <summary>Start of the cited range.</summary>
    public int StartIndex { get; init; }

    /// <summary>End of the cited range.</summary>
    public int EndIndex { get; init; }

    /// <summary>The URL.</summary>
    public string Url { get; init; } = "";

    /// <summary>The title.</summary>
    public string Title { get; init; } = "";
}

/// <summary><c>file_citation</c>.</summary>
public sealed class ResponsesFileCitationAnnotation : ResponsesOutputTextAnnotationProviderMetadata
{
    /// <summary>The file id.</summary>
    public string FileId { get; init; } = "";

    /// <summary>The file name.</summary>
    public string Filename { get; init; } = "";

    /// <summary>The index in the text.</summary>
    public int Index { get; init; }
}

/// <summary><c>container_file_citation</c>.</summary>
public sealed class ResponsesContainerFileCitationAnnotation
    : ResponsesOutputTextAnnotationProviderMetadata
{
    /// <summary>The container id.</summary>
    public string ContainerId { get; init; } = "";

    /// <summary>The file id.</summary>
    public string FileId { get; init; } = "";

    /// <summary>The file name.</summary>
    public string Filename { get; init; } = "";

    /// <summary>Start of the cited range.</summary>
    public int StartIndex { get; init; }

    /// <summary>End of the cited range.</summary>
    public int EndIndex { get; init; }
}

/// <summary><c>file_path</c>.</summary>
public sealed class ResponsesFilePathAnnotation : ResponsesOutputTextAnnotationProviderMetadata
{
    /// <summary>The file id.</summary>
    public string FileId { get; init; } = "";

    /// <summary>The index in the text.</summary>
    public int Index { get; init; }
}

/// <summary>The <c>openai</c> entry of the provider metadata of a text part. Maps to <c>ResponsesTextProviderMetadata</c>.</summary>
public sealed class ResponsesTextProviderMetadata
{
    /// <summary>The id of the message item.</summary>
    public string ItemId { get; init; } = "";

    /// <summary>The phase of the message: <c>commentary</c> or <c>final_answer</c>.</summary>
    public string? Phase { get; init; }

    /// <summary>The annotations of the text.</summary>
    public IReadOnlyList<ResponsesOutputTextAnnotationProviderMetadata>? Annotations { get; init; }

    internal static ResponsesTextProviderMetadata Read(JsonElement entry) =>
        new()
        {
            ItemId = ResponsesProviderMetadata.String(entry, "itemId") ?? "",
            Phase = ResponsesProviderMetadata.String(entry, "phase"),
            Annotations = ResponsesProviderMetadata
                .Array(entry, "annotations")
                ?.Select(ResponsesOutputTextAnnotationProviderMetadata.Read)
                .OfType<ResponsesOutputTextAnnotationProviderMetadata>()
                .ToList(),
        };
}

/// <summary>
/// The <c>openai</c> entry of the provider metadata of a document source. Maps to <c>ResponsesSourceDocumentProviderMetadata</c>.
/// The <c>type</c> is <c>file_search</c>, <c>file_citation</c>, <c>container_file_citation</c> or <c>file_path</c>.
/// </summary>
public sealed class ResponsesSourceDocumentProviderMetadata
{
    /// <summary>The kind of source.</summary>
    public string Type { get; init; } = "";

    /// <summary>The file id.</summary>
    public string FileId { get; init; } = "";

    /// <summary>The index. Set for <c>file_citation</c> and <c>file_path</c>.</summary>
    public int? Index { get; init; }

    /// <summary>The container id. Set for <c>container_file_citation</c>.</summary>
    public string? ContainerId { get; init; }

    internal static ResponsesSourceDocumentProviderMetadata Read(JsonElement entry) =>
        new()
        {
            Type = ResponsesProviderMetadata.String(entry, "type") ?? "",
            FileId = ResponsesProviderMetadata.String(entry, "fileId") ?? "",
            Index =
                entry.TryGetProperty("index", out var index)
                && index.ValueKind == JsonValueKind.Number
                    ? index.GetInt32()
                    : null,
            ContainerId = ResponsesProviderMetadata.String(entry, "containerId"),
        };
}

/// <summary>Maps to <c>OpenaiResponsesProviderMetadata</c>: <c>{ openai: ResponsesProviderMetadata }</c>.</summary>
public sealed class OpenAIResponsesProviderMetadata
{
    /// <summary>The <c>openai</c> entry.</summary>
    public ResponsesProviderMetadata OpenAI { get; init; } = new();

    /// <summary>Reads the entry of a result's provider metadata. Returns null when there is none.</summary>
    public static OpenAIResponsesProviderMetadata? From(JsonElement? providerMetadata) =>
        ResponsesProviderMetadata.Entry(providerMetadata, "openai") is { } entry
            ? new() { OpenAI = ResponsesProviderMetadata.Read(entry) }
            : null;
}

/// <summary>Maps to <c>OpenaiResponsesReasoningProviderMetadata</c>.</summary>
public sealed class OpenAIResponsesReasoningProviderMetadata
{
    /// <summary>The <c>openai</c> entry.</summary>
    public ResponsesReasoningProviderMetadata OpenAI { get; init; } = new();

    /// <summary>Reads the entry of a part's provider metadata. Returns null when there is none.</summary>
    public static OpenAIResponsesReasoningProviderMetadata? From(JsonElement? providerMetadata) =>
        ResponsesProviderMetadata.Entry(providerMetadata, "openai") is { } entry
            ? new() { OpenAI = ResponsesReasoningProviderMetadata.Read(entry) }
            : null;
}

/// <summary>Maps to <c>OpenaiResponsesTextProviderMetadata</c>.</summary>
public sealed class OpenAIResponsesTextProviderMetadata
{
    /// <summary>The <c>openai</c> entry.</summary>
    public ResponsesTextProviderMetadata OpenAI { get; init; } = new();

    /// <summary>Reads the entry of a part's provider metadata. Returns null when there is none.</summary>
    public static OpenAIResponsesTextProviderMetadata? From(JsonElement? providerMetadata) =>
        ResponsesProviderMetadata.Entry(providerMetadata, "openai") is { } entry
            ? new() { OpenAI = ResponsesTextProviderMetadata.Read(entry) }
            : null;
}

/// <summary>Maps to <c>OpenaiResponsesSourceDocumentProviderMetadata</c>.</summary>
public sealed class OpenAIResponsesSourceDocumentProviderMetadata
{
    /// <summary>The <c>openai</c> entry.</summary>
    public ResponsesSourceDocumentProviderMetadata OpenAI { get; init; } = new();

    /// <summary>Reads the entry of a source's provider metadata. Returns null when there is none.</summary>
    public static OpenAIResponsesSourceDocumentProviderMetadata? From(
        JsonElement? providerMetadata
    ) =>
        ResponsesProviderMetadata.Entry(providerMetadata, "openai") is { } entry
            ? new() { OpenAI = ResponsesSourceDocumentProviderMetadata.Read(entry) }
            : null;
}

/// <summary>Maps to <c>OpenaiResponsesToolCallProviderMetadata</c>.</summary>
public sealed class OpenAIResponsesToolCallProviderMetadata
{
    /// <summary>The <c>openai</c> entry.</summary>
    public ResponsesToolCallProviderMetadata OpenAI { get; init; } = new();

    /// <summary>Reads the entry of a part's provider metadata. Returns null when there is none.</summary>
    public static OpenAIResponsesToolCallProviderMetadata? From(JsonElement? providerMetadata) =>
        ResponsesProviderMetadata.Entry(providerMetadata, "openai") is { } entry
            ? new() { OpenAI = ResponsesToolCallProviderMetadata.Read(entry) }
            : null;
}

/// <summary>Maps to <c>OpenaiResponsesCompactionProviderMetadata</c>.</summary>
public sealed class OpenAIResponsesCompactionProviderMetadata
{
    /// <summary>The <c>openai</c> entry.</summary>
    public ResponsesCompactionProviderMetadata OpenAI { get; init; } = new();

    /// <summary>Reads the entry of a part's provider metadata. Returns null when there is none.</summary>
    public static OpenAIResponsesCompactionProviderMetadata? From(JsonElement? providerMetadata) =>
        ResponsesProviderMetadata.Entry(providerMetadata, "openai") is { } entry
            ? new() { OpenAI = ResponsesCompactionProviderMetadata.Read(entry) }
            : null;
}
