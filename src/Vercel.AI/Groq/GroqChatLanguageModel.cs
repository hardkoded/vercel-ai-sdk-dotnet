// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Groq;

/// <summary>
/// Groq Chat Completions language model. Maps to <c>GroqChatLanguageModel</c> in <c>groq-chat-language-model.ts</c>.
/// </summary>
public sealed class GroqChatLanguageModel : ILanguageModel
{
    private static readonly JsonSerializerOptions CompactOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private static readonly IReadOnlyDictionary<string, string> ImageUrls =
        new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(
            new Dictionary<string, string> { ["image/*"] = "^https?://.*\\z" }
        );

    private readonly OpenAICompatibleProvider _provider;
    private readonly Func<string> _generateId;

    /// <summary>Creates a model.</summary>
    public GroqChatLanguageModel(OpenAICompatibleProvider provider, string modelId)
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
    public IReadOnlyDictionary<string, string> SupportedUrls => ImageUrls;

    /// <summary>Maps a streamed <c>error</c> chunk to a provider stream error. Maps to <c>createGroqStreamError</c>.</summary>
    internal static ProviderStreamError? CreateGroqStreamError(JsonObject data)
    {
        if (
            data["error"] is not JsonObject error
            || error["message"] is not JsonValue message
            || !message.TryGetValue<string>(out var text)
            || error["type"] is not JsonValue type
            || !type.TryGetValue<string>(out var typeText)
        )
        {
            return null;
        }

        var (statusCode, isRetryable) = GetGroqStreamErrorMetadata(typeText);
        return new ProviderStreamError(text, data, typeText, null, statusCode, isRetryable);
    }

    /// <summary>Maps to <c>getGroqStreamErrorMetadata</c>.</summary>
    internal static (int? StatusCode, bool? IsRetryable) GetGroqStreamErrorMetadata(string type)
    {
        return type switch
        {
            "rate_limit_error" => (429, true),
            "api_error" or "internal_server_error" or "server_error" => (500, true),
            "overloaded_error" or "service_unavailable" => (503, true),
            "timeout" or "timeout_error" => (504, true),
            "authentication_error" or "invalid_api_key" => (401, false),
            "permission_error" => (403, false),
            "not_found_error" or "model_not_found" => (404, false),
            "bad_request" or "context_length_exceeded" or "invalid_request_error" => (400, false),
            _ => (null, null),
        };
    }

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options ??= new LanguageModelCallOptions();
        var (args, warnings, jsonResponseToolName) = GetArgs(options);
        var body = args.ToJsonString(CompactOptions);
        var response = await _provider
            .PostJsonAsync(
                _provider.ChatUri(ModelId),
                body,
                await _provider
                    .CreateHeadersAsync(options.Headers, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);

        using var document = ParseResponseBody(response.Body);
        var parsed = GroqChatApiTypes.ParseResponse(document.RootElement);
        if (parsed.Choices.Count == 0)
        {
            throw new InvalidResponseDataException(
                response.Body,
                "Response did not contain any choices."
            );
        }

        var choice = parsed.Choices[0];
        var content = new List<GeneratedContent>();

        // reasoning:
        if (!string.IsNullOrEmpty(choice.Reasoning))
        {
            content.Add(new GeneratedReasoning(choice.Reasoning!));
        }

        // text content:
        if (jsonResponseToolName == null && !string.IsNullOrEmpty(choice.Content))
        {
            content.Add(new GeneratedText(choice.Content!));
        }

        // tool calls:
        if (choice.ToolCalls != null)
        {
            foreach (var toolCall in choice.ToolCalls)
            {
                if (jsonResponseToolName != null && toolCall.Name == jsonResponseToolName)
                {
                    content.Add(new GeneratedText(toolCall.Arguments));
                }
                else
                {
                    content.Add(
                        new GeneratedToolCall(
                            string.IsNullOrEmpty(toolCall.Id) ? _generateId() : toolCall.Id!,
                            toolCall.Name,
                            toolCall.Arguments
                        )
                    );
                }
            }
        }

        var finishReason =
            jsonResponseToolName != null
            && content.Any(part => part is GeneratedText)
            && !content.Any(part => part is GeneratedToolCall)
            && choice.FinishReason == "tool_calls"
                ? FinishReason.Stop
                : MapGroqFinishReason.Map(choice.FinishReason);
        return new LanguageModelGenerateResult(
            content,
            finishReason,
            ConvertGroqUsage.Convert(parsed.Usage),
            choice.FinishReason,
            warnings,
            parsed.Id,
            null,
            response.Body,
            parsed.Model,
            Created(parsed.Created),
            response.Headers,
            null,
            LanguageModelStreamRequest.FromJson(body)
        );
    }

