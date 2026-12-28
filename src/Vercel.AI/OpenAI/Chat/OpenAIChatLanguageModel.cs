// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>Chat Completions request body and the warnings produced while building it.</summary>
public sealed class OpenAIChatPreparedRequest
{
    internal OpenAIChatPreparedRequest(JsonObject body, IReadOnlyList<OpenAICallWarning> warnings)
    {
        Body = body;
        Warnings = warnings;
    }

    /// <summary>JSON body sent to <c>/chat/completions</c>.</summary>
    public JsonObject Body { get; }

    /// <summary>Warnings produced while preparing the request.</summary>
    public IReadOnlyList<OpenAICallWarning> Warnings { get; }
}

/// <summary>OpenAI Chat Completions language model.</summary>
public sealed class OpenAIChatLanguageModel : ILanguageModel
{
    private readonly ProviderHttp _http;
    private readonly string _providerName;
    private static readonly string[] OpenAIProviderOptionsNames = { "openai" };
    private static readonly string[] AzureProviderOptionsNames = { "openai", "azure" };

    private readonly string? _requestModelId;
    private readonly string[] _providerOptionsNames = OpenAIProviderOptionsNames;
    private readonly Func<Uri> _url;
    private readonly Func<
        IReadOnlyDictionary<string, string?>?,
        CancellationToken,
        Task<Dictionary<string, string?>>
    > _headers;

    /// <summary>Creates a Chat Completions model.</summary>
    public OpenAIChatLanguageModel(OpenAIProvider provider, string modelId)
    {
        if (provider == null)
        {
            throw new ArgumentNullException(nameof(provider));
        }

        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _http = provider.Http;
        _providerName = provider.Name;
        _url = () => ApiKeys.Combine(provider.Options.BaseUrl, "chat/completions");
        _headers = provider.CreateOpenAIHeadersAsync;
    }

    /// <summary>
    /// Creates an Azure OpenAI Chat Completions model for a deployment. <see cref="ModelId"/> reports
    /// <paramref name="settings"/>.<see cref="Azure.AzureOpenAILanguageModelSettings.ModelId"/> when set and
    /// drives capability detection. Requests always use <paramref name="deploymentId"/>.
    /// </summary>
    public OpenAIChatLanguageModel(
        Azure.AzureOpenAIProvider provider,
        string deploymentId,
        Azure.AzureOpenAILanguageModelSettings? settings
    )
    {
        if (provider == null)
        {
            throw new ArgumentNullException(nameof(provider));
        }

        _requestModelId = deploymentId ?? throw new ArgumentNullException(nameof(deploymentId));
        // `openai` and `azure` are merged; `azure` wins, like it does for Azure completion models.
        _providerOptionsNames = AzureProviderOptionsNames;
        ModelId = settings?.ModelId ?? deploymentId;
        _http = provider.Http;
        _providerName = provider.Name;
        _url = () => provider.ChatUri(deploymentId);
        _headers = provider.CreateHeadersAsync;
    }

    /// <inheritdoc />
    public string SpecificationVersion => "V4";

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> SupportedUrls { get; } =
        new Dictionary<string, string> { ["image/*"] = "^https?://.*\\z" };

    /// <inheritdoc />
    public string Provider => _providerName + ".chat";

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>Builds the Chat Completions body for <paramref name="modelId"/>.</summary>
    public static OpenAIChatPreparedRequest Prepare(
        string modelId,
        LanguageModelCallOptions options
    )
    {
        return Prepare(modelId, options, null);
    }

    /// <summary>
    /// Builds the Chat Completions body. <paramref name="modelId"/> drives capability detection and
    /// <paramref name="requestModelId"/>, when set, is sent as the request <c>model</c>.
    /// </summary>
    public static OpenAIChatPreparedRequest Prepare(
        string modelId,
        LanguageModelCallOptions options,
        string? requestModelId
    )
    {
        return Prepare(modelId, options, requestModelId, OpenAIProviderOptionsNames);
    }

