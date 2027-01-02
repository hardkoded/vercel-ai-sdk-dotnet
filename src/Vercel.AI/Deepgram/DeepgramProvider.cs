// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;
using TranscriptSegment = Vercel.AI.Operations.TranscriptSegment;

namespace Vercel.AI.Deepgram;

/// <summary>Deepgram settings.</summary>
public class DeepgramOptions : OpenAICompatibleOptions
{
    /// <summary>Clock used for response timestamps. Defaults to UTC now.</summary>
    public Func<DateTimeOffset>? Clock { get; set; }

    /// <summary>Overrides the Flux keepalive interval. Maps to the 30 s <c>KEEPALIVE_INTERVAL_MS</c>.</summary>
    internal TimeSpan? FluxKeepaliveInterval { get; set; }

    /// <summary>Custom WebSocket implementation for streaming transcription. Defaults to <c>ClientWebSocket</c>.</summary>
    public WebSocketFactory? WebSocket { get; set; }
}

/// <summary>Parsed Deepgram error body.</summary>
public sealed class DeepgramErrorData
{
    /// <summary>Creates parsed error data.</summary>
    public DeepgramErrorData(string errCode, string errMsg, string? requestId)
    {
        ErrCode = errCode ?? string.Empty;
        ErrMsg = errMsg ?? string.Empty;
        RequestId = requestId;
    }

    /// <summary>Error code, such as <c>INVALID_AUTH</c>.</summary>
    public string ErrCode { get; }

    /// <summary>Error message.</summary>
    public string ErrMsg { get; }

    /// <summary>Request id, when Deepgram sends one.</summary>
    public string? RequestId { get; }
}

/// <summary>Result of parsing a Deepgram error body.</summary>
public sealed class DeepgramErrorParseResult
{
    /// <summary>Creates a parse result.</summary>
    public DeepgramErrorParseResult(bool success, DeepgramErrorData? value)
    {
        Success = success;
        Value = value;
        RawValue = value;
    }

    /// <summary>True when <c>err_code</c> and <c>err_msg</c> were present.</summary>
    public bool Success { get; }

    /// <summary>Parsed error.</summary>
    public DeepgramErrorData? Value { get; }

    /// <summary>Same payload as <see cref="Value"/>.</summary>
    public DeepgramErrorData? RawValue { get; }
}

/// <summary>Parses Deepgram error JSON.</summary>
public static class DeepgramError
{
    /// <summary>Parses an <c>err_code</c>/<c>err_msg</c> body.</summary>
    public static DeepgramErrorParseResult Parse(string? json)
    {
        if (!string.IsNullOrWhiteSpace(json))
        {
            try
            {
                using var document = SecureJson.ParseDocument(json!);
                var root = document.RootElement;
                if (
                    root.ValueKind == JsonValueKind.Object
                    && root.TryGetProperty("err_code", out var code)
                    && code.ValueKind == JsonValueKind.String
                    && root.TryGetProperty("err_msg", out var message)
                    && message.ValueKind == JsonValueKind.String
                )
                {
                    var requestId =
                        root.TryGetProperty("request_id", out var id)
                        && id.ValueKind == JsonValueKind.String
                            ? id.GetStringValue()
                            : null;
                    return new DeepgramErrorParseResult(
                        true,
                        new DeepgramErrorData(
                            code.GetStringValue()!,
                            message.GetStringValue()!,
                            requestId
                        )
                    );
                }
            }
            catch (JsonException) { }
        }

        return new DeepgramErrorParseResult(false, null);
    }
}

/// <summary>Response metadata for one Deepgram call.</summary>
public sealed class DeepgramResponse
{
    /// <summary>Creates response metadata.</summary>
    public DeepgramResponse(
        DateTimeOffset timestamp,
        string modelId,
        IReadOnlyDictionary<string, string> headers,
        JsonElement? body
    )
    {
        Timestamp = timestamp;
        ModelId = modelId ?? string.Empty;
        Headers = headers ?? new Dictionary<string, string>();
        Body = body;
    }

    /// <summary>Timestamp captured when the call started.</summary>
    public DateTimeOffset Timestamp { get; }

    /// <summary>Model id.</summary>
    public string ModelId { get; }

    /// <summary>Response headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>JSON response body. Speech calls return audio, so this is null for them.</summary>
    public JsonElement? Body { get; }
}

/// <summary>One Deepgram text-to-speech call.</summary>
public sealed class DeepgramSpeechRequest
{
    /// <summary>Creates a speech request.</summary>
    public DeepgramSpeechRequest(string text)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    /// <summary>Text to speak.</summary>
    public string Text { get; }

    /// <summary>
    /// Voice of the <c>aura</c>, <c>aura-2</c> and <c>flux</c> family ids, where it becomes part of the model id: a name
    /// (<c>thalia</c>) or a full name of the same family (<c>aura-2-thalia-en</c>). When it is omitted, a default English voice is used.
    /// </summary>
    public string? Voice { get; set; }

    /// <summary>Output format, such as <c>mp3</c>, <c>wav</c>, or <c>linear16_16000</c>.</summary>
    public string OutputFormat { get; set; } = "mp3";

    /// <summary>Speaking rate, sent as the <c>speed</c> query parameter.</summary>
    public double? Speed { get; set; }

    /// <summary>Language. Used to compose family model ids. <c>auto</c> uses the language of a full voice name, or <c>en</c>.</summary>
    public string? Language { get; set; }

    /// <summary>Ignored. Deepgram does not accept instructions; a warning is returned.</summary>
    public string? Instructions { get; set; }

    /// <summary>Provider options. The <c>deepgram</c> object is read.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }

    internal JsonElement? ProviderOptionsElement => OperationJson.ToElement(ProviderOptions);

    /// <summary>Headers merged over the provider headers.</summary>
    public IDictionary<string, string>? Headers { get; set; }
}

