// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAICompatible;

/// <summary>Legacy Completions language model.</summary>
public sealed class OpenAICompatibleCompletionLanguageModel : ILanguageModel
{
    private static readonly string[] KnownOptionNames = { "echo", "logitBias", "suffix", "user" };

    private readonly OpenAICompatibleProvider _provider;
    private readonly string _providerId;
    private readonly string? _requestModelId;

    /// <summary>Creates a completion model.</summary>
    public OpenAICompatibleCompletionLanguageModel(
        OpenAICompatibleProvider provider,
        string modelId
    )
        : this(provider, modelId, null) { }

    /// <summary>Creates a completion model with an explicit provider id.</summary>
    public OpenAICompatibleCompletionLanguageModel(
        OpenAICompatibleProvider provider,
        string modelId,
        string? providerId
    )
        : this(provider, modelId, providerId, null) { }

    /// <summary>
    /// Creates a completion model whose reported <see cref="ModelId"/> differs from the model sent to the API.
    /// <paramref name="requestModelId"/>, when set, is used for the request <c>model</c> and the deployment route.
    /// </summary>
    public OpenAICompatibleCompletionLanguageModel(
        OpenAICompatibleProvider provider,
        string modelId,
        string? providerId,
        string? requestModelId
    )
    {
        _requestModelId = requestModelId;
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _providerId = providerId
            ?? OpenAICompatibleChat.Qualify(provider.Options.ProviderName, "completion");
    }

    /// <inheritdoc />
    public string SpecificationVersion => "V4";

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> SupportedUrls => UrlSupport.None;

    /// <inheritdoc />
    public string Provider => _providerId;

    /// <summary>Provider-options key. The segment before the first dot of <see cref="Provider"/>.</summary>
    public string ProviderOptionsName => OpenAICompatibleChat.BaseProviderName(Provider);

    /// <inheritdoc />
    public string ModelId { get; }

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = options ?? new LanguageModelCallOptions();
        var prepared = Prepare(options, stream: false);
        var headers = await _provider
            .CreateHeadersAsync(options.Headers, cancellationToken)
            .ConfigureAwait(false);
        var response = await _provider
            .PostJsonAsync(
                _provider.CompletionsUri(_requestModelId ?? ModelId),
                prepared.Json,
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        var root = ResponseHandlers.ParseJsonResponse(response, ValidateResponse);
        var choices = root.GetProperty("choices");
        if (choices.GetArrayLength() == 0)
        {
            throw new AiSdkException("Response did not contain any choices.");
        }

        var choice = choices[0];
        var content = new List<GeneratedContent>();
        if (choice.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
        {
            var value = text.GetStringValue();
            if (!string.IsNullOrEmpty(value))
            {
                content.Add(new GeneratedText(value!));
            }
        }

        var raw =
            choice.TryGetProperty("finish_reason", out var finish)
            && finish.ValueKind == JsonValueKind.String
                ? finish.GetStringValue()
                : null;
        var usage = root.TryGetProperty("usage", out var usageElement)
            ? OpenAICompatibleChat.ConvertCompletionUsage(usageElement)
            : new LanguageModelUsage(null, null, null);
        return new LanguageModelGenerateResult(
            content,
            MapFinish(raw),
            usage,
            raw,
            prepared.Warnings,
            Text(root, "id"),
            null,
            response.Body,
            Text(root, "model"),
            Timestamp(root),
            response.Headers
        );
    }

    // Maps to openaiCompatibleCompletionResponseSchema.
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
        }

        return value;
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
            .CreateHeadersAsync(options.Headers, cancellationToken)
            .ConfigureAwait(false);
        var sse = await _provider
            .PostSseAsync(
                _provider.CompletionsUri(_requestModelId ?? ModelId),
                prepared.Json,
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        return new LanguageModelStreamResult(
            new ReleasingAsyncEnumerable<LanguageModelStreamPart>(
                StreamAsync(options, prepared, sse, cancellationToken),
                sse
            ),
            LanguageModelStreamRequest.FromJson(prepared.Json),
            new LanguageModelStreamResponse(sse.Headers),
            sse
        );
    }