    /// <summary>
    /// Builds the Chat Completions body. The options under <paramref name="providerOptionsNames"/> are merged in
    /// order and later names win, so an Azure model passes <c>openai</c> then <c>azure</c>.
    /// </summary>
    public static OpenAIChatPreparedRequest Prepare(
        string modelId,
        LanguageModelCallOptions options,
        string? requestModelId,
        IReadOnlyList<string> providerOptionsNames
    )
    {
        options ??= new LanguageModelCallOptions();
        var warnings = new List<OpenAICallWarning>();
        var openai = OpenAIJson.MergedProvider(
            options.ProviderOptions,
            providerOptionsNames.ToArray()
        );
        var capabilities = OpenAILanguageModelCapabilities.ForModel(modelId);
        // Some models reject function tools unless reasoning is disabled, even
        // when no reasoning effort is sent, so reasoning is set to 'none'.
        var requiresNoReasoningEffort =
            !capabilities.SupportsChatFunctionToolsWithReasoning
            && OpenAIJson.String(openai, "reasoningEffort") == null
            && options.Tools is { Count: > 0 };
        if (
            requiresNoReasoningEffort
            && capabilities.SupportedReasoningEfforts is { } efforts
            && !efforts.Contains("none")
        )
        {
            var functionality =
                "function tools with "
                + modelId
                + " in the Chat Completions API; use the Responses API instead";
            throw new UnsupportedFunctionalityException(
                functionality,
                "'" + functionality + "' functionality not supported."
            );
        }

        if (
            requiresNoReasoningEffort
            && options.Reasoning != null
            && options.Reasoning != "provider-default"
            && options.Reasoning != "none"
        )
        {
            warnings.Add(
                new OpenAICallWarning(
                    "compatibility",
                    "reasoning",
                    modelId
                        + " does not support function tools with reasoning in the Chat Completions API. reasoning effort set to \"none\". Use the Responses API to combine reasoning with function tools."
                )
            );
        }

        var effort = requiresNoReasoningEffort
            ? "none"
            : ResolveEffort(openai, options.Reasoning, capabilities, warnings);
        var reasoning = OpenAIJson.Bool(openai, "forceReasoning") ?? capabilities.IsReasoningModel;
        if (options.TopK != null)
        {
            warnings.Add(new OpenAICallWarning("unsupported", "topK", null));
        }

        // reasoningSummary is a Responses API option the chat options ignore, so check the raw
        // provider options to avoid silently dropping it.
        if (HasReasoningSummary(options.ProviderOptions, providerOptionsNames))
        {
            warnings.Add(
                new OpenAICallWarning(
                    "unsupported",
                    "reasoningSummary",
                    "reasoningSummary is only supported by the Responses API, not the Chat Completions API"
                )
            );
        }

        var systemMode = OpenAIJson.String(openai, "systemMessageMode")
            ?? (reasoning ? "developer" : capabilities.SystemMessageMode);
        var converted = OpenAIChatMessages.Convert(
            OpenAIPromptCacheBreakpoints.RemoveUnsupportedPromptCacheBreakpoints(
                options.Prompt,
                providerOptionsNames,
                OpenAIModelCatalog.GetOpenAILanguageModelEntry(modelId).Row.PromptCacheBreakpoints,
                warnings
            ),
            systemMode,
            providerOptionsNames
        );
        warnings.AddRange(converted.Warnings);

        var strictJsonSchema = OpenAIJson.Bool(openai, "strictJsonSchema") ?? true;
        var body = new JsonObject
        {
            ["model"] = requestModelId ?? modelId,
            ["messages"] = converted.Messages,
        };
        Copy(body, "logit_bias", OpenAIJson.Node(OpenAIJson.Child(openai, "logitBias")));
        var logprobs = ReadLogprobs(openai);
        if (logprobs.Enabled)
        {
            body["logprobs"] = true;
        }

        if (logprobs.Top != null)
        {
            body["top_logprobs"] = logprobs.Top.Value;
        }

        Copy(body, "user", OpenAIJson.String(openai, "user"));
        if (OpenAIJson.Bool(openai, "parallelToolCalls") is { } parallel)
        {
            body["parallel_tool_calls"] = parallel;
        }

        if (options.MaxOutputTokens is { } maxOutput)
        {
            body["max_tokens"] = maxOutput;
        }

        if (options.Temperature is { } temperature)
        {
            body["temperature"] = temperature;
        }

        if (options.TopP is { } topP)
        {
            body["top_p"] = topP;
        }

        if (options.FrequencyPenalty is { } frequency)
        {
            body["frequency_penalty"] = frequency;
        }

        if (options.PresencePenalty is { } presence)
        {
            body["presence_penalty"] = presence;
        }

        ApplyResponseFormat(body, warnings, options, openai, strictJsonSchema);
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

        Copy(body, "verbosity", OpenAIJson.String(openai, "textVerbosity"));
        if (OpenAIJson.Int(openai, "maxCompletionTokens") is { } maxCompletion)
        {
            body["max_completion_tokens"] = maxCompletion;
        }

        if (OpenAIJson.Bool(openai, "store") is { } store)
        {
            body["store"] = store;
        }

        Copy(body, "metadata", OpenAIJson.Node(OpenAIJson.Child(openai, "metadata")));
        Copy(body, "prediction", OpenAIJson.Node(OpenAIJson.Child(openai, "prediction")));
        Copy(body, "reasoning_effort", effort);
        Copy(body, "service_tier", OpenAIJson.String(openai, "serviceTier"));
        Copy(body, "prompt_cache_key", OpenAIJson.String(openai, "promptCacheKey"));
        Copy(
            body,
            "prompt_cache_options",
            OpenAIJson.Node(OpenAIJson.Child(openai, "promptCacheOptions"))
        );
        Copy(body, "prompt_cache_retention", OpenAIJson.String(openai, "promptCacheRetention"));
        Copy(body, "safety_identifier", OpenAIJson.String(openai, "safetyIdentifier"));

        if (capabilities.SupportsConfigurationUpdate && body["prompt_cache_retention"] != null)
        {
            body.Remove("prompt_cache_retention");
            warnings.Add(
                new OpenAICallWarning(
                    "unsupported",
                    "promptCacheRetention",
                    "promptCacheRetention is not supported by GPT-6 and later models; use promptCacheOptions instead"
                )
            );
        }

        if (reasoning)
        {
            var keepSampling = effort == "none" && capabilities.SupportsNonReasoningParameters;
            if (!keepSampling)
            {
                Remove(
                    body,
                    warnings,
                    "temperature",
                    "unsupported",
                    "temperature",
                    "temperature is not supported for reasoning models"
                );
                Remove(
                    body,
                    warnings,
                    "top_p",
                    "unsupported",
                    "topP",
                    "topP is not supported for reasoning models"
                );
                Remove(
                    body,
                    warnings,
                    "logprobs",
                    "other",
                    null,
                    null,
                    "logprobs is not supported for reasoning models"
                );
            }

            Remove(
                body,
                warnings,
                "frequency_penalty",
                "unsupported",
                "frequencyPenalty",
                "frequencyPenalty is not supported for reasoning models"
            );
            Remove(
                body,
                warnings,
                "presence_penalty",
                "unsupported",
                "presencePenalty",
                "presencePenalty is not supported for reasoning models"
            );
            Remove(
                body,
                warnings,
                "logit_bias",
                "other",
                null,
                null,
                "logitBias is not supported for reasoning models"
            );
            Remove(
                body,
                warnings,
                "top_logprobs",
                "other",
                null,
                null,
                "topLogprobs is not supported for reasoning models"
            );
            if (body["max_tokens"] != null)
            {
                if (body["max_completion_tokens"] == null)
                {
                    body["max_completion_tokens"] = body["max_tokens"]!.DeepClone();
                }

                body.Remove("max_tokens");
            }
        }
        else if (!OpenAIModelCatalog.GetOpenAILanguageModelEntry(modelId).Row.ChatTemperature)
        {
            Remove(
                body,
                warnings,
                "temperature",
                "unsupported",
                "temperature",
                "temperature is not supported for the search preview models and has been removed."
            );
        }

        var serviceTier = OpenAIJson.String(openai, "serviceTier");
        if (serviceTier == "flex" && !capabilities.SupportsFlexProcessing)
        {
            body.Remove("service_tier");
            warnings.Add(
                new OpenAICallWarning(
                    "unsupported",
                    "serviceTier",
                    "flex processing is only available for o3, o4-mini, and gpt-5 models"
                )
            );
        }

        if (
            (serviceTier == "priority" || serviceTier == "fast")
            && !capabilities.SupportsPriorityProcessing
        )
        {
            body.Remove("service_tier");
            warnings.Add(
                new OpenAICallWarning(
                    "unsupported",
                    "serviceTier",
                    "priority processing is only available for supported models (gpt-4, gpt-5, gpt-5-mini, o3, o4-mini) and requires Enterprise access. gpt-5-nano is not supported"
                )
            );
        }

        var tools = OpenAIChatTools.Prepare(options.Tools, options.ToolChoice);
        warnings.AddRange(tools.Warnings);
        if (tools.Tools != null)
        {
            body["tools"] = tools.Tools;
        }

        if (tools.ToolChoice != null)
        {
            body["tool_choice"] = tools.ToolChoice;
        }

        return new OpenAIChatPreparedRequest(body, warnings);
    }

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var prepared = Prepare(ModelId, options, _requestModelId, _providerOptionsNames);
        var response = await _http
            .SendJsonStringAsync(
                HttpMethod.Post,
                _url(),
                prepared.Body.StringifyJson(),
                await _headers(options.Headers, cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        var root = ResponseHandlers.ParseJsonResponse(response, ValidateResponse);
        return Parse(root, prepared.Warnings, response.Body, response.Headers);
    }

    // Maps to openaiChatResponseSchema.
    private static JsonElement ValidateResponse(JsonElement value)
    {
        ZodFields.Object(value, "response");
        ZodFields.ResponseMetadata(value);
        if (ZodFields.NullishObject(value, "usage") is { } usage)
        {
            ValidateUsage(usage);
        }

        foreach (var choice in Items(value, "choices"))
        {
            ZodFields.Object(choice, "choices");
            ZodFields.Number(choice, "index");
            ZodFields.NullishString(choice, "finish_reason");
            if (ZodFields.NullishObject(choice, "logprobs") is { } logprobs)
            {
                ValidateLogprobs(logprobs, "content");
                ValidateLogprobs(logprobs, "refusal");
            }

            var message = choice.TryGetProperty("message", out var found) ? found : default;
            ZodFields.Object(message, "message");
            if (ZodFields.NullishString(message, "role") is not (null or "assistant"))
            {
                throw ZodFields.Expected("role", "\"assistant\"");
            }

            ZodFields.NullishString(message, "content");
            ZodFields.NullishString(message, "refusal");
            if (ZodFields.NullishObject(message, "audio") is { } audio)
            {
                ZodFields.NullishString(audio, "transcript");
            }

            foreach (var toolCall in NullishItems(message, "tool_calls"))
            {
                ZodFields.Object(toolCall, "tool_calls");
                ZodFields.NullishString(toolCall, "id");
                RequireLiteral(toolCall, "type", "function");
                var function = toolCall.TryGetProperty("function", out var call) ? call : default;
                ZodFields.Object(function, "function");
                ZodFields.String(function, "name");
                ZodFields.String(function, "arguments");
            }

            foreach (var annotation in NullishItems(message, "annotations"))
            {
                ZodFields.Object(annotation, "annotations");
                RequireLiteral(annotation, "type", "url_citation");
                var citation = annotation.TryGetProperty("url_citation", out var url)
                    ? url
                    : default;
                ZodFields.Object(citation, "url_citation");
                ZodFields.Number(citation, "start_index");
                ZodFields.Number(citation, "end_index");
                ZodFields.String(citation, "url");
                ZodFields.String(citation, "title");
            }
        }

        return value;
    }

    private static void ValidateUsage(JsonElement usage)
    {
        ZodFields.NullishNumber(usage, "prompt_tokens");
        ZodFields.NullishNumber(usage, "completion_tokens");
        ZodFields.NullishNumber(usage, "total_tokens");
        if (ZodFields.NullishObject(usage, "prompt_tokens_details") is { } prompt)
        {
            ZodFields.NullishNumber(prompt, "cached_tokens");
            ZodFields.NullishNumber(prompt, "cache_write_tokens");
        }

        if (ZodFields.NullishObject(usage, "completion_tokens_details") is { } completion)
        {
            ZodFields.NullishNumber(completion, "reasoning_tokens");
            ZodFields.NullishNumber(completion, "accepted_prediction_tokens");
            ZodFields.NullishNumber(completion, "rejected_prediction_tokens");
        }
    }

    private static void ValidateLogprobs(JsonElement logprobs, string name)
    {
        foreach (var token in NullishItems(logprobs, name))
        {
            ValidateToken(token, name);
            foreach (var top in Items(token, "top_logprobs"))
            {
                ValidateToken(top, "top_logprobs");
            }
        }
    }

    private static void ValidateToken(JsonElement token, string name)
    {
        ZodFields.Object(token, name);
        ZodFields.String(token, "token");
        ZodFields.Number(token, "logprob");
    }

    private static void RequireLiteral(JsonElement value, string name, string literal)
    {
        if (ZodFields.String(value, name) != literal)
        {
            throw ZodFields.Expected(name, "\"" + literal + "\"");
        }
    }

    private static JsonElement.ArrayEnumerator Items(JsonElement value, string name) =>
        value.TryGetProperty(name, out var items) && items.ValueKind == JsonValueKind.Array
            ? items.EnumerateArray()
            : throw ZodFields.Expected(name, "array");

    private static IEnumerable<JsonElement> NullishItems(JsonElement value, string name) =>
        value.TryGetProperty(name, out var items) && items.ValueKind != JsonValueKind.Null
            ? Items(value, name)
            : [];

    /// <inheritdoc />
    public async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var prepared = Prepare(ModelId, options, _requestModelId, _providerOptionsNames);
        var body = prepared.Body;
        body["stream"] = true;
        body["stream_options"] = new JsonObject { ["include_usage"] = true };
        var json = body.StringifyJson();
        var sse = await _http
            .OpenSseResponseAsync(
                _url(),
                json,
                await _headers(options.Headers, cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        return sse.ToStreamResult(StreamAsync(options, prepared, sse, cancellationToken), json);
    }

    private async IAsyncEnumerable<LanguageModelStreamPart> StreamAsync(
        LanguageModelCallOptions options,
        OpenAIChatPreparedRequest prepared,
        ProviderSseResponse sse,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var enumerator = sse.Events.GetAsyncEnumerator(cancellationToken);
        try
        {
            var checkedStream = await OpenAIStreamError
                .ThrowIfErrorBeforeOutputAsync(
                    enumerator,
                    ErrorFrame,
                    data => !IsJsonObject(data) || IsOutputChunk(data),
                    url: sse.Url,
                    requestBodyValues: sse.RequestBodyValues,
                    responseHeaders: sse.Headers
                )
                .ConfigureAwait(false);
            yield return new StreamStartStreamPart(ToCallWarnings(prepared.Warnings));
            var state = new StreamState();
            await foreach (var data in checkedStream.ConfigureAwait(false))
            {
                foreach (var part in state.Read(data, options.IncludeRawChunks))
                {
                    yield return part;
                }
            }

            foreach (var part in state.Finish())
            {
                yield return part;
            }
        }
        finally
        {
            await enumerator.DisposeAsync().ConfigureAwait(false);
        }
    }

    internal static LanguageModelGenerateResult Parse(
        JsonElement root,
        IReadOnlyList<OpenAICallWarning> warnings,
        string raw,
        IReadOnlyDictionary<string, string> headers
    )
    {
        var choices = root.GetProperty("choices");
        if (choices.GetArrayLength() == 0)
        {
            throw new InvalidResponseDataException(
                root.Clone(),
                "Response did not contain any choices."
            );
        }

        var choice = choices[0];
        var message = choice.TryGetProperty("message", out var messageElement)
            ? messageElement
            : default;
        var content = new List<GeneratedContent>();
        string? text = null;
        if (
            message.ValueKind == JsonValueKind.Object
            && message.TryGetProperty("content", out var contentElement)
            && contentElement.ValueKind == JsonValueKind.String
        )
        {
            text = contentElement.GetStringValue();
        }

        if (
            string.IsNullOrEmpty(text)
            && message.ValueKind == JsonValueKind.Object
            && message.TryGetProperty("audio", out var audio)
            && audio.ValueKind == JsonValueKind.Object
            && audio.TryGetProperty("transcript", out var transcript)
            && transcript.ValueKind == JsonValueKind.String
        )
        {
            text = transcript.GetStringValue();
        }

        if (!string.IsNullOrEmpty(text))
        {
            content.Add(new GeneratedText(text!));
        }

        // When the model refuses to answer, the API returns the refusal in `refusal` and sets `content` to null.
        // Content and refusal are both returned when the model refuses after answering, so keep both.
        var hasRefusal = false;
        if (
            message.ValueKind == JsonValueKind.Object
            && message.TryGetProperty("refusal", out var refusalElement)
            && refusalElement.ValueKind == JsonValueKind.String
            && !string.IsNullOrEmpty(refusalElement.GetStringValue())
        )
        {
            hasRefusal = true;
            content.Add(new GeneratedText(refusalElement.GetStringValue()!));
        }

        if (
            message.ValueKind == JsonValueKind.Object
            && message.TryGetProperty("tool_calls", out var toolCalls)
            && toolCalls.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var call in toolCalls.EnumerateArray())
            {
                var id =
                    call.TryGetProperty("id", out var idElement)
                    && idElement.ValueKind == JsonValueKind.String
                        ? idElement.GetStringValue()
                        : null;
                var function = call.TryGetProperty("function", out var functionElement)
                    ? functionElement
                    : default;
                var name =
                    function.ValueKind == JsonValueKind.Object
                    && function.TryGetProperty("name", out var nameElement)
                        ? nameElement.GetStringValue() ?? string.Empty
                        : string.Empty;
                var arguments =
                    function.ValueKind == JsonValueKind.Object
                    && function.TryGetProperty("arguments", out var argumentsElement)
                        ? argumentsElement.GetStringValue() ?? "{}"
                        : "{}";
                content.Add(
                    new GeneratedToolCall(
                        string.IsNullOrEmpty(id) ? JsonValues.GenerateId("call_") : id!,
                        name,
                        arguments
                    )
                );
            }
        }

        if (
            message.ValueKind == JsonValueKind.Object
            && message.TryGetProperty("annotations", out var annotations)
            && annotations.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var annotation in annotations.EnumerateArray())
            {
                if (
                    !annotation.TryGetProperty("url_citation", out var citation)
                    || citation.ValueKind != JsonValueKind.Object
                )
                {
                    continue;
                }

                var url = citation.TryGetProperty("url", out var urlElement)
                    ? urlElement.GetStringValue() ?? string.Empty
                    : string.Empty;
                var title =
                    citation.TryGetProperty("title", out var titleElement)
                    && titleElement.ValueKind == JsonValueKind.String
                        ? titleElement.GetStringValue()
                        : null;
                content.Add(new GeneratedSource(JsonValues.GenerateId("source_"), url, title));
            }
        }

        var metadata = new JsonObject();
        if (
            root.TryGetProperty("usage", out var usage)
            && usage.TryGetProperty("completion_tokens_details", out var details)
            && details.ValueKind == JsonValueKind.Object
        )
        {
            if (
                details.TryGetProperty("accepted_prediction_tokens", out var accepted)
                && accepted.ValueKind == JsonValueKind.Number
            )
            {
                metadata["acceptedPredictionTokens"] = accepted.GetDouble();
            }

            if (
                details.TryGetProperty("rejected_prediction_tokens", out var rejected)
                && rejected.ValueKind == JsonValueKind.Number
            )
            {
                metadata["rejectedPredictionTokens"] = rejected.GetDouble();
            }
        }

        if (
            choice.TryGetProperty("logprobs", out var logprobs)
            && logprobs.ValueKind == JsonValueKind.Object
            && logprobs.TryGetProperty("content", out var logprobContent)
            && logprobContent.ValueKind != JsonValueKind.Null
        )
        {
            metadata["logprobs"] = logprobContent.ToNode();
        }

        var rawReason =
            choice.TryGetProperty("finish_reason", out var finish)
            && finish.ValueKind == JsonValueKind.String
                ? finish.GetStringValue()
                : null;
        var responseId = StringOrNull(root, "id");
        var responseModel = StringOrNull(root, "model");
        var created = OpenAIJson.Unix(root, "created");
        return new LanguageModelGenerateResult(
            content,
            MapOpenAIFinishReason(rawReason, hasRefusal),
            OpenAIJson.ChatUsage(
                root.TryGetProperty("usage", out var usageElement)
                    ? usageElement
                    : (JsonElement?)null
            ),
            rawReason,
            ToCallWarnings(warnings),
            responseId,
            OpenAIJson.ProviderMetadata(metadata),
            raw,
            responseModel,
            OpenAIJson.UnixSeconds(created),
            headers
        );
    }

