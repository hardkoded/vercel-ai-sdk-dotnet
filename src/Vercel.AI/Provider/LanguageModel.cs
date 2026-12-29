// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.GenerateText;
using Vercel.AI.Prompt;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Provider;

/// <summary>Why a language-model call stopped.</summary>
public enum FinishReason
{
    /// <summary>The model finished naturally.</summary>
    Stop,

    /// <summary>The output token limit was reached.</summary>
    Length,

    /// <summary>The provider filtered the content.</summary>
    ContentFilter,

    /// <summary>The model called one or more tools.</summary>
    ToolCalls,

    /// <summary>The call failed.</summary>
    Error,

    /// <summary>A provider-specific reason.</summary>
    Other,

    /// <summary>The provider stream ended without a completion signal. Output may be incomplete.</summary>
    Interrupted,
}

/// <summary>Token counts for a model call.</summary>
public sealed class LanguageModelUsage
{
    /// <summary>Creates usage counts.</summary>
    public LanguageModelUsage(
        double? inputTokens,
        double? outputTokens,
        double? totalTokens,
        double? cacheReadTokens = null,
        double? cacheWriteTokens = null,
        double? reasoningTokens = null,
        JsonElement? raw = null,
        double? noCacheInputTokens = null,
        double? textTokens = null
    )
    {
        InputTokens = inputTokens;
        OutputTokens = outputTokens;
        TotalTokens = totalTokens ?? ((inputTokens ?? 0) + (outputTokens ?? 0));
        CacheReadTokens = cacheReadTokens;
        CacheWriteTokens = cacheWriteTokens;
        ReasoningTokens = reasoningTokens;
        Raw = raw;
        NoCacheInputTokens = noCacheInputTokens;
        TextTokens = textTokens;
    }

    private LanguageModelUsage() { }

    /// <summary>Prompt tokens.</summary>
    public double? InputTokens { get; }

    /// <summary>Generated tokens.</summary>
    public double? OutputTokens { get; }

    /// <summary>Input plus output tokens.</summary>
    public double? TotalTokens { get; }

    /// <summary>Input tokens read from cache, when the provider reports them.</summary>
    public double? CacheReadTokens { get; }

    /// <summary>Input tokens written to cache, when the provider reports them.</summary>
    public double? CacheWriteTokens { get; }

    /// <summary>Output tokens spent on reasoning, when the provider reports them.</summary>
    public double? ReasoningTokens { get; }

    /// <summary>Provider usage object, unchanged.</summary>
    public JsonElement? Raw { get; }

    /// <summary>Input tokens that were not served from cache, when the provider reports them.</summary>
    public double? NoCacheInputTokens { get; }

    /// <summary>Output tokens that were not reasoning tokens, when the provider reports them.</summary>
    public double? TextTokens { get; }

    /// <summary>Adds two usage values. <see cref="Raw"/> survives only when one side is <see cref="Null"/>.</summary>
    public static LanguageModelUsage Add(LanguageModelUsage left, LanguageModelUsage right)
    {
        return new LanguageModelUsage(
            Sum(left.InputTokens, right.InputTokens),
            Sum(left.OutputTokens, right.OutputTokens),
            Sum(left.TotalTokens, right.TotalTokens),
            Sum(left.CacheReadTokens, right.CacheReadTokens),
            Sum(left.CacheWriteTokens, right.CacheWriteTokens),
            Sum(left.ReasoningTokens, right.ReasoningTokens),
            raw: left.IsNull ? right.Raw
                : right.IsNull ? left.Raw
                : null,
            noCacheInputTokens: Sum(left.NoCacheInputTokens, right.NoCacheInputTokens),
            textTokens: Sum(left.TextTokens, right.TextTokens)
        );
    }

    /// <summary>Zero usage.</summary>
    public static LanguageModelUsage Empty { get; } = new(0, 0, 0);

    /// <summary>Usage with every count and <see cref="Raw"/> unset. It is the start value for adding steps.</summary>
    public static LanguageModelUsage Null { get; } = new();

    private bool IsNull =>
        InputTokens is null
        && NoCacheInputTokens is null
        && CacheReadTokens is null
        && CacheWriteTokens is null
        && OutputTokens is null
        && TextTokens is null
        && ReasoningTokens is null
        && TotalTokens is null
        && Raw is null;

    private static double? Sum(double? left, double? right)
    {
        if (left is null && right is null)
        {
            return null;
        }

        return (left ?? 0) + (right ?? 0);
    }
}

/// <summary>A warning produced while calling a model.</summary>
public sealed class CallWarning
{
    /// <summary>Creates a warning.</summary>
    public CallWarning(string type, string message)
    {
        Type = type;
        Message = message;
    }

    /// <summary>Creates an <c>unsupported</c> or <c>compatibility</c> warning about a feature.</summary>
    /// <param name="type">Warning category, such as <c>unsupported</c>.</param>
    /// <param name="feature">The feature the warning is about.</param>
    /// <param name="details">Additional details. When omitted, <see cref="Message"/> is the feature name.</param>
    public CallWarning(string type, string feature, string? details)
    {
        Type = type;
        Feature = feature;
        Message = details ?? feature;
    }

    /// <summary>Creates a <c>deprecated</c> warning about a setting. Maps to <c>{ type: 'deprecated', setting, message }</c>.</summary>
    /// <param name="setting">The deprecated setting.</param>
    /// <param name="message">Human-readable warning.</param>
    public static CallWarning Deprecated(string setting, string message)
    {
        return new CallWarning("deprecated", message) { Setting = setting };
    }

    /// <summary>Warning category, such as <c>unsupported</c>.</summary>
    public string Type { get; }

    /// <summary>The deprecated setting of a <c>deprecated</c> warning, or <see langword="null"/> for other warnings.</summary>
    public string? Setting { get; init; }

    /// <summary>The feature that is unsupported or used in compatibility mode, or <see langword="null"/> when the provider did not set one.</summary>
    public string? Feature { get; }

    /// <summary>Human-readable warning. For a feature warning, this is its details text.</summary>
    public string Message { get; }
}

/// <summary>Content the model generated.</summary>
public abstract class GeneratedContent
{
    /// <summary>Creates content of the given type.</summary>
    protected GeneratedContent(string type)
    {
        Type = type;
    }

    /// <summary>Content type name from the V4 specification.</summary>
    public string Type { get; }
}

/// <summary>Generated text.</summary>
public class GeneratedText : GeneratedContent
{
    /// <summary>Creates text content.</summary>
    public GeneratedText(
        string text,
        IReadOnlyList<Citation>? citations = null,
        JsonElement? providerMetadata = null
    )
        : base("text")
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
        Citations = citations;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Generated text.</summary>
    public string Text { get; }

    /// <summary>
    /// References supporting this text, or null when the provider sent none. They are separate from the retrieved
    /// <see cref="GeneratedSource"/> parts.
    /// </summary>
    public IReadOnlyList<Citation>? Citations { get; }

    /// <summary>Provider metadata for this text, keyed by provider name, such as the message <c>itemId</c>.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>A function tool call.</summary>
public class GeneratedToolCall : GeneratedContent
{
    /// <summary>Creates a tool call.</summary>
    public GeneratedToolCall(
        string toolCallId,
        string toolName,
        string argumentsJson,
        JsonElement? providerMetadata = null
    )
        : base("tool-call")
    {
        ToolCallId = toolCallId ?? throw new ArgumentNullException(nameof(toolCallId));
        ToolName = toolName ?? throw new ArgumentNullException(nameof(toolName));
        ArgumentsJson = argumentsJson ?? "{}";
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Creates a tool call from a typed input.</summary>
    /// <param name="toolCallId">Provider id for this call.</param>
    /// <param name="toolName">Tool name.</param>
    /// <param name="input">The input, serialized to <see cref="ArgumentsJson"/>.</param>
    /// <param name="providerMetadata">Provider-specific metadata for this call.</param>
    /// <param name="serializerOptions">Options that serialize the input. Defaults to <see cref="ProviderUtils.JsonSchemas.TypeOptions"/>.</param>
    /// <param name="providerExecuted">True when the provider executed the tool.</param>
    public static GeneratedToolCall Create<TInput>(
        string toolCallId,
        string toolName,
        TInput input,
        JsonElement? providerMetadata = null,
        JsonSerializerOptions? serializerOptions = null,
        bool providerExecuted = false
    )
    {
        return new GeneratedToolCall(
            toolCallId,
            toolName,
            ProviderUtils.TypedJson.Serialize(input, serializerOptions),
            providerMetadata
        )
        {
            ProviderExecuted = providerExecuted,
        };
    }

    /// <summary>Deserializes <see cref="ArgumentsJson"/>.</summary>
    /// <param name="serializerOptions">Options that deserialize the input. Defaults to <see cref="ProviderUtils.JsonSchemas.TypeOptions"/>.</param>
    /// <exception cref="JsonException">The arguments are not JSON or do not match <typeparamref name="TInput"/>.</exception>
    public TInput? GetInput<TInput>(JsonSerializerOptions? serializerOptions = null)
    {
        // A provider may send nothing for a call without arguments.
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
        return ProviderUtils.TypedJson.Deserialize<TInput>(
            string.IsNullOrWhiteSpace(ArgumentsJson) ? "{}" : ArgumentsJson,
            serializerOptions
        );
#pragma warning restore RS0030
    }

    /// <summary>Provider id for this call.</summary>
    public string ToolCallId { get; }

    /// <summary>Tool name.</summary>
    public string ToolName { get; }

    /// <summary>JSON object arguments. A stream transform that replaces the call changes the input the tool runs with, like upstream's in-place mutation of the chunk.</summary>
    public string ArgumentsJson { get; internal set; }

    /// <summary>Provider-specific metadata for this call, such as a thought signature.</summary>
    public JsonElement? ProviderMetadata { get; }

    // Completes when the stream transforms have seen the call, so the tool runs with the transformed input.
    internal TaskCompletionSource<bool>? TransformSettled { get; set; }

    /// <summary>True when the provider executed the tool, so the caller has nothing to run.</summary>
    public bool ProviderExecuted { get; init; }

    /// <summary>True when the tool is not known up front, such as a provider-executed MCP tool. Maps to the call's <c>dynamic</c>.</summary>
    public bool Dynamic { get; init; }

    /// <summary>
    /// True when the call failed to parse: its tool is unknown, its input did not parse, or the input did not match the tool's
    /// input schema. Such a call is <see cref="Dynamic"/> and is never executed. Maps to <c>invalid</c>.
    /// </summary>
    public bool Invalid { get; init; }

    /// <summary>Why the call is <see cref="Invalid"/>. Maps to <c>error</c>.</summary>
    public Exception? Error { get; init; }

    /// <summary>Display title of the tool, when the tool has one. Maps to <c>title</c>.</summary>
    public string? Title { get; init; }

    /// <summary>Metadata of the tool, kept apart from <see cref="ProviderMetadata"/>. Maps to <c>toolMetadata</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ToolMetadata { get; init; }

    /// <summary>The input of the call before its input schema transformed it. Maps to <c>getToolCallInputSchemaInput</c> and <c>setToolCallInputSchemaInput</c>.</summary>
    public JsonElement? InputSchemaInput { get; init; }
}

/// <summary>
/// A request to approve a tool call, such as one a provider-executed MCP tool needs. A model returns it with
/// <see cref="ToolCallId"/> only; the generation loop fills in <see cref="ToolCall"/>.
/// </summary>
public sealed class GeneratedToolApprovalRequest : GeneratedContent
{
    /// <summary>Creates an approval request.</summary>
    public GeneratedToolApprovalRequest(string approvalId, string toolCallId)
        : base("tool-approval-request")
    {
        ApprovalId = approvalId ?? throw new ArgumentNullException(nameof(approvalId));
        ToolCallId = toolCallId ?? throw new ArgumentNullException(nameof(toolCallId));
    }

    /// <summary>Approval id the response must carry.</summary>
    public string ApprovalId { get; }

    /// <summary>Id of the tool call that needs approval.</summary>
    public string ToolCallId { get; }

    /// <summary>The tool call that needs approval, once the generation loop resolved it.</summary>
    public GeneratedToolCall? ToolCall { get; init; }

    /// <summary>Why the tool call needs approval. It can be shown to the approver.</summary>
    public string? Reason { get; init; }

    /// <summary>True when the request was approved or denied automatically, so nobody needs to answer it.</summary>
    public bool IsAutomatic { get; init; }

    /// <summary>HMAC-SHA256 signature that binds this request to its tool call, when an approval secret is set.</summary>
    public string? Signature { get; init; }

    /// <summary>Provider metadata of the request, keyed by provider name.</summary>
    public JsonElement? ProviderMetadata { get; init; }
}

/// <summary>
/// The answer to a tool approval request that the generation loop produced itself, such as an automatic approval or denial.
/// Maps to the <c>tool-approval-response</c> output part.
/// </summary>
public sealed class GeneratedToolApprovalResponse : GeneratedContent
{
    /// <summary>Creates an approval response.</summary>
    public GeneratedToolApprovalResponse(
        string approvalId,
        GeneratedToolCall toolCall,
        bool approved,
        string? reason = null,
        bool providerExecuted = false
    )
        : base("tool-approval-response")
    {
        ApprovalId = approvalId ?? throw new ArgumentNullException(nameof(approvalId));
        ToolCall = toolCall ?? throw new ArgumentNullException(nameof(toolCall));
        Approved = approved;
        Reason = reason;
        ProviderExecuted = providerExecuted;
    }

    /// <summary>Id of the approval request this answers.</summary>
    public string ApprovalId { get; }

    /// <summary>The tool call the response is for.</summary>
    public GeneratedToolCall ToolCall { get; }

    /// <summary>Whether the approval was granted or denied.</summary>
    public bool Approved { get; }

    /// <summary>Reason for the approval or denial.</summary>
    public string? Reason { get; }

    /// <summary>True when the tool call is provider-executed.</summary>
    public bool ProviderExecuted { get; }
}

/// <summary>Reasoning text kept separate from the answer.</summary>
public class GeneratedReasoning : GeneratedContent
{
    /// <summary>Creates reasoning content.</summary>
    public GeneratedReasoning(string text)
        : this(text, null) { }