/// <summary>Synthesized Deepgram audio.</summary>
public sealed class DeepgramSpeechResult
{
    /// <summary>Creates a speech result.</summary>
    public DeepgramSpeechResult(
        byte[] audio,
        string mediaType,
        IReadOnlyList<ModelWarning> warnings,
        string requestBody,
        DeepgramResponse response,
        JsonElement providerMetadata,
        AudioUsage? usage = null
    )
    {
        Usage = usage;
        Audio = audio ?? Array.Empty<byte>();
        MediaType = mediaType ?? "audio/mpeg";
        Warnings = warnings ?? Array.Empty<ModelWarning>();
        RequestBody = requestBody ?? string.Empty;
        Response = response;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Audio bytes.</summary>
    public byte[] Audio { get; }

    /// <summary>Response media type.</summary>
    public string MediaType { get; }

    /// <summary>Warnings for ignored or adjusted settings.</summary>
    public IReadOnlyList<ModelWarning> Warnings { get; }

    /// <summary>JSON request body.</summary>
    public string RequestBody { get; }

    /// <summary>Response metadata.</summary>
    public DeepgramResponse Response { get; }

    /// <summary><c>{ "deepgram": { ... } }</c> with model and usage details from the <c>dg-*</c> response headers.</summary>
    public JsonElement ProviderMetadata { get; }

    /// <summary>Characters billed, from the <c>dg-char-count</c> header. Null when the header is absent.</summary>
    public AudioUsage? Usage { get; }
}

/// <summary>Provider options and headers for one Deepgram transcription.</summary>
public sealed class DeepgramTranscriptionRequest
{
    /// <summary>Provider options. The <c>deepgram</c> object is read.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }

    internal JsonElement? ProviderOptionsElement => OperationJson.ToElement(ProviderOptions);

    /// <summary>Headers merged over the provider headers.</summary>
    public IDictionary<string, string>? Headers { get; set; }
}

/// <summary>Deepgram transcription with word timings and response metadata.</summary>
public sealed class DeepgramTranscriptionResult
{
    /// <summary>Creates a transcription result.</summary>
    public DeepgramTranscriptionResult(
        string text,
        IReadOnlyList<TranscriptSegment> segments,
        string? language,
        double? durationInSeconds,
        IReadOnlyList<ModelWarning> warnings,
        DeepgramResponse response
    )
        : this(text, segments, language, durationInSeconds, warnings, response, null, null) { }

    /// <summary>Creates a transcription result with provider metadata and response warnings.</summary>
    public DeepgramTranscriptionResult(
        string text,
        IReadOnlyList<TranscriptSegment> segments,
        string? language,
        double? durationInSeconds,
        IReadOnlyList<ModelWarning> warnings,
        DeepgramResponse response,
        DeepgramTranscriptionProviderMetadata? providerMetadata,
        IReadOnlyList<OperationWarning>? responseWarnings
    )
    {
        ProviderMetadata = providerMetadata;
        ResponseWarnings = responseWarnings ?? Array.Empty<OperationWarning>();
        Text = text ?? string.Empty;
        Segments = segments ?? Array.Empty<TranscriptSegment>();
        Language = language;
        DurationInSeconds = durationInSeconds;
        Warnings = warnings ?? Array.Empty<ModelWarning>();
        Response = response;
    }

    /// <summary>Transcript of the first channel.</summary>
    public string Text { get; }

    /// <summary>One segment per word.</summary>
    public IReadOnlyList<TranscriptSegment> Segments { get; }

    /// <summary>Detected language, when language detection ran.</summary>
    public string? Language { get; }

    /// <summary>Audio duration from the response metadata.</summary>
    public double? DurationInSeconds { get; }

    /// <summary>Warnings for ignored settings.</summary>
    public IReadOnlyList<ModelWarning> Warnings { get; }

    /// <summary>Response metadata.</summary>
    public DeepgramResponse Response { get; }

    /// <summary>
    /// Audio intelligence, entities and speaker labels, when Deepgram returned any of them. Maps to
    /// <c>providerMetadata.deepgram</c>.
    /// </summary>
    public DeepgramTranscriptionProviderMetadata? ProviderMetadata { get; }

    /// <summary>Features Deepgram accepted but did not run, from <c>metadata.warnings</c>.</summary>
    public IReadOnlyList<OperationWarning> ResponseWarnings { get; }
}

/// <summary>Deepgram provider.</summary>
public sealed class DeepgramProvider : OpenAICompatibleProvider
{
    /// <summary>Provider id.</summary>
    public const string ProviderId = "deepgram";

    /// <summary>Default API origin.</summary>
    public const string DefaultBaseUrl = "https://api.deepgram.com";

    private readonly ProviderHttp _http;

    /// <summary>Creates a provider.</summary>
    public DeepgramProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
        : base(Prepare(options), httpClient)
    {
        _http = new ProviderHttp(httpClient ?? throw new ArgumentNullException(nameof(httpClient)));
    }

    /// <inheritdoc />
    public override ILanguageModel LanguageModel(string modelId)
    {
        throw new NoSuchModelError(modelId, "languageModel");
    }

    /// <inheritdoc />
    public override IEmbeddingModel EmbeddingModel(string modelId)
    {
        throw new NoSuchModelError(modelId, "embeddingModel");
    }

    /// <inheritdoc />
    public override IImageModel ImageModel(string modelId)
    {
        throw new NoSuchModelError(modelId, "imageModel");
    }

    /// <summary>Creates a provider.</summary>
    public static new DeepgramProvider Create(
        OpenAICompatibleOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        return new DeepgramProvider(client, options);
    }