    private static bool HasReasoningSummary(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IReadOnlyList<string> providerOptionsNames
    )
    {
        if (providerOptions is null)
        {
            return false;
        }

        foreach (var name in providerOptionsNames)
        {
            if (
                providerOptions.TryGetValue(name, out var value)
                && value.ValueKind == JsonValueKind.Object
                && value.TryGetProperty("reasoningSummary", out var summary)
                && summary.ValueKind != JsonValueKind.Null
            )
            {
                return true;
            }
        }

        return false;
    }

    private static List<CallWarning> ToCallWarnings(IReadOnlyList<OpenAICallWarning> warnings)
    {
        var result = new List<CallWarning>(warnings.Count);
        foreach (var warning in warnings)
        {
            result.Add(warning.ToCallWarning());
        }

        return result;
    }

    private static void ApplyResponseFormat(
        JsonObject body,
        List<OpenAICallWarning> warnings,
        LanguageModelCallOptions options,
        JsonElement? openai,
        bool strictJsonSchema
    )
    {
        var format = OpenAIJson.Child(openai, "responseFormat");
        JsonElement? schema = options.JsonSchema;
        string? name = options.JsonSchemaName;
        string? description = null;
        string? type = schema != null || options.JsonResponse ? "json" : null;
        if (format != null)
        {
            type = OpenAIJson.String(format, "type") ?? type;
            var formatSchema = OpenAIJson.Child(format, "schema");
            if (formatSchema != null)
            {
                schema = formatSchema;
                type ??= "json";
            }

            name = OpenAIJson.String(format, "name") ?? name;
            description = OpenAIJson.String(format, "description");
        }

        if (type == null)
        {
            return;
        }

        if (type == "json_object" || (type == "json" && schema == null))
        {
            body["response_format"] = new JsonObject { ["type"] = "json_object" };
            return;
        }

        if (schema == null)
        {
            return;
        }

        var normalized = OpenAIJsonSchema.Normalize(schema.Value);
        warnings.AddRange(normalized.Warnings);
        var jsonSchema = new JsonObject
        {
            ["schema"] = normalized.Schema,
            ["strict"] = strictJsonSchema,
            ["name"] = string.IsNullOrEmpty(name) ? "response" : name,
        };
        if (description != null)
        {
            jsonSchema["description"] = description;
        }

        body["response_format"] = new JsonObject
        {
            ["type"] = "json_schema",
            ["json_schema"] = jsonSchema,
        };
    }

