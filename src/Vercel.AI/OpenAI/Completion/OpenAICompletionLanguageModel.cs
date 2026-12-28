// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>Completion request body and warnings.</summary>
public sealed class OpenAICompletionPreparedRequest
{
    internal OpenAICompletionPreparedRequest(
        JsonObject body,
        IReadOnlyList<OpenAICallWarning> warnings
    )
    {
        Body = body;
        Warnings = warnings;
    }

    /// <summary>JSON body sent to <c>/completions</c>.</summary>
    public JsonObject Body { get; }

    /// <summary>Warnings produced while preparing the request.</summary>
    public IReadOnlyList<OpenAICallWarning> Warnings { get; }
}

/// <summary>OpenAI legacy completions language model.</summary>
public sealed class OpenAICompletionLanguageModel : ILanguageModel
{
    private readonly OpenAIProvider _provider;

    /// <summary>Creates a completion model.</summary>
    public OpenAICompletionLanguageModel(OpenAIProvider provider, string modelId)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
    }

    /// <inheritdoc />
    public string SpecificationVersion => "V4";

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> SupportedUrls => UrlSupport.None;

    /// <inheritdoc />
    public string Provider => _provider.Name + ".completion";

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>Builds the completions body. <paramref name="stream"/> adds streaming fields.</summary>
    public static OpenAICompletionPreparedRequest Prepare(
        string modelId,
        LanguageModelCallOptions options,
        bool stream
    )
    {
        options ??= new LanguageModelCallOptions();
        var warnings = new List<OpenAICallWarning>();
        var openai = OpenAIJson.Provider(options.ProviderOptions);
        if (options.TopK != null)
        {
            warnings.Add(new OpenAICallWarning("unsupported", "topK", null));
        }

        if (options.Tools is { Count: > 0 })
        {
            warnings.Add(new OpenAICallWarning("unsupported", "tools", null));
        }

        if (options.ToolChoice != null)
        {
            warnings.Add(new OpenAICallWarning("unsupported", "toolChoice", null));
        }

        if (options.JsonSchema != null)
        {
            warnings.Add(
                new OpenAICallWarning(
                    "unsupported",
                    "responseFormat",
                    "JSON response format is not supported."
                )
            );
        }

        var prompt = ConvertPrompt(options.Prompt);
        var body = new JsonObject { ["model"] = modelId, ["prompt"] = prompt.Prompt };
        if (OpenAIJson.Bool(openai, "echo") is { } echo)
        {
            body["echo"] = echo;
        }

        var logitBias = OpenAIJson.Node(OpenAIJson.Child(openai, "logitBias"));
        if (logitBias != null)
        {
            body["logit_bias"] = logitBias;
        }

        var logprobs = OpenAIJson.Child(openai, "logprobs");
        if (logprobs != null && logprobs.Value.ValueKind == JsonValueKind.True)
        {
            body["logprobs"] = 0;
        }
        else if (logprobs != null && logprobs.Value.ValueKind == JsonValueKind.Number)
        {
            body["logprobs"] = logprobs.Value.GetInt32();
        }

        var suffix = OpenAIJson.String(openai, "suffix");
        if (suffix != null)
        {
            body["suffix"] = suffix;
        }

        var user = OpenAIJson.String(openai, "user");
        if (user != null)
        {
            body["user"] = user;
        }

        if (options.MaxOutputTokens is { } max)
        {
            body["max_tokens"] = max;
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

        if (options.Seed is { } seed)
        {
            body["seed"] = seed;
        }

        var stop = new JsonArray();
        foreach (var sequence in prompt.Stop)
        {
            stop.Add(sequence);
        }

        if (options.StopSequences != null)
        {
            foreach (var sequence in options.StopSequences)
            {
                stop.Add(sequence);
            }
        }

        if (stop.Count > 0)
        {
            body["stop"] = stop;
        }

        if (stream)
        {
            body["stream"] = true;
            body["stream_options"] = new JsonObject { ["include_usage"] = true };
        }

        return new OpenAICompletionPreparedRequest(body, warnings);
    }

    /// <summary>Converts messages into a completion prompt and the default stop sequence.</summary>
    public static OpenAICompletionPrompt ConvertPrompt(IReadOnlyList<ModelMessage> prompt)
    {
        var text = new StringBuilder();
        var index = 0;
        if (prompt.Count > 0 && prompt[0] is SystemModelMessage first)
        {
            text.Append(first.Content);
            text.Append("\n\n");
            index = 1;
        }

        for (var i = index; i < prompt.Count; i++)
        {
            var message = prompt[i];
            switch (message)
            {
                case SystemModelMessage:
                    throw new AiSdkException("Unexpected system message in prompt: ${content}");
                case UserModelMessage user:
                    var userText = new StringBuilder();
                    foreach (var part in user.Content)
                    {
                        if (
                            part is TextContentPart textPart
                            && !string.IsNullOrEmpty(textPart.Text)
                        )
                        {
                            userText.Append(textPart.Text);
                        }
                    }

                    text.Append("user:\n");
                    text.Append(userText);
                    text.Append("\n\n");
                    break;
                case AssistantModelMessage assistant:
                    if (assistant.ToolCalls.Count > 0)
                    {
                        throw new AiSdkException("tool-call messages");
                    }

                    text.Append("assistant:\n");
                    text.Append(assistant.Text ?? string.Empty);
                    text.Append("\n\n");
                    break;
                case ToolModelMessage:
                case ToolApprovalResponseModelMessage:
                    throw new AiSdkException("tool messages");
                default:
                    throw new AiSdkException("Unsupported role: " + message.Role);
            }
        }

        text.Append("assistant:\n");
        return new OpenAICompletionPrompt(text.ToString(), new[] { "\nuser:" });
    }

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var prepared = Prepare(ModelId, options, false);
        var response = await _provider
            .Http.SendJsonStringAsync(
                HttpMethod.Post,
                ApiKeys.Combine(_provider.Options.BaseUrl, "completions"),
                prepared.Body.StringifyJson(),
                await _provider
                    .CreateOpenAIHeadersAsync(options.Headers, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        var root = ResponseHandlers.ParseJsonResponse(response, ValidateResponse);
        var choice = root.GetProperty("choices")[0];
        var text = choice.TryGetProperty("text", out var textElement)
            ? textElement.GetStringValue() ?? string.Empty
            : string.Empty;
        var rawReason =
            choice.TryGetProperty("finish_reason", out var finish)
            && finish.ValueKind == JsonValueKind.String
                ? finish.GetStringValue()
                : null;
        var metadata = new JsonObject();
        if (
            choice.TryGetProperty("logprobs", out var logprobs)
            && logprobs.ValueKind != JsonValueKind.Null
        )
        {
            metadata["logprobs"] = logprobs.ToNode();
        }

        return new LanguageModelGenerateResult(
            new GeneratedContent[] { new GeneratedText(text) },
            FinishReasons.Parse(rawReason),
            OpenAIJson.CompletionUsage(
                root.TryGetProperty("usage", out var usage) ? usage : (JsonElement?)null
            ),
            rawReason,
            ToCallWarnings(prepared.Warnings),
            StringOrNull(root, "id"),
            OpenAIJson.ProviderMetadata(metadata),
            response.Body,
            StringOrNull(root, "model"),
            OpenAIJson.UnixSeconds(OpenAIJson.Unix(root, "created")),
            response.Headers,
            request: LanguageModelStreamRequest.FromJson(prepared.Body.StringifyJson())
        );
    }

    // Maps to openaiCompletionResponseSchema.
    private static JsonElement ValidateResponse(JsonElement value)
    {
        ZodFields.Object(value, "response");
        ZodFields.ResponseMetadata(value);
        if (ZodFields.NullishObject(value, "usage") is { } usage)
        {
            ZodFields.Number(usage, "prompt_tokens");
            ZodFields.Number(usage, "completion_tokens");
            ZodFields.Number(usage, "total_tokens");
        }

        if (
            !value.TryGetProperty("choices", out var choices)
            || choices.ValueKind != JsonValueKind.Array
        )
        {
            throw ZodFields.Expected("choices", "array");
        }

        foreach (var choice in choices.EnumerateArray())
        {
            ZodFields.Object(choice, "choices");
            ZodFields.String(choice, "text");
            ZodFields.String(choice, "finish_reason");
            if (ZodFields.NullishObject(choice, "logprobs") is { } logprobs)
            {
                RequireArray(logprobs, "tokens", JsonValueKind.String);
                RequireArray(logprobs, "token_logprobs", JsonValueKind.Number);
                if (
                    logprobs.TryGetProperty("top_logprobs", out var top)
                    && top.ValueKind != JsonValueKind.Null
                    && (
                        top.ValueKind != JsonValueKind.Array
                        || top.EnumerateArray()
                            .Any(item =>
                                item.ValueKind != JsonValueKind.Object
                                || item.EnumerateObject()
                                    .Any(pair => pair.Value.ValueKind != JsonValueKind.Number)
                            )
                    )
                )
                {
                    throw ZodFields.Expected("top_logprobs", "array");
                }
            }
        }

        return value;
    }

    private static void RequireArray(JsonElement value, string name, JsonValueKind kind)
    {
        if (
            !value.TryGetProperty(name, out var items)
            || items.ValueKind != JsonValueKind.Array
            || items.EnumerateArray().Any(item => item.ValueKind != kind)
        )
        {
            throw ZodFields.Expected(name, "array");
        }
    }

    /// <inheritdoc />
    public async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var prepared = Prepare(ModelId, options, true);
        var json = prepared.Body.StringifyJson();
        var sse = await _provider
            .Http.OpenSseResponseAsync(
                ApiKeys.Combine(_provider.Options.BaseUrl, "completions"),
                json,
                await _provider
                    .CreateOpenAIHeadersAsync(options.Headers, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        return sse.ToStreamResult(StreamAsync(options, prepared, sse, cancellationToken), json);
    }

    private async IAsyncEnumerable<LanguageModelStreamPart> StreamAsync(
        LanguageModelCallOptions options,
        OpenAICompletionPreparedRequest prepared,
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
                    OpenAIChatLanguageModel.ErrorFrame,
                    data => !OpenAIChatLanguageModel.IsJsonObject(data) || IsOutputChunk(data),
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

    private static bool IsOutputChunk(string data)
    {
        try
        {
            using var document = SecureJson.ParseDocument(data);
            var root = document.RootElement;
            if (
                root.ValueKind != JsonValueKind.Object
                || root.TryGetProperty("error", out _)
                || !root.TryGetProperty("choices", out var choices)
                || choices.ValueKind != JsonValueKind.Array
            )
            {
                return false;
            }

            foreach (var choice in choices.EnumerateArray())
            {
                if (
                    choice.TryGetProperty("text", out var text)
                    && text.ValueKind == JsonValueKind.String
                    && (text.GetStringValue() ?? string.Empty).Length > 0
                )
                {
                    return true;
                }
            }

            return false;
        }
        catch (JsonException)
        {
            return false;
        }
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

    private static List<CallWarning> ToCallWarnings(IReadOnlyList<OpenAICallWarning> warnings)
    {
        var result = new List<CallWarning>(warnings.Count);
        foreach (var warning in warnings)
        {
            result.Add(warning.ToCallWarning());
        }

        return result;
    }

    private sealed class StreamState
    {
        private readonly JsonObject _metadata = new JsonObject();
        private bool _started;
        private FinishReason _finish = FinishReason.Interrupted; // A clean end without the provider's completion signal is interrupted.
        private string? _rawFinish;
        private LanguageModelUsage? _usage;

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
                Fail();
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
                    Fail();
                    var streamError = OpenAIStreamError.CreateProviderStreamError(error);
                    yield return streamError != null
                        ? new ErrorStreamPart(streamError)
                        : new ErrorStreamPart(StringOrNull(error, "message") ?? "stream error");
                    yield break;
                }

                if (!_started)
                {
                    _started = true;
                    yield return new ResponseMetadataStreamPart(
                        StringOrNull(root, "id"),
                        StringOrNull(root, "model"),
                        OpenAIJson.UnixSeconds(OpenAIJson.Unix(root, "created"))
                    );
                    yield return new TextStartStreamPart("0");
                }

                if (
                    root.TryGetProperty("usage", out var usage)
                    && usage.ValueKind == JsonValueKind.Object
                )
                {
                    _usage = OpenAIJson.CompletionUsage(usage);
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
                    _finish = FinishReasons.Parse(_rawFinish);
                }

                if (
                    choice.TryGetProperty("logprobs", out var logprobs)
                    && logprobs.ValueKind != JsonValueKind.Null
                )
                {
                    _metadata["logprobs"] = logprobs.ToNode();
                }

                var text = StringOrNull(choice, "text");
                if (text != null)
                {
                    yield return new TextDeltaStreamPart("0", text);
                }
            }
        }

        public IEnumerable<LanguageModelStreamPart> Finish()
        {
            if (_started)
            {
                yield return new TextEndStreamPart("0");
            }

            yield return new FinishStreamPart(
                _finish,
                _usage ?? new LanguageModelUsage(null, null, null),
                _rawFinish,
                OpenAIJson.ProviderMetadata(_metadata)
            );
        }

        private void Fail()
        {
            _finish = FinishReason.Error;
            _rawFinish = null;
        }
    }
}

/// <summary>A completion prompt and its default stop sequences.</summary>
public sealed class OpenAICompletionPrompt
{
    internal OpenAICompletionPrompt(string prompt, IReadOnlyList<string> stop)
    {
        Prompt = prompt;
        Stop = stop;
    }

    /// <summary>Prompt text.</summary>
    public string Prompt { get; }

    /// <summary>Stop sequences implied by the prompt.</summary>
    public IReadOnlyList<string> Stop { get; }
}