    private async IAsyncEnumerable<LanguageModelStreamPart> StreamAsync(
        LanguageModelCallOptions options,
        Prepared prepared,
        OpenAICompatibleSseResponse sse,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        using var disposable = sse;
        yield return new StreamStartStreamPart(prepared.Warnings);

        string? finishRaw = null;
        var sawFinish = false;
        var failed = false;
        JsonElement? usageElement = null;
        var started = false;

        await foreach (var data in sse.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            if (options.IncludeRawChunks)
            {
                yield return new RawStreamPart(data);
            }

            JsonNode? node = null;
            var invalidJson = false;
            try
            {
                node = SecureJson.ParseNode(data);
            }
            catch (JsonException)
            {
                invalidJson = true;
            }

            if (invalidJson)
            {
                failed = true;
                yield return new ErrorStreamPart("The provider stream chunk could not be parsed.");
                continue;
            }

            if (node is not JsonObject root)
            {
                failed = true;
                yield return new ErrorStreamPart("The provider stream chunk could not be parsed.");
                continue;
            }

            if (root["error"] != null)
            {
                failed = true;
                yield return new ErrorStreamPart(ErrorText(root["error"]));
                continue;
            }

            if (!started)
            {
                started = true;
                var created = ReadDouble(root, "created");
                var timestamp = created == 0 ? null : UnixTime.FromSeconds(created);
                yield return new ResponseMetadataStreamPart(
                    AsString(root["id"]),
                    AsString(root["model"]),
                    timestamp
                );
                yield return new TextStartStreamPart("0");
            }

            if (root["usage"] is JsonObject usageObject)
            {
                var usageDocument = usageObject.ToElement();
                usageElement = usageDocument;
            }

            var choice = root["choices"] is JsonArray { Count: > 0 } choices
                ? choices[0] as JsonObject
                : null;
            var finishText = choice == null ? null : AsString(choice["finish_reason"]);
            if (!string.IsNullOrEmpty(finishText))
            {
                finishRaw = finishText;
                sawFinish = true;
            }

            var delta = choice == null ? null : AsString(choice["text"]);
            if (delta != null)
            {
                yield return new TextDeltaStreamPart("0", delta);
            }
        }

        if (started)
        {
            yield return new TextEndStreamPart("0");
        }

        var usage = OpenAICompatibleChat.ConvertCompletionUsage(usageElement);
        var reason =
            failed && !sawFinish ? FinishReason.Error
            : sawFinish ? MapFinish(finishRaw)
            : FinishReason.Other;
        yield return new FinishStreamPart(reason, usage, sawFinish ? finishRaw : null);
    }

    private Prepared Prepare(LanguageModelCallOptions options, bool stream)
    {
        var warnings = new List<CallWarning>();
        var rawName = ProviderOptionsName;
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

        if (options.TopK != null)
        {
            warnings.Add(new CallWarning("unsupported", "topK", null));
        }

        if (options.Tools != null && options.Tools.Count > 0)
        {
            warnings.Add(new CallWarning("unsupported", "tools", null));
        }

        if (options.ToolChoice != null)
        {
            warnings.Add(new CallWarning("unsupported", "toolChoice", null));
        }

        if (
            options.JsonSchema != null
            && options.JsonSchema.Value.ValueKind != JsonValueKind.Undefined
            && options.JsonSchema.Value.ValueKind != JsonValueKind.Null
        )
        {
            warnings.Add(
                new CallWarning(
                    "unsupported",
                    "responseFormat",
                    "JSON response format is not supported."
                )
            );
        }

        var settings = ReadSettings(options.ProviderOptions, rawName, camel);
        var converted = ConvertPrompt(options.Prompt);
        var body = new JsonObject { ["model"] = _requestModelId ?? ModelId };
        if (settings.Echo != null)
        {
            body["echo"] = settings.Echo.Value;
        }

        if (settings.LogitBias != null)
        {
            body["logit_bias"] = settings.LogitBias.DeepClone();
        }

        if (settings.Suffix != null)
        {
            body["suffix"] = settings.Suffix;
        }

        if (settings.User != null)
        {
            body["user"] = settings.User;
        }

        if (options.MaxOutputTokens is { } maxTokens)
        {
            body["max_tokens"] = maxTokens;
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

        foreach (var pair in settings.Extras)
        {
            body[pair.Key] = pair.Value?.DeepClone();
        }

        body["prompt"] = converted.Prompt;
        var stop = new JsonArray();
        if (converted.Stop != null)
        {
            stop.Add(converted.Stop);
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
            if (_provider.Options.IncludeUsage)
            {
                body["stream_options"] = new JsonObject { ["include_usage"] = true };
            }
        }

        return new Prepared(body.StringifyJson(), warnings);
    }

    private static CompletionSettings ReadSettings(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string rawName,
        string camel
    )
    {
        var settings = new CompletionSettings();
        Apply(settings, providerOptions, rawName);
        if (!string.Equals(camel, rawName, StringComparison.Ordinal))
        {
            Apply(settings, providerOptions, camel);
        }

        return settings;
    }

    private static void Apply(
        CompletionSettings settings,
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
                case "echo":
                    if (
                        property.Value.ValueKind == JsonValueKind.True
                        || property.Value.ValueKind == JsonValueKind.False
                    )
                    {
                        settings.Echo = property.Value.GetBoolean();
                    }

                    break;
                case "logitBias":
                    settings.LogitBias = property.Value.ToNode();
                    break;
                case "suffix":
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        settings.Suffix = property.Value.GetStringValue();
                    }

                    break;
                case "user":
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        settings.User = property.Value.GetStringValue();
                    }