    /// <summary>Creates reasoning content that carries provider metadata, such as an <c>itemId</c> or encrypted content.</summary>
    public GeneratedReasoning(string text, JsonElement? providerMetadata)
        : base("reasoning")
    {
        Text = text ?? string.Empty;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Reasoning text.</summary>
    public string Text { get; }

    /// <summary>Provider metadata for this reasoning, keyed by provider name.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>
/// A source the model used to generate text, upstream's <c>Source</c>: a <see cref="GeneratedSource"/> (URL) or a
/// <see cref="GeneratedDocumentSource"/>.
/// </summary>
public abstract class Source : GeneratedContent
{
    private protected Source(string id, string? title, JsonElement? providerMetadata)
        : base("source")
    {
        Id = id;
        Title = title;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Source id. Search results keep the provider result id so citations can be correlated.</summary>
    public string Id { get; }

    /// <summary>Source title. A URL source may have none.</summary>
    public string? Title { get; }

    /// <summary>Provider-specific source metadata, such as a snippet, a file id or a page range.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>A URL source cited by the model.</summary>
public sealed class GeneratedSource : Source
{
    /// <summary>Creates a source.</summary>
    public GeneratedSource(
        string id,
        string url,
        string? title,
        JsonElement? providerMetadata = null
    )
        : base(id, title, providerMetadata)
    {
        Url = url;
    }

    /// <summary>Source URL.</summary>
    public string Url { get; }
}

/// <summary>A document source, such as a retrieved file or a cited document.</summary>
public sealed class GeneratedDocumentSource : Source
{
    /// <summary>Creates a document source.</summary>
    public GeneratedDocumentSource(
        string id,
        string mediaType,
        string title,
        string? filename = null,
        JsonElement? providerMetadata = null
    )
        : base(
            id ?? throw new ArgumentNullException(nameof(id)),
            title ?? throw new ArgumentNullException(nameof(title)),
            providerMetadata
        )
    {
        MediaType = mediaType ?? throw new ArgumentNullException(nameof(mediaType));
        Filename = filename;
    }

    /// <summary>IANA media type of the document.</summary>
    public string MediaType { get; }

    /// <summary>Document title.</summary>
    public new string Title => base.Title!;

    /// <summary>Optional file name.</summary>
    public string? Filename { get; }
}

/// <summary>
/// A reference that supports generated text: the source it points at, plus the optional range of the text it supports
/// and the cited passage. It is not a second copy of the retrieved sources.
/// </summary>
public sealed class Citation
{
    /// <summary>Creates a citation.</summary>
    public Citation(
        Source source,
        int? startIndex = null,
        int? endIndex = null,
        string? citedText = null
    )
    {
        Source = source ?? throw new ArgumentNullException(nameof(source));
        StartIndex = startIndex;
        EndIndex = endIndex;
        CitedText = citedText;
    }

    /// <summary>The referenced source: a <see cref="GeneratedSource"/> (URL) or a <see cref="GeneratedDocumentSource"/>.</summary>
    public Source Source { get; }

    /// <summary>Start offset in the containing generated text, when the provider supplied one.</summary>
    public int? StartIndex { get; }

    /// <summary>Exclusive end offset in the containing generated text, when the provider supplied one.</summary>
    public int? EndIndex { get; }

    /// <summary>The supporting passage from the source, when the provider supplied one.</summary>
    public string? CitedText { get; }
}

/// <summary>A tool result: one the provider produced itself, such as a web or file search, or one the generation loop produced by running a client tool.</summary>
public sealed class GeneratedToolResult : GeneratedContent
{
    /// <summary>Creates a provider-executed tool result.</summary>
    public GeneratedToolResult(
        string toolCallId,
        string toolName,
        string resultJson,
        bool isError = false
    )
        : base("tool-result")
    {
        ToolCallId = toolCallId ?? string.Empty;
        ToolName = toolName ?? string.Empty;
        ResultJson = resultJson ?? "null";
        IsError = isError;
    }

    /// <summary>Creates a provider-executed tool result from a typed result.</summary>
    /// <param name="toolCallId">Matching tool call id.</param>
    /// <param name="toolName">Tool name.</param>
    /// <param name="result">The result, serialized to <see cref="ResultJson"/>.</param>
    /// <param name="isError">Whether the tool failed.</param>
    /// <param name="serializerOptions">Options that serialize the result. Defaults to <see cref="ProviderUtils.JsonSchemas.TypeOptions"/>.</param>
    /// <param name="providerMetadata">Provider-specific metadata of the result.</param>
    public static GeneratedToolResult Create<TResult>(
        string toolCallId,
        string toolName,
        TResult result,
        bool isError = false,
        JsonSerializerOptions? serializerOptions = null,
        JsonElement? providerMetadata = null
    )
    {
        return new GeneratedToolResult(
            toolCallId,
            toolName,
            ProviderUtils.TypedJson.Serialize(result, serializerOptions),
            isError
        )
        {
            ProviderMetadata = providerMetadata,
        };
    }

    /// <summary>Deserializes <see cref="ResultJson"/>. A <see cref="string"/> also reads a result that is plain text.</summary>
    /// <param name="serializerOptions">Options that deserialize the result. Defaults to <see cref="ProviderUtils.JsonSchemas.TypeOptions"/>.</param>
    /// <exception cref="JsonException">The result is not JSON or does not match <typeparamref name="TResult"/>.</exception>
    public TResult? GetResult<TResult>(JsonSerializerOptions? serializerOptions = null)
    {
        return ProviderUtils.TypedJson.DeserializeOutput<TResult>(ResultJson, serializerOptions);
    }

    /// <summary>Matching tool call id.</summary>
    public string ToolCallId { get; }

    /// <summary>Tool name.</summary>
    public string ToolName { get; }

    /// <summary>JSON result.</summary>
    public string ResultJson { get; }

    /// <summary>Whether the tool failed.</summary>
    public bool IsError { get; }

    /// <summary>The exception the tool threw, when the generation loop ran a client tool that failed.</summary>
    public Exception? Error { get; init; }

    /// <summary>Provider-specific metadata for this result, keyed by provider name.</summary>
    public JsonElement? ProviderMetadata { get; init; }

    /// <summary>True when the tool is dynamic. Maps to the result's <c>dynamic</c>.</summary>
    public bool Dynamic { get; init; }

    /// <summary>Metadata of the tool, apart from provider metadata. Maps to the result's <c>toolMetadata</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ToolMetadata { get; init; }

    /// <summary>False when the generation loop ran a client tool. A provider's own result is provider-executed. Maps to the result's <c>providerExecuted</c>.</summary>
    public bool ProviderExecuted { get; init; } = true;

    /// <summary>True when the result is preliminary: the tool streamed it before its final result. Maps to the result's <c>preliminary</c>.</summary>
    public bool? Preliminary { get; init; }

    /// <summary>The JSON input of the tool call this result answers. Maps to the result's <c>input</c>.</summary>
    public string? InputJson { get; init; }
}

/// <summary>
/// A provider-specific content part, identified by <see cref="Kind"/>. It carries no data of its own; the provider keeps it in
/// <see cref="ProviderMetadata"/>.
/// </summary>
public sealed class GeneratedCustom : GeneratedContent
{
    /// <summary>Creates a custom content part.</summary>
    public GeneratedCustom(string kind, JsonElement? providerMetadata = null)
        : base("custom")
    {
        Kind = kind ?? throw new ArgumentNullException(nameof(kind));
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Provider-scoped kind, such as <c>open-responses.extension-replay</c>.</summary>
    public string Kind { get; }

    /// <summary>Provider metadata for this part, keyed by provider name.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>A generated file.</summary>
public class GeneratedFile : GeneratedContent
{
    /// <summary>Creates file content from bytes. Maps to <c>new DefaultGeneratedFile({ data: Uint8Array })</c>.</summary>
    public GeneratedFile(byte[] data, string mediaType)
        : base("file")
    {
        _data = data ?? throw new ArgumentNullException(nameof(data));
        MediaType = mediaType;
    }

    /// <summary>Creates file content from a base64 string. Maps to <c>new DefaultGeneratedFile({ data: string })</c>.</summary>
    public GeneratedFile(string base64, string mediaType)
        : base("file")
    {
        _base64 = base64 ?? throw new ArgumentNullException(nameof(base64));
        MediaType = mediaType;
    }

    private byte[]? _data;
    private string? _base64;

    /// <summary>File bytes. Decoded from base64 on first read and cached. Maps to <c>DefaultGeneratedFile.uint8Array</c>.</summary>
    public byte[] Data => _data ??= ByteEncoding.FromBase64(_base64!);

    /// <summary>File as a base64 string. Encoded on first read and cached. Maps to <c>DefaultGeneratedFile.base64</c>.</summary>
    public string Base64 => _base64 ??= Convert.ToBase64String(_data!);

    /// <summary>IANA media type.</summary>
    public string MediaType { get; }

    /// <summary>
    /// Provider metadata for this file, keyed by provider name. A model sets it on the files it returns. In the content of a result,
    /// it is on <see cref="GenerateText.GeneratedFileContent"/> instead, and the file has none.
    /// </summary>
    public JsonElement? ProviderMetadata { get; init; }

    // Maps to the `new DefaultGeneratedFile({ data, mediaType })` of convertLanguageModelContent: the file of a content part
    // has no provider metadata. The data is passed on as it is, without a conversion.
    internal GeneratedFile WithoutProviderMetadata() =>
        ProviderMetadata is null ? this
        : _data is { } data ? new GeneratedFile(data, MediaType)
        : new GeneratedFile(_base64!, MediaType);

    /// <summary>
    /// File decoded as a UTF-8 string. Useful for text-based files such as SVGs. Decoded on first read and cached.
    /// Maps to <c>DefaultGeneratedFile.text</c>.
    /// </summary>
    public string Text => field ??= Encoding.UTF8.GetString(Data);
}

/// <summary>
/// A file the model produced as part of its reasoning. Maps to <c>LanguageModelV4ReasoningFile</c>. In the content of a result,
/// it is a <see cref="GenerateText.ReasoningFileOutput"/> instead.
/// </summary>
public sealed class GeneratedReasoningFile : GeneratedContent
{
    /// <summary>Creates reasoning-file content.</summary>
    public GeneratedReasoningFile(
        byte[] data,
        string mediaType,
        JsonElement? providerMetadata = null
    )
        : base("reasoning-file")
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        MediaType = mediaType;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>File bytes.</summary>
    public byte[] Data { get; }

    /// <summary>IANA media type.</summary>
    public string MediaType { get; }

    /// <summary>Provider metadata for this part, keyed by provider name.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>How the model should choose tools. Maps to <c>toolChoice</c>.</summary>
public abstract class ToolChoice
{
    private ToolChoice(string type)
    {
        Type = type;
    }

    /// <summary>Choice type: auto, none, required, or tool.</summary>
    public string Type { get; }

    /// <summary>The model may call tools.</summary>
    public static ToolChoice Auto { get; } = new AutoChoice();

    /// <summary>The model must not call tools.</summary>
    public static ToolChoice None { get; } = new NoneChoice();

    /// <summary>The model must call a tool.</summary>
    public static ToolChoice Required { get; } = new RequiredChoice();

    /// <summary>The model must call <paramref name="toolName"/>.</summary>
    public static ToolChoice Tool(string toolName)
    {
        if (string.IsNullOrWhiteSpace(toolName))
        {
            throw new ArgumentException("Tool name is required.", nameof(toolName));
        }

        return new NamedChoice(toolName);
    }

    private sealed class AutoChoice : ToolChoice
    {
        public AutoChoice()
            : base("auto") { }
    }

    private sealed class NoneChoice : ToolChoice
    {
        public NoneChoice()
            : base("none") { }
    }

    private sealed class RequiredChoice : ToolChoice
    {
        public RequiredChoice()
            : base("required") { }
    }

    /// <summary>A named tool choice.</summary>
    public sealed class NamedChoice : ToolChoice
    {
        internal NamedChoice(string toolName)
            : base("tool")
        {
            ToolName = toolName;
        }

        /// <summary>Required tool name.</summary>
        public string ToolName { get; }
    }
}

/// <summary>A function tool definition sent to the model.</summary>
public sealed class LanguageModelTool
{
    /// <summary>Creates a function tool.</summary>
    public LanguageModelTool(
        string name,
        string? description,
        JsonElement inputSchema,
        bool? strict = null
    )
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        InputSchema = inputSchema;
        Strict = strict;
    }

    private LanguageModelTool(string providerToolId, string name, JsonElement args)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        ProviderToolId = providerToolId ?? throw new ArgumentNullException(nameof(providerToolId));
        Args = args;
    }

    /// <summary>
    /// Creates a provider-defined tool. Maps to <c>{ type: 'provider', id, name, args }</c>.
    /// <paramref name="id"/> is <c>&lt;provider&gt;.&lt;tool&gt;</c>. <paramref name="args"/> must be a JSON object.
    /// <paramref name="redactArgs"/> is the provider-owned telemetry view of the arguments. Maps to the <c>redactArgs</c> option of a provider tool factory.
    /// </summary>
    public static LanguageModelTool ProviderDefined(
        string id,
        string name,
        JsonElement args,
        Func<JsonElement, JsonElement>? redactArgs = null
    )
    {
        return new LanguageModelTool(id, name, args) { RedactArgs = redactArgs };
    }

    /// <summary>Tool name.</summary>
    public string Name { get; }

    /// <summary>Provider-defined tool id, or null for a function tool.</summary>
    public string? ProviderToolId { get; }

    /// <summary>Whether this is a provider-defined tool rather than a function tool.</summary>
    public bool IsProviderDefined => ProviderToolId != null;

    /// <summary>Arguments of a provider-defined tool. Undefined for a function tool.</summary>
    public JsonElement Args { get; private set; }

    // A copy of the tool whose arguments are the provider-owned telemetry view. A redactor that throws leaves no arguments.
    // Maps to the `tools` redaction of `redactTelemetryCredentials`.
    internal LanguageModelTool WithRedactedTelemetryArgs()
    {
        if (!IsProviderDefined || RedactArgs == null)
        {
            return this;
        }

        var copy = (LanguageModelTool)MemberwiseClone();
        copy.Args = RedactTelemetryArgs() ?? default;
        return copy;
    }

    /// <summary>
    /// Provider-owned telemetry view of <see cref="Args"/>, which hides credentials. Maps to the <c>redactArgs</c> option of a provider tool factory.
    /// </summary>
    public Func<JsonElement, JsonElement>? RedactArgs { get; init; }

    /// <summary>
    /// Applies <see cref="RedactArgs"/> to <see cref="Args"/> for telemetry, leaving <see cref="Args"/> unchanged. Returns <see cref="Args"/> when the tool has no
    /// redactor, and null when the redactor throws, so a broken redactor neither exposes credentials nor fails the call. Maps to <c>redactTelemetryValue</c>.
    /// </summary>
    public JsonElement? RedactTelemetryArgs()
    {
        return ProviderUtils.TelemetryRedaction.RedactTelemetryValue(Args, RedactArgs);
    }

    /// <summary>Tool description.</summary>
    public string? Description { get; }

    /// <summary>JSON Schema for the arguments.</summary>
    public JsonElement InputSchema { get; }

    /// <summary>Responses strict mode. Null means unset, which Responses sends as false.</summary>
    public bool? Strict { get; }

    /// <summary>Example inputs of a function tool. Maps to <c>inputExamples</c>.</summary>
    public IReadOnlyList<ToolInputExample>? InputExamples { get; init; }

    /// <summary>
    /// Provider options of the tool, keyed by provider name, such as <c>{ "openai": { "omitFromRequestTools": true } }</c>.
    /// Maps to the tool's <c>providerOptions</c>.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; init; }

    internal JsonElement? ProviderOptionsElement =>
        Vercel.AI.Operations.OperationJson.ToElement(ProviderOptions);
}

/// <summary>A prompt message.</summary>
public abstract class ModelMessage
{
    /// <summary>Creates a message with a role.</summary>
    protected ModelMessage(string role)
    {
        Role = role;
    }

    /// <summary>Message role.</summary>
    public string Role { get; }

    /// <summary>
    /// Whether this message represents a compaction summary of earlier conversation history. It is never forwarded to providers.
    /// Set it with <c>MarkSummaryMessage</c> or <c>CreateSummaryMessage</c>. Maps to <c>summary</c>.
    /// </summary>
    public bool? Summary { get; internal set; }

    // A copy of this message with its summary flag set. Messages are immutable, so the copy shares the parts of the original.
    internal ModelMessage CopyWithSummary(bool? summary)
    {
        var copy = (ModelMessage)MemberwiseClone();
        copy.OnCopied(this);
        copy.Summary = summary;
        return copy;
    }

    private protected virtual void OnCopied(ModelMessage original) { }
}

/// <summary>System instructions. Subclass it to carry caller fields; they survive <c>MarkSummaryMessage</c>, which copies the message.</summary>
public class SystemModelMessage : ModelMessage
{
    /// <summary>Creates a system message.</summary>
    public SystemModelMessage(string content)
        : this(content, null) { }

    /// <summary>Creates a system message with provider options, such as an OpenAI <c>reasoningEffortUpdate</c>.</summary>
    public SystemModelMessage(
        string content,
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
        : base("system")
    {
        Content = content ?? string.Empty;
        ProviderOptions = providerOptions;
    }

    /// <summary>Instruction text.</summary>
    public string Content { get; }

    /// <summary>Provider-specific options for this message.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; private set; }

    // A copy of this message with other provider options. The copy keeps the runtime type and every field of a subclass.
    internal SystemModelMessage CopyWithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (SystemModelMessage)MemberwiseClone();
        copy.ProviderOptions = providerOptions;
        return copy;
    }
}

/// <summary>A user content part.</summary>
public abstract class UserContentPart
{
    /// <summary>Creates a part.</summary>
    protected UserContentPart(string type)
    {
        Type = type;
    }

    /// <summary>Part type.</summary>
    public string Type { get; }

    // A copy of this part with other provider options. A subclass from outside the assembly keeps its own options.
    internal virtual IReadOnlyDictionary<string, JsonElement>? ProviderOptionsOfPart => null;

    internal virtual UserContentPart WithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    ) => this;
}

/// <summary>Text in a user message.</summary>
public sealed class TextContentPart : UserContentPart
{
    /// <summary>Creates a text part.</summary>
    public TextContentPart(string text)
        : base("text")
    {
        Text = text ?? string.Empty;
    }

    /// <summary>Text.</summary>
    public string Text { get; }

    /// <summary>Provider-specific options for this part, such as the Amazon Bedrock <c>guardContent</c> or <c>cachePoint</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    internal override IReadOnlyDictionary<string, JsonElement>? ProviderOptionsOfPart =>
        _providerOptions;

    internal override UserContentPart WithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (TextContentPart)MemberwiseClone();
        copy._providerOptions = providerOptions;
        return copy;
    }
}

/// <summary>A file or image in a user message.</summary>
public sealed class FileContentPart : UserContentPart
{
    /// <summary>Creates a file part.</summary>
    public FileContentPart(string mediaType, string? url, byte[]? data, string? fileName)
        : base("file")
    {
        MediaType = mediaType;
        Url = url;
        Data = data;
        FileName = fileName;
    }

    private FileContentPart(
        string mediaType,
        IReadOnlyDictionary<string, string> providerReference,
        string? fileName,
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
        : this(mediaType, null, null, fileName)
    {
        ProviderReference = providerReference
            ?? throw new ArgumentNullException(nameof(providerReference));
        ProviderOptions = providerOptions;
    }

    /// <summary>
    /// Creates a file part that refers to an uploaded file. Maps to <c>data: { type: "reference", reference }</c>.
    /// </summary>
    /// <param name="mediaType">IANA media type.</param>
    /// <param name="providerReference">Map from provider name to the provider's file id.</param>
    /// <param name="fileName">Optional file name.</param>
    /// <param name="providerOptions">Provider-specific options for this part.</param>
    public static FileContentPart FromProviderReference(
        string mediaType,
        IReadOnlyDictionary<string, string> providerReference,
        string? fileName = null,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
    {
        return new FileContentPart(mediaType, providerReference, fileName, providerOptions);
    }

    /// <summary>
    /// Creates a file part with inline text. Maps to <c>data: { type: "text", text }</c>.
    /// </summary>
    /// <param name="mediaType">IANA media type.</param>
    /// <param name="text">The inline text content.</param>
    /// <param name="fileName">Optional file name.</param>
    /// <param name="providerOptions">Provider-specific options for this part.</param>
    public static FileContentPart FromText(
        string mediaType,
        string text,
        string? fileName = null,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
    {
        if (text == null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        return new FileContentPart(mediaType, null, null, fileName)
        {
            Text = text,
            ProviderOptions = providerOptions,
        };
    }

    /// <summary>
    /// Creates a file part whose inline data is a string that is sent as it is. Maps to <c>data: { type: "data", data: string }</c>.
    /// The Responses converter treats it as an uploaded file id when it starts with one of its file id prefixes.
    /// </summary>
    /// <param name="mediaType">IANA media type.</param>
    /// <param name="base64">The base64 text.</param>
    /// <param name="fileName">Optional file name.</param>
    /// <param name="providerOptions">Provider-specific options for this part.</param>
    public static FileContentPart FromBase64(
        string mediaType,
        string base64,
        string? fileName = null,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
    {
        if (base64 == null)
        {
            throw new ArgumentNullException(nameof(base64));
        }

        return new FileContentPart(mediaType, null, null, fileName)
        {
            Base64 = base64,
            ProviderOptions = providerOptions,
        };
    }

    /// <summary>Inline base64 text, set when the file data is a string. Used when <see cref="Data"/> is null.</summary>
    public string? Base64 { get; private init; }

    /// <summary>Map from provider name to an uploaded file id, used when there is no URL or inline data.</summary>
    public IReadOnlyDictionary<string, string>? ProviderReference { get; }

    /// <summary>Inline text, set when the file data is <c>{ type: "text", text }</c>.</summary>
    public string? Text { get; private init; }

    /// <summary>Provider-specific options for this part, such as the xAI <c>imageDetail</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    internal override IReadOnlyDictionary<string, JsonElement>? ProviderOptionsOfPart =>
        _providerOptions;

    internal override UserContentPart WithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (FileContentPart)MemberwiseClone();
        copy._providerOptions = providerOptions;
        return copy;
    }

    /// <summary>IANA media type.</summary>
    public string MediaType { get; }

    /// <summary>Remote URL, when the file is not inlined.</summary>
    public string? Url { get; }

    /// <summary>Inline bytes.</summary>
    public byte[]? Data { get; }

    /// <summary>Optional file name.</summary>
    public string? FileName { get; }
}

/// <summary>
/// A deprecated <c>file-url</c> part inside a tool result. Use <see cref="FileContentPart"/> with a URL instead.
/// Maps to <c>{ type: 'file-url', url, mediaType?, providerOptions }</c> in the tool result content.
/// </summary>
public sealed class FileUrlContentPart : UserContentPart
{
    /// <summary>Creates a file-url part.</summary>
    public FileUrlContentPart(string url, string? mediaType = null)
        : base("file-url")
    {
        Url = url ?? throw new ArgumentNullException(nameof(url));
        MediaType = mediaType;
    }

    /// <summary>Remote URL.</summary>
    public string Url { get; }

    /// <summary>IANA media type. When it is null, it is inferred from the URL.</summary>
    public string? MediaType { get; }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    internal override IReadOnlyDictionary<string, JsonElement>? ProviderOptionsOfPart =>
        _providerOptions;

    internal override UserContentPart WithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (FileUrlContentPart)MemberwiseClone();
        copy._providerOptions = providerOptions;
        return copy;
    }
}

/// <summary>
/// A deprecated <c>image-url</c> part inside a tool result. Use <see cref="FileContentPart"/> with the <c>image</c> media type and a URL instead.
/// Maps to <c>{ type: 'image-url', url, providerOptions }</c> in the tool result content.
/// </summary>
public sealed class ImageUrlContentPart : UserContentPart
{
    /// <summary>Creates an image-url part.</summary>
    public ImageUrlContentPart(string url)
        : base("image-url")
    {
        Url = url ?? throw new ArgumentNullException(nameof(url));
    }

    /// <summary>Remote URL.</summary>
    public string Url { get; }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    internal override IReadOnlyDictionary<string, JsonElement>? ProviderOptionsOfPart =>
        _providerOptions;

    internal override UserContentPart WithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (ImageUrlContentPart)MemberwiseClone();
        copy._providerOptions = providerOptions;
        return copy;
    }
}

/// <summary>
/// A deprecated <c>file-data</c> part inside a tool result. Use <see cref="FileContentPart"/> with inline data instead.
/// Maps to <c>{ type: 'file-data', data, mediaType, filename?, providerOptions }</c> in the tool result content.
/// </summary>
public sealed class FileDataContentPart : UserContentPart
{
    /// <summary>Creates a file-data part.</summary>
    public FileDataContentPart(string data, string mediaType, string? fileName = null)
        : base("file-data")
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        MediaType = mediaType ?? throw new ArgumentNullException(nameof(mediaType));
        FileName = fileName;
    }

    /// <summary>Base64-encoded file data.</summary>
    public string Data { get; }

    /// <summary>IANA media type.</summary>
    public string MediaType { get; }

    /// <summary>Optional file name.</summary>
    public string? FileName { get; }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    internal override IReadOnlyDictionary<string, JsonElement>? ProviderOptionsOfPart =>
        _providerOptions;

    internal override UserContentPart WithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (FileDataContentPart)MemberwiseClone();
        copy._providerOptions = providerOptions;
        return copy;
    }
}

/// <summary>
/// A deprecated <c>file-id</c> part inside a tool result. Use <see cref="FileContentPart.FromProviderReference"/> instead.
/// Maps to <c>{ type: 'file-id', fileId, providerOptions }</c> in the tool result content, where <c>fileId</c> is a string or a map from provider name to file id.
/// </summary>
public sealed class FileIdContentPart : UserContentPart
{
    /// <summary>Creates a file-id part from a single file id. The provider of the model is used as the reference key.</summary>
    public FileIdContentPart(string fileId)
        : base("file-id")
    {
        FileId = fileId ?? throw new ArgumentNullException(nameof(fileId));
    }

    /// <summary>Creates a file-id part from a map from provider name to file id.</summary>
    public FileIdContentPart(IReadOnlyDictionary<string, string> fileIds)
        : base("file-id")
    {
        FileIds = fileIds ?? throw new ArgumentNullException(nameof(fileIds));
    }

    /// <summary>The file id, when it is a string. Exactly one of <see cref="FileId"/> and <see cref="FileIds"/> is set.</summary>
    public string? FileId { get; }

    /// <summary>The map from provider name to file id, when the file id is a record.</summary>
    public IReadOnlyDictionary<string, string>? FileIds { get; }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    internal override IReadOnlyDictionary<string, JsonElement>? ProviderOptionsOfPart =>
        _providerOptions;

    internal override UserContentPart WithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (FileIdContentPart)MemberwiseClone();
        copy._providerOptions = providerOptions;
        return copy;
    }
}

/// <summary>
/// A deprecated <c>file-reference</c> part inside a tool result. Use <see cref="FileContentPart.FromProviderReference"/> instead.
/// Maps to <c>{ type: 'file-reference', providerReference, providerOptions }</c> in the tool result content.
/// </summary>
public sealed class FileReferenceContentPart : UserContentPart
{
    /// <summary>Creates a file-reference part.</summary>
    public FileReferenceContentPart(IReadOnlyDictionary<string, string> providerReference)
        : base("file-reference")
    {
        ProviderReference = providerReference
            ?? throw new ArgumentNullException(nameof(providerReference));
    }

    /// <summary>Map from provider name to the provider's file id.</summary>
    public IReadOnlyDictionary<string, string> ProviderReference { get; }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    internal override IReadOnlyDictionary<string, JsonElement>? ProviderOptionsOfPart =>
        _providerOptions;

    internal override UserContentPart WithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (FileReferenceContentPart)MemberwiseClone();
        copy._providerOptions = providerOptions;
        return copy;
    }
}

/// <summary>
/// A deprecated <c>image-data</c> part inside a tool result. Use <see cref="FileContentPart"/> with inline data instead.
/// Maps to <c>{ type: 'image-data', data, mediaType, providerOptions }</c> in the tool result content.
/// </summary>
public sealed class ImageDataContentPart : UserContentPart
{
    /// <summary>Creates an image-data part.</summary>
    public ImageDataContentPart(string data, string mediaType)
        : base("image-data")
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        MediaType = mediaType ?? throw new ArgumentNullException(nameof(mediaType));
    }