    /// <inheritdoc />
    public async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options ??= new LanguageModelCallOptions();
        var (args, warnings, jsonResponseToolName) = GetArgs(options);
        args["stream"] = true;
        var json = args.ToJsonString(CompactOptions);
        var sse = await _provider
            .PostSseAsync(
                _provider.ChatUri(ModelId),
                json,
                await _provider
                    .CreateHeadersAsync(options.Headers, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        try
        {
            var stream = StreamAsync(options, warnings, sse, cancellationToken);
            if (jsonResponseToolName != null)
            {
                stream = JsonResponseTools.ConvertJsonResponseToolStream(
                    stream,
                    jsonResponseToolName,
                    cancellationToken
                );
            }

            return new LanguageModelStreamResult(
                new ReleasingAsyncEnumerable<LanguageModelStreamPart>(stream, sse),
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

    private static DateTimeOffset? Created(double? created)
    {
        return
            created is { } seconds
            && !double.IsNaN(seconds)
            && seconds is >= -62135596800 and <= 253402300799
            ? DateTimeOffset.FromUnixTimeMilliseconds((long)(seconds * 1000))
            : null;
    }

    private static JsonDocument ParseResponseBody(string body)
    {
        try
        {
            return JsonDocument.Parse(body);
        }
        catch (JsonException exception)
        {
            throw new TypeValidationException("Invalid JSON response: " + exception.Message, null);
        }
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

    private static void Set(JsonObject target, string name, bool? value)
    {
        if (value != null)
        {
            target[name] = value;
        }
    }

    private static void Set(JsonObject target, string name, string? value)
    {
        if (value != null)
        {
            target[name] = value;
        }
    }

    /// <summary>Maps to <c>getArgs</c>.</summary>
    private (JsonObject Args, List<CallWarning> Warnings, string? JsonResponseToolName) GetArgs(
        LanguageModelCallOptions options
    )
    {
        var warnings = new List<CallWarning>();
        var entry = GroqModelCatalog.GetGroqLanguageModelEntry(ModelId);
        var capabilities = entry.Capabilities;
        var defaults = entry.RequestConfig;
        var groqOptions = GroqChatLanguageModelOptions.Parse(options.ProviderOptions);
        var hasJson = options.JsonResponse || options.JsonSchema != null;
        var hasSchema =
            options.JsonSchema is { } schema
            && schema.ValueKind != JsonValueKind.Undefined
            && schema.ValueKind != JsonValueKind.Null;

        // Groq rejects JSON response formatting together with function tools.
        LanguageModelTool? jsonResponseTool = null;
        if (
            !capabilities.StructuredOutput.WithFunctionTools
            && hasJson
            && hasSchema
            && options.Tools is { } callTools
            && callTools.Any(tool => !tool.IsProviderDefined)
        )
        {
            jsonResponseTool = JsonResponseTools.CreateTool(
                callTools,
                options.JsonSchema!.Value,
                options.JsonSchemaDescription
            );
        }

        var structuredOutputs = groqOptions?.StructuredOutputs ?? defaults.StructuredOutputs;
        var strictJsonSchema = groqOptions?.StrictJsonSchema ?? defaults.StrictJsonSchema;
        if (options.TopK != null && !capabilities.Sampling.TopK)
        {
            warnings.Add(new CallWarning("unsupported", "topK", null));
        }

        if (hasJson && hasSchema && !structuredOutputs && jsonResponseTool == null)
        {
            warnings.Add(
                new CallWarning(
                    "unsupported",
                    "responseFormat",
                    "JSON response format schema is only supported with structuredOutputs"
                )
            );
        }

        var prepared = GroqPrepareTools.PrepareTools(
            ModelId,
            jsonResponseTool != null ? [.. options.Tools ?? [], jsonResponseTool] : options.Tools,
            jsonResponseTool == null
                ? options.ToolChoice
                : JsonResponseTools.ChoiceFor(options.ToolChoice, jsonResponseTool.Name)
        );

        var reasoningEffort = groqOptions?.ReasoningEffort;
        if (reasoningEffort == null && ReasoningMap.IsCustomReasoning(options.Reasoning))
        {
            var supportsNoneReasoning = capabilities.Reasoning.Disable;

            // GPT-OSS models always reason, so reasoning 'none' maps to the lowest effort. Other models do not
            // reason, so there is nothing to disable.
            var alwaysReasons = capabilities.Reasoning.Always;
            if (options.Reasoning == "none" && !supportsNoneReasoning && !alwaysReasons)
            {
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "reasoning",
                        "reasoning \"" + options.Reasoning + "\" is not supported by this model."
                    )
                );
            }
            else
            {
                var effortMap = new Dictionary<string, string>();
                if (supportsNoneReasoning)
                {
                    effortMap["none"] = "none";
                }

                effortMap["low"] = "low";
                effortMap["medium"] = "medium";
                effortMap["high"] = "high";
                var mappingWarnings = new List<ModelWarning>();
                reasoningEffort = ReasoningMap.MapReasoningToProviderEffort(
                    options.Reasoning!,
                    effortMap,
                    mappingWarnings
                );
                foreach (var warning in mappingWarnings)
                {
                    if (ReasoningMap.ToCallWarning(warning) is { } callWarning)
                    {
                        warnings.Add(callWarning);
                    }
                }
            }
        }

        var args = new JsonObject { ["model"] = ModelId };

        // model specific settings:
        Set(args, "user", groqOptions?.User);
        Set(
            args,
            "parallel_tool_calls",
            jsonResponseTool != null ? false : groqOptions?.ParallelToolCalls
        );

        // standardized settings:
        Set(args, "max_tokens", options.MaxOutputTokens);
        Set(args, "temperature", options.Temperature);
        Set(args, "top_p", options.TopP);
        Set(args, "frequency_penalty", options.FrequencyPenalty);
        Set(args, "presence_penalty", options.PresencePenalty);
        if (options.StopSequences != null)
        {
            args["stop"] = new JsonArray(
                options.StopSequences.Select(stop => (JsonNode?)stop).ToArray()
            );
        }

        Set(args, "seed", options.Seed);

        // response format:
        if (jsonResponseTool == null && hasJson)
        {
            if (structuredOutputs && hasSchema)
            {
                var jsonSchema = new JsonObject
                {
                    ["schema"] = JsonNode.Parse(options.JsonSchema!.Value.GetRawText()),
                    ["strict"] = strictJsonSchema,
                    ["name"] = options.JsonSchemaName ?? "response",
                };
                Set(jsonSchema, "description", options.JsonSchemaDescription);
                args["response_format"] = new JsonObject
                {
                    ["type"] = "json_schema",
                    ["json_schema"] = jsonSchema,
                };
            }
            else
            {
                args["response_format"] = new JsonObject { ["type"] = "json_object" };
            }
        }

        // provider options:
        Set(args, "reasoning_format", groqOptions?.ReasoningFormat);
        Set(args, "reasoning_effort", reasoningEffort);
        Set(args, "service_tier", groqOptions?.ServiceTier);

        // messages:
        args["messages"] = ConvertToGroqChatMessages.Convert(options.Prompt);

        // tools:
        if (prepared.Tools != null)
        {
            args["tools"] = prepared.Tools;
        }

        if (prepared.ToolChoice != null)
        {
            args["tool_choice"] = prepared.ToolChoice;
        }

        warnings.AddRange(prepared.ToolWarnings);
        if (_provider.Options.TransformRequestBody is { } transform)
        {
            args = transform(args, warnings) ?? args;
        }

        return (args, warnings, jsonResponseTool?.Name);
    }

    private async IAsyncEnumerable<LanguageModelStreamPart> StreamAsync(
        LanguageModelCallOptions options,
        List<CallWarning> warnings,
        OpenAICompatibleSseResponse sse,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        using var disposable = sse;
        var toolCalls = new StreamingToolCallTracker(
            _generateId,
            StreamingToolCallTypeValidation.Required
        );

        // A clean end without the provider's completion signal is interrupted.
        var finishReason = FinishReason.Interrupted;
        string? rawFinishReason = null;
        JsonElement? usage = null;
        var isFirstChunk = true;
        var isActiveText = false;
        var isActiveReasoning = false;

        yield return new StreamStartStreamPart(warnings);

        await foreach (var data in sse.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            // Emit raw chunk if requested (before anything else)
            if (options.IncludeRawChunks)
            {
                yield return new RawStreamPart(data);
            }

            // handle failed chunk parsing / validation:
            var parsed = JsonParsing.SafeParse(data);
            GroqChatChunk? chunk = null;
            Exception? chunkError = parsed.Error;
            if (parsed.Success)
            {
                try
                {
                    chunk = GroqChatApiTypes.ParseChunk(parsed.Value!.Value);
                }
                catch (TypeValidationException error)
                {
                    chunkError = error;
                }
            }

            if (chunk == null)
            {
                finishReason = FinishReason.Error;
                rawFinishReason = null;
                yield return new ErrorStreamPart(chunkError!);
                continue;
            }

            // handle error chunks:
            if (chunk.Error is { } errorChunk)
            {
                finishReason = FinishReason.Error;
                rawFinishReason = null;
                var errorObject = JsonNode.Parse(errorChunk.GetRawText())!.AsObject();
                yield return new ErrorStreamPart(
                    CreateGroqStreamError(errorObject)
                        ?? new ProviderStreamError(
                            errorObject["error"]?["message"]?.GetValue<string>() ?? string.Empty,
                            errorObject
                        )
                );
                continue;
            }

            if (isFirstChunk)
            {
                isFirstChunk = false;
                yield return new ResponseMetadataStreamPart(
                    chunk.Id,
                    chunk.Model,
                    Created(chunk.Created)
                );
            }

            if (chunk.Usage != null)
            {
                usage = chunk.Usage;
            }

            var choice = chunk.Choices.Count > 0 ? chunk.Choices[0] : null;
            if (choice?.FinishReason != null)
            {
                finishReason = MapGroqFinishReason.Map(choice.FinishReason);
                rawFinishReason = choice.FinishReason;
            }

            if (choice == null || !choice.HasDelta)
            {
                continue;
            }

            if (!string.IsNullOrEmpty(choice.Reasoning))
            {
                if (!isActiveReasoning)
                {
                    yield return new ReasoningStartStreamPart("reasoning-0");
                    isActiveReasoning = true;
                }

                yield return new ReasoningDeltaStreamPart("reasoning-0", choice.Reasoning!);
            }

            if (!string.IsNullOrEmpty(choice.Content))
            {
                // end active reasoning block before text starts
                if (isActiveReasoning)
                {
                    yield return new ReasoningEndStreamPart("reasoning-0");
                    isActiveReasoning = false;
                }

                if (!isActiveText)
                {
                    yield return new TextStartStreamPart("txt-0");
                    isActiveText = true;
                }

                yield return new TextDeltaStreamPart("txt-0", choice.Content!);
            }

            if (choice.ToolCalls is { Count: > 0 } toolCallDeltas)
            {
                // end active reasoning block before tool calls start
                if (isActiveReasoning)
                {
                    yield return new ReasoningEndStreamPart("reasoning-0");
                    isActiveReasoning = false;
                }

                foreach (var toolCallDelta in toolCallDeltas)
                {
                    var input = toolCalls.ProcessDelta(
                        new StreamingToolCallDelta(
                            toolCallDelta.Index,
                            toolCallDelta.Id,
                            toolCallDelta.Name,
                            toolCallDelta.Arguments,
                            toolCallDelta.Type
                        )
                    );
                    if (input == null)
                    {
                        continue;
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
            }
        }

        if (isActiveReasoning)
        {
            yield return new ReasoningEndStreamPart("reasoning-0");
        }

        if (isActiveText)
        {
            yield return new TextEndStreamPart("txt-0");
        }

        foreach (var call in toolCalls.Flush())
        {
            yield return new ToolInputEndStreamPart(call.ToolCallId);
            yield return call;
        }

        yield return new FinishStreamPart(
            finishReason,
            ConvertGroqUsage.Convert(usage),
            rawFinishReason
        );
    }
}