                    break;
                default:
                    if (Array.IndexOf(KnownOptionNames, property.Name) < 0)
                    {
                        settings.Extras[property.Name] = property.Value.ToNode();
                    }

                    break;
            }
        }
    }

    private static CompletionPrompt ConvertPrompt(IReadOnlyList<ModelMessage> prompt)
    {
        var text = new StringBuilder();
        var messages = prompt ?? Array.Empty<ModelMessage>();
        var start = 0;
        if (messages.Count > 0 && messages[0] is SystemModelMessage first)
        {
            text.Append(first.Content);
            text.Append("\n\n");
            start = 1;
        }

        for (var i = start; i < messages.Count; i++)
        {
            switch (messages[i])
            {
                case SystemModelMessage:
                    throw new AiSdkException("Unexpected system message in prompt.");
                case UserModelMessage user:
                    text.Append("user:\n");
                    text.Append(UserText(user));
                    text.Append("\n\n");
                    break;
                case AssistantModelMessage assistant:
                    if (assistant.ToolCalls.Count > 0)
                    {
                        throw OpenAICompatibleChat.Unsupported("tool-call messages");
                    }

                    text.Append("assistant:\n");
                    text.Append(assistant.Text ?? string.Empty);
                    text.Append("\n\n");
                    break;
                case ToolModelMessage:
                case ToolApprovalResponseModelMessage:
                    throw OpenAICompatibleChat.Unsupported("tool messages");
                default:
                    throw new AiSdkException("Unsupported role: " + messages[i].Role + ".");
            }
        }

        text.Append("assistant:\n");
        return new CompletionPrompt(text.ToString(), "\nuser:");
    }

    private static string UserText(UserModelMessage user)
    {
        var builder = new StringBuilder();
        foreach (var part in user.Content)
        {
            if (part is TextContentPart text && !string.IsNullOrEmpty(text.Text))
            {
                builder.Append(text.Text);
            }
        }

        return builder.ToString();
    }

    private FinishReason MapFinish(string? raw)
    {
        var mapped = _provider.Options.MapFinishReason?.Invoke(raw);
        return mapped ?? FinishReasons.Parse(raw);
    }

    private static string? Text(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        var text = value.GetStringValue();
        return string.IsNullOrEmpty(text) ? null : text;
    }

    // Some OpenAI-compatible providers use 0 as a placeholder timestamp.
    private static DateTimeOffset? Timestamp(JsonElement root) =>
        root.TryGetProperty("created", out var created)
        && created.ValueKind == JsonValueKind.Number
        && created.TryGetDouble(out var seconds)
        && seconds != 0
            ? UnixTime.FromSeconds(seconds)
            : null;

    private static double? ReadDouble(JsonObject obj, string name) =>
        obj[name] is JsonValue value && value.TryGetValue<double>(out var number) ? number : null;

    private static int? ReadInt(JsonObject obj, string name)
    {
        if (obj[name] is JsonValue value && value.TryGetValue<int>(out var number))
        {
            return number;
        }

        return null;
    }

    private static string? AsString(JsonNode? node)
    {
        if (node is JsonValue value && value.TryGetValue<string>(out var text))
        {
            return text;
        }

        return null;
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

    private sealed class CompletionSettings
    {
        public bool? Echo { get; set; }

        public JsonNode? LogitBias { get; set; }

        public string? Suffix { get; set; }

        public string? User { get; set; }

        public JsonObject Extras { get; } = new();
    }

    private sealed class CompletionPrompt
    {
        public CompletionPrompt(string prompt, string stop)
        {
            Prompt = prompt;
            Stop = stop;
        }

        public string Prompt { get; }

        public string Stop { get; }
    }

    private sealed class Prepared
    {
        public Prepared(string json, List<CallWarning> warnings)
        {
            Json = json;
            Warnings = warnings;
        }

        public string Json { get; }

        public List<CallWarning> Warnings { get; }
    }
}
