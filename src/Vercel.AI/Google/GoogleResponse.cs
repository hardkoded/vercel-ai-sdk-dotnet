// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>Parses a Gemini generateContent response.</summary>
public static class GoogleResponse
{
    /// <summary>Parses one generateContent JSON document.</summary>
    public static LanguageModelGenerateResult Parse(JsonElement root, GoogleParseContext context)
    {
        context ??= new GoogleParseContext();
        ValidateCandidateMetadata(root);
        var content = new List<GeneratedContent>();
        var candidate = First(root, "candidates");
        string? finish = null;
        string? finishMessage = null;
        JsonElement? grounding = null;
        JsonElement? urlContext = null;
        JsonElement? safety = null;
        if (candidate is { } candidateElement)
        {
            finish = GoogleJson.String(candidateElement, "finishReason");
            finishMessage = GoogleJson.String(candidateElement, "finishMessage");
            if (
                candidateElement.TryGetProperty("groundingMetadata", out var groundingValue)
                && groundingValue.ValueKind != JsonValueKind.Null
            )
            {
                grounding = groundingValue;
            }

            if (candidateElement.TryGetProperty("urlContextMetadata", out var urlValue))
            {
                urlContext = urlValue;
            }

            if (candidateElement.TryGetProperty("safetyRatings", out var safetyValue))
            {
                safety = safetyValue;
            }

            if (
                candidateElement.TryGetProperty("content", out var body)
                && body.TryGetProperty("parts", out var parts)
                && parts.ValueKind == JsonValueKind.Array
            )
            {
                string? codeId = null;
                foreach (var part in parts.EnumerateArray())
                {
                    AppendPart(content, part, context, ref codeId);
                }
            }
        }

        if (grounding != null)
        {
            foreach (var source in Sources(grounding.Value, context))
            {
                content.Add(source);
            }
        }

        var block = root.TryGetProperty("promptFeedback", out var feedback)
            ? GoogleJson.String(feedback, "blockReason")
            : null;
        var confirmed = GoogleFinishReason.IsConfirmedPromptBlock(block);
        var blocked = finish == null && confirmed;
        var raw = finish ?? (confirmed ? block : null);
        var clientTool = false;
        foreach (var part in content)
        {
            if (part is GoogleToolCall tool && !tool.ProviderExecuted)
            {
                clientTool = true;
            }
            else if (part is GeneratedToolCall && part is not GoogleToolCall)
            {
                clientTool = true;
            }
        }

        var usageElement = root.TryGetProperty("usageMetadata", out var usageValue)
            ? usageValue
            : (JsonElement?)null;
        var usage = GoogleUsage.Convert(usageElement);
        var metadata = Metadata(
            context,
            feedbackOrNull(root),
            grounding,
            urlContext,
            safety,
            usageElement,
            finishMessage
        );
        return new LanguageModelGenerateResult(
            content,
            blocked ? FinishReason.ContentFilter : GoogleFinishReason.Map(raw, clientTool),
            usage?.ToLanguageModelUsage() ?? LanguageModelUsage.Null,
            raw,
            CallWarnings(context.Warnings),
            root.TryGetProperty("responseId", out var id) ? id.GetString() : null,
            metadata,
            root.GetRawText()
        );
    }