    private static OpenAICompatibleOptions Prepare(OpenAICompatibleOptions? options)
    {
        options = options?.Copy() ?? new OpenAICompatibleOptions();
        options.ProviderName = ProviderId;
        options.BaseUrl =
            string.IsNullOrEmpty(options.BaseUrl) || options.BaseUrl == "https://api.openai.com/v1"
                ? DefaultBaseUrl
                : options.BaseUrl;
        options.ApiKeyEnvironmentVariable = "DEEPGRAM_API_KEY";
        options.SupportsEmbeddings = false;
        options.SupportsImages = false;
        options.ApiKeyStyle = ApiKeyStyle.Token;
        options.UserAgent = ProviderExchange.UserAgent("deepgram");
        return options;
    }

    /// <inheritdoc />
    public override ITranscriptionModel TranscriptionModel(string modelId) =>
        new DeepgramTranscriptionModel(this, modelId);

    /// <inheritdoc />
    public override ISpeechModel SpeechModel(string modelId) =>
        new DeepgramSpeechModel(this, modelId);

    /// <summary>Posts raw audio to <c>/v1/listen?model=</c>.</summary>
    public Task<DeepgramTranscriptionResult> TranscribeAsync(
        string modelId,
        AudioInput audio,
        DeepgramTranscriptionRequest? request,
        CancellationToken cancellationToken
    )
    {
        return new DeepgramTranscriptionModel(this, modelId).TranscribeAsync(
            audio,
            request,
            cancellationToken
        );
    }

    /// <summary>The WebSocket factory for streaming transcription.</summary>
    internal WebSocketFactory? WebSocket => (Options as DeepgramOptions)?.WebSocket;

    /// <summary>Time without audio after which a Flux stream sends a keepalive. Tests shorten it.</summary>
    internal TimeSpan? FluxKeepaliveInterval => (Options as DeepgramOptions)?.FluxKeepaliveInterval;

    internal DateTimeOffset Now()
    {
        var clock = (Options as DeepgramOptions)?.Clock;
        return clock != null ? clock() : DateTimeOffset.UtcNow;
    }

    internal FetchFunction Fetch => _http.ToFetchFunction();

    internal string Url(string path, IReadOnlyList<KeyValuePair<string, string>> query) =>
        ApiKeys.Combine(Options.BaseUrl, path).AbsoluteUri
        + "?"
        + string.Join(
            "&",
            query.Select(pair =>
                pair.Key + "=" + DeepgramStreamingTranscription.FormEncode(pair.Value)
            )
        );

    internal async Task<IReadOnlyDictionary<string, string?>> CreateRequestHeadersAsync(
        IDictionary<string, string>? headers,
        CancellationToken cancellationToken
    )
    {
        var merged = ProviderExchange.Merge(
            await CreateHeadersAsync(cancellationToken).ConfigureAwait(false),
            headers
        );
        ProviderExchange.AddUserAgent(merged, "deepgram");
        return merged;
    }

    private static JsonElement? DeepgramObject(JsonElement? providerOptions)
    {
        return
            providerOptions is { ValueKind: JsonValueKind.Object } bag
            && bag.TryGetProperty("deepgram", out var value)
            && value.ValueKind == JsonValueKind.Object
            ? value
            : null;
    }

    private static JsonElement? Child(JsonElement? parent, string name)
    {
        return
            parent != null
            && parent.Value.ValueKind == JsonValueKind.Object
            && parent.Value.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null
            ? value
            : null;
    }

    private static string QueryValue(JsonElement value)
    {
        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetStringValue()!,
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.Number => value.GetDouble().ToString(CultureInfo.InvariantCulture),
            JsonValueKind.Array => string.Join(",", value.EnumerateArray().Select(QueryValue)),
            _ => value.GetRawText(),
        };
    }

    /// <summary>Deepgram Aura text-to-speech model.</summary>
    public sealed class DeepgramSpeechModel : ISpeechModel, IStreamingSpeechCaller
    {
        private static readonly string[] Pcm = { "linear16", "mulaw", "alaw" };
        private static readonly string[] NoContainer = { "mp3", "flac", "aac" };
        private static readonly string[] FixedRate = { "mp3", "opus", "aac" };
        private static readonly string[] NoBitRate = { "linear16", "mulaw", "alaw", "flac" };

        private readonly DeepgramProvider _provider;

        /// <summary>Creates a speech model.</summary>
        public DeepgramSpeechModel(DeepgramProvider provider, string modelId)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        }

        /// <inheritdoc />
        public string Provider => "deepgram.speech";

        /// <inheritdoc />
        public string ModelId { get; }

        /// <inheritdoc />
        public async Task<SpeechResult> DoGenerateAsync(
            SpeechCallOptions options,
            CancellationToken cancellationToken
        )
        {
            options = options ?? throw new ArgumentNullException(nameof(options));
            var result = await GenerateAsync(ToRequest(options), cancellationToken)
                .ConfigureAwait(false);
            return new SpeechResult(result.Audio, result.MediaType, result.Usage);
        }

        /// <inheritdoc />
        public async Task<SpeechModelResult> DoGenerateAsync(
            SpeechModelCall call,
            CancellationToken cancellationToken
        )
        {
            call = call ?? throw new ArgumentNullException(nameof(call));
            var request = new DeepgramSpeechRequest(call.Text)
            {
                Voice = call.Voice,
                Speed = call.Speed,
                Language = call.Language,
                Instructions = call.Instructions,
                ProviderOptions =
                    call.ProviderOptionsElement.ValueKind == JsonValueKind.Object
                        ? call.ProviderOptions
                        : null,
                Headers = call.Headers.ToDictionary(pair => pair.Key, pair => pair.Value),
            };
            if (!string.IsNullOrEmpty(call.OutputFormat))
            {
                request.OutputFormat = call.OutputFormat!;
            }

            var result = await GenerateAsync(request, cancellationToken).ConfigureAwait(false);
            var headers = result.Response.Headers.ToDictionary(
                pair => pair.Key,
                pair => pair.Value,
                StringComparer.OrdinalIgnoreCase
            );
            headers["Content-Type"] = result.MediaType;
            return new SpeechModelResult(
                result.Audio,
                result.Warnings.Select(DeepgramSpeechStream.ToOperationWarning).ToList(),
                result.ProviderMetadata,
                new ProviderResponse(
                    headers,
                    result.Response.Body,
                    timestamp: result.Response.Timestamp.UtcDateTime,
                    modelId: result.Response.ModelId
                ),
                new ProviderRequest(result.RequestBody)
            );
        }