    /// <summary>Base64-encoded image data.</summary>
    public string Data { get; }

    /// <summary>IANA media type.</summary>
    public string MediaType { get; }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    internal override IReadOnlyDictionary<string, JsonElement>? ProviderOptionsOfPart =>
        _providerOptions;

    internal override UserContentPart WithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (ImageDataContentPart)MemberwiseClone();
        copy._providerOptions = providerOptions;
        return copy;
    }
}

/// <summary>
/// A deprecated <c>image-file-id</c> part inside a tool result. Use <see cref="FileContentPart.FromProviderReference"/> with the <c>image</c> media type instead.
/// Maps to <c>{ type: 'image-file-id', fileId, providerOptions }</c> in the tool result content, where <c>fileId</c> is a string or a map from provider name to file id.
/// </summary>
public sealed class ImageFileIdContentPart : UserContentPart
{
    /// <summary>Creates an image-file-id part from a single file id. The provider of the model is used as the reference key.</summary>
    public ImageFileIdContentPart(string fileId)
        : base("image-file-id")
    {
        FileId = fileId ?? throw new ArgumentNullException(nameof(fileId));
    }

    /// <summary>Creates an image-file-id part from a map from provider name to file id.</summary>
    public ImageFileIdContentPart(IReadOnlyDictionary<string, string> fileIds)
        : base("image-file-id")
    {
        FileIds = fileIds ?? throw new ArgumentNullException(nameof(fileIds));
    }

    /// <summary>The file id, when it is a string. Exactly one of <see cref="FileId"/> and <see cref="FileIds"/> is set.</summary>
    public string? FileId { get; }

    /// <summary>The map from provider name to file id, when the file id is a record.</summary>
    public IReadOnlyDictionary<string, string>? FileIds { get; }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    internal override IReadOnlyDictionary<string, JsonElement>? ProviderOptionsOfPart =>
        _providerOptions;

    internal override UserContentPart WithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (ImageFileIdContentPart)MemberwiseClone();
        copy._providerOptions = providerOptions;
        return copy;
    }
}

/// <summary>
/// A deprecated <c>image-file-reference</c> part inside a tool result. Use <see cref="FileContentPart.FromProviderReference"/> with the <c>image</c> media type instead.
/// Maps to <c>{ type: 'image-file-reference', providerReference, providerOptions }</c> in the tool result content.
/// </summary>
public sealed class ImageFileReferenceContentPart : UserContentPart
{
    /// <summary>Creates an image-file-reference part.</summary>
    public ImageFileReferenceContentPart(IReadOnlyDictionary<string, string> providerReference)
        : base("image-file-reference")
    {
        ProviderReference = providerReference
            ?? throw new ArgumentNullException(nameof(providerReference));
    }

    /// <summary>Map from provider name to the provider's file id.</summary>
    public IReadOnlyDictionary<string, string> ProviderReference { get; }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    internal override IReadOnlyDictionary<string, JsonElement>? ProviderOptionsOfPart =>
        _providerOptions;

    internal override UserContentPart WithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (ImageFileReferenceContentPart)MemberwiseClone();
        copy._providerOptions = providerOptions;
        return copy;
    }
}

/// <summary>
/// A custom content part inside a tool result, used to carry provider-specific content.
/// Maps to <c>{ type: 'custom', providerOptions }</c> in the tool result content of <c>LanguageModelV4Prompt</c>.
/// </summary>
public sealed class CustomContentPart : UserContentPart
{
    /// <summary>Creates a custom part.</summary>
    public CustomContentPart()
        : base("custom") { }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    internal override IReadOnlyDictionary<string, JsonElement>? ProviderOptionsOfPart =>
        _providerOptions;

    internal override UserContentPart WithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (CustomContentPart)MemberwiseClone();
        copy._providerOptions = providerOptions;
        return copy;
    }
}

/// <summary>A user message. Subclass it to carry caller fields; they survive <c>MarkSummaryMessage</c>, which copies the message.</summary>
public class UserModelMessage : ModelMessage
{
    /// <summary>Creates a user message from text.</summary>
    public UserModelMessage(string text)
        : this(new UserContentPart[] { new TextContentPart(text) }) { }

    /// <summary>Creates a user message from parts.</summary>
    public UserModelMessage(IReadOnlyList<UserContentPart> content)
        : base("user")
    {
        Content = content ?? throw new ArgumentNullException(nameof(content));
    }

    /// <summary>User content parts.</summary>
    public IReadOnlyList<UserContentPart> Content { get; private set; }

    /// <summary>Provider-specific options for this message, such as an Amazon Bedrock <c>cachePoint</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    // A copy of this message with other content. The copy keeps the runtime type and every field of a subclass.
    internal UserModelMessage CopyWithContent(IReadOnlyList<UserContentPart> content)
    {
        var copy = (UserModelMessage)MemberwiseClone();
        copy.Content = content;
        return copy;
    }

    // A copy of this message with other provider options and content. The copy keeps the runtime type and every field of a subclass.
    internal UserModelMessage CopyWithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IReadOnlyList<UserContentPart> content
    )
    {
        var copy = (UserModelMessage)MemberwiseClone();
        copy._providerOptions = providerOptions;
        copy.Content = content;
        return copy;
    }
}

/// <summary>One part of an assistant message, kept in the order the model produced it.</summary>
public abstract class AssistantContentPart
{
    /// <summary>Creates a part.</summary>
    protected AssistantContentPart(
        string type,
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        Type = type;
        ProviderOptions = providerOptions;
    }

    /// <summary>Part type: <c>text</c>, <c>file</c>, <c>reasoning</c>, <c>reasoning-file</c>, <c>tool-call</c>, <c>tool-result</c>, or <c>custom</c>.</summary>
    public string Type { get; }

    /// <summary>Provider-specific options for this part, such as an <c>itemId</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; private set; }

    // A copy of this part with other provider options. The copy keeps the runtime type.
    internal AssistantContentPart CopyWithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = (AssistantContentPart)MemberwiseClone();
        copy.ProviderOptions = providerOptions;
        return copy;
    }
}