    private static string? ResolveEffort(
        JsonElement? openai,
        string? reasoning,
        OpenAILanguageModelCapabilities capabilities,
        List<OpenAICallWarning> warnings
    )
    {
        // Only the Responses API supports `max`.
        var supported = capabilities
            .SupportedReasoningEfforts?.Where(effort => effort != "max")
            .ToList();
        return OpenAILanguageModelCapabilities.ResolveOpenAIReasoningEffort(
            OpenAIJson.String(openai, "reasoningEffort"),
            reasoning,
            supported,
            warnings
        );
    }

    private static bool Contains(IReadOnlyList<string> values, string effort)
    {
        foreach (var value in values)
        {
            if (value == effort)
            {
                return true;
            }
        }

        return false;
    }

    private static (bool Enabled, int? Top) ReadLogprobs(JsonElement? openai)
    {
        var child = OpenAIJson.Child(openai, "logprobs");
        if (child == null)
        {
            return (false, null);
        }

        if (child.Value.ValueKind == JsonValueKind.True)
        {
            return (true, 0);
        }

        if (child.Value.ValueKind == JsonValueKind.False)
        {
            return (false, null);
        }

        if (
            child.Value.ValueKind == JsonValueKind.Number
            && child.Value.TryGetInt32(out var number)
        )
        {
            return (true, number);
        }

        return (false, null);
    }