        /// <inheritdoc />
        public async Task<SpeechModelStreamResult> DoStreamAsync(
            SpeechModelStreamCall call,
            CancellationToken cancellationToken
        )
        {
            call = call ?? throw new ArgumentNullException(nameof(call));
            try
            {
                return await DeepgramSpeechStream
                    .StreamDeepgramSpeechAsync(ModelId, _provider, call, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception)
            {
                // The provider owns the text stream once doStream is called.
                try
                {
                    await call.Text.CancelAsync().ConfigureAwait(false);
                }
                catch (Exception)
                {
                    // The original failure is the one to report.
                }

                throw;
            }
        }

        private static DeepgramSpeechRequest ToRequest(SpeechCallOptions options)
        {
            var request = new DeepgramSpeechRequest(options.Text)
            {
                Voice = options.Voice,
                Speed = options.Speed,
                Language = options.Language,
                Instructions = options.Instructions,
            };
            if (!string.IsNullOrEmpty(options.OutputFormat))
            {
                request.OutputFormat = options.OutputFormat!;
            }

            if (options.ProviderOptions is { } providerOptions)
            {
                var bag = new JsonObject();
                foreach (var pair in providerOptions)
                {
                    bag[pair.Key] = pair.Value.ToNode();
                }

                var document = bag.ToElement();
                request.ProviderOptions = OperationJson.ToDictionary(document);
            }

            if (options.Headers is { } headers)
            {
                request.Headers = headers
                    .Where(pair => pair.Value != null)
                    .ToDictionary(pair => pair.Key, pair => pair.Value!);
            }

            return request;
        }

        /// <summary>Synthesizes speech with <c>/v1/speak</c> (Aura) or <c>/v2/speak</c> (Flux).</summary>
        /// <remarks>
        /// <c>providerOptions.deepgram.callback</c> is rejected with an <see cref="Vercel.AI.Operations.InvalidArgumentException"/>: with a callback URL
        /// Deepgram answers with a JSON acknowledgement instead of audio. <c>callbackMethod</c> is ignored with an unsupported warning.
        /// </remarks>
        public async Task<DeepgramSpeechResult> GenerateAsync(
            DeepgramSpeechRequest request,
            CancellationToken cancellationToken
        )
        {
            request = request ?? throw new ArgumentNullException(nameof(request));
            var timestamp = _provider.Now();
            var warnings = new List<ModelWarning>();
            var deepgram = DeepgramObject(request.ProviderOptionsElement);
            if (deepgram is { } speechOptions)
            {
                DeepgramSpeechModelOptions.ValidateProviderOptions(speechOptions);
            }

            // With a `callback` URL Deepgram processes the request asynchronously and answers with a JSON
            // acknowledgement ({"request_id": "..."}) instead of audio, so the audio can never be returned.
            if (
                deepgram != null
                && Child(deepgram.Value, "callback")
                    is { ValueKind: not JsonValueKind.Null } callback
            )
            {
                throw new Vercel.AI.Operations.InvalidArgumentException(
                    "providerOptions.deepgram.callback",
                    callback.ValueKind == JsonValueKind.String
                        ? callback.GetStringValue()
                        : callback.ToString(),
                    "Deepgram processes speech requests with a `callback` URL asynchronously: it returns a JSON acknowledgement instead of audio and delivers the audio to the callback URL. `generateSpeech` requires the audio response, so `providerOptions.deepgram.callback` is not supported. Remove the option to receive the audio, or call the Deepgram REST API directly when you need asynchronous callback delivery."
                );
            }

            if (
                deepgram != null
                && Child(deepgram.Value, "callbackMethod") is { ValueKind: not JsonValueKind.Null }
            )
            {
                warnings.Add(
                    new UnsupportedWarning(
                        "providerOptions.deepgram.callbackMethod",
                        "providerOptions.deepgram.callbackMethod is only used together with `callback`, which is not supported by the AI SDK. Callback method was ignored."
                    )
                );
            }

            var upstreamModelId = DeepgramSpeechModelId.ComposeDeepgramSpeechModelId(
                ModelId,
                request.Voice,
                request.Language,
                warnings
            );

            // Flux TTS (/v2/speak) accepts more output settings than Aura (/v1/speak).
            var isFlux = DeepgramSpeechModelId.IsDeepgramFluxSpeechModelId(ModelId);

            var query = new Dictionary<string, string> { ["model"] = upstreamModelId };
            var tags = new List<string>();
            ApplyOutputFormat(query, request.OutputFormat, isFlux);
            if (deepgram != null)
            {
                ApplyProviderOptions(query, tags, deepgram.Value, warnings, isFlux, ModelId);
            }

            if (
                DeepgramSpeechModelId.GetIgnoredVoiceWarning(
                    ModelId,
                    upstreamModelId,
                    request.Voice
                ) is
                { } ignoredVoiceWarning
            )
            {
                warnings.Add(ignoredVoiceWarning);
            }

            if (request.Speed is { } speed)
            {
                query["speed"] = speed.ToString(CultureInfo.InvariantCulture);
            }

            if (
                DeepgramSpeechModelId.GetIgnoredLanguageWarning(
                    ModelId,
                    upstreamModelId,
                    request.Language
                ) is
                { } ignoredLanguageWarning
            )
            {
                warnings.Add(ignoredLanguageWarning);
            }

            if (!string.IsNullOrEmpty(request.Instructions))
            {
                warnings.Add(
                    new UnsupportedWarning(
                        "instructions",
                        "Deepgram TTS REST API does not support instructions. Instructions parameter was ignored."
                    )
                );
            }

            var requestBody = new JsonObject { ["text"] = request.Text };
            var json = requestBody.StringifyJson();
            var response = await PostToApi
                .PostJsonToApiAsync(
                    _provider.Url(
                        isFlux ? "/v2/speak" : "/v1/speak",
                        [
                            .. query,
                            .. tags.Select(tag => new KeyValuePair<string, string>("tag", tag)),
                        ]
                    ),
                    requestBody,
                    ResponseHandlers.CreateBinaryResponseAsync,
                    DeepgramFailedResponseHandler.Instance,
                    await _provider
                        .CreateRequestHeadersAsync(request.Headers, cancellationToken)
                        .ConfigureAwait(false),
                    cancellationToken,
                    _provider.Fetch
                )
                .ConfigureAwait(false);
            var mediaType = "audio/mpeg";
            if (
                response.ResponseHeaders.TryGetValue("content-type", out var contentType)
                && contentType.StartsWith("audio/", StringComparison.OrdinalIgnoreCase)
            )
            {
                var separator = contentType.IndexOf(';');
                mediaType = (
                    separator >= 0 ? contentType.Substring(0, separator) : contentType
                ).Trim();
            }

            return new DeepgramSpeechResult(
                response.Value,
                mediaType,
                warnings,
                json,
                new DeepgramResponse(timestamp, ModelId, response.ResponseHeaders, null),
                Metadata(response.ResponseHeaders),
                response.ResponseHeaders.TryGetValue("dg-char-count", out var charCount)
                && double.TryParse(
                    charCount,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out var characters
                )
                && !double.IsNaN(characters)
                    ? new AudioUsage(characters: characters)
                    : null
            );
        }

        private static void ApplyOutputFormat(
            Dictionary<string, string> query,
            string? outputFormat,
            bool isFlux
        )
        {
            if (string.IsNullOrEmpty(outputFormat))
            {
                return;
            }

            var format = outputFormat!.ToLowerInvariant();
            (string? Encoding, string? Container)? mapped = format switch
            {
                "mp3" => ("mp3", null),
                "wav" or "linear16" => ("linear16", "wav"),
                "mulaw" => ("mulaw", "wav"),
                "alaw" => ("alaw", "wav"),
                "opus" or "ogg" => ("opus", "ogg"),
                "flac" => ("flac", null),
                "aac" => ("aac", null),
                "pcm" => ("linear16", "none"),
                _ => null,
            };
            if (mapped != null)
            {
                query["encoding"] = mapped.Value.Encoding!;
                if (mapped.Value.Container != null)
                {
                    query["container"] = mapped.Value.Container;
                }

                return;
            }

            // Formats such as linear16_24000 or wav_44100.
            var parts = format.Split('_');
            if (parts.Length < 2)
            {
                return;
            }

            var encoding = parts[0];
            var hasRate = int.TryParse(
                parts[1],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var rate
            );
            if (
                Array.IndexOf(
                    new[] { "linear16", "mulaw", "alaw", "mp3", "opus", "flac", "aac" },
                    encoding
                ) >= 0
            )
            {
                query["encoding"] = encoding;
                if (Array.IndexOf(Pcm, encoding) >= 0)
                {
                    query["container"] = "wav";
                }
                else if (encoding == "opus")
                {
                    query["container"] = "ogg";
                }

                if (hasRate && SupportsRate(encoding, rate, isFlux))
                {
                    query["sample_rate"] = rate.ToString(CultureInfo.InvariantCulture);
                }
            }
            else if (encoding == "wav" || encoding == "ogg")
            {
                query["container"] = encoding;
                query["encoding"] = encoding == "wav" ? "linear16" : "opus";
                if (hasRate)
                {
                    query["sample_rate"] = rate.ToString(CultureInfo.InvariantCulture);
                }
            }
        }

        private static void ApplyProviderOptions(
            Dictionary<string, string> query,
            List<string> tags,
            JsonElement deepgram,
            List<ModelWarning> warnings,
            bool isFlux,
            string modelId
        )
        {
            var container = Child(deepgram, "container")?.GetStringValue();
            if (Child(deepgram, "encoding")?.GetStringValue() is { Length: > 0 } requested)
            {
                var encoding = requested.ToLowerInvariant();
                query["encoding"] = encoding;
                if (!string.IsNullOrEmpty(container))
                {
                    if (Array.IndexOf(Pcm, encoding) >= 0)
                    {
                        if (container!.ToLowerInvariant() is "wav" or "none")
                        {
                            query["container"] = container.ToLowerInvariant();
                        }
                        else
                        {
                            warnings.Add(
                                new UnsupportedWarning(
                                    "providerOptions",
                                    "Encoding \""
                                        + DeepgramWarningText.SanitizeWarningText(encoding)
                                        + "\" only supports containers \"wav\" or \"none\". Container \""
                                        + DeepgramWarningText.SanitizeWarningText(container!)
                                        + "\" was ignored."
                                )
                            );
                        }
                    }
                    else if (encoding == "opus")
                    {
                        query["container"] = "ogg";
                    }
                    else if (Array.IndexOf(NoContainer, encoding) >= 0)
                    {
                        warnings.Add(
                            new UnsupportedWarning(
                                "providerOptions",
                                "Encoding \""
                                    + DeepgramWarningText.SanitizeWarningText(encoding)
                                    + "\" does not support container parameter. Container \""
                                    + DeepgramWarningText.SanitizeWarningText(container!)
                                    + "\" was ignored."
                            )
                        );
                        query.Remove("container");
                    }
                }
                else if (Array.IndexOf(NoContainer, encoding) >= 0)
                {
                    query.Remove("container");
                }
                else if (Array.IndexOf(Pcm, encoding) >= 0)
                {
                    if (!query.ContainsKey("container"))
                    {
                        query["container"] = "wav";
                    }
                }
                else if (encoding == "opus")
                {
                    query["container"] = "ogg";
                }

                RemoveIncompatible(query, encoding);
            }
            else if (!string.IsNullOrEmpty(container))
            {
                var lower = container!.ToLowerInvariant();
                query.TryGetValue("encoding", out var oldEncoding);
                string? newEncoding = null;
                if (lower is "wav" or "none")
                {
                    query["container"] = lower;
                    newEncoding = "linear16";
                }
                else if (lower == "ogg")
                {
                    query["container"] = "ogg";
                    newEncoding = "opus";
                }

                if (newEncoding != null && newEncoding != oldEncoding?.ToLowerInvariant())
                {
                    query["encoding"] = newEncoding;
                    RemoveIncompatible(query, newEncoding);
                }
            }

            if (Child(deepgram, "sampleRate") is { } sampleRateValue)
            {
                var sampleRate = sampleRateValue.GetDouble();
                var encoding = query.TryGetValue("encoding", out var current)
                    ? current.ToLowerInvariant()
                    : string.Empty;
                var text = sampleRate.ToString(CultureInfo.InvariantCulture);
                if (
                    encoding == "linear16"
                    || encoding == "mulaw"
                    || encoding == "alaw"
                    || encoding == "flac"
                )
                {
                    if (SupportsRate(encoding, sampleRate, isFlux))
                    {
                        query["sample_rate"] = text;
                    }
                    else
                    {
                        var rates =
                            encoding == "linear16"
                                ? (
                                    isFlux
                                        ? "8000, 16000, 24000, 32000, 44100, 48000"
                                        : "8000, 16000, 24000, 32000, 48000"
                                )
                            : encoding == "flac" ? "8000, 16000, 22050, 32000, 48000"
                            : "8000, 16000";
                        warnings.Add(
                            new UnsupportedWarning(
                                "providerOptions",
                                "Encoding \""
                                    + DeepgramWarningText.SanitizeWarningText(encoding)
                                    + "\" only supports sample rates: "
                                    + rates
                                    + ". Sample rate "
                                    + text
                                    + " was ignored."
                            )
                        );
                    }
                }
                else if (Array.IndexOf(FixedRate, encoding) >= 0)
                {
                    warnings.Add(
                        new UnsupportedWarning(
                            "providerOptions",
                            "Encoding \""
                                + DeepgramWarningText.SanitizeWarningText(encoding)
                                + "\" has a fixed sample rate and does not support sample_rate parameter. Sample rate "
                                + text
                                + " was ignored."
                        )
                    );
                }
                else
                {
                    query["sample_rate"] = text;
                }
            }

            if (Child(deepgram, "bitRate") is { } bitRateValue)
            {
                var text = QueryValue(bitRateValue);
                var encoding = query.TryGetValue("encoding", out var current)
                    ? current.ToLowerInvariant()
                    : string.Empty;
                double.TryParse(
                    text,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out var bitRate
                );
                if (encoding == "mp3")
                {
                    AddBitRate(
                        query,
                        warnings,
                        text,
                        isFlux
                            ? bitRate is 8000 or 16000 or 24000 or 32000 or 40000 or 48000
                            : bitRate == 32000 || bitRate == 48000,
                        "Encoding \"mp3\" only supports bit rates: "
                            + (isFlux ? "8000, 16000, 24000, 32000, 40000, 48000" : "32000, 48000")
                            + ". Bit rate "
                            + DeepgramWarningText.SanitizeWarningText(text)
                            + " was ignored."
                    );
                }
                else if (encoding == "opus")
                {
                    AddBitRate(
                        query,
                        warnings,
                        text,
                        bitRate >= 4000 && bitRate <= 650000,
                        "Encoding \"opus\" supports bit rates between 4000 and 650000. Bit rate "
                            + DeepgramWarningText.SanitizeWarningText(text)
                            + " was ignored."
                    );
                }
                else if (encoding == "aac")
                {
                    AddBitRate(
                        query,
                        warnings,
                        text,
                        bitRate >= 4000 && bitRate <= 192000,
                        "Encoding \"aac\" supports bit rates between 4000 and 192000. Bit rate "
                            + DeepgramWarningText.SanitizeWarningText(text)
                            + " was ignored."
                    );
                }
                else if (Array.IndexOf(NoBitRate, encoding) >= 0)
                {
                    warnings.Add(
                        new UnsupportedWarning(
                            "providerOptions",
                            "Encoding \""
                                + DeepgramWarningText.SanitizeWarningText(encoding)
                                + "\" does not support bit_rate parameter. Bit rate "
                                + DeepgramWarningText.SanitizeWarningText(text)
                                + " was ignored."
                        )
                    );
                }
                else
                {
                    query["bit_rate"] = text;
                }
            }

            if (Child(deepgram, "expressivity") is { } expressivity)
            {
                if (isFlux)
                {
                    query["expressivity"] = QueryValue(expressivity);
                }
                else
                {
                    warnings.Add(
                        new UnsupportedWarning(
                            "providerOptions.deepgram.expressivity",
                            "Expressivity is only supported by Flux TTS models and was ignored for \""
                                + DeepgramWarningText.SanitizeWarningText(modelId)
                                + "\"."
                        )
                    );
                }
            }

            if (Child(deepgram, "mipOptOut") is { } mipOptOut)
            {
                query["mip_opt_out"] = QueryValue(mipOptOut);
            }

            // Deepgram takes multiple `tag` values as repeated query parameters
            // (`tag=a&tag=b`), not comma-joined.
            if (Child(deepgram, "tag") is { } tag)
            {
                var entries =
                    tag.ValueKind == JsonValueKind.Array
                        ? tag.EnumerateArray().Select(QueryValue)
                        : [QueryValue(tag)];
                tags.AddRange(entries.Where(entry => entry.Length > 0));
            }
        }

        private static void AddBitRate(
            Dictionary<string, string> query,
            List<ModelWarning> warnings,
            string text,
            bool valid,
            string warning
        )
        {
            if (valid)
            {
                query["bit_rate"] = text;
            }
            else
            {
                warnings.Add(new UnsupportedWarning("providerOptions", warning));
            }
        }

        private static void RemoveIncompatible(Dictionary<string, string> query, string encoding)
        {
            if (Array.IndexOf(FixedRate, encoding) >= 0)
            {
                query.Remove("sample_rate");
            }

            if (Array.IndexOf(NoBitRate, encoding) >= 0)
            {
                query.Remove("bit_rate");
            }
        }

        private static bool SupportsRate(string encoding, double rate, bool isFlux)
        {
            return encoding switch
            {
                "linear16" => isFlux
                    ? rate is 8000 or 16000 or 24000 or 32000 or 44100 or 48000
                    : rate is 8000 or 16000 or 24000 or 32000 or 48000,
                "mulaw" or "alaw" => rate is 8000 or 16000,
                "flac" => rate is 8000 or 16000 or 22050 or 32000 or 48000,
                _ => false,
            };
        }

        private static JsonElement Metadata(IReadOnlyDictionary<string, string> headers)
        {
            // dg-project-id is left out because it identifies the account.
            var deepgram = new JsonObject();
            AddText(deepgram, headers, "dg-model-name", "modelName");
            AddText(deepgram, headers, "dg-model-uuid", "modelUuid");
            if (headers.TryGetValue("dg-additional-model-uuids", out var additional))
            {
                deepgram["additionalModelUuids"] = new JsonArray(
                    additional
                        .Split(',')
                        .Select(uuid => (JsonNode?)JsonValue.Create(uuid))
                        .ToArray()
                );
            }

            AddNumber(deepgram, headers, "dg-char-count", "charCount");
            AddNumber(deepgram, headers, "dg-breaks-applied", "breaksApplied");
            AddNumber(deepgram, headers, "dg-pronunciations-applied", "pronunciationsApplied");
            AddText(deepgram, headers, "dg-pronunciation-warnings", "pronunciationWarnings");
            AddText(deepgram, headers, "dg-request-id", "requestId");
            var document = new JsonObject { ["deepgram"] = deepgram }.ToElement();
            return document;
        }

        private static void AddText(
            JsonObject target,
            IReadOnlyDictionary<string, string> headers,
            string header,
            string name
        )
        {
            if (headers.TryGetValue(header, out var value) && value.Length > 0)
            {
                target[name] = value;
            }
        }

        private static void AddNumber(
            JsonObject target,
            IReadOnlyDictionary<string, string> headers,
            string header,
            string name
        )
        {
            if (
                headers.TryGetValue(header, out var value)
                && double.TryParse(
                    value,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out var number
                )
            )
            {
                target[name] = number;
            }
        }
    }