    /// <summary>
    /// Reads URL and document sources from grounding metadata. Maps to <c>extractSources</c>.
    /// A source whose key is in <paramref name="emittedSourceKeys"/> is skipped; new keys are added.
    /// </summary>
    public static IReadOnlyList<GeneratedContent> Sources(
        JsonElement grounding,
        GoogleParseContext context,
        HashSet<string>? emittedSourceKeys = null
    )
    {
        var sources = new List<GeneratedContent>();
        if (
            grounding.ValueKind != JsonValueKind.Object
            || !grounding.TryGetProperty("groundingChunks", out var chunks)
            || chunks.ValueKind != JsonValueKind.Array
        )
        {
            return sources;
        }

        void AddSource(GeneratedContent source, string key)
        {
            if (emittedSourceKeys is not null && !emittedSourceKeys.Add(key))
            {
                return;
            }

            sources.Add(source);
        }

        static string Key(params string?[] parts) => JsonSerializer.Serialize(parts);

        foreach (var chunk in chunks.EnumerateArray())
        {
            if (chunk.TryGetProperty("web", out var web) && web.ValueKind == JsonValueKind.Object)
            {
                var uri = GoogleJson.String(web, "uri");
                if (!string.IsNullOrEmpty(uri))
                {
                    AddSource(
                        new GeneratedSource(
                            context.NextId(),
                            uri!,
                            GoogleJson.String(web, "title")
                        ),
                        Key("url", uri)
                    );
                }
            }
            else if (
                chunk.TryGetProperty("image", out var image)
                && image.ValueKind == JsonValueKind.Object
            )
            {
                var uri = GoogleJson.String(image, "sourceUri");
                if (!string.IsNullOrEmpty(uri))
                {
                    AddSource(
                        new GeneratedSource(
                            context.NextId(),
                            uri!,
                            GoogleJson.String(image, "title")
                        ),
                        Key("url", uri)
                    );
                }
            }
            else if (chunk.TryGetProperty("retrievedContext", out var retrieved))
            {
                var uri = GoogleJson.String(retrieved, "uri");
                var store = GoogleJson.String(retrieved, "fileSearchStore");
                var title = GoogleJson.String(retrieved, "title");
                if (
                    !string.IsNullOrEmpty(uri)
                    && (
                        uri!.StartsWith("http://", StringComparison.Ordinal)
                        || uri.StartsWith("https://", StringComparison.Ordinal)
                    )
                )
                {
                    AddSource(new GeneratedSource(context.NextId(), uri, title), Key("url", uri));
                }
                else if (!string.IsNullOrEmpty(uri))
                {
                    var mediaType = "application/octet-stream";
                    if (uri!.EndsWith(".pdf", StringComparison.Ordinal))
                    {
                        mediaType = "application/pdf";
                    }
                    else if (uri.EndsWith(".txt", StringComparison.Ordinal))
                    {
                        mediaType = "text/plain";
                    }
                    else if (uri.EndsWith(".docx", StringComparison.Ordinal))
                    {
                        mediaType =
                            "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    }
                    else if (uri.EndsWith(".doc", StringComparison.Ordinal))
                    {
                        mediaType = "application/msword";
                    }
                    else if (
                        uri.EndsWith(".md", StringComparison.Ordinal)
                        || uri.EndsWith(".markdown", StringComparison.Ordinal)
                    )
                    {
                        mediaType = "text/markdown";
                    }

                    AddSource(
                        new GeneratedDocumentSource(
                            context.NextId(),
                            mediaType,
                            title ?? "Unknown Document",
                            LastSegment(uri)
                        ),
                        Key("document", uri)
                    );
                }
                else if (!string.IsNullOrEmpty(store))
                {
                    var documentTitle = title ?? "Unknown Document";
                    AddSource(
                        new GeneratedDocumentSource(
                            context.NextId(),
                            "application/octet-stream",
                            documentTitle,
                            LastSegment(store!)
                        ),
                        Key("file-search", store, documentTitle)
                    );
                }
            }
            else if (chunk.TryGetProperty("maps", out var maps))
            {
                var uri = GoogleJson.String(maps, "uri");
                if (!string.IsNullOrEmpty(uri))
                {
                    AddSource(
                        new GeneratedSource(
                            context.NextId(),
                            uri!,
                            GoogleJson.String(maps, "title")
                        ),
                        Key("url", uri)
                    );
                }
            }
        }

        return sources;
    }

    private static string LastSegment(string value)
    {
        var index = value.LastIndexOf('/');
        return index < 0 ? value : value.Substring(index + 1);
    }

    internal static void AppendPart(
        List<GeneratedContent> content,
        JsonElement part,
        GoogleParseContext context,
        ref string? codeId
    )
    {
        if (
            part.TryGetProperty("executableCode", out var code)
            && code.ValueKind == JsonValueKind.Object
            && code.TryGetProperty("code", out _)
        )
        {
            codeId = context.NextId();
            content.Add(
                new GoogleToolCall(
                    codeId,
                    context.Tools.CustomName("code_execution"),
                    code.GetRawText(),
                    null,
                    true
                )
            );
            return;
        }

        if (
            part.TryGetProperty("codeExecutionResult", out var result)
            && result.ValueKind == JsonValueKind.Object
        )
        {
            var output =
                result.TryGetProperty("output", out var outputValue)
                && outputValue.ValueKind == JsonValueKind.String
                    ? outputValue.GetString()
                    : string.Empty;
            content.Add(
                new GoogleToolResult(
                    codeId ?? context.NextId(),
                    context.Tools.CustomName("code_execution"),
                    GoogleJson.String(result, "outcome") ?? string.Empty,
                    output ?? string.Empty
                )
            );
            return;
        }

        if (
            part.TryGetProperty("functionCall", out var call)
            && call.ValueKind == JsonValueKind.Object
            && call.TryGetProperty("name", out var name)
            && name.ValueKind == JsonValueKind.String
        )
        {
            var id = GoogleJson.String(call, "id");
            if (string.IsNullOrEmpty(id))
            {
                id = context.NextId();
            }

            var args = call.TryGetProperty("args", out var argsValue)
                ? argsValue.GetRawText()
                : "{}";
            if (name.GetString() == context.JsonResponseToolName)
            {
                var jsonText =
                    call.TryGetProperty("args", out var textArgs)
                    && textArgs.ValueKind == JsonValueKind.String
                        ? textArgs.GetString() ?? string.Empty
                    : textArgs.ValueKind == JsonValueKind.Null ? "{}"
                    : args;
                content.Add(new GoogleText(jsonText, SignatureMetadata(part, context)));
                return;
            }

            content.Add(
                new GeneratedToolCall(
                    id!,
                    name.GetString() ?? string.Empty,
                    args,
                    SignatureMetadata(part, context)
                )
            );
            return;
        }

        if (
            part.TryGetProperty("toolCall", out var server)
            && server.ValueKind == JsonValueKind.Object
        )
        {
            var serverId = GoogleJson.String(server, "id") ?? context.NextId();
            var toolType = GoogleJson.String(server, "toolType") ?? string.Empty;
            var args = server.TryGetProperty("args", out var serverArgs)
                ? serverArgs.GetRawText()
                : "{}";
            // Gemini runs a server tool without it being declared, so the call is dynamic.
            content.Add(
                new GoogleToolCall(
                    serverId,
                    "server:" + toolType,
                    args,
                    ServerMetadata(part, context, serverId, toolType),
                    true
                )
                {
                    Dynamic = true,
                }
            );
            return;
        }

        if (
            part.TryGetProperty("toolResponse", out var serverResult)
            && serverResult.ValueKind == JsonValueKind.Object
        )
        {
            var toolType = GoogleJson.String(serverResult, "toolType") ?? string.Empty;
            // Each response carries the id of its own call, so parallel server-side calls keep distinct ids.
            var id = GoogleJson.String(serverResult, "id") ?? context.NextId();
            var response = serverResult.TryGetProperty("response", out var responseValue)
                ? responseValue.GetRawText()
                : "{}";
            content.Add(
                new GoogleToolResult(
                    id,
                    "server:" + toolType,
                    string.Empty,
                    response,
                    ServerMetadata(part, context, id, toolType)
                )
            );
            return;
        }

        if (
            part.TryGetProperty("inlineData", out var inline)
            && inline.ValueKind == JsonValueKind.Object
        )
        {
            var bytes = Decode(inline);
            var media = GoogleJson.String(inline, "mimeType") ?? "application/octet-stream";
            var thought =
                part.TryGetProperty("thought", out var thoughtValue)
                && thoughtValue.ValueKind == JsonValueKind.True;
            var signature = SignatureMetadata(part, context);
            content.Add(
                thought
                    ? new GeneratedReasoningFile(bytes, media, signature)
                    : new GoogleGeneratedFile(bytes, media, signature)
            );
            return;
        }

        if (part.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
        {
            var isThought =
                part.TryGetProperty("thought", out var thoughtMarker)
                && thoughtMarker.ValueKind == JsonValueKind.True;
            if (context.JsonResponseToolName != null && !isThought)
            {
                // The response tool supplies the output. Omit conversational text.
                return;
            }

            var value = text.GetString() ?? string.Empty;
            var signature = SignatureMetadata(part, context);
            if (value.Length == 0)
            {
                if (
                    signature != null
                    && content.Count > 0
                    && content[content.Count - 1] is GeneratedToolCall last
                )
                {
                    content[content.Count - 1] = new GeneratedToolCall(
                        last.ToolCallId,
                        last.ToolName,
                        last.ArgumentsJson,
                        signature
                    );
                }

                return;
            }

            var thought =
                part.TryGetProperty("thought", out var thoughtFlag)
                && thoughtFlag.ValueKind == JsonValueKind.True;
            if (thought)
            {
                content.Add(new GoogleReasoning(value, signature));
            }
            else
            {
                content.Add(new GoogleText(value, signature));
            }
        }
    }

    private static JsonElement? Metadata(
        GoogleParseContext context,
        JsonElement? feedback,
        JsonElement? grounding,
        JsonElement? urlContext,
        JsonElement? safety,
        JsonElement? usage,
        string? finishMessage
    )
    {
        var payload = new Dictionary<string, object?>
        {
            ["promptFeedback"] = feedback,
            ["groundingMetadata"] = grounding,
            ["urlContextMetadata"] = urlContext,
            ["safetyRatings"] = safety,
            ["usageMetadata"] = usage,
            ["finishMessage"] = finishMessage,
            ["serviceTier"] = (
                usage is { } usageElement ? GoogleJson.String(usageElement, "serviceTier") : null
            ) ?? context.ServiceTierHeader(),
        };
        var wrapped = new Dictionary<string, object?>();
        foreach (var name in context.MetadataNames)
        {
            wrapped[name] = payload;
        }

        return JsonSerializer.SerializeToElement(wrapped, GoogleJson.Metadata);
    }

    /// <summary>
    /// Adds the long decode fields to provider metadata built by <see cref="Parse"/>, and replaces <c>usageMetadata</c> when
    /// <paramref name="usage"/> is set. Absent values are not written.
    /// </summary>
    internal static JsonElement? WithLongDecode(
        JsonElement? metadata,
        string? continuationToken,
        int? initialPromptTokenCount,
        JsonElement? usage,
        IReadOnlyList<JsonElement?>? groundingMetadataPerRequest = null
    )
    {
        if (
            metadata is not { ValueKind: JsonValueKind.Object } element
            || (
                continuationToken == null
                && initialPromptTokenCount == null
                && usage == null
                && groundingMetadataPerRequest == null
            )
        )
        {
            return metadata;
        }

        var root = new JsonObject();
        foreach (var property in element.EnumerateObject())
        {
            var payload =
                JsonNode.Parse(property.Value.GetRawText()) as JsonObject ?? new JsonObject();
            if (usage is { } summed)
            {
                payload["usageMetadata"] = JsonNode.Parse(summed.GetRawText());
            }

            if (groundingMetadataPerRequest != null)
            {
                var perRequest = new JsonArray();
                foreach (var grounding in groundingMetadataPerRequest)
                {
                    perRequest.Add(
                        grounding is { } value ? JsonNode.Parse(value.GetRawText()) : null
                    );
                }

                payload["groundingMetadataPerRequest"] = perRequest;
            }

            if (continuationToken != null)
            {
                payload["continuationToken"] = continuationToken;
            }

            if (initialPromptTokenCount is { } initial)
            {
                payload["initialPromptTokenCount"] = initial;
            }

            root[property.Name] = payload;
        }

        return JsonSerializer.SerializeToElement(root);
    }

    private static JsonElement? feedbackOrNull(JsonElement root)
    {
        return root.TryGetProperty("promptFeedback", out var feedback) ? feedback : null;
    }

    internal static JsonElement? SignatureMetadata(JsonElement part, GoogleParseContext context)
    {
        var signature = GoogleJson.String(part, "thoughtSignature");
        if (signature == null)
        {
            return null;
        }

        return Wrap(context, new Dictionary<string, string> { ["thoughtSignature"] = signature });
    }

    private static JsonElement ServerMetadata(
        JsonElement part,
        GoogleParseContext context,
        string id,
        string toolType
    )
    {
        var payload = new Dictionary<string, string?>
        {
            ["serverToolCallId"] = id,
            ["serverToolType"] = toolType,
            ["thoughtSignature"] = GoogleJson.String(part, "thoughtSignature"),
        };
        return Wrap(context, payload) ?? default;
    }

    private static JsonElement? Wrap(GoogleParseContext context, object payload)
    {
        var wrapped = new Dictionary<string, object>();
        foreach (var name in context.MetadataNames)
        {
            wrapped[name] = payload;
        }

        return JsonSerializer.SerializeToElement(wrapped, GoogleJson.Metadata);
    }

    /// <summary>
    /// Validates <c>groundingMetadata</c> and <c>urlContextMetadata</c> of every candidate with
    /// <c>getGroundingMetadataSchema</c> and <c>getUrlContextMetadataSchema</c>, as upstream's <c>responseSchema</c> and
    /// <c>chunkSchema</c> do.
    /// </summary>
    /// <exception cref="InvalidResponseDataException">A candidate's metadata does not match its schema.</exception>
    internal static void ValidateCandidateMetadata(JsonElement root)
    {
        if (
            root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("candidates", out var candidates)
            || candidates.ValueKind != JsonValueKind.Array
        )
        {
            return;
        }

        foreach (var candidate in candidates.EnumerateArray())
        {
            if (candidate.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            ValidateMetadata(
                candidate,
                "groundingMetadata",
                GoogleLanguageModel.GetGroundingMetadataSchema()
            );
            ValidateMetadata(
                candidate,
                "urlContextMetadata",
                GoogleLanguageModel.GetUrlContextMetadataSchema()
            );
        }
    }

    private static void ValidateMetadata(JsonElement candidate, string name, GoogleSchema schema)
    {
        if (
            candidate.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null
            && !schema.SafeParse(value).Success
        )
        {
            throw new InvalidResponseDataException(
                value.GetRawText(),
                "Invalid Google response: " + name + " does not match the expected schema."
            );
        }
    }

    private static byte[] Decode(JsonElement inline)
    {
        // Upstream requires inlineData.data to be a string and decodes it when the file is used.
        if (
            !inline.TryGetProperty("data", out var value)
            || value.ValueKind != JsonValueKind.String
        )
        {
            throw new InvalidResponseDataException(
                inline.GetRawText(),
                "Invalid Google response: inlineData.data must be a string."
            );
        }

        var data = value.GetString()!;
        try
        {
            return Convert.FromBase64String(data);
        }
        catch (FormatException ex)
        {
            throw new InvalidResponseDataException(
                inline.GetRawText(),
                "Invalid Google response: inlineData.data is not valid base64. " + ex.Message
            );
        }
    }

    private static JsonElement? First(JsonElement root, string name)
    {
        if (
            !root.TryGetProperty(name, out var array)
            || array.ValueKind != JsonValueKind.Array
            || array.GetArrayLength() == 0
        )
        {
            return null;
        }

        return array[0];
    }

    private static IReadOnlyList<CallWarning> CallWarnings(IReadOnlyList<GoogleWarning>? warnings)
    {
        if (warnings == null || warnings.Count == 0)
        {
            return Array.Empty<CallWarning>();
        }

        var result = new List<CallWarning>(warnings.Count);
        foreach (var warning in warnings)
        {
            result.Add(warning.ToCallWarning());
        }

        return result;
    }
}

/// <summary>Ids and metadata keys used while parsing a Gemini response.</summary>
public sealed class GoogleParseContext
{
    private int _ids;

    /// <summary>Creates a parse context.</summary>
    public GoogleParseContext(
        string? provider = null,
        Func<string>? generateId = null,
        GoogleToolPreparation? tools = null,
        IReadOnlyList<GoogleWarning>? warnings = null,
        string? jsonResponseToolName = null
    )
    {
        JsonResponseToolName = jsonResponseToolName;
        var vertex =
            provider != null && provider.IndexOf("vertex", StringComparison.OrdinalIgnoreCase) >= 0;
        MetadataNames = vertex ? new[] { "vertex", "googleVertex" } : new[] { "google" };
        GenerateId = generateId ?? (() => "id_" + _ids);
        Tools = tools
            ?? new GoogleToolPreparation(
                null,
                null,
                Array.Empty<GoogleWarning>(),
                new Dictionary<string, string>()
            );
        Warnings = warnings ?? Array.Empty<GoogleWarning>();
    }

    /// <summary>Metadata namespaces written onto the result.</summary>
    public IReadOnlyList<string> MetadataNames { get; }

    /// <summary>The response headers of the request, read for the <c>x-gemini-service-tier</c> fallback of <c>serviceTier</c>. Maps to <c>responseHeaders</c>.</summary>
    internal IReadOnlyDictionary<string, string>? ResponseHeaders { get; set; }

    internal string? ServiceTierHeader()
    {
        if (ResponseHeaders is null)
        {
            return null;
        }

        foreach (var pair in ResponseHeaders)
        {
            if (
                string.Equals(pair.Key, "x-gemini-service-tier", StringComparison.OrdinalIgnoreCase)
            )
            {
                return pair.Value;
            }
        }

        return null;
    }

    /// <summary>Id factory. The default uses an increasing counter.</summary>
    public Func<string> GenerateId { get; set; }

    /// <summary>Tool name mapping.</summary>
    public GoogleToolPreparation Tools { get; }

    /// <summary>Warnings copied onto the result.</summary>
    public IReadOnlyList<GoogleWarning> Warnings { get; }

    /// <summary>Name of the internal tool that carries structured output. Its calls become text and ordinary text is omitted.</summary>
    public string? JsonResponseToolName { get; }

    /// <summary>Returns the next synthetic id.</summary>
    public string NextId()
    {
        _ids++;
        return GenerateId();
    }
}

/// <summary>Generated text that can carry a thought signature.</summary>
public sealed class GoogleText : GeneratedText
{
    /// <summary>Creates text.</summary>
    public GoogleText(string text, JsonElement? providerMetadata)
        : base(text, null, providerMetadata) { }
}

/// <summary>Reasoning text that can carry a thought signature.</summary>
public sealed class GoogleReasoning : GeneratedReasoning
{
    /// <summary>Creates reasoning.</summary>
    public GoogleReasoning(string text, JsonElement? providerMetadata)
        : base(text, providerMetadata) { }
}

/// <summary>A tool call that records whether the provider executed it.</summary>
public sealed class GoogleToolCall : GeneratedToolCall
{
    /// <summary>Creates a tool call.</summary>
    public GoogleToolCall(
        string toolCallId,
        string toolName,
        string argumentsJson,
        JsonElement? providerMetadata,
        bool providerExecuted
    )
        : base(toolCallId, toolName, argumentsJson, providerMetadata)
    {
        ProviderExecuted = providerExecuted;
    }
}

/// <summary>A provider-executed tool result.</summary>
public sealed class GoogleToolResult : GeneratedContent
{
    /// <summary>Creates a tool result.</summary>
    public GoogleToolResult(
        string toolCallId,
        string toolName,
        string outcome,
        string output,
        JsonElement? providerMetadata = null
    )
        : base("tool-result")
    {
        ToolCallId = toolCallId;
        ToolName = toolName;
        Outcome = outcome;
        Output = output ?? string.Empty;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Matching tool-call id.</summary>
    public string ToolCallId { get; }

    /// <summary>Tool name.</summary>
    public string ToolName { get; }

    /// <summary>Code-execution outcome, when this result came from code execution.</summary>
    public string Outcome { get; }

    /// <summary>Result payload.</summary>
    public string Output { get; }

    /// <summary>Provider metadata.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>A generated file. Files the model marks as thoughts are <see cref="GeneratedReasoningFile"/> instead.</summary>
public sealed class GoogleGeneratedFile : GeneratedFile
{
    /// <summary>Creates a file.</summary>
    public GoogleGeneratedFile(byte[] data, string mediaType, JsonElement? providerMetadata)
        : base(data, mediaType)
    {
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Creates a file the provider returned as a URL. <see cref="GeneratedFile.Data"/> is empty and <see cref="Url"/> holds the location.</summary>
    public GoogleGeneratedFile(Uri url, string mediaType, JsonElement? providerMetadata)
        : this(Array.Empty<byte>(), mediaType, providerMetadata)
    {
        Url = url ?? throw new ArgumentNullException(nameof(url));
    }

    /// <summary>The file URL, or null when the file is inline.</summary>
    public Uri? Url { get; }

    /// <summary>Provider metadata.</summary>
    public JsonElement? ProviderMetadata { get; }
}