    private static void Copy(JsonObject body, string name, string? value)
    {
        if (value != null)
        {
            body[name] = value;
        }
    }

    private static void Copy(JsonObject body, string name, JsonNode? value)
    {
        if (value != null)
        {
            body[name] = value;
        }
    }

    private static void Remove(
        JsonObject body,
        List<OpenAICallWarning> warnings,
        string field,
        string type,
        string? feature,
        string? details,
        string? message = null
    )
    {
        if (body[field] == null)
        {
            return;
        }

        body.Remove(field);
        warnings.Add(new OpenAICallWarning(type, feature, details, message));
    }

    private static string? StringOrNull(JsonElement element, string name)
    {
        if (!element.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        var text = value.GetStringValue();
        return string.IsNullOrEmpty(text) ? null : text;
    }

    internal static bool IsJsonObject(string data)
    {
        try
        {
            using var document = SecureJson.ParseDocument(data);
            return document.RootElement.ValueKind == JsonValueKind.Object;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    // OpenAI reports a completed response for refusals, so the refusal is the reason the response ended.
    private static FinishReason MapOpenAIFinishReason(string? raw, bool hasRefusal)
    {
        return hasRefusal && raw == "stop" ? FinishReason.ContentFilter : FinishReasons.Parse(raw);
    }

    private static bool IsOutputChunk(string data)
    {
        if (!IsJsonObject(data))
        {
            return false;
        }

        using var document = SecureJson.ParseDocument(data);
        var root = document.RootElement;
        if (root.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object)
        {
            return false;
        }

        if (
            !root.TryGetProperty("choices", out var choices)
            || choices.ValueKind != JsonValueKind.Array
        )
        {
            return false;
        }

        foreach (var choice in choices.EnumerateArray())
        {
            if (
                !choice.TryGetProperty("delta", out var delta)
                || delta.ValueKind != JsonValueKind.Object
            )
            {
                continue;
            }

            if (
                delta.TryGetProperty("content", out var content)
                && content.ValueKind == JsonValueKind.String
                && (content.GetStringValue() ?? string.Empty).Length > 0
            )
            {
                return true;
            }

            if (
                delta.TryGetProperty("refusal", out var refusal)
                && refusal.ValueKind == JsonValueKind.String
                && (refusal.GetStringValue() ?? string.Empty).Length > 0
            )
            {
                return true;
            }

            if (
                delta.TryGetProperty("tool_calls", out var tools)
                && tools.ValueKind == JsonValueKind.Array
                && tools.GetArrayLength() > 0
            )
            {
                return true;
            }

            if (
                delta.TryGetProperty("annotations", out var annotations)
                && annotations.ValueKind == JsonValueKind.Array
                && annotations.GetArrayLength() > 0
            )
            {
                return true;
            }
        }

        return false;
    }

    internal static JsonElement? ErrorFrame(string data)
    {
        if (!IsJsonObject(data))
        {
            return null;
        }

        using var document = SecureJson.ParseDocument(data);
        return
            document.RootElement.TryGetProperty("error", out var error)
            && error.ValueKind == JsonValueKind.Object
            && error.TryGetProperty("message", out _)
            ? error.Clone()
            : null;
    }

    private sealed class StreamState
    {
        private readonly StreamingToolCallTracker _tools = new StreamingToolCallTracker();
        private bool _metadata;
        private bool _text;
        private bool _hasRefusal;
        private FinishReason _finish = FinishReason.Interrupted; // A clean end without the provider's completion signal is interrupted.
        private string? _rawFinish;
        private LanguageModelUsage? _usage;
        private readonly JsonObject _metadataObject = new JsonObject();
        private bool _failed;

        public IEnumerable<LanguageModelStreamPart> Read(string data, bool includeRaw)
        {
            if (includeRaw)
            {
                yield return new RawStreamPart(data);
            }

            JsonDocument? document = null;
            JsonException? parseError = null;
            try
            {
                document = SecureJson.ParseDocument(data);
            }
            catch (JsonException exception)
            {
                parseError = exception;
            }

            if (parseError != null || document == null)
            {
                _failed = true;
                _finish = FinishReason.Error;
                yield return new ErrorStreamPart(
                    new JsonParseException(
                        data,
                        parseError ?? new JsonException("JSON parsing failed.")
                    )
                );
                yield break;
            }

            using (document)
            {
                var root = document.RootElement;
                if (
                    root.TryGetProperty("error", out var error)
                    && error.ValueKind == JsonValueKind.Object
                )
                {
                    _failed = true;
                    _finish = FinishReason.Error;
                    var streamError = OpenAIStreamError.CreateProviderStreamError(error);
                    if (streamError != null)
                    {
                        yield return new ErrorStreamPart(streamError);
                        yield break;
                    }

                    var message =
                        error.TryGetProperty("message", out var messageElement)
                        && messageElement.ValueKind == JsonValueKind.String
                            ? messageElement.GetStringValue() ?? "stream error"
                            : "stream error";
                    yield return new ErrorStreamPart(message);
                    yield break;
                }

                if (!_metadata)
                {
                    var id = StringOrNull(root, "id");
                    var model = StringOrNull(root, "model");
                    var created = OpenAIJson.UnixSeconds(OpenAIJson.Unix(root, "created"));
                    if (id != null || model != null || created != null)
                    {
                        _metadata = true;
                        yield return new ResponseMetadataStreamPart(id, model, created);
                    }
                }

                if (
                    root.TryGetProperty("usage", out var usage)
                    && usage.ValueKind == JsonValueKind.Object
                )
                {
                    _usage = OpenAIJson.ChatUsage(usage);
                    if (
                        usage.TryGetProperty("completion_tokens_details", out var details)
                        && details.ValueKind == JsonValueKind.Object
                    )
                    {
                        if (
                            details.TryGetProperty("accepted_prediction_tokens", out var accepted)
                            && accepted.ValueKind == JsonValueKind.Number
                        )
                        {
                            _metadataObject["acceptedPredictionTokens"] = accepted.GetDouble();
                        }

                        if (
                            details.TryGetProperty("rejected_prediction_tokens", out var rejected)
                            && rejected.ValueKind == JsonValueKind.Number
                        )
                        {
                            _metadataObject["rejectedPredictionTokens"] = rejected.GetDouble();
                        }
                    }
                }

                if (
                    !root.TryGetProperty("choices", out var choices)
                    || choices.ValueKind != JsonValueKind.Array
                    || choices.GetArrayLength() == 0
                )
                {
                    yield break;
                }

                var choice = choices[0];
                if (
                    choice.TryGetProperty("finish_reason", out var finish)
                    && finish.ValueKind == JsonValueKind.String
                )
                {
                    _rawFinish = finish.GetStringValue();
                    _finish = MapOpenAIFinishReason(_rawFinish, _hasRefusal);
                }

                if (
                    choice.TryGetProperty("logprobs", out var logprobs)
                    && logprobs.ValueKind == JsonValueKind.Object
                    && logprobs.TryGetProperty("content", out var logprobContent)
                    && logprobContent.ValueKind != JsonValueKind.Null
                )
                {
                    _metadataObject["logprobs"] = logprobContent.ToNode();
                }

                if (
                    !choice.TryGetProperty("delta", out var delta)
                    || delta.ValueKind != JsonValueKind.Object
                )
                {
                    yield break;
                }

                // When the model refuses to answer, the API streams the refusal in `refusal` instead of `content`.
                // Content and refusal deltas can both occur, so append each to the same text part.
                var textDeltas = new List<string>();
                if (
                    delta.TryGetProperty("content", out var content)
                    && content.ValueKind == JsonValueKind.String
                    && (content.GetStringValue() ?? string.Empty).Length > 0
                )
                {
                    textDeltas.Add(content.GetStringValue()!);
                }

                if (
                    delta.TryGetProperty("refusal", out var refusal)
                    && refusal.ValueKind == JsonValueKind.String
                    && (refusal.GetStringValue() ?? string.Empty).Length > 0
                )
                {
                    _hasRefusal = true;
                    textDeltas.Add(refusal.GetStringValue()!);
                }

                // Empty `content: ""` deltas keep their previous behavior.
                if (textDeltas.Count == 0 && content.ValueKind == JsonValueKind.String)
                {
                    textDeltas.Add(string.Empty);
                }

                foreach (var text in textDeltas)
                {
                    if (!_text)
                    {
                        _text = true;
                        yield return new TextStartStreamPart("0");
                    }

                    yield return new TextDeltaStreamPart("0", text);
                }

                if (
                    delta.TryGetProperty("tool_calls", out var toolCalls)
                    && toolCalls.ValueKind == JsonValueKind.Array
                )
                {
                    foreach (var call in toolCalls.EnumerateArray())
                    {
                        int? index =
                            call.TryGetProperty("index", out var indexElement)
                            && indexElement.TryGetInt32(out var indexValue)
                                ? indexValue
                                : null;
                        var id =
                            call.TryGetProperty("id", out var idElement)
                            && idElement.ValueKind == JsonValueKind.String
                                ? idElement.GetStringValue()
                                : null;
                        string? name = null;
                        string? arguments = null;
                        var hasArguments = false;
                        if (
                            call.TryGetProperty("function", out var function)
                            && function.ValueKind == JsonValueKind.Object
                        )
                        {
                            if (
                                function.TryGetProperty("name", out var nameElement)
                                && nameElement.ValueKind == JsonValueKind.String
                            )
                            {
                                name = nameElement.GetStringValue();
                            }

                            if (
                                function.TryGetProperty("arguments", out var argumentsElement)
                                && argumentsElement.ValueKind == JsonValueKind.String
                            )
                            {
                                arguments = argumentsElement.GetStringValue();
                                hasArguments = true;
                            }
                        }

                        var input = _tools.ProcessDelta(
                            new StreamingToolCallDelta(
                                index,
                                id,
                                name,
                                hasArguments ? arguments : null
                            )
                        );
                        if (input?.Started == true)
                        {
                            yield return new ToolInputStartStreamPart(input.Id, input.Name);
                        }

                        if (input?.ArgumentsDelta != null)
                        {
                            yield return new ToolInputDeltaStreamPart(
                                input.Id,
                                input.ArgumentsDelta
                            );
                        }
                    }
                }

                if (
                    delta.TryGetProperty("annotations", out var annotations)
                    && annotations.ValueKind == JsonValueKind.Array
                )
                {
                    foreach (var annotation in annotations.EnumerateArray())
                    {
                        if (!annotation.TryGetProperty("url_citation", out var citation))
                        {
                            continue;
                        }

                        var url = citation.TryGetProperty("url", out var urlElement)
                            ? urlElement.GetStringValue() ?? string.Empty
                            : string.Empty;
                        var title =
                            citation.TryGetProperty("title", out var titleElement)
                            && titleElement.ValueKind == JsonValueKind.String
                                ? titleElement.GetStringValue()
                                : null;
                        yield return new SourceStreamPart(
                            JsonValues.GenerateId("source_"),
                            url,
                            title
                        );
                    }
                }
            }
        }

        public IEnumerable<LanguageModelStreamPart> Finish()
        {
            if (_text)
            {
                yield return new TextEndStreamPart("0");
            }

            foreach (var call in _tools.Flush())
            {
                yield return new ToolInputEndStreamPart(call.ToolCallId);
                yield return call;
            }

            if (_failed)
            {
                _finish = FinishReason.Error;
            }

            yield return new FinishStreamPart(
                _finish,
                _usage ?? new LanguageModelUsage(null, null, null),
                _rawFinish,
                OpenAIJson.ProviderMetadata(_metadataObject)
            );
        }
    }
}