    /// <summary>Deepgram pre-recorded transcription model.</summary>
    public sealed class DeepgramTranscriptionModel : ITranscriptionModel, ITranscriptionCaller
    {
        private static readonly (string Option, string Query)[] QueryOptions =
        {
            ("detectEntities", "detect_entities"),
            ("detectLanguage", "detect_language"),
            ("diarize", "diarize"),
            ("fillerWords", "filler_words"),
            ("intents", "intents"),
            ("keyterm", "keyterm"),
            ("language", "language"),
            ("mipOptOut", "mip_opt_out"),
            ("paragraphs", "paragraphs"),
            ("punctuate", "punctuate"),
            ("redact", "redact"),
            ("redactUsage", "redact_usage"),
            ("replace", "replace"),
            ("search", "search"),
            ("sentiment", "sentiment"),
            ("smartFormat", "smart_format"),
            ("summarize", "summarize"),
            ("topics", "topics"),
            ("utterances", "utterances"),
            ("uttSplit", "utt_split"),
        };

        private readonly DeepgramProvider _provider;

        /// <summary>Creates a transcription model.</summary>
        public DeepgramTranscriptionModel(DeepgramProvider provider, string modelId)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        }

        /// <inheritdoc />
        public string Provider => "deepgram.transcription";

        /// <inheritdoc />
        public string ModelId { get; }