/// <summary>Text in an assistant message.</summary>
public sealed class AssistantTextPart : AssistantContentPart
{
    /// <summary>Creates a text part.</summary>
    public AssistantTextPart(
        string text,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
        : base("text", providerOptions)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    /// <summary>Text.</summary>
    public string Text { get; }
}

/// <summary>Reasoning in an assistant message.</summary>
public sealed class AssistantReasoningPart : AssistantContentPart
{
    /// <summary>Creates a reasoning part.</summary>
    public AssistantReasoningPart(
        string text,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
        : base("reasoning", providerOptions)
    {
        Text = text ?? string.Empty;
    }

    /// <summary>Reasoning text.</summary>
    public string Text { get; }
}

/// <summary>A file in an assistant message. Maps to the assistant <c>file</c> part.</summary>
public class AssistantFilePart : AssistantContentPart
{
    /// <summary>Creates a file part.</summary>
    /// <param name="mediaType">IANA media type.</param>
    /// <param name="url">Remote URL, when the file is not inlined.</param>
    /// <param name="data">Inline bytes.</param>
    /// <param name="fileName">Optional file name.</param>
    /// <param name="providerOptions">Provider-specific options for this part.</param>
    public AssistantFilePart(
        string mediaType,
        string? url,
        byte[]? data,
        string? fileName = null,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
        : this("file", mediaType, url, data, fileName, providerOptions) { }

    /// <summary>
    /// Creates a file part that refers to an uploaded file. Maps to <c>data: { type: "reference", reference }</c>.
    /// </summary>
    /// <param name="mediaType">IANA media type.</param>
    /// <param name="providerReference">Map from provider name to the provider's file id.</param>
    /// <param name="fileName">Optional file name.</param>
    /// <param name="providerOptions">Provider-specific options for this part.</param>
    public static AssistantFilePart FromProviderReference(
        string mediaType,
        IReadOnlyDictionary<string, string> providerReference,
        string? fileName = null,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
    {
        return new AssistantFilePart("file", mediaType, null, null, fileName, providerOptions)
        {
            ProviderReference = providerReference
                ?? throw new ArgumentNullException(nameof(providerReference)),
        };
    }

    /// <summary>
    /// Creates a file part whose inline data is a base64 string that is passed through as it is. Maps to <c>data: { type: "data", data: string }</c>.
    /// </summary>
    /// <param name="mediaType">IANA media type.</param>
    /// <param name="base64">The base64 text.</param>
    /// <param name="fileName">Optional file name.</param>
    /// <param name="providerOptions">Provider-specific options for this part.</param>
    public static AssistantFilePart FromBase64(
        string mediaType,
        string base64,
        string? fileName = null,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
    {
        return new AssistantFilePart("file", mediaType, null, null, fileName, providerOptions)
        {
            Base64 = base64 ?? throw new ArgumentNullException(nameof(base64)),
        };
    }

    private protected AssistantFilePart(
        string type,
        string mediaType,
        string? url,
        byte[]? data,
        string? fileName,
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
        : base(type, providerOptions)
    {
        MediaType = mediaType ?? throw new ArgumentNullException(nameof(mediaType));
        Url = url;
        Data = data;
        FileName = fileName;
    }

    /// <summary>IANA media type.</summary>
    public string MediaType { get; }

    /// <summary>Remote URL, when the file is not inlined.</summary>
    public string? Url { get; }

    /// <summary>Inline bytes.</summary>
    public byte[]? Data { get; }

    /// <summary>Optional file name.</summary>
    public string? FileName { get; }

    /// <summary>Inline base64 text, set when the file data is a string. Used when <see cref="Data"/> is null.</summary>
    public string? Base64 { get; private protected init; }

    /// <summary>Map from provider name to an uploaded file id, used when there is no URL or inline data.</summary>
    public IReadOnlyDictionary<string, string>? ProviderReference { get; private init; }
}

/// <summary>A file the model produced as part of its reasoning. Maps to the assistant <c>reasoning-file</c> part.</summary>
public sealed class AssistantReasoningFilePart : AssistantFilePart
{
    /// <summary>Creates a reasoning-file part.</summary>
    /// <param name="mediaType">IANA media type.</param>
    /// <param name="url">Remote URL, when the file is not inlined.</param>
    /// <param name="data">Inline bytes.</param>
    /// <param name="providerOptions">Provider-specific options for this part.</param>
    public AssistantReasoningFilePart(
        string mediaType,
        string? url,
        byte[]? data,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
        : base("reasoning-file", mediaType, url, data, null, providerOptions) { }

    private AssistantReasoningFilePart(
        string mediaType,
        string base64,
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
        : base("reasoning-file", mediaType, null, null, null, providerOptions)
    {
        Base64 = base64;
    }

    /// <summary>
    /// Creates a reasoning-file part whose inline data is a base64 string that is passed through as it is. Maps to <c>data: { type: "data", data: string }</c>.
    /// </summary>
    /// <param name="mediaType">IANA media type.</param>
    /// <param name="base64">The base64 text.</param>
    /// <param name="providerOptions">Provider-specific options for this part.</param>
    public static AssistantReasoningFilePart FromBase64(
        string mediaType,
        string base64,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
    {
        return new AssistantReasoningFilePart(
            mediaType,
            base64 ?? throw new ArgumentNullException(nameof(base64)),
            providerOptions
        );
    }
}

/// <summary>A tool call in an assistant message.</summary>
public sealed class AssistantToolCallPart : AssistantContentPart
{
    /// <summary>Creates a tool-call part. Without <paramref name="providerOptions"/>, the call's provider metadata is used.</summary>
    public AssistantToolCallPart(
        GeneratedToolCall toolCall,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
        : base("tool-call", providerOptions ?? ToOptions(toolCall))
    {
        ToolCall = toolCall ?? throw new ArgumentNullException(nameof(toolCall));
    }

    /// <summary>The call.</summary>
    public GeneratedToolCall ToolCall { get; }

    private static IReadOnlyDictionary<string, JsonElement>? ToOptions(GeneratedToolCall? call)
    {
        if (call?.ProviderMetadata is not { ValueKind: JsonValueKind.Object } metadata)
        {
            return null;
        }

        var options = new Dictionary<string, JsonElement>();
        foreach (var property in metadata.EnumerateObject())
        {
            options[property.Name] = property.Value.Clone();
        }

        return options;
    }
}

/// <summary>A request to approve a tool call, kept in an assistant message.</summary>
public sealed class AssistantToolApprovalRequestPart : AssistantContentPart
{
    /// <summary>Creates a tool-approval-request part.</summary>
    public AssistantToolApprovalRequestPart(
        string approvalId,
        string toolCallId,
        bool? isAutomatic = null
    )
        : base("tool-approval-request", null)
    {
        ApprovalId = approvalId ?? throw new ArgumentNullException(nameof(approvalId));
        ToolCallId = toolCallId ?? throw new ArgumentNullException(nameof(toolCallId));
        IsAutomatic = isAutomatic;
    }

    /// <summary>Approval id.</summary>
    public string ApprovalId { get; }

    /// <summary>Id of the tool call that needs approval.</summary>
    public string ToolCallId { get; }

    /// <summary>Whether the approval was decided automatically, when known.</summary>
    public bool? IsAutomatic { get; }

    /// <summary>Why the call needs approval, when a reason was given.</summary>
    public string? Reason { get; init; }

    /// <summary>HMAC-SHA256 signature that binds this request to its tool call, when the request was signed.</summary>
    public string? Signature { get; init; }

    /// <summary>The input of the call before its input schema transformed it. Maps to <c>inputSchemaInput</c>.</summary>
    public JsonElement? InputSchemaInput { get; init; }
}

/// <summary>An assistant message. Subclass it to carry caller fields; they survive <c>MarkSummaryMessage</c>, which copies the message.</summary>
public class AssistantModelMessage : ModelMessage
{
    /// <summary>Creates an assistant message.</summary>
    public AssistantModelMessage(
        string? text,
        IReadOnlyList<GeneratedToolCall>? toolCalls,
        string? reasoning
    )
        : this(text, toolCalls, reasoning, null) { }

    /// <summary>
    /// Creates an assistant message whose reasoning carries provider options, such as an OpenAI
    /// <c>itemId</c> for reasoning stored by the Responses API.
    /// </summary>
    public AssistantModelMessage(
        string? text,
        IReadOnlyList<GeneratedToolCall>? toolCalls,
        string? reasoning,
        IReadOnlyDictionary<string, JsonElement>? reasoningProviderOptions
    )
        : this(text, toolCalls, reasoning, reasoningProviderOptions, null) { }

    /// <summary>
    /// Creates an assistant message that also keeps its content parts in order. When <paramref name="parts"/> is null,
    /// the parts are the reasoning, the text, and the tool calls, in that order.
    /// </summary>
    public AssistantModelMessage(
        string? text,
        IReadOnlyList<GeneratedToolCall>? toolCalls,
        string? reasoning,
        IReadOnlyDictionary<string, JsonElement>? reasoningProviderOptions,
        IReadOnlyList<AssistantContentPart>? parts
    )
        : base("assistant")
    {
        Text = text;
        ToolCalls = toolCalls ?? Array.Empty<GeneratedToolCall>();
        Reasoning = reasoning;
        ReasoningProviderOptions = reasoningProviderOptions;
        Parts = parts ?? DefaultParts(text, ToolCalls, reasoning, reasoningProviderOptions);
    }

    /// <summary>Creates an assistant message from ordered parts. The text, reasoning, and tool calls are derived from them.</summary>
    public AssistantModelMessage(IReadOnlyList<AssistantContentPart> parts)
        : this(
            JoinText(parts ?? throw new ArgumentNullException(nameof(parts)), "text"),
            ToolCallsOf(parts),
            JoinText(parts, "reasoning"),
            FirstReasoningOptions(parts),
            parts
        ) { }

    /// <summary>
    /// Creates an assistant message from generated content, keeping order and each part's provider metadata as its provider options.
    /// This is how a generate result is replayed as history. Sources and files have no assistant part and are skipped.
    /// </summary>
    public static AssistantModelMessage FromGeneratedContent(
        IReadOnlyList<GeneratedContent> content
    )
    {
        if (content == null)
        {
            throw new ArgumentNullException(nameof(content));
        }

        var parts = new List<AssistantContentPart>();
        foreach (var item in content)
        {
            switch (item)
            {
                case GeneratedText text:
                    parts.Add(
                        new AssistantTextPart(text.Text, MetadataToOptions(text.ProviderMetadata))
                    );
                    break;
                case GeneratedReasoning reasoning:
                    parts.Add(
                        new AssistantReasoningPart(
                            reasoning.Text,
                            MetadataToOptions(reasoning.ProviderMetadata)
                        )
                    );
                    break;
                case GeneratedToolCall call:
                    parts.Add(new AssistantToolCallPart(call));
                    break;
                case GeneratedToolResult result:
                    parts.Add(
                        new AssistantToolResultPart(
                            result.ToolCallId,
                            result.ToolName,
                            new ToolModelMessage(
                                result.ToolCallId,
                                result.ToolName,
                                result.ResultJson,
                                result.IsError
                            ),
                            MetadataToOptions(result.ProviderMetadata)
                        )
                    );
                    break;
                case GeneratedCustom custom:
                    parts.Add(
                        new AssistantCustomPart(
                            custom.Kind,
                            MetadataToOptions(custom.ProviderMetadata)
                        )
                    );
                    break;
                case GenerateText.ReasoningFileOutput reasoningFile:
                    parts.Add(
                        new AssistantReasoningFilePart(
                            reasoningFile.File.MediaType,
                            null,
                            reasoningFile.File.Data,
                            MetadataToOptions(reasoningFile.ProviderMetadata)
                        )
                    );
                    break;
                case GeneratedReasoningFile modelFile:
                    parts.Add(
                        new AssistantReasoningFilePart(
                            modelFile.MediaType,
                            null,
                            modelFile.Data,
                            MetadataToOptions(modelFile.ProviderMetadata)
                        )
                    );
                    break;
                case GeneratedReasoningFileUrl reasoningFileUrl:
                    parts.Add(
                        new AssistantReasoningFilePart(
                            reasoningFileUrl.MediaType,
                            reasoningFileUrl.Url.ToString(),
                            null,
                            MetadataToOptions(reasoningFileUrl.ProviderMetadata)
                        )
                    );
                    break;
            }
        }

        return new AssistantModelMessage(parts);
    }

    private static IReadOnlyDictionary<string, JsonElement>? MetadataToOptions(
        JsonElement? metadata
    )
    {
        if (metadata is not { ValueKind: JsonValueKind.Object } bag)
        {
            return null;
        }

        var options = new Dictionary<string, JsonElement>();
        foreach (var property in bag.EnumerateObject())
        {
            options[property.Name] = property.Value;
        }

        return options;
    }

    /// <summary>Provider-specific options for this message, such as an Amazon Bedrock <c>cachePoint</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    /// <summary>Assistant text.</summary>
    public string? Text { get; private set; }

    /// <summary>Tool calls made in this turn.</summary>
    public IReadOnlyList<GeneratedToolCall> ToolCalls { get; private set; }

    /// <summary>Reasoning text, when the provider returned it.</summary>
    public string? Reasoning { get; private set; }

    /// <summary>Provider options of the reasoning part, such as an OpenAI <c>itemId</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ReasoningProviderOptions { get; private set; }

    /// <summary>The content parts in the order the model produced them, each with its own provider options.</summary>
    public IReadOnlyList<AssistantContentPart> Parts { get; private set; }

    // A copy of this message with other provider options and parts. The text, reasoning, and tool calls stay as they are.
    internal AssistantModelMessage CopyWithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IReadOnlyList<AssistantContentPart> parts
    )
    {
        var copy = CopyWithParts(parts, false);
        copy._providerOptions = providerOptions;
        return copy;
    }

    // A copy of this message with other parts. The copy keeps the runtime type and every field of a subclass.
    // With deriveFields, the text, reasoning, and tool calls come from the new parts. Otherwise they stay as they are.
    internal AssistantModelMessage CopyWithParts(
        IReadOnlyList<AssistantContentPart> parts,
        bool deriveFields
    )
    {
        var copy = (AssistantModelMessage)MemberwiseClone();
        copy.Parts = parts;
        if (deriveFields)
        {
            copy.Text = JoinText(parts, "text");
            copy.ToolCalls = ToolCallsOf(parts);
            copy.Reasoning = JoinText(parts, "reasoning");
            copy.ReasoningProviderOptions = FirstReasoningOptions(parts);
        }

        return copy;
    }

    private static IReadOnlyList<AssistantContentPart> DefaultParts(
        string? text,
        IReadOnlyList<GeneratedToolCall> toolCalls,
        string? reasoning,
        IReadOnlyDictionary<string, JsonElement>? reasoningProviderOptions
    )
    {
        var parts = new List<AssistantContentPart>();
        if (!string.IsNullOrEmpty(reasoning) || reasoningProviderOptions != null)
        {
            parts.Add(
                new AssistantReasoningPart(reasoning ?? string.Empty, reasoningProviderOptions)
            );
        }

        if (!string.IsNullOrEmpty(text))
        {
            parts.Add(new AssistantTextPart(text!));
        }

        foreach (var call in toolCalls)
        {
            parts.Add(new AssistantToolCallPart(call));
        }

        return parts;
    }

    private static string? JoinText(IReadOnlyList<AssistantContentPart> parts, string type)
    {
        var builder = new System.Text.StringBuilder();
        var found = false;
        foreach (var part in parts)
        {
            if (part is AssistantTextPart text && type == "text")
            {
                builder.Append(text.Text);
                found = true;
            }
            else if (part is AssistantReasoningPart reasoning && type == "reasoning")
            {
                builder.Append(reasoning.Text);
                found = true;
            }
        }

        return found ? builder.ToString() : null;
    }

    private static IReadOnlyList<GeneratedToolCall> ToolCallsOf(
        IReadOnlyList<AssistantContentPart> parts
    )
    {
        var calls = new List<GeneratedToolCall>();
        foreach (var part in parts)
        {
            if (part is AssistantToolCallPart call)
            {
                calls.Add(call.ToolCall);
            }
        }

        return calls;
    }

    private static IReadOnlyDictionary<string, JsonElement>? FirstReasoningOptions(
        IReadOnlyList<AssistantContentPart> parts
    )
    {
        foreach (var part in parts)
        {
            if (part is AssistantReasoningPart reasoning && reasoning.ProviderOptions != null)
            {
                return reasoning.ProviderOptions;
            }
        }

        return null;
    }
}

/// <summary>A provider-executed tool result in an assistant message.</summary>
public sealed class AssistantToolResultPart : AssistantContentPart
{
    /// <summary>Creates a tool-result part. <paramref name="output"/> carries the output type and value.</summary>
    public AssistantToolResultPart(
        string toolCallId,
        string toolName,
        ToolModelMessage output,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
        : base("tool-result", providerOptions)
    {
        ToolCallId = toolCallId ?? throw new ArgumentNullException(nameof(toolCallId));
        ToolName = toolName ?? throw new ArgumentNullException(nameof(toolName));
        Output = output ?? throw new ArgumentNullException(nameof(output));
    }

    /// <summary>Matching tool call id.</summary>
    public string ToolCallId { get; }

    /// <summary>Tool name.</summary>
    public string ToolName { get; }

    /// <summary>The output, as a tool message with the same call id and name. Use its <see cref="ToolModelMessage.OutputType"/> and <see cref="ToolModelMessage.OutputJson"/>.</summary>
    public ToolModelMessage Output { get; private set; }

    // A copy of this part with other provider options and output.
    internal AssistantToolResultPart CopyWithProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        ToolModelMessage output
    )
    {
        var copy = (AssistantToolResultPart)CopyWithProviderOptions(providerOptions);
        copy.Output = output;
        return copy;
    }
}

/// <summary>A transient provider heartbeat that keeps the stream connection alive. It carries no generated content or usage. Maps to <c>ping</c>.</summary>
public sealed class PingStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a ping part.</summary>
    public PingStreamPart()
        : base("ping") { }
}

/// <summary>A provider-specific part, identified by <see cref="Kind"/>.</summary>
public sealed class AssistantCustomPart : AssistantContentPart
{
    /// <summary>Creates a custom part.</summary>
    public AssistantCustomPart(
        string kind,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
        : base("custom", providerOptions)
    {
        Kind = kind ?? throw new ArgumentNullException(nameof(kind));
    }

    /// <summary>Provider-scoped kind.</summary>
    public string Kind { get; }
}

/// <summary>
/// The caller's answer to a <see cref="GeneratedToolApprovalRequest"/>. Only a response with
/// <see cref="ProviderExecuted"/> reaches the model; the generation loop drops the others from the prompt.
/// </summary>
public sealed class ToolApprovalResponseModelMessage : ModelMessage
{
    /// <summary>Creates an approval response.</summary>
    public ToolApprovalResponseModelMessage(
        string approvalId,
        bool approved,
        string? reason = null,
        bool providerExecuted = false
    )
        : base("tool")
    {
        ApprovalId = approvalId ?? throw new ArgumentNullException(nameof(approvalId));
        Approved = approved;
        Reason = reason;
        ProviderExecuted = providerExecuted;
    }

    /// <summary>Approval id of the request this answers.</summary>
    public string ApprovalId { get; }

    /// <summary>Whether the call was approved.</summary>
    public bool Approved { get; }

    /// <summary>Reason for the decision, when given.</summary>
    public string? Reason { get; }

    /// <summary>True when the provider runs the tool, so the model must see the response.</summary>
    public bool ProviderExecuted { get; }

    /// <summary>
    /// Provider options of the response part, as on upstream's <c>LanguageModelV4ToolApprovalResponsePart</c>.
    /// A provider model that you call directly receives them. When the SDK combines consecutive tool messages, it moves
    /// the options of the earlier message onto this part if it is the last one. Options that you set on an input of
    /// <c>GenerateText</c> or <c>StreamText</c> are dropped, as upstream drops them.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; init; }

    /// <summary>
    /// For a denied provider-executed call, the <c>execution-denied</c> result that goes with the response.
    /// The generation loop sets it while it prepares the prompt. The model receives it as a result of the tool message.
    /// </summary>
    public ToolModelMessage? DeniedToolResult { get; init; }

    /// <summary>How many results of the carrying tool message come before this response. Keeps the part order of upstream's tool content.</summary>
    internal int PrecedingResults { get; init; }

    /// <summary>Provider options of the tool message that carried this response and no results. They are combined with the next tool message.</summary>
    internal IReadOnlyDictionary<string, JsonElement>? MessageProviderOptions
    {
        get => _messageProviderOptions;
        init => _messageProviderOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _messageProviderOptions;
}

/// <summary>A tool result fed back to the model. Subclass it to carry caller fields; they survive <c>MarkSummaryMessage</c>, which copies the message.</summary>
public class ToolModelMessage : ModelMessage
{
    private static readonly string[] OutputTypes =
    {
        "text",
        "json",
        "error-text",
        "error-json",
        "execution-denied",
    };

    /// <summary>Creates a tool result message. The output type comes from <paramref name="isError"/> and from whether <paramref name="outputJson"/> is valid JSON.</summary>
    public ToolModelMessage(
        string toolCallId,
        string toolName,
        string outputJson,
        bool isError,
        JsonElement? providerMetadata = null
    )
        : this(toolCallId, toolName, outputJson, isError, null, providerMetadata) { }

    /// <summary>
    /// Creates a tool result message. <paramref name="outputType"/> is <c>text</c>, <c>json</c>, <c>error-text</c>, <c>error-json</c>,
    /// or <c>execution-denied</c>. When it is null, the type comes from <paramref name="isError"/> and from whether
    /// <paramref name="outputJson"/> is valid JSON. When it is set, it decides <see cref="IsError"/> and <paramref name="isError"/> is ignored.
    /// For <c>execution-denied</c>, <paramref name="outputJson"/> is the reason, or null for none.
    /// </summary>
    public ToolModelMessage(
        string toolCallId,
        string toolName,
        string? outputJson,
        bool isError,
        string? outputType,
        JsonElement? providerMetadata = null
    )
        : base("tool")
    {
        ToolCallId = toolCallId ?? throw new ArgumentNullException(nameof(toolCallId));
        ToolName = toolName ?? throw new ArgumentNullException(nameof(toolName));
        if (outputType != null && Array.IndexOf(OutputTypes, outputType) < 0)
        {
            throw new ArgumentException(
                "Unknown tool output type '" + outputType + "'.",
                nameof(outputType)
            );
        }

        if ((outputType == "json" || outputType == "error-json") && !IsJson(outputJson))
        {
            throw new ArgumentException(
                "Output type '" + outputType + "' needs valid JSON.",
                nameof(outputJson)
            );
        }

        OutputType = outputType
            ?? (
                isError
                    ? (IsJson(outputJson) ? "error-json" : "error-text")
                    : (IsJson(outputJson) ? "json" : "text")
            );
        OutputJson = outputJson ?? (OutputType == "execution-denied" ? string.Empty : "null");
        ExecutionDeniedReason = OutputType == "execution-denied" ? outputJson : null;
        IsError = OutputType != "text" && OutputType != "json";
        ProviderMetadata = providerMetadata;
    }

    /// <summary>
    /// Creates a tool result message from a typed result. A string result is sent as <c>text</c> (<c>error-text</c> for an error)
    /// and any other result as <c>json</c> (<c>error-json</c>), as upstream's <c>createToolModelOutput</c> does.
    /// </summary>
    /// <param name="toolCallId">Matching tool call id.</param>
    /// <param name="toolName">Tool name.</param>
    /// <param name="result">The result of the tool.</param>
    /// <param name="isError">Whether the tool failed.</param>
    /// <param name="providerMetadata">Provider-specific metadata of the result.</param>
    /// <param name="serializerOptions">Options that serialize the result. Defaults to <see cref="ProviderUtils.JsonSchemas.TypeOptions"/>.</param>
    public static ToolModelMessage Create<TResult>(
        string toolCallId,
        string toolName,
        TResult result,
        bool isError = false,
        JsonElement? providerMetadata = null,
        JsonSerializerOptions? serializerOptions = null
    )
    {
        var json = ProviderUtils.TypedJson.Serialize(result, serializerOptions);
#pragma warning disable RS0030 // JSON the SDK wrote.
        using var document = JsonStrings.ParseDocument(json);
#pragma warning restore RS0030

        // A value that serializes to a JSON string, such as an enum or a Guid, is text too.
        var isText = document.RootElement.ValueKind == JsonValueKind.String;
        return new ToolModelMessage(
            toolCallId,
            toolName,
            isText ? document.RootElement.GetStringValue() : json,
            isError,
            (isError ? "error-" : string.Empty) + (isText ? "text" : "json"),
            providerMetadata
        );
    }

    /// <summary>
    /// Deserializes the output of the first result in this message. A <c>text</c> output is read as a string value,
    /// such as a <see cref="string"/>, an enum or a <see cref="Guid"/>.
    /// </summary>
    /// <param name="serializerOptions">Options that deserialize the output. Defaults to <see cref="ProviderUtils.JsonSchemas.TypeOptions"/>.</param>
    /// <exception cref="InvalidOperationException">The call was denied, or the message carries no result.</exception>
    /// <exception cref="JsonException">The output does not match <typeparamref name="TResult"/>.</exception>
    public TResult? GetOutput<TResult>(JsonSerializerOptions? serializerOptions = null)
    {
        // A message with approval responses only has no output type.
        if (Results.Count == 0 || OutputType == "execution-denied")
        {
            throw new InvalidOperationException("The message has no tool output.");
        }

        if (OutputType is not ("text" or "error-text"))
        {
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
            return ProviderUtils.TypedJson.Deserialize<TResult>(OutputJson, serializerOptions);
#pragma warning restore RS0030
        }

        // The text is the string value, so the converters of the options read it too.
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
        return ProviderUtils.TypedJson.Deserialize<TResult>(
            JsonStrings.Serialize(OutputJson),
            serializerOptions
        );
#pragma warning restore RS0030
    }

    /// <summary>
    /// Creates a tool result whose output is a list of text, file, and custom parts, as upstream <c>output: { type: 'content' }</c>.
    /// <see cref="OutputType"/> is <c>json</c> and <see cref="OutputJson"/> is the JSON text of the parts, so a provider that
    /// does not read <see cref="OutputContent"/> sends the stringified parts, as upstream does by default.
    /// </summary>
    public ToolModelMessage(
        string toolCallId,
        string toolName,
        IReadOnlyList<UserContentPart> content,
        JsonElement? providerMetadata = null
    )
        : this(toolCallId, toolName, Snapshot(content), providerMetadata, true) { }

    private ToolModelMessage(
        string toolCallId,
        string toolName,
        UserContentPart[] snapshot,
        JsonElement? providerMetadata,
        bool snapshotted
    )
        : this(toolCallId, toolName, SerializeContent(snapshot), false, "json", providerMetadata)
    {
        OutputContent = snapshot;
    }

    /// <summary>
    /// Creates one tool message that carries several tool results, as upstream does for the calls of one step.
    /// Its single-result members describe the first result.
    /// </summary>
    public ToolModelMessage(IReadOnlyList<ToolModelMessage> results)
        : base("tool")
    {
        if (results is null || results.Count == 0)
        {
            throw new ArgumentException(
                "A tool message needs at least one result.",
                nameof(results)
            );
        }

        var flat = new List<ToolModelMessage>();
        foreach (var result in results)
        {
            flat.AddRange(result.Results);
        }

        var first = flat[0];
        ToolCallId = first.ToolCallId;
        ToolName = first.ToolName;
        OutputType = first.OutputType;
        OutputJson = first.OutputJson;
        ExecutionDeniedReason = first.ExecutionDeniedReason;
        OutputContent = first.OutputContent;
        IsError = first.IsError;
        ProviderMetadata = first.ProviderMetadata;
        OutputProviderOptions = first.OutputProviderOptions;
        ProviderOptions = first.ProviderOptions;
        _results = flat;
    }

    /// <summary>
    /// Creates a tool message that carries approval responses and no tool results, as upstream does for an approved provider-executed call.
    /// Its single-result members are empty.
    /// </summary>
    public ToolModelMessage(IReadOnlyList<ToolApprovalResponseModelMessage> approvalResponses)
        : base("tool")
    {
        if (approvalResponses is null || approvalResponses.Count == 0)
        {
            throw new ArgumentException(
                "A tool message needs at least one approval response.",
                nameof(approvalResponses)
            );
        }

        ToolCallId = string.Empty;
        ToolName = string.Empty;
        OutputType = "text";
        OutputJson = string.Empty;
        _results = [];
        _approvalResponses = approvalResponses;
    }

    private IReadOnlyList<ToolModelMessage>? _results;

    // A single-result message lists itself in the cached results. A copy must list the copy.
    private protected override void OnCopied(ModelMessage original)
    {
        if (_results is { Count: 1 } results && ReferenceEquals(results[0], original))
        {
            _results = null;
        }
    }

    /// <summary>The <c>tool-approval-response</c> parts of this tool message. They come before its results, except in a prompt where consecutive tool messages were combined, which keeps the order of the parts. Maps to the <c>tool-approval-response</c> parts of upstream's tool content.</summary>
    public IReadOnlyList<ToolApprovalResponseModelMessage> ApprovalResponses
    {
        get => _approvalResponses ?? [];
        init => _approvalResponses = value;
    }

    private IReadOnlyList<ToolApprovalResponseModelMessage>? _approvalResponses;

    // A copy of this message with other output content. The copy keeps the runtime type and every field of a subclass.
    internal ToolModelMessage CopyWithOutputContent(IReadOnlyList<UserContentPart> content)
    {
        var snapshot = Snapshot(content);
        var copy = (ToolModelMessage)MemberwiseClone();
        copy.OnCopied(this);
        copy.OutputContent = snapshot;
        copy.OutputJson = SerializeContent(snapshot);
        return copy;
    }

    // A copy of this grouped message with other results. Its single-result members describe the first result.
    internal ToolModelMessage CopyWithResults(IReadOnlyList<ToolModelMessage> results)
    {
        var flat = new List<ToolModelMessage>();
        foreach (var result in results)
        {
            flat.AddRange(result.Results);
        }

        var copy = (ToolModelMessage)MemberwiseClone();
        copy.OutputContent = flat[0].OutputContent;
        copy.OutputJson = flat[0].OutputJson;
        copy._results = flat;
        return copy;
    }

    /// <summary>Splits the approval responses out of tool messages, each as a message of its own before the tool message that carried it. Other messages pass through.</summary>
    // A copy of this message with other provider options of the message, of the tool output, and of the results.
    internal ToolModelMessage CopyWithProviderOptions(
        JsonElement? providerMetadata,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IReadOnlyDictionary<string, JsonElement>? outputProviderOptions,
        IReadOnlyDictionary<string, JsonElement>? messageProviderOptions
    )
    {
        var copy = (ToolModelMessage)MemberwiseClone();
        copy.OnCopied(this);
        copy.ProviderMetadata = providerMetadata;
        copy._providerOptions = providerOptions;
        copy._outputProviderOptions = outputProviderOptions;
        copy._messageProviderOptions = messageProviderOptions;
        return copy;
    }

    internal static IReadOnlyList<ModelMessage> ExpandApprovalResponses(
        IReadOnlyList<ModelMessage> messages
    )
    {
        var carries = false;
        foreach (var message in messages)
        {
            if (message is ToolModelMessage { ApprovalResponses.Count: > 0 })
            {
                carries = true;
                break;
            }
        }

        if (!carries)
        {
            return messages;
        }

        var expanded = new List<ModelMessage>(messages.Count);
        foreach (var message in messages)
        {
            if (message is not ToolModelMessage { ApprovalResponses.Count: > 0 } tool)
            {
                expanded.Add(message);
                continue;
            }

            var responses = tool.ApprovalResponses;
            var sent = 0;
            for (var i = 0; i < responses.Count; i++)
            {
                var response = responses[i];
                var preceding = Math.Min(response.PrecedingResults, tool.Results.Count);
                if (preceding > sent)
                {
                    expanded.Add(tool.Slice(sent, preceding));
                    sent = preceding;
                }

                if (
                    i == responses.Count - 1
                    && tool.Results.Count == 0
                    && tool.MessageProviderOptions != null
                )
                {
                    response = new ToolApprovalResponseModelMessage(
                        response.ApprovalId,
                        response.Approved,
                        response.Reason,
                        response.ProviderExecuted
                    )
                    {
                        DeniedToolResult = response.DeniedToolResult,
                        ProviderOptions = response.ProviderOptions,
                        MessageProviderOptions = tool.MessageProviderOptions,
                    };
                }

                expanded.Add(response);
            }

            if (tool.Results.Count > sent)
            {
                expanded.Add(
                    sent == 0
                        ? tool.WithoutApprovalResponses()
                        : tool.Slice(sent, tool.Results.Count)
                );
            }
        }

        return expanded;
    }

    // The approval responses and the results of this message, in the order of upstream's tool content.
    internal IEnumerable<ModelMessage> OrderedParts()
    {
        var approvals = ApprovalResponses;
        var next = 0;
        for (var index = 0; index < Results.Count; index++)
        {
            while (next < approvals.Count && approvals[next].PrecedingResults <= index)
            {
                yield return approvals[next++];
            }

            yield return Results[index];
        }

        while (next < approvals.Count)
        {
            yield return approvals[next++];
        }
    }

    // The results between two approval responses. The options of the message stay with its last result.
    private ToolModelMessage Slice(int start, int end)
    {
        var options = end == Results.Count ? MessageProviderOptions : null;
        return end - start == 1 && options == null
            ? Results[start]
            : new ToolModelMessage(Results.Skip(start).Take(end - start).ToArray())
            {
                MessageProviderOptions = options,
            };
    }

    // The results without the approval responses. They are the results of this message, so no result is rebuilt.
    private ToolModelMessage WithoutApprovalResponses()
    {
        var copy = (ToolModelMessage)MemberwiseClone();
        copy.OnCopied(this);
        copy._approvalResponses = null;
        return copy;
    }

    /// <summary>The tool results this message carries, one per executed call. A single-result message lists itself.</summary>
    public IReadOnlyList<ToolModelMessage> Results => _results ??= new[] { this };

    /// <summary>Splits grouped tool messages into one message per result, in order, with the approval responses they carry in their places. Other messages pass through.</summary>
    public static IReadOnlyList<ModelMessage> Flatten(IReadOnlyList<ModelMessage> messages)
    {
        messages = ExpandApprovalResponses(messages);
        var grouped = false;
        foreach (var message in messages)
        {
            if (message is ToolModelMessage { Results.Count: > 1 })
            {
                grouped = true;
                break;
            }
        }

        if (!grouped)
        {
            return messages;
        }

        var flat = new List<ModelMessage>(messages.Count);
        foreach (var message in messages)
        {
            if (message is ToolModelMessage tool)
            {
                flat.AddRange(tool.Results);
            }
            else
            {
                flat.Add(message);
            }
        }

        return flat;
    }

    /// <summary>Matching tool call id.</summary>
    public string ToolCallId { get; }

    /// <summary>Tool name.</summary>
    public string ToolName { get; }

    /// <summary>JSON result. For <c>text</c> and <c>error-text</c> it is the text itself. For <c>execution-denied</c> it is the reason, or empty for none.</summary>
    public string OutputJson { get; private set; }

    /// <summary>The <c>reason</c> of an <c>execution-denied</c> output. Null when the output has no reason, which differs from an empty reason.</summary>
    public string? ExecutionDeniedReason { get; }

    /// <summary>Text, file, and custom parts of a multi-part output, or null for a single value. <see cref="OutputJson"/> holds the same parts as JSON text.</summary>
    public IReadOnlyList<UserContentPart>? OutputContent { get; private set; }

    /// <summary>Whether the tool failed.</summary>
    public bool IsError { get; }

    /// <summary>Output type: <c>text</c>, <c>json</c>, <c>error-text</c>, <c>error-json</c>, or <c>execution-denied</c>.</summary>
    public string OutputType { get; }

    /// <summary>Provider metadata carried on this tool result, such as a thought signature.</summary>
    public JsonElement? ProviderMetadata { get; private set; }

    /// <summary>Provider options set on this tool result, such as an Amazon Bedrock <c>cachePoint</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions
    {
        get => _providerOptions;
        init => _providerOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _providerOptions;

    /// <summary>Provider options set on the tool output itself rather than on the tool result, such as an OpenAI <c>promptCacheBreakpoint</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? OutputProviderOptions
    {
        get => _outputProviderOptions;
        init => _outputProviderOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _outputProviderOptions;

    internal JsonElement? OutputProviderOptionsElement =>
        Vercel.AI.Operations.OperationJson.ToElement(OutputProviderOptions);

    /// <summary>Provider options of the whole tool message, such as an Amazon Bedrock <c>cachePoint</c> added after all its results.</summary>
    public IReadOnlyDictionary<string, JsonElement>? MessageProviderOptions
    {
        get => _messageProviderOptions;
        init => _messageProviderOptions = value;
    }

    private IReadOnlyDictionary<string, JsonElement>? _messageProviderOptions;

    private static readonly JsonSerializerOptions ContentJsonOptions = new JsonSerializerOptions
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private static Dictionary<string, string> CloneReference(
        IReadOnlyDictionary<string, string> reference
    )
    {
        return reference.ToDictionary(pair => pair.Key, pair => pair.Value);
    }

    private static IReadOnlyDictionary<string, JsonElement>? GetDeprecatedProviderOptions(
        UserContentPart part
    )
    {
        return part switch
        {
            FileUrlContentPart p => p.ProviderOptions,
            ImageUrlContentPart p => p.ProviderOptions,
            FileDataContentPart p => p.ProviderOptions,
            FileIdContentPart p => p.ProviderOptions,
            FileReferenceContentPart p => p.ProviderOptions,
            ImageDataContentPart p => p.ProviderOptions,
            ImageFileIdContentPart p => p.ProviderOptions,
            ImageFileReferenceContentPart p => p.ProviderOptions,
            _ => null,
        };
    }

    private static JsonNode FileIdToJson(
        string? fileId,
        IReadOnlyDictionary<string, string>? fileIds
    )
    {
        return fileIds is null ? JsonValue.Create(fileId)! : ReferenceToJson(fileIds);
    }

    private static JsonObject ReferenceToJson(IReadOnlyDictionary<string, string> reference)
    {
        var json = new JsonObject();
        foreach (var pair in reference)
        {
            json[pair.Key] = pair.Value;
        }

        return json;
    }

    private static Dictionary<string, JsonElement>? CloneProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? options
    )
    {
        return options?.ToDictionary(pair => pair.Key, pair => pair.Value.Clone());
    }

    private static UserContentPart[] Snapshot(IReadOnlyList<UserContentPart> content)
    {
        if (content is null)
        {
            throw new ArgumentNullException(nameof(content));
        }

        var copy = new UserContentPart[content.Count];
        for (var i = 0; i < copy.Length; i++)
        {
            var part = content[i]
                ?? throw new ArgumentException(
                    "Tool content parts cannot be null.",
                    nameof(content)
                );
            if (part is FileContentPart file)
            {
                var options =
                    file.ProviderOptions == null
                        ? null
                        : file.ProviderOptions.ToDictionary(
                            pair => pair.Key,
                            pair => pair.Value.Clone()
                        );
                copy[i] =
                    file.Text != null
                        ? FileContentPart.FromText(
                            file.MediaType,
                            file.Text,
                            file.FileName,
                            options
                        )
                    : file.Base64 != null
                        ? FileContentPart.FromBase64(
                            file.MediaType,
                            file.Base64,
                            file.FileName,
                            options
                        )
                    : file.ProviderReference != null
                        ? FileContentPart.FromProviderReference(
                            file.MediaType,
                            file.ProviderReference.ToDictionary(
                                pair => pair.Key,
                                pair => pair.Value
                            ),
                            file.FileName,
                            options
                        )
                    : new FileContentPart(
                        file.MediaType,
                        file.Url,
                        (byte[]?)file.Data?.Clone(),
                        file.FileName
                    )
                    {
                        ProviderOptions = options,
                    };
            }
            else if (part is TextContentPart)
            {
                copy[i] = part;
            }
            else if (part is FileUrlContentPart fileUrl)
            {
                copy[i] = new FileUrlContentPart(fileUrl.Url, fileUrl.MediaType)
                {
                    ProviderOptions = CloneProviderOptions(fileUrl.ProviderOptions),
                };
            }
            else if (part is ImageUrlContentPart imageUrl)
            {
                copy[i] = new ImageUrlContentPart(imageUrl.Url)
                {
                    ProviderOptions = CloneProviderOptions(imageUrl.ProviderOptions),
                };
            }
            else if (part is FileDataContentPart fileData)
            {
                copy[i] = new FileDataContentPart(
                    fileData.Data,
                    fileData.MediaType,
                    fileData.FileName
                )
                {
                    ProviderOptions = CloneProviderOptions(fileData.ProviderOptions),
                };
            }
            else if (part is FileIdContentPart fileId)
            {
                var clonedProviderOptions = CloneProviderOptions(fileId.ProviderOptions);
                copy[i] = fileId.FileIds is { } fileIds
                    ? new FileIdContentPart(CloneReference(fileIds))
                    {
                        ProviderOptions = clonedProviderOptions,
                    }
                    : new FileIdContentPart(fileId.FileId!)
                    {
                        ProviderOptions = clonedProviderOptions,
                    };
            }
            else if (part is FileReferenceContentPart fileReference)
            {
                copy[i] = new FileReferenceContentPart(
                    CloneReference(fileReference.ProviderReference)
                )
                {
                    ProviderOptions = CloneProviderOptions(fileReference.ProviderOptions),
                };
            }
            else if (part is ImageDataContentPart imageData)
            {
                copy[i] = new ImageDataContentPart(imageData.Data, imageData.MediaType)
                {
                    ProviderOptions = CloneProviderOptions(imageData.ProviderOptions),
                };
            }
            else if (part is ImageFileIdContentPart imageFileId)
            {
                var clonedProviderOptions = CloneProviderOptions(imageFileId.ProviderOptions);
                copy[i] = imageFileId.FileIds is { } imageFileIds
                    ? new ImageFileIdContentPart(CloneReference(imageFileIds))
                    {
                        ProviderOptions = clonedProviderOptions,
                    }
                    : new ImageFileIdContentPart(imageFileId.FileId!)
                    {
                        ProviderOptions = clonedProviderOptions,
                    };
            }
            else if (part is ImageFileReferenceContentPart imageFileReference)
            {
                copy[i] = new ImageFileReferenceContentPart(
                    CloneReference(imageFileReference.ProviderReference)
                )
                {
                    ProviderOptions = CloneProviderOptions(imageFileReference.ProviderOptions),
                };
            }
            else if (part is CustomContentPart custom)
            {
                copy[i] = new CustomContentPart
                {
                    ProviderOptions = custom.ProviderOptions?.ToDictionary(
                        pair => pair.Key,
                        pair => pair.Value.Clone()
                    ),
                };
            }
            else
            {
                throw new ArgumentException(
                    "Tool content parts must be text, file, or custom parts.",
                    nameof(content)
                );
            }
        }

        return copy;
    }

    private static string SerializeContent(IReadOnlyList<UserContentPart> content)
    {
        if (content is null)
        {
            throw new ArgumentNullException(nameof(content));
        }

        var array = new JsonArray();
        foreach (var part in content)
        {
            if (part is TextContentPart text)
            {
                array.Add(new JsonObject { ["type"] = "text", ["text"] = text.Text });
            }
            else if (part is FileContentPart file)
            {
                var data = new JsonObject();
                if (file.ProviderReference != null)
                {
                    var reference = new JsonObject();
                    foreach (var pair in file.ProviderReference)
                    {
                        reference[pair.Key] = pair.Value;
                    }

                    data["type"] = "reference";
                    data["reference"] = reference;
                }
                else if (file.Data != null)
                {
                    data["type"] = "data";
                    data["data"] = Convert.ToBase64String(file.Data);
                }
                else if (file.Base64 != null)
                {
                    data["type"] = "data";
                    data["data"] = file.Base64;
                }
                else if (file.Url != null)
                {
                    data["type"] = "url";
                    data["url"] = file.Url;
                }
                else if (file.Text != null)
                {
                    data["type"] = "text";
                    data["text"] = file.Text;
                }
                else
                {
                    throw new ArgumentException(
                        "A file part needs a URL, data, text, or a provider reference.",
                        nameof(content)
                    );
                }

                var json = new JsonObject
                {
                    ["type"] = "file",
                    ["data"] = data,
                    ["mediaType"] = file.MediaType,
                };
                if (file.FileName != null)
                {
                    json["filename"] = file.FileName;
                }

                array.Add(json);
            }
            else if (part is FileUrlContentPart fileUrl)
            {
                var json = new JsonObject { ["type"] = "file-url", ["url"] = fileUrl.Url };
                if (fileUrl.MediaType != null)
                {
                    json["mediaType"] = fileUrl.MediaType;
                }

                array.Add(json);
            }
            else if (part is ImageUrlContentPart imageUrl)
            {
                array.Add(new JsonObject { ["type"] = "image-url", ["url"] = imageUrl.Url });
            }
            else if (part is FileDataContentPart fileData)
            {
                var json = new JsonObject
                {
                    ["type"] = "file-data",
                    ["data"] = fileData.Data,
                    ["mediaType"] = fileData.MediaType,
                };
                if (fileData.FileName != null)
                {
                    json["filename"] = fileData.FileName;
                }

                array.Add(json);
            }
            else if (part is FileIdContentPart fileId)
            {
                array.Add(
                    new JsonObject
                    {
                        ["type"] = "file-id",
                        ["fileId"] = FileIdToJson(fileId.FileId, fileId.FileIds),
                    }
                );
            }
            else if (part is FileReferenceContentPart fileReference)
            {
                array.Add(
                    new JsonObject
                    {
                        ["type"] = "file-reference",
                        ["providerReference"] = ReferenceToJson(fileReference.ProviderReference),
                    }
                );
            }
            else if (part is ImageDataContentPart imageData)
            {
                array.Add(
                    new JsonObject
                    {
                        ["type"] = "image-data",
                        ["data"] = imageData.Data,
                        ["mediaType"] = imageData.MediaType,
                    }
                );
            }
            else if (part is ImageFileIdContentPart imageFileId)
            {
                array.Add(
                    new JsonObject
                    {
                        ["type"] = "image-file-id",
                        ["fileId"] = FileIdToJson(imageFileId.FileId, imageFileId.FileIds),
                    }
                );
            }
            else if (part is ImageFileReferenceContentPart imageFileReference)
            {
                array.Add(
                    new JsonObject
                    {
                        ["type"] = "image-file-reference",
                        ["providerReference"] = ReferenceToJson(
                            imageFileReference.ProviderReference
                        ),
                    }
                );
            }
            else if (part is CustomContentPart custom)
            {
                var json = new JsonObject { ["type"] = "custom" };
                if (custom.ProviderOptions != null)
                {
                    var options = new JsonObject();
                    foreach (var pair in custom.ProviderOptions)
                    {
                        options[pair.Key] = pair.Value.ToNode();
                    }

                    json["providerOptions"] = options;
                }

                array.Add(json);
            }
            else
            {
                throw new ArgumentException(
                    "Tool content parts must be text, file, or custom parts.",
                    nameof(content)
                );
            }

            if (GetDeprecatedProviderOptions(part) is { } deprecatedOptions)
            {
                var options = new JsonObject();
                foreach (var pair in deprecatedOptions)
                {
                    options[pair.Key] = pair.Value.ToNode();
                }

                array[array.Count - 1]!["providerOptions"] = options;
            }
        }

        return array.StringifyJson(ContentJsonOptions);
    }

    private static bool IsJson(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        try
        {
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
            using var document = JsonStrings.ParseDocument(value!);
#pragma warning restore RS0030
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}

/// <summary>Settings for one language-model call. Property names follow the V4 call options.</summary>
public sealed class LanguageModelCallOptions
{
    /// <summary>Prompt messages.</summary>
    public IReadOnlyList<ModelMessage> Prompt { get; set; } = Array.Empty<ModelMessage>();

    /// <summary>Maximum tokens to generate. Maps to <c>maxOutputTokens</c>.</summary>
    public int? MaxOutputTokens { get; set; }

    /// <summary>Sampling temperature.</summary>
    public double? Temperature { get; set; }

    /// <summary>Nucleus sampling.</summary>
    public double? TopP { get; set; }

    /// <summary>Top-k sampling.</summary>
    public double? TopK { get; set; }

    /// <summary>Presence penalty.</summary>
    public double? PresencePenalty { get; set; }

    /// <summary>Frequency penalty.</summary>
    public double? FrequencyPenalty { get; set; }

    /// <summary>Stop sequences.</summary>
    public IReadOnlyList<string>? StopSequences { get; set; }

    /// <summary>Random seed.</summary>
    public int? Seed { get; set; }

    /// <summary>Asks for a JSON response without a schema. Maps to <c>responseFormat: { type: 'json' }</c> with no schema. Providers send <c>json_object</c> or the matching format. Ignored when <see cref="JsonSchema"/> is set.</summary>
    public bool JsonResponse { get; set; }

    /// <summary>JSON schema when structured output is requested.</summary>
    public JsonElement? JsonSchema { get; set; }

    /// <summary>Schema name sent to providers that require one.</summary>
    public string? JsonSchemaName { get; set; }

    /// <summary>Response format description. Maps to <c>responseFormat.description</c>.</summary>
    public string? JsonSchemaDescription { get; set; }

    /// <summary>Tools the model may call.</summary>
    public IReadOnlyList<LanguageModelTool>? Tools { get; set; }

    /// <summary>Tool selection mode.</summary>
    public ToolChoice? ToolChoice { get; set; }

    /// <summary>Extra HTTP headers for this call.</summary>
    public IReadOnlyDictionary<string, string?>? Headers { get; set; }

    /// <summary>Provider-specific options, keyed by provider name.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }

    /// <summary>
    /// Reasoning effort for providers that accept it: <c>none</c>, <c>minimal</c>, <c>low</c>, <c>medium</c>, <c>high</c>, <c>xhigh</c>, or <c>max</c>.
    /// </summary>
    public string? Reasoning { get; set; }

    /// <summary>When true, the stream includes one raw provider chunk for each event.</summary>
    public bool IncludeRawChunks { get; set; }

    /// <summary>
    /// Aborts when the call is aborted. It carries the reason, for example a <see cref="Vercel.AI.Util.TimeoutError"/> for an expired timeout.
    /// Set only when the call has a timeout or a <see cref="StreamTextOptions.AbortSignal"/>. The <see cref="CancellationToken"/> of the call is cancelled at the same time. Maps to <c>abortSignal</c>.
    /// </summary>
    public Vercel.AI.Util.AbortSignal? AbortSignal { get; set; }

    /// <summary>Copies the options, so a provider can adjust them without changing the caller's object.</summary>
    internal LanguageModelCallOptions Copy()
    {
        return (LanguageModelCallOptions)MemberwiseClone();
    }
}

/// <summary>Result of <see cref="ILanguageModel.DoGenerateAsync"/>.</summary>
public sealed class LanguageModelGenerateResult
{
    /// <summary>Creates a generate result.</summary>
    public LanguageModelGenerateResult(
        IReadOnlyList<GeneratedContent> content,
        FinishReason finishReason,
        LanguageModelUsage usage,
        string? rawFinishReason = null,
        IReadOnlyList<CallWarning>? warnings = null,
        string? responseId = null,
        JsonElement? providerMetadata = null,
        string? rawResponse = null,
        string? responseModelId = null,
        DateTimeOffset? responseTimestamp = null,
        IReadOnlyDictionary<string, string>? responseHeaders = null,
        string? structuredOutputText = null,
        LanguageModelStreamRequest? request = null
    )
    {
        Content = content ?? Array.Empty<GeneratedContent>();
        Request = request;
        StructuredOutputText = structuredOutputText;
        FinishReason = finishReason;
        Usage = usage ?? LanguageModelUsage.Empty;
        RawFinishReason = rawFinishReason;
        Warnings = warnings ?? Array.Empty<CallWarning>();
        ResponseId = responseId;
        ProviderMetadata = providerMetadata;
        RawResponse = rawResponse;
        ResponseModelId = responseModelId;
        ResponseTimestamp = responseTimestamp;
        ResponseHeaders = responseHeaders ?? new Dictionary<string, string>();
    }

    /// <summary>Generated content parts.</summary>
    public IReadOnlyList<GeneratedContent> Content { get; }

    /// <summary>
    /// Text to parse for structured JSON output when it differs from the concatenation of all text parts in
    /// <see cref="Content"/>, such as drafts followed by a final answer. It does not replace or remove any content.
    /// When null, consumers concatenate all text parts. An empty string is an explicit selection and does not fall
    /// back to the text parts. Maps to <c>structuredOutputText</c>.
    /// </summary>
    public string? StructuredOutputText { get; }

    internal LanguageModelGenerateResult WithRedactRawResponse(
        Func<JsonElement, JsonElement>? redactRawResponse
    )
    {
        var result = WithContent(Content);
        result.RedactRawResponse = redactRawResponse;
        return result;
    }

    // A copy that hides credentials from telemetry: the request body and the raw response go through their provider-owned views.
    internal LanguageModelGenerateResult WithRedactedTelemetry()
    {
        var copy = (LanguageModelGenerateResult)MemberwiseClone();
        if (Request?.RedactBody != null)
        {
            copy.Request = new LanguageModelStreamRequest(Request.RedactTelemetryBody())
            {
                Url = Request.Url,
            };
        }

        if (RedactRawResponse != null)
        {
            copy.RawResponse = RedactTelemetryRawResponse()?.GetRawText();
            copy.RedactRawResponse = null;
        }

        return copy;
    }

    // Sets what the HTTP response added around the parsed result.
    internal LanguageModelGenerateResult WithResponse(
        string rawResponse,
        IReadOnlyDictionary<string, string> responseHeaders
    )
    {
        var copy = (LanguageModelGenerateResult)MemberwiseClone();
        copy.RawResponse = rawResponse;
        copy.ResponseHeaders = responseHeaders;
        return copy;
    }

    internal LanguageModelGenerateResult WithRequest(LanguageModelStreamRequest? request)
    {
        return new LanguageModelGenerateResult(
            Content,
            FinishReason,
            Usage,
            RawFinishReason,
            Warnings,
            ResponseId,
            ProviderMetadata,
            RawResponse,
            ResponseModelId,
            ResponseTimestamp,
            ResponseHeaders,
            StructuredOutputText,
            request
        )
        {
            RedactRawResponse = RedactRawResponse,
        };
    }

    internal LanguageModelGenerateResult WithWarnings(IReadOnlyList<CallWarning> warnings)
    {
        return new LanguageModelGenerateResult(
            Content,
            FinishReason,
            Usage,
            RawFinishReason,
            warnings,
            ResponseId,
            ProviderMetadata,
            RawResponse,
            ResponseModelId,
            ResponseTimestamp,
            ResponseHeaders,
            StructuredOutputText,
            Request
        )
        {
            RedactRawResponse = RedactRawResponse,
        };
    }

    internal LanguageModelGenerateResult WithContent(IReadOnlyList<GeneratedContent> content)
    {
        return new LanguageModelGenerateResult(
            content,
            FinishReason,
            Usage,
            RawFinishReason,
            Warnings,
            ResponseId,
            ProviderMetadata,
            RawResponse,
            ResponseModelId,
            ResponseTimestamp,
            ResponseHeaders,
            StructuredOutputText,
            Request
        )
        {
            RedactRawResponse = RedactRawResponse,
        };
    }

    /// <summary>Request info, when the model reports it. Maps to the <c>request</c> field of <c>doGenerate</c>.</summary>
    public LanguageModelStreamRequest? Request { get; private set; }

    /// <summary>Normalized finish reason.</summary>
    public FinishReason FinishReason { get; }

    /// <summary>Provider finish reason, when it differs from <see cref="FinishReason"/>.</summary>
    public string? RawFinishReason { get; }

    /// <summary>Token usage.</summary>
    public LanguageModelUsage Usage { get; }

    /// <summary>Call warnings.</summary>
    public IReadOnlyList<CallWarning> Warnings { get; }

    /// <summary>Provider response id.</summary>
    public string? ResponseId { get; }

    /// <summary>Provider metadata for this call, keyed by provider name.</summary>
    public JsonElement? ProviderMetadata { get; }

    /// <summary>Raw provider response body, when the model captured it.</summary>
    public string? RawResponse { get; private set; }

    /// <summary>Provider-owned telemetry view of <see cref="RawResponse"/>, which hides credentials. Maps to the annotation of <c>withTelemetryRedaction</c> on the response body.</summary>
    public Func<JsonElement, JsonElement>? RedactRawResponse { get; private set; }

    /// <summary>
    /// Applies <see cref="RedactRawResponse"/> to <see cref="RawResponse"/> for telemetry, leaving <see cref="RawResponse"/> unchanged. Returns null when there is no JSON
    /// body or the redactor throws. Maps to <c>redactTelemetryValue</c>.
    /// </summary>
    public JsonElement? RedactTelemetryRawResponse()
    {
        if (string.IsNullOrWhiteSpace(RawResponse))
        {
            return null;
        }

        try
        {
#pragma warning disable RS0030 // Text that was already parsed and checked.
            using var document = JsonStrings.ParseDocument(RawResponse);
#pragma warning restore RS0030
            return ProviderUtils.TelemetryRedaction.RedactTelemetryValue(
                document.RootElement.Clone(),
                RedactRawResponse
            );
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Model id reported by the provider.</summary>
    public string? ResponseModelId { get; }

    /// <summary>Provider timestamp for the response.</summary>
    public DateTimeOffset? ResponseTimestamp { get; }

    /// <summary>HTTP response headers.</summary>
    public IReadOnlyDictionary<string, string> ResponseHeaders { get; private set; }

    /// <summary>Concatenated text parts.</summary>
    public string Text
    {
        get
        {
            var parts = new List<string>();
            foreach (var part in Content)
            {
                if (part is GeneratedText text)
                {
                    parts.Add(text.Text);
                }
            }

            return string.Concat(parts);
        }
    }
}

/// <summary>One part of a language-model stream.</summary>
public abstract class LanguageModelStreamPart
{
    /// <summary>Creates a stream part.</summary>
    protected LanguageModelStreamPart(string type)
    {
        Type = type;
    }

    /// <summary>Part type.</summary>
    public string Type { get; }

    /// <summary>
    /// The provider chunk this part was parsed from, with every field the typed part does not model.
    /// It is set only by providers that pass chunks through unchanged, such as the Gateway.
    /// </summary>
    public JsonElement? Chunk { get; internal set; }
}

/// <summary>
/// A part whose type the SDK does not know. Upstream passes such a chunk through, so its fields are in
/// <see cref="LanguageModelStreamPart.Chunk"/>.
/// </summary>
internal sealed class UnknownStreamPart(string type) : LanguageModelStreamPart(type);

/// <summary>
/// A file in a model stream. The data is inline bytes or a URL the SDK downloads before it emits the file. Maps to the <c>file</c> stream part.
/// </summary>
public sealed class FileStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a file part with inline bytes.</summary>
    public FileStreamPart(byte[] data, string mediaType, JsonElement? providerMetadata = null)
        : base("file")
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        MediaType = mediaType ?? throw new ArgumentNullException(nameof(mediaType));
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Creates a file part that points at a URL.</summary>
    public FileStreamPart(Uri url, string mediaType, JsonElement? providerMetadata = null)
        : base("file")
    {
        Url = url ?? throw new ArgumentNullException(nameof(url));
        MediaType = mediaType ?? throw new ArgumentNullException(nameof(mediaType));
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Inline bytes, or null when the file is a URL.</summary>
    public byte[]? Data { get; }

    /// <summary>File URL, or null when the bytes are inline.</summary>
    public Uri? Url { get; }

    /// <summary>IANA media type.</summary>
    public string MediaType { get; }

    /// <summary>Provider metadata.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>
/// A file the model produced as part of its reasoning, in a model stream. The data is inline bytes or a URL the SDK downloads
/// before it emits the file. Maps to the <c>reasoning-file</c> stream part.
/// </summary>
public sealed class ReasoningFileStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a reasoning-file part with inline bytes.</summary>
    public ReasoningFileStreamPart(
        byte[] data,
        string mediaType,
        JsonElement? providerMetadata = null
    )
        : base("reasoning-file")
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        MediaType = mediaType ?? throw new ArgumentNullException(nameof(mediaType));
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Creates a reasoning-file part that points at a URL.</summary>
    public ReasoningFileStreamPart(Uri url, string mediaType, JsonElement? providerMetadata = null)
        : base("reasoning-file")
    {
        Url = url ?? throw new ArgumentNullException(nameof(url));
        MediaType = mediaType ?? throw new ArgumentNullException(nameof(mediaType));
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Inline bytes, or null when the file is a URL.</summary>
    public byte[]? Data { get; }

    /// <summary>File URL, or null when the bytes are inline.</summary>
    public Uri? Url { get; }

    /// <summary>IANA media type.</summary>
    public string MediaType { get; }

    /// <summary>Provider metadata.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>A text delta.</summary>
public sealed class TextDeltaStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a text delta.</summary>
    public TextDeltaStreamPart(string id, string delta, JsonElement? providerMetadata = null)
        : base("text-delta")
    {
        Id = id;
        Delta = delta ?? string.Empty;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Text block id.</summary>
    public string Id { get; }

    /// <summary>Text fragment.</summary>
    public string Delta { get; }

    /// <summary>Provider metadata for this delta.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>A reasoning delta.</summary>
public sealed class ReasoningDeltaStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a reasoning delta.</summary>
    public ReasoningDeltaStreamPart(string id, string delta, JsonElement? providerMetadata = null)
        : base("reasoning-delta")
    {
        Id = id;
        Delta = delta ?? string.Empty;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Reasoning block id.</summary>
    public string Id { get; }

    /// <summary>Reasoning fragment.</summary>
    public string Delta { get; }

    /// <summary>Provider metadata for this fragment, such as a reasoning signature.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>A completed tool call.</summary>
public sealed class ToolCallStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a tool-call part.</summary>
    public ToolCallStreamPart(
        string toolCallId,
        string toolName,
        string argumentsJson,
        JsonElement? providerMetadata = null
    )
        : base("tool-call")
    {
        ToolCallId = toolCallId;
        ToolName = toolName;
        ArgumentsJson = argumentsJson ?? "{}";
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Tool call id.</summary>
    public string ToolCallId { get; }

    /// <summary>Tool name.</summary>
    public string ToolName { get; }

    /// <summary>JSON arguments.</summary>
    public string ArgumentsJson { get; }

    /// <summary>Provider metadata for this call.</summary>
    public JsonElement? ProviderMetadata { get; }

    /// <summary>True when the provider executed the tool, so the caller has nothing to run.</summary>
    public bool ProviderExecuted { get; init; }

    /// <summary>True when the tool is not known up front, such as a provider-executed MCP tool. Maps to the call's <c>dynamic</c>.</summary>
    public bool Dynamic { get; init; }
}

/// <summary>A request to approve a tool call.</summary>
public sealed class ToolApprovalRequestStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a tool-approval-request part.</summary>
    public ToolApprovalRequestStreamPart(string approvalId, string toolCallId)
        : base("tool-approval-request")
    {
        ApprovalId = approvalId ?? throw new ArgumentNullException(nameof(approvalId));
        ToolCallId = toolCallId ?? throw new ArgumentNullException(nameof(toolCallId));
    }

    /// <summary>Approval id the response must carry.</summary>
    public string ApprovalId { get; }

    /// <summary>Id of the tool call that needs approval.</summary>
    public string ToolCallId { get; }

    /// <summary>Provider metadata of the request, keyed by provider name.</summary>
    public JsonElement? ProviderMetadata { get; init; }
}

/// <summary>Marks the start of streamed tool input.</summary>
public sealed class ToolInputStartStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a tool-input-start part.</summary>
    public ToolInputStartStreamPart(
        string id,
        string toolName,
        JsonElement? providerMetadata = null,
        bool? providerExecuted = null,
        bool? dynamic = null,
        string? title = null,
        ToolInputEncoding? inputEncoding = null
    )
        : base("tool-input-start")
    {
        Id = id ?? string.Empty;
        ToolName = toolName ?? string.Empty;
        InputEncoding = inputEncoding;
        ProviderMetadata = providerMetadata;
        ProviderExecuted = providerExecuted;
        Dynamic = dynamic;
        Title = title;
    }

    /// <summary>Tool call id.</summary>
    public string Id { get; }

    /// <summary>Tool name.</summary>
    public string ToolName { get; }

    /// <summary>Provider metadata for this tool input.</summary>
    public JsonElement? ProviderMetadata { get; }

    /// <summary>True when the provider executes the tool.</summary>
    public bool? ProviderExecuted { get; }

    /// <summary>True for a tool the caller did not declare.</summary>
    public bool? Dynamic { get; }

    /// <summary>Optional tool title.</summary>
    public string? Title { get; }

    /// <summary>
    /// Encoding of the input deltas. Defaults to JSON when <see langword="null"/>. Text deltas concatenate
    /// to a raw string. The final tool call input must still be JSON-encoded, whatever the delta encoding.
    /// </summary>
    public ToolInputEncoding? InputEncoding { get; }
}

/// <summary>Encoding of the deltas that follow a tool-input-start part.</summary>
public enum ToolInputEncoding
{
    /// <summary>The deltas concatenate to JSON text.</summary>
    Json,

    /// <summary>The deltas concatenate to a raw string, such as OpenAI custom-tool code or HTML.</summary>
    Text,
}

/// <summary>A streamed tool-argument fragment.</summary>
public sealed class ToolInputDeltaStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a tool-input-delta part.</summary>
    public ToolInputDeltaStreamPart(string id, string delta, JsonElement? providerMetadata = null)
        : base("tool-input-delta")
    {
        Id = id ?? string.Empty;
        Delta = delta ?? string.Empty;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Tool call id.</summary>
    public string Id { get; }

    /// <summary>JSON fragment.</summary>
    public string Delta { get; }

    /// <summary>Provider metadata for this fragment.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>Marks the end of streamed tool input.</summary>
public sealed class ToolInputEndStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a tool-input-end part.</summary>
    public ToolInputEndStreamPart(string id, JsonElement? providerMetadata = null)
        : base("tool-input-end")
    {
        Id = id ?? string.Empty;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Tool call id.</summary>
    public string Id { get; }

    /// <summary>Provider metadata for this tool input.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>A tool result the provider reported.</summary>
public sealed class ToolResultStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a tool-result part.</summary>
    public ToolResultStreamPart(string toolCallId, string toolName, JsonElement result)
        : base("tool-result")
    {
        ToolCallId = toolCallId ?? string.Empty;
        ToolName = toolName ?? string.Empty;
        Result = result;
    }

    /// <summary>Matching tool call id.</summary>
    public string ToolCallId { get; }

    /// <summary>Tool name.</summary>
    public string ToolName { get; }

    /// <summary>Result value.</summary>
    public JsonElement Result { get; }

    /// <summary>Whether the tool failed. <see cref="Result"/> then holds the error.</summary>
    public bool IsError { get; init; }

    /// <summary>Provider metadata for this result, keyed by provider name.</summary>
    public JsonElement? ProviderMetadata { get; init; }

    /// <summary>True when the result is preliminary: the provider-executed tool streams it before its final result, such as a partial image.</summary>
    public bool? Preliminary { get; init; }

    /// <summary>Whether the tool is not known to the caller, like an MCP tool. Maps to <c>dynamic</c>.</summary>
    public bool? Dynamic { get; init; }
}

/// <summary>A cited URL.</summary>
public sealed class SourceStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a source part.</summary>
    public SourceStreamPart(
        string id,
        string url,
        string? title,
        JsonElement? providerMetadata = null
    )
        : base("source")
    {
        Id = id;
        Url = url;
        Title = title;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Source id.</summary>
    public string Id { get; }

    /// <summary>Source URL.</summary>
    public string Url { get; }

    /// <summary>Optional title.</summary>
    public string? Title { get; }

    /// <summary>Provider-specific source metadata.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>A retrieved document, such as a file a search tool returned.</summary>
public sealed class DocumentSourceStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a document source part.</summary>
    public DocumentSourceStreamPart(
        string id,
        string mediaType,
        string title,
        string? filename = null,
        JsonElement? providerMetadata = null
    )
        : base("source")
    {
        Id = id;
        MediaType = mediaType;
        Title = title;
        Filename = filename;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Source id.</summary>
    public string Id { get; }

    /// <summary>IANA media type of the document.</summary>
    public string MediaType { get; }

    /// <summary>Document title.</summary>
    public string Title { get; }

    /// <summary>Optional file name.</summary>
    public string? Filename { get; }

    /// <summary>Provider-specific source metadata.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>The stream finished.</summary>
public sealed class FinishStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a finish part.</summary>
    public FinishStreamPart(
        FinishReason finishReason,
        LanguageModelUsage usage,
        string? rawFinishReason = null,
        JsonElement? providerMetadata = null
    )
        : base("finish")
    {
        FinishReason = finishReason;
        Usage = usage ?? LanguageModelUsage.Empty;
        RawFinishReason = rawFinishReason;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Finish reason.</summary>
    public FinishReason FinishReason { get; }

    /// <summary>Usage reported with the finish part.</summary>
    public LanguageModelUsage Usage { get; }

    /// <summary>Provider finish reason.</summary>
    public string? RawFinishReason { get; }

    /// <summary>Provider metadata reported with the finish event.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>A stream error from the provider.</summary>
public sealed class ErrorStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates an error part.</summary>
    public ErrorStreamPart(string message)
        : base("error")
    {
        Message = message ?? "Unknown provider error.";
    }

    /// <summary>Creates an error part that carries the provider's structured error.</summary>
    public ErrorStreamPart(ProviderStreamError error)
        : base("error")
    {
        Error = error ?? throw new ArgumentNullException(nameof(error));
        Message = error.Message;
    }

    /// <summary>Creates an error part that carries the error object itself (upstream <c>error: unknown</c>).</summary>
    public ErrorStreamPart(Exception exception)
        : base("error")
    {
        Exception = exception ?? throw new ArgumentNullException(nameof(exception));
        Message = exception.Message;
    }

    /// <summary>Error message.</summary>
    public string Message { get; }

    /// <summary>The error object, such as an <see cref="Provider.ApiException"/> or a <see cref="ProviderUtils.TypeValidationException"/>. Null when the provider reported a message or a <see cref="Error"/>.</summary>
    public Exception? Exception { get; }

    /// <summary>
    /// The provider's structured error (<c>type</c>, <c>code</c>, status, retry flag, and the original <c>data</c>).
    /// Null when the provider reported only a message.
    /// </summary>
    public ProviderStreamError? Error { get; }
}

/// <summary>Marks the start of a stream and carries call warnings.</summary>
public sealed class StreamStartStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a stream-start part.</summary>
    public StreamStartStreamPart(IReadOnlyList<CallWarning>? warnings)
        : base("stream-start")
    {
        Warnings = warnings ?? Array.Empty<CallWarning>();
    }

    /// <summary>Warnings discovered while preparing the request.</summary>
    public IReadOnlyList<CallWarning> Warnings { get; }
}

/// <summary>Marks the start of one text block.</summary>
public sealed class TextStartStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a text-start part.</summary>
    public TextStartStreamPart(string id, JsonElement? providerMetadata = null)
        : base("text-start")
    {
        Id = id ?? string.Empty;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Text block id.</summary>
    public string Id { get; }

    /// <summary>Provider metadata for this block.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>Marks the end of one text block.</summary>
public sealed class TextEndStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a text-end part.</summary>
    public TextEndStreamPart(
        string id,
        IReadOnlyList<Citation>? citations = null,
        JsonElement? providerMetadata = null
    )
        : base("text-end")
    {
        Id = id ?? string.Empty;
        Citations = citations;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Text block id.</summary>
    public string Id { get; }

    /// <summary>References supporting the text block with this id, or null when there are none.</summary>
    public IReadOnlyList<Citation>? Citations { get; }

    /// <summary>Provider metadata for this block.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>Marks the start of one reasoning block.</summary>
public sealed class ReasoningStartStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a reasoning-start part.</summary>
    public ReasoningStartStreamPart(string id, JsonElement? providerMetadata = null)
        : base("reasoning-start")
    {
        Id = id ?? string.Empty;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Reasoning block id.</summary>
    public string Id { get; }

    /// <summary>Provider metadata for this block.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>Marks the end of one reasoning block.</summary>
public sealed class ReasoningEndStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a reasoning-end part.</summary>
    public ReasoningEndStreamPart(string id)
        : this(id, null) { }

    /// <summary>Creates a reasoning-end part that carries provider metadata.</summary>
    public ReasoningEndStreamPart(string id, JsonElement? providerMetadata)
        : base("reasoning-end")
    {
        Id = id ?? string.Empty;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Reasoning block id.</summary>
    public string Id { get; }

    /// <summary>Provider metadata for this block, such as encrypted reasoning content.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>Identifies the provider response.</summary>
public sealed class ResponseMetadataStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a response-metadata part.</summary>
    public ResponseMetadataStreamPart(string? id, string? modelId, DateTimeOffset? timestamp)
        : base("response-metadata")
    {
        Id = id;
        ModelId = modelId;
        Timestamp = timestamp;
    }

    /// <summary>Provider response id.</summary>
    public string? Id { get; }

    /// <summary>Provider model id.</summary>
    public string? ModelId { get; }

    /// <summary>Provider timestamp.</summary>
    public DateTimeOffset? Timestamp { get; }
}

/// <summary>One raw provider stream event.</summary>
public sealed class RawStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a raw part.</summary>
    public RawStreamPart(string rawJson)
        : base("raw")
    {
        RawJson = rawJson ?? string.Empty;
    }

    /// <summary>Raw event JSON.</summary>
    public string RawJson { get; }
}

/// <summary>A provider-specific part, identified by <see cref="Kind"/>.</summary>
public sealed class CustomStreamPart : LanguageModelStreamPart
{
    /// <summary>Creates a custom part.</summary>
    public CustomStreamPart(string kind, JsonElement? providerMetadata = null)
        : base("custom")
    {
        Kind = kind ?? throw new ArgumentNullException(nameof(kind));
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Provider-scoped kind, such as <c>anthropic.message_start</c>.</summary>
    public string Kind { get; }

    /// <summary>Provider metadata for this part, keyed by provider name.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>
/// Language model specification V4. <c>doGenerate</c> is <see cref="DoGenerateAsync"/> and
/// <c>doStream</c> is <see cref="DoStreamAsync"/>.
/// </summary>
public interface ILanguageModel
{
    /// <summary>Always <c>V4</c>.</summary>
    string SpecificationVersion { get; }

    /// <summary>Provider id, such as <c>openai</c>.</summary>
    string Provider { get; }

    /// <summary>Model id.</summary>
    string ModelId { get; }

    /// <summary>
    /// URLs the model can read itself, keyed by media type pattern (such as <c>image/*</c>). Each value is a regular expression that a URL
    /// must match. Prompt file URLs that match are passed through. All others are downloaded before the call. Maps to <c>supportedUrls</c>.
    /// </summary>
    IReadOnlyDictionary<string, string> SupportedUrls { get; }

    /// <summary>Generates a complete result.</summary>
    Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    );

    /// <summary>Streams partial results. The result carries the stream with the request and response info.</summary>
    Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    );
}

/// <summary>Request info for a stream call. Maps to the <c>request</c> field of <c>doStream</c>.</summary>
public sealed class LanguageModelStreamRequest
{
    /// <summary>Creates request info.</summary>
    public LanguageModelStreamRequest(JsonElement? body = null)
    {
        Body = body;
    }

    /// <summary>Creates request info from the JSON text that was sent.</summary>
    public static LanguageModelStreamRequest FromJson(string json)
    {
#pragma warning disable RS0030 // JSON the SDK wrote.
        using var document = JsonStrings.ParseDocument(json);
#pragma warning restore RS0030
        return new LanguageModelStreamRequest(document.RootElement.Clone());
    }

    /// <summary>Request body sent to the provider, for debugging.</summary>
    public JsonElement? Body { get; }

    /// <summary>URL the request was sent to. Telemetry events carry only its origin. Maps to <c>request.url</c>.</summary>
    public string? Url { get; init; }

    /// <summary>Provider-owned telemetry view of <see cref="Body"/>, which hides credentials. Maps to the annotation of <c>withTelemetryRedaction</c> on the request body.</summary>
    public Func<JsonElement, JsonElement>? RedactBody { get; init; }

    /// <summary>
    /// Applies <see cref="RedactBody"/> to <see cref="Body"/> for telemetry, leaving <see cref="Body"/> unchanged. Returns null when there is no body or the redactor throws.
    /// Maps to <c>redactTelemetryValue</c>.
    /// </summary>
    public JsonElement? RedactTelemetryBody() =>
        Body is { } body
            ? ProviderUtils.TelemetryRedaction.RedactTelemetryValue(body, RedactBody)
            : null;
}

/// <summary>Response info for a stream call. Maps to the <c>response</c> field of <c>doStream</c>.</summary>
public sealed class LanguageModelStreamResponse
{
    /// <summary>Creates response info.</summary>
    public LanguageModelStreamResponse(IReadOnlyDictionary<string, string>? headers = null)
    {
        Headers = headers ?? new Dictionary<string, string>();
    }

    /// <summary>HTTP response headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }
}

/// <summary>
/// What <see cref="ILanguageModel.DoStreamAsync"/> returns: the stream plus the request and response info.
/// Maps to the <c>{ stream, request, response }</c> object returned by <c>doStream</c>.
/// Enumerating the result enumerates <see cref="Stream"/>.
/// A provider opens the HTTP response in <c>DoStreamAsync</c>. Dispose the result to release that response when you stop without enumerating the stream, or while you enumerate it.
/// Disposing is safe to repeat, and it does nothing after the stream has ended.
/// </summary>
public sealed class LanguageModelStreamResult
    : IAsyncEnumerable<LanguageModelStreamPart>,
        IAsyncDisposable,
        IDisposable
{
    private IDisposable? _resource;
    private IAsyncEnumerable<LanguageModelStreamPart> _stream;

    // Set on a telemetry view: stream replacements and disposal are forwarded to the original result.
    private LanguageModelStreamResult? _origin;

    /// <summary>Creates a stream result.</summary>
    /// <param name="stream">The stream parts.</param>
    /// <param name="request">Request info.</param>
    /// <param name="response">Response info.</param>
    /// <param name="resource">A resource the provider opened for the stream, such as the HTTP response. The result disposes it once.</param>
    public LanguageModelStreamResult(
        IAsyncEnumerable<LanguageModelStreamPart> stream,
        LanguageModelStreamRequest? request = null,
        LanguageModelStreamResponse? response = null,
        IDisposable? resource = null
    )
    {
        _stream = stream ?? throw new ArgumentNullException(nameof(stream));
        Request = request;
        Response = response;
        _resource = resource;
    }

    /// <summary>The stream parts.</summary>
    public IAsyncEnumerable<LanguageModelStreamPart> Stream
    {
        get => _origin != null ? _origin.Stream : _stream;
        // Instrumentation replaces the stream with a tapped one. Maps to the writable <c>result.stream</c> upstream.
        internal set
        {
            if (_origin != null)
            {
                _origin.Stream = value;
            }
            else
            {
                _stream = value;
            }
        }
    }

    /// <summary>
    /// A telemetry view of this result with another request. It reads and replaces the stream of this result and disposes it too.
    /// Maps to <c>replaceProperties</c> in <c>redact-telemetry-credentials.ts</c>.
    /// </summary>
    internal LanguageModelStreamResult WithTelemetryRequest(LanguageModelStreamRequest? request) =>
        new(_stream, request, Response) { _origin = this };

    /// <summary>Request info, when the model reports it.</summary>
    public LanguageModelStreamRequest? Request { get; }

    /// <summary>Response info, when the model reports it.</summary>
    public LanguageModelStreamResponse? Response { get; }

    /// <inheritdoc />
    public IAsyncEnumerator<LanguageModelStreamPart> GetAsyncEnumerator(
        CancellationToken cancellationToken = default
    )
    {
        return Stream.GetAsyncEnumerator(cancellationToken);
    }

    /// <summary>
    /// Configures how awaits on the stream parts run. This instance method keeps <c>await foreach (var part in result.ConfigureAwait(false))</c>
    /// unambiguous, because the result is both an async enumerable and an async disposable.
    /// </summary>
    public System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable<LanguageModelStreamPart> ConfigureAwait(
        bool continueOnCapturedContext
    )
    {
        return Stream.ConfigureAwait(continueOnCapturedContext);
    }

    /// <summary>Releases the resource the provider opened for this stream. Safe to call more than once.</summary>
    public void Dispose()
    {
        _origin?.Dispose();
        Interlocked.Exchange(ref _resource, null)?.Dispose();
    }

    /// <summary>Releases the resource the provider opened for this stream. Safe to call more than once.</summary>
    public ValueTask DisposeAsync()
    {
        Dispose();
        return default;
    }
}

/// <summary>Maps provider finish-reason strings onto <see cref="FinishReason"/>.</summary>
public static class FinishReasons
{
    /// <summary>Maps a provider finish reason.</summary>
    public static FinishReason Parse(string? raw)
    {
        if (raw == null || raw.Length == 0)
        {
            return FinishReason.Other;
        }

        switch (raw.ToUpperInvariant())
        {
            case "STOP":
            case "END_TURN":
            case "STOP_SEQUENCE":
            case "COMPLETE":
            case "COMPLETED":
                return FinishReason.Stop;
            case "LENGTH":
            case "MAX_TOKENS":
            case "MAX_OUTPUT_TOKENS":
                return FinishReason.Length;
            case "CONTENT_FILTER":
            case "CONTENT-FILTER":
            case "SAFETY":
            case "RECITATION":
                return FinishReason.ContentFilter;
            case "TOOL_CALLS":
            case "TOOL-CALLS":
            case "TOOL_USE":
            case "FUNCTION_CALL":
                return FinishReason.ToolCalls;
            case "ERROR":
                return FinishReason.Error;
            default:
                return FinishReason.Other;
        }
    }
}