        /// <inheritdoc />
        public string SpecificationVersion => "v4";

        /// <inheritdoc />
        public bool CanStream => true;

        /// <inheritdoc />
        public Task<TranscriptionModelResult> DoGenerateAsync(
            TranscriptionModelCall call,
            CancellationToken cancellationToken
        )
        {
            return GenerateAsync(
                call ?? throw new ArgumentNullException(nameof(call)),
                cancellationToken
            );
        }

        /// <inheritdoc />
        public Task<TranscriptionStreamStart?> DoStreamAsync(
            TranscriptionStreamCall call,
            CancellationToken cancellationToken
        )
        {
            return StreamAsync(
                call ?? throw new ArgumentNullException(nameof(call)),
                cancellationToken
            );
        }

        /// <inheritdoc />
        public async Task<TranscriptionResult> DoTranscribeAsync(
            AudioInput audio,
            CancellationToken cancellationToken
        )
        {
            var result = await TranscribeAsync(audio, null, cancellationToken)
                .ConfigureAwait(false);
            return new TranscriptionResult(result.Text);
        }

        private async Task<TranscriptionStreamStart?> StreamAsync(
            TranscriptionStreamCall call,
            CancellationToken cancellationToken
        )
        {
            return await DeepgramStreamingTranscription
                .StreamAsync(ModelId, _provider, call, cancellationToken)
                .ConfigureAwait(false);
        }

        private async Task<TranscriptionModelResult> GenerateAsync(
            TranscriptionModelCall call,
            CancellationToken cancellationToken
        )
        {
            var request = new DeepgramTranscriptionRequest
            {
                ProviderOptions = call.ProviderOptions,
                Headers = call.Headers.ToDictionary(pair => pair.Key, pair => pair.Value),
            };
            var result = await TranscribeAsync(
                    new AudioInput(call.Audio, call.MediaType, null),
                    request,
                    cancellationToken
                )
                .ConfigureAwait(false);
            var warnings = new List<OperationWarning>();
            if (
                DeepgramObject(call.ProviderOptionsElement) is { } options
                && Child(options, "streaming") is not null
            )
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "providerOptions.deepgram.streaming",
                        "Deepgram batch transcription does not support streaming options."
                    )
                );
            }

            // Features Deepgram accepted but did not run come back as warnings.
            warnings.AddRange(result.ResponseWarnings);

            return new TranscriptionModelResult(
                result.Text,
                result.Segments,
                result.Language,
                result.DurationInSeconds,
                warnings,
                providerMetadata: result.ProviderMetadata is { } deepgramMetadata
                    ? DeepgramTranscriptionProviderMetadataParser.ToProviderMetadata(
                        deepgramMetadata
                    )
                    : null,
                usage: result.DurationInSeconds is { } seconds
                    ? JsonStrings.SerializeToElement(
                        new Dictionary<string, double> { ["seconds"] = seconds }
                    )
                    : null,
                response: new ProviderResponse(
                    result.Response.Headers,
                    result.Response.Body,
                    timestamp: result.Response.Timestamp.UtcDateTime,
                    modelId: ModelId
                )
            );
        }

        /// <summary>Posts raw audio to <c>/v1/listen</c>. Provider options become query parameters.</summary>
        public async Task<DeepgramTranscriptionResult> TranscribeAsync(
            AudioInput audio,
            DeepgramTranscriptionRequest? request,
            CancellationToken cancellationToken
        )
        {
            audio = audio ?? throw new ArgumentNullException(nameof(audio));
            if (DeepgramFluxStreamingTranscription.IsDeepgramFluxTranscriptionModelId(ModelId))
            {
                throw new UnsupportedFunctionalityException(
                    "non-streaming transcription with " + ModelId,
                    "Deepgram "
                        + ModelId
                        + " is a streaming-only model; use StreamTranscription instead."
                );
            }

            var timestamp = _provider.Now();
            var deepgram = DeepgramObject(request?.ProviderOptionsElement);
            if (deepgram is { } providerOptions)
            {
                DeepgramStreamingTranscription.ValidateProviderOptions(providerOptions);
            }

            var query = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("model", ModelId),
            };
            foreach (var (option, name) in QueryOptions)
            {
                if (Child(deepgram, option) is not { ValueKind: not JsonValueKind.Null } value)
                {
                    continue;
                }

                // Deepgram takes several values of a list option (redact, keyterm) as a repeated parameter.
                foreach (var entry in DeepgramStreamingTranscription.QueryEntries(option, value))
                {
                    query.Add(new KeyValuePair<string, string>(name, QueryValue(entry)));
                }
            }

            var content = new ByteArrayContent(audio.Data);
            content.Headers.ContentType = MediaTypeHeaderValue.Parse(
                string.IsNullOrEmpty(audio.MediaType) ? "application/octet-stream" : audio.MediaType
            );
            var response = await PostToApi
                .PostToApiAsync(
                    _provider.Url("/v1/listen", query),
                    new PostToApiBody(content, audio.Data),
                    ResponseHandlers.CreateJsonResponseHandler<bool>(_ => true),
                    DeepgramFailedResponseHandler.Instance,
                    await _provider
                        .CreateRequestHeadersAsync(request?.Headers, cancellationToken)
                        .ConfigureAwait(false),
                    cancellationToken,
                    _provider.Fetch
                )
                .ConfigureAwait(false);
            var root = response.RawValue;
            var channel =
                Child(root, "results") is { } results
                && Child(results, "channels") is { ValueKind: JsonValueKind.Array } channels
                && channels.GetArrayLength() > 0
                    ? channels[0]
                    : (JsonElement?)null;
            var alternative =
                Child(channel, "alternatives") is { ValueKind: JsonValueKind.Array } alternatives
                && alternatives.GetArrayLength() > 0
                    ? alternatives[0]
                    : (JsonElement?)null;
            var segments = new List<TranscriptSegment>();
            if (Child(alternative, "words") is { ValueKind: JsonValueKind.Array } words)
            {
                foreach (var word in words.EnumerateArray())
                {
                    segments.Add(
                        new TranscriptSegment(
                            Child(word, "word")?.GetStringValue() ?? string.Empty,
                            Child(word, "start")?.GetDouble() ?? 0,
                            Child(word, "end")?.GetDouble() ?? 0
                        )
                    );
                }
            }

            return new DeepgramTranscriptionResult(
                Child(alternative, "transcript")?.GetStringValue() ?? string.Empty,
                segments,
                Child(channel, "detected_language")?.GetStringValue(),
                Child(Child(root, "metadata"), "duration")?.GetDouble(),
                Array.Empty<ModelWarning>(),
                new DeepgramResponse(timestamp, ModelId, response.ResponseHeaders, root.Clone()),
                DeepgramTranscriptionProviderMetadataParser.ExtractDeepgramTranscriptionProviderMetadata(
                    root
                ),
                DeepgramTranscriptionProviderMetadataParser.ExtractDeepgramResponseWarnings(root)
            );
        }
    }
}

/// <summary>Registers Deepgram.</summary>
public static class DeepgramServiceCollectionExtensions
{
    /// <summary>Adds the provider.</summary>
    public static IServiceCollection AddDeepgram(
        this IServiceCollection services,
        Action<OpenAICompatibleOptions>? configure = null
    )
    {
        services.AddHttpClient(DeepgramProvider.ProviderId);
        services.AddSingleton(sp =>
        {
            var options = new OpenAICompatibleOptions();
            configure?.Invoke(options);
            return new DeepgramProvider(
                sp.GetRequiredService<IHttpClientFactory>()
                    .CreateClient(DeepgramProvider.ProviderId),
                options
            );
        });
        return services;
    }
}
