// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.AssemblyAI;

/// <summary>AssemblyAI settings.</summary>
public class AssemblyAIOptions : OpenAICompatibleOptions
{
    /// <summary>Clock used for response timestamps. Defaults to UTC now.</summary>
    public Func<DateTimeOffset>? Clock { get; set; }

    /// <summary>Wait between transcript status polls. Defaults to three seconds.</summary>
    public Func<CancellationToken, Task>? PollDelay { get; set; }

    /// <summary>
    /// Custom WebSocket implementation for streaming transcription. Defaults to <c>ClientWebSocket</c>, which can send the
    /// <c>Authorization</c> header AssemblyAI authenticates the streaming WebSocket with. Maps to <c>webSocket</c>.
    /// </summary>
    public WebSocketFactory? WebSocket { get; set; }
}

/// <summary>
/// Parsed AssemblyAI error. AssemblyAI documents a flat <c>{ "error": "Invalid API key" }</c> body for 4xx and 5xx responses.
/// The nested <c>{ "error": { "message": "...", "code": 429 } }</c> body is still read.
/// </summary>
public sealed class AssemblyAIErrorData
{
    /// <summary>Creates parsed error data from the flat shape. <see cref="Code"/> is null.</summary>
    public AssemblyAIErrorData(string message)
    {
        Message = message ?? string.Empty;
    }

    /// <summary>Creates parsed error data from the nested shape.</summary>
    public AssemblyAIErrorData(string message, int code)
    {
        Message = message ?? string.Empty;
        Code = code;
    }

    /// <summary>Provider message. Nested JSON is left as text.</summary>
    public string Message { get; }

    /// <summary>Provider error code. Null for the flat shape, which has none.</summary>
    public int? Code { get; }
}

/// <summary>Result of parsing an AssemblyAI error body.</summary>
public sealed class AssemblyAIErrorParseResult
{
    /// <summary>Creates a parse result.</summary>
    public AssemblyAIErrorParseResult(bool success, AssemblyAIErrorData? value)
    {
        Success = success;
        Value = value;
        RawValue = value;
    }

    /// <summary>True when the body had a flat <c>error</c> string, or a nested <c>error.message</c> and <c>error.code</c>.</summary>
    public bool Success { get; }

    /// <summary>Parsed error. Keys other than <c>error</c>, such as <c>status</c>, are dropped.</summary>
    public AssemblyAIErrorData? Value { get; }

    /// <summary>Same payload as <see cref="Value"/>.</summary>
    public AssemblyAIErrorData? RawValue { get; }
}

/// <summary>Parses AssemblyAI error JSON.</summary>
public static class AssemblyAIError
{
    /// <summary>Parses an error body in the flat or the nested shape.</summary>
    public static AssemblyAIErrorParseResult Parse(string? json)
    {
        if (json == null)
        {
            return new AssemblyAIErrorParseResult(false, null);
        }

        try
        {
            using (var document = SecureJson.ParseDocument(json))
            {
                if (
                    document.RootElement.ValueKind == JsonValueKind.Object
                    && document.RootElement.TryGetProperty("error", out var error)
                    && error.ValueKind == JsonValueKind.String
                )
                {
                    return new AssemblyAIErrorParseResult(
                        true,
                        new AssemblyAIErrorData(error.GetStringValue() ?? string.Empty)
                    );
                }
            }
        }
        catch (JsonException)
        {
            return new AssemblyAIErrorParseResult(false, null);
        }

        if (ProviderExchange.TryParseError(json, out var message, out var code))
        {
            return new AssemblyAIErrorParseResult(true, new AssemblyAIErrorData(message, code));
        }

        return new AssemblyAIErrorParseResult(false, null);
    }

    /// <summary>Maps parsed error data to the most informative message: the flat <c>error</c> string, or the nested <c>error.message</c>.</summary>
    public static string ToMessage(AssemblyAIErrorData data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        return data.Message;
    }
}

/// <summary>Creates .NET API exceptions from AssemblyAI failed JSON responses.</summary>
public static class AssemblyAIFailedResponseHandler
{
    /// <summary>
    /// Parses an AssemblyAI error response and preserves the parsed body on <see cref="ApiException.ErrorData"/>.
    /// A body that is not recognized falls back to <paramref name="statusText"/>, then to the body.
    /// </summary>
    public static ApiException Handle(
        string responseBody,
        int statusCode,
        string url,
        object? requestBodyValues,
        IReadOnlyDictionary<string, string>? responseHeaders = null,
        string? statusText = null
    )
    {
        var data = AssemblyAIError.Parse(responseBody).Value;
        var message =
            data != null ? AssemblyAIError.ToMessage(data)
            : !string.IsNullOrEmpty(statusText) ? statusText!
            : JsonValues.ExtractErrorMessage(responseBody, statusCode);

        return statusCode switch
        {
            400 => new BadRequestException(message, responseBody)
            {
                Url = url,
                RequestBodyValues = requestBodyValues,
                ResponseHeaders = responseHeaders,
                ErrorData = data,
            },
            401 => new AuthenticationException(message, responseBody)
            {
                Url = url,
                RequestBodyValues = requestBodyValues,
                ResponseHeaders = responseHeaders,
                ErrorData = data,
            },
            403 => new PermissionDeniedException(message, responseBody)
            {
                Url = url,
                RequestBodyValues = requestBodyValues,
                ResponseHeaders = responseHeaders,
                ErrorData = data,
            },
            404 => new NotFoundException(message, responseBody)
            {
                Url = url,
                RequestBodyValues = requestBodyValues,
                ResponseHeaders = responseHeaders,
                ErrorData = data,
            },
            422 => new UnprocessableEntityException(message, responseBody)
            {
                Url = url,
                RequestBodyValues = requestBodyValues,
                ResponseHeaders = responseHeaders,
                ErrorData = data,
            },
            429 => new RateLimitException(message, responseBody)
            {
                Url = url,
                RequestBodyValues = requestBodyValues,
                ResponseHeaders = responseHeaders,
                ErrorData = data,
            },
            >= 500 and <= 599 => new InternalServerException(message, statusCode, responseBody)
            {
                Url = url,
                RequestBodyValues = requestBodyValues,
                ResponseHeaders = responseHeaders,
                ErrorData = data,
            },
            _ => new ApiException(message, statusCode, responseBody)
            {
                Url = url,
                RequestBodyValues = requestBodyValues,
                ResponseHeaders = responseHeaders,
                ErrorData = data,
            },
        };
    }
}

/// <summary>Provider options and headers for one AssemblyAI transcription.</summary>
public sealed class AssemblyAITranscriptionRequest
{
    /// <summary>Headers merged over the provider headers for this call.</summary>
    public IDictionary<string, string>? Headers { get; set; }

    /// <summary>Provider options. The <c>assemblyai</c> object is read, with camelCase keys.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }
}

/// <summary>One AssemblyAI text-to-speech call.</summary>
public sealed class AssemblyAISpeechRequest
{
    /// <summary>Creates a speech request.</summary>
    public AssemblyAISpeechRequest(string text)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    /// <summary>Text to speak.</summary>
    public string Text { get; }

    /// <summary>Voice id, sent as <c>voice_id</c>.</summary>
    public string? Voice { get; set; }

    /// <summary>Output format: <c>mp3</c> (default), <c>wav</c>, <c>pcm</c>, <c>mulaw</c>, or <c>alaw</c>.</summary>
    public string? OutputFormat { get; set; }

    /// <summary>Ignored. AssemblyAI does not accept instructions; a warning is returned.</summary>
    public string? Instructions { get; set; }

    /// <summary>Speaking rate. Only the default speed is supported; another value returns a warning.</summary>
    public double? Speed { get; set; }

    /// <summary>ISO 639-1 code (<c>de</c>, <c>en</c>, <c>es</c>, <c>fr</c>, <c>it</c>, <c>pt</c>) or the full language name.</summary>
    public string? Language { get; set; }

    /// <summary>Provider options. The <c>assemblyai</c> object is read: <c>encoding</c>, <c>container</c>, <c>sampleRate</c>, <c>bitRate</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }

    /// <summary>Headers merged over the provider headers for this call.</summary>
    public IDictionary<string, string>? Headers { get; set; }
}

/// <summary>Metadata returned with synthesized AssemblyAI speech.</summary>
public sealed class AssemblyAISpeechResponse
{
    /// <summary>Creates response metadata.</summary>
    public AssemblyAISpeechResponse(
        DateTimeOffset timestamp,
        string modelId,
        IReadOnlyDictionary<string, string> headers
    )
    {
        Timestamp = timestamp;
        ModelId = modelId ?? string.Empty;
        Headers = headers ?? new Dictionary<string, string>();
    }

    /// <summary>Timestamp captured when the call started.</summary>
    public DateTimeOffset Timestamp { get; }

    /// <summary>Model id.</summary>
    public string ModelId { get; }

    /// <summary>Response headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }
}

/// <summary>Synthesized AssemblyAI audio.</summary>
public sealed class AssemblyAISpeechResult
{
    /// <summary>Creates a speech result.</summary>
    public AssemblyAISpeechResult(
        byte[] audio,
        string mediaType,
        IReadOnlyList<ModelWarning> warnings,
        string requestBody,
        AudioUsage? usage,
        JsonElement? providerMetadata,
        AssemblyAISpeechResponse response
    )
    {
        Audio = audio ?? Array.Empty<byte>();
        MediaType = mediaType ?? "audio/mpeg";
        Warnings = warnings ?? Array.Empty<ModelWarning>();
        RequestBody = requestBody ?? string.Empty;
        Usage = usage;
        ProviderMetadata = providerMetadata;
        Response = response;
    }

    /// <summary>Audio bytes.</summary>
    public byte[] Audio { get; }

    /// <summary>Response media type.</summary>
    public string MediaType { get; }

    /// <summary>Warnings for ignored settings.</summary>
    public IReadOnlyList<ModelWarning> Warnings { get; }

    /// <summary>JSON request body.</summary>
    public string RequestBody { get; }

    /// <summary>Billed characters, when the response reports them.</summary>
    public AudioUsage? Usage { get; }

    /// <summary>Response details under <c>assemblyai</c>: request id, model, voice, language, encoding, sample rate, duration, billed characters.</summary>
    public JsonElement? ProviderMetadata { get; }

    /// <summary>Response metadata.</summary>
    public AssemblyAISpeechResponse Response { get; }
}

/// <summary>One transcribed word.</summary>
public sealed class AssemblyAITranscriptionSegment
{
    /// <summary>Creates a segment.</summary>
    public AssemblyAITranscriptionSegment(string text, double startSecond, double endSecond)
    {
        Text = text ?? string.Empty;
        StartSecond = startSecond;
        EndSecond = endSecond;
    }

    /// <summary>Word text.</summary>
    public string Text { get; }

    /// <summary>Start time in seconds.</summary>
    public double StartSecond { get; }

    /// <summary>End time in seconds.</summary>
    public double EndSecond { get; }
}

/// <summary>Metadata returned with a transcription.</summary>
public sealed class AssemblyAITranscriptionResponse
{
    /// <summary>Creates response metadata.</summary>
    public AssemblyAITranscriptionResponse(
        DateTimeOffset timestamp,
        string modelId,
        IReadOnlyDictionary<string, string> headers,
        string body
    )
    {
        Timestamp = timestamp;
        ModelId = modelId ?? string.Empty;
        Headers = headers ?? new Dictionary<string, string>();
        Body = body ?? string.Empty;
    }

    /// <summary>Timestamp captured when the call started.</summary>
    public DateTimeOffset Timestamp { get; }

    /// <summary>Model id.</summary>
    public string ModelId { get; }

    /// <summary>Headers from the final transcript poll.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>Raw transcript JSON from the final poll.</summary>
    public string Body { get; }
}

/// <summary>AssemblyAI transcription, including word segments and audio-intelligence metadata.</summary>
public sealed class AssemblyAITranscriptionResult
{
    /// <summary>Creates a transcription result.</summary>
    public AssemblyAITranscriptionResult(
        string text,
        IReadOnlyList<AssemblyAITranscriptionSegment> segments,
        string? language,
        double? durationInSeconds,
        IReadOnlyList<ModelWarning> warnings,
        JsonElement? providerMetadata,
        AssemblyAITranscriptionResponse response
    )
    {
        Text = text ?? string.Empty;
        Segments = segments ?? Array.Empty<AssemblyAITranscriptionSegment>();
        Language = language;
        DurationInSeconds = durationInSeconds;
        Warnings = warnings ?? Array.Empty<ModelWarning>();
        ProviderMetadata = providerMetadata;
        Response = response;
    }

    /// <summary>Full transcript.</summary>
    public string Text { get; }

    /// <summary>Words with timings in seconds.</summary>
    public IReadOnlyList<AssemblyAITranscriptionSegment> Segments { get; }

    /// <summary>Language code reported on the transcript.</summary>
    public string? Language { get; }

    /// <summary>Audio duration, or the last word end when the duration is missing.</summary>
    public double? DurationInSeconds { get; }

    /// <summary>Warnings produced while building the request.</summary>
    public IReadOnlyList<ModelWarning> Warnings { get; }

    /// <summary>
    /// Diarization and audio-intelligence results under <c>assemblyai</c>, when the transcript has any.
    /// Timings inside these objects stay in milliseconds, as AssemblyAI returns them.
    /// </summary>
    public JsonElement? ProviderMetadata { get; }

    /// <summary>Response metadata.</summary>
    public AssemblyAITranscriptionResponse Response { get; }
}

/// <summary>AssemblyAI provider.</summary>
public sealed class AssemblyAIProvider : OpenAICompatibleProvider
{
    /// <summary>Provider id.</summary>
    public const string ProviderId = "assemblyai";

    /// <summary>Default API origin.</summary>
    public const string DefaultBaseUrl = "https://api.assemblyai.com";

    /// <summary>Default text-to-speech API origin.</summary>
    public const string DefaultSpeechBaseUrl = "https://tts.us.assemblyai.com";

    /// <summary>Default streaming transcription origin. Streaming transcription runs on its own host.</summary>
    public const string DefaultStreamingBaseUrl = "https://streaming.assemblyai.com";

    private readonly HttpClient _httpClient;

    /// <summary>Creates a provider.</summary>
    public AssemblyAIProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
        : base(Prepare(options), httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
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
    public static new AssemblyAIProvider Create(
        OpenAICompatibleOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        return new AssemblyAIProvider(client, options);
    }

    private static OpenAICompatibleOptions Prepare(OpenAICompatibleOptions? options)
    {
        options = options?.Copy() ?? new OpenAICompatibleOptions();
        options.ProviderName = ProviderId;
        options.BaseUrl =
            string.IsNullOrEmpty(options.BaseUrl) || options.BaseUrl == "https://api.openai.com/v1"
                ? DefaultBaseUrl
                : options.BaseUrl;
        options.ApiKeyEnvironmentVariable = "ASSEMBLYAI_API_KEY";
        options.SupportsEmbeddings = false;
        options.SupportsImages = false;
        options.ApiKeyStyle = ApiKeyStyle.RawAuthorization;
        options.UserAgent = ProviderExchange.UserAgent("assemblyai");
        return options;
    }

    /// <inheritdoc />
    public override ITranscriptionModel TranscriptionModel(string modelId) =>
        Transcription(modelId);

    /// <inheritdoc />
    public override ISpeechModel SpeechModel(string modelId) => Speech(modelId);

    /// <summary>Creates the typed speech model.</summary>
    public AssemblyAISpeechModel Speech(string modelId) => new AssemblyAISpeechModel(this, modelId);

    /// <summary>Creates the typed transcription model.</summary>
    public AssemblyAITranscriptionModel Transcription(string modelId) =>
        new AssemblyAITranscriptionModel(this, modelId);

    /// <summary>AssemblyAI text-to-speech model. Requests are buffered, not streamed.</summary>
    public sealed class AssemblyAISpeechModel : ISpeechModel
    {
        private static readonly Dictionary<
            string,
            (string Encoding, string? Container, int? SampleRate)
        > OutputFormats = new(StringComparer.Ordinal)
        {
            ["alaw"] = ("pcm_alaw", "raw", 8000),
            ["mp3"] = ("mp3", null, null),
            ["mulaw"] = ("pcm_mulaw", "raw", 8000),
            ["pcm"] = ("pcm_s16le", "raw", null),
            ["wav"] = ("pcm_s16le", "wav", null),
        };

        // The API names languages in full, so ISO 639-1 codes are translated.
        private static readonly Dictionary<string, string> Languages = new(StringComparer.Ordinal)
        {
            ["de"] = "german",
            ["en"] = "english",
            ["es"] = "spanish",
            ["fr"] = "french",
            ["it"] = "italian",
            ["pt"] = "portuguese",
        };

        private readonly AssemblyAIProvider _provider;

        /// <summary>Creates a speech model.</summary>
        public AssemblyAISpeechModel(AssemblyAIProvider provider, string modelId)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        }

        /// <inheritdoc />
        public string Provider => "assemblyai.speech";

        /// <inheritdoc />
        public string ModelId { get; }

        /// <inheritdoc />
        public async Task<SpeechModelResult> DoGenerateAsync(
            SpeechModelCall call,
            CancellationToken cancellationToken
        )
        {
            call = call ?? throw new ArgumentNullException(nameof(call));
            var providerOptions = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
            if (call.ProviderOptionsElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var property in call.ProviderOptionsElement.EnumerateObject())
                {
                    providerOptions[property.Name] = property.Value.Clone();
                }
            }

            var result = await GenerateAsync(
                    new AssemblyAISpeechRequest(call.Text)
                    {
                        Voice = call.Voice,
                        OutputFormat = call.OutputFormat,
                        Instructions = call.Instructions,
                        Speed = call.Speed,
                        Language = call.Language,
                        ProviderOptions = providerOptions,
                        Headers = call.Headers.ToDictionary(pair => pair.Key, pair => pair.Value),
                    },
                    cancellationToken
                )
                .ConfigureAwait(false);
            JsonElement? usage = null;
            if (result.Usage?.Characters is { } characters)
            {
                usage = JsonStrings.SerializeToElement(new { characters });
            }

            return new SpeechModelResult(
                result.Audio,
                result.Warnings.Select(SpeechModelBridge.ToWarning).ToList(),
                result.ProviderMetadata,
                new ProviderResponse(
                    result.Response.Headers,
                    timestamp: result.Response.Timestamp.UtcDateTime,
                    modelId: result.Response.ModelId
                ),
                new ProviderRequest(result.RequestBody),
                usage
            );
        }

        /// <inheritdoc />
        public async Task<SpeechResult> DoGenerateAsync(
            SpeechCallOptions options,
            CancellationToken cancellationToken
        )
        {
            options = options ?? throw new ArgumentNullException(nameof(options));
            var result = await GenerateAsync(
                    new AssemblyAISpeechRequest(options.Text)
                    {
                        Voice = options.Voice,
                        OutputFormat = options.OutputFormat,
                        Instructions = options.Instructions,
                        Speed = options.Speed,
                        Language = options.Language,
                        ProviderOptions = options.ProviderOptions,
                        Headers = options.Headers is null
                            ? null
                            : options
                                .Headers.Where(pair => pair.Value != null)
                                .ToDictionary(pair => pair.Key, pair => pair.Value!),
                    },
                    cancellationToken
                )
                .ConfigureAwait(false);
            return new SpeechResult(result.Audio, result.MediaType, result.Usage);
        }

        /// <summary>Synthesizes speech and returns the audio with warnings, usage, and response metadata.</summary>
        public async Task<AssemblyAISpeechResult> GenerateAsync(
            AssemblyAISpeechRequest request,
            CancellationToken cancellationToken
        )
        {
            request = request ?? throw new ArgumentNullException(nameof(request));
            var options = _provider.Options as AssemblyAIOptions;
            var timestamp = options?.Clock != null ? options.Clock() : DateTimeOffset.UtcNow;
            var (body, warnings) = Args(request);
            var json = body.StringifyJson();
            var uri = ApiKeys.Combine(DefaultSpeechBaseUrl, "/v1/speech");
            ProviderExchangeResult response;
            try
            {
                response = await ProviderExchange
                    .SendAsync(
                        _provider._httpClient,
                        HttpMethod.Post,
                        uri,
                        ProviderExchange.Json(json),
                        ProviderExchange.Merge(
                            await _provider
                                .CreateHeadersAsync(cancellationToken)
                                .ConfigureAwait(false),
                            request.Headers
                        ),
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }
            catch (ApiException exception)
                when (AssemblyAIError.Parse(exception.ResponseBody).Success)
            {
                throw AssemblyAIFailedResponseHandler.Handle(
                    exception.ResponseBody!,
                    exception.StatusCode,
                    uri.ToString(),
                    body,
                    exception.ResponseHeaders
                );
            }

            var mediaType = "audio/mpeg";
            if (
                response.Headers.TryGetValue("Content-Type", out var contentType)
                && contentType.StartsWith("audio/", StringComparison.OrdinalIgnoreCase)
            )
            {
                var separator = contentType.IndexOf(';');
                mediaType = (
                    separator >= 0 ? contentType.Substring(0, separator) : contentType
                ).Trim();
            }

            var billedCharacters = HeaderNumber(response.Headers, "x-tts-billed-characters");
            var audioDurationMs = HeaderNumber(response.Headers, "x-tts-audio-duration-ms");
            var sampleRate = HeaderNumber(response.Headers, "x-tts-sample-rate");
            var metadata = new JsonObject();
            AddHeader(metadata, "requestId", response.Headers, "x-request-id");
            AddHeader(metadata, "model", response.Headers, "x-tts-model");
            AddHeader(metadata, "voiceId", response.Headers, "x-tts-voice-id");
            AddHeader(metadata, "language", response.Headers, "x-tts-language");
            AddHeader(metadata, "encoding", response.Headers, "x-tts-encoding");
            if (sampleRate != null)
            {
                metadata["sampleRate"] = sampleRate;
            }

            if (audioDurationMs != null)
            {
                metadata["audioDurationMs"] = audioDurationMs;
            }

            if (billedCharacters != null)
            {
                metadata["billedCharacters"] = billedCharacters;
            }

            JsonElement providerMetadata;
#pragma warning disable RS0030 // JSON the SDK wrote.
            using (
                var document = JsonStrings.ParseDocument(
                    new JsonObject { [ProviderId] = metadata }.StringifyJson()
                )
#pragma warning restore RS0030
            )
            {
                providerMetadata = document.RootElement.Clone();
            }

            return new AssemblyAISpeechResult(
                response.Bytes,
                mediaType,
                warnings,
                json,
                billedCharacters is { } characters ? new AudioUsage(characters: characters) : null,
                providerMetadata,
                new AssemblyAISpeechResponse(timestamp, ModelId, response.Headers)
            );
        }

        private static double? HeaderNumber(
            IReadOnlyDictionary<string, string> headers,
            string name
        )
        {
            foreach (var header in headers)
            {
                if (string.Equals(header.Key, name, StringComparison.OrdinalIgnoreCase))
                {
                    return double.TryParse(
                        header.Value,
                        System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out var parsed
                    )
                        ? parsed
                        : null;
                }
            }

            return null;
        }

        private static void AddHeader(
            JsonObject target,
            string name,
            IReadOnlyDictionary<string, string> headers,
            string header
        )
        {
            foreach (var pair in headers)
            {
                if (
                    string.Equals(pair.Key, header, StringComparison.OrdinalIgnoreCase)
                    && pair.Value.Length > 0
                )
                {
                    target[name] = pair.Value;
                    return;
                }
            }
        }

        private (JsonObject Body, List<ModelWarning> Warnings) Args(AssemblyAISpeechRequest request)
        {
            var warnings = new List<ModelWarning>();
            var assemblyai = AssemblyAISpeechModelOptions.Parse(request.ProviderOptions);
            var outputFormat = request.OutputFormat ?? "mp3";
            if (!OutputFormats.TryGetValue(outputFormat.ToLowerInvariant(), out var format))
            {
                warnings.Add(
                    new UnsupportedWarning(
                        "outputFormat",
                        "Unknown output format \""
                            + outputFormat
                            + "\". Falling back to mp3. Use providerOptions.assemblyai to configure encoding, container, and sampleRate directly."
                    )
                );
                format = OutputFormats["mp3"];
            }

            var encoding = assemblyai?.Encoding ?? format.Encoding;
            // Container and sample rate implied by outputFormat only apply to the encoding they were derived for.
            var formatApplies = encoding == format.Encoding;
            var body = new JsonObject
            {
                ["text"] = request.Text,
                ["model_id"] = ModelId,
                ["encoding"] = encoding,
                // Buffered responses report the final billed character count and are never cut mid-body.
                ["stream"] = false,
            };
            if (!string.IsNullOrEmpty(request.Voice))
            {
                body["voice_id"] = request.Voice;
            }

            var container = assemblyai?.Container ?? (formatApplies ? format.Container : null);
            if (container != null)
            {
                if (encoding == "mp3")
                {
                    warnings.Add(
                        new UnsupportedWarning(
                            "providerOptions.assemblyai.container",
                            "AssemblyAI MP3 output has no container. The container option was ignored."
                        )
                    );
                }
                else
                {
                    body["container"] = container;
                }
            }

            var sampleRate = assemblyai?.SampleRate ?? (formatApplies ? format.SampleRate : null);
            if (sampleRate != null)
            {
                body["sample_rate"] = sampleRate;
            }

            if (assemblyai?.BitRate is { } bitRate)
            {
                if (encoding == "mp3")
                {
                    body["bit_rate"] = bitRate;
                }
                else
                {
                    warnings.Add(
                        new UnsupportedWarning(
                            "providerOptions.assemblyai.bitRate",
                            "AssemblyAI only accepts a bit rate for MP3 output. The bitRate option was ignored."
                        )
                    );
                }
            }

            if (!string.IsNullOrEmpty(request.Language))
            {
                var normalized = request.Language!.ToLowerInvariant();
                if (Languages.TryGetValue(normalized, out var mapped))
                {
                    body["language"] = mapped;
                }
                else if (Languages.ContainsValue(normalized))
                {
                    body["language"] = normalized;
                }
                else
                {
                    warnings.Add(
                        new UnsupportedWarning(
                            "language",
                            normalized == "auto"
                                ? "AssemblyAI text-to-speech does not detect the language. The voice speaks its own language."
                                : "AssemblyAI text-to-speech does not support language \""
                                    + request.Language
                                    + "\" (supported: "
                                    + string.Join(", ", Languages.Keys)
                                    + "). The language option was ignored."
                        )
                    );
                }
            }

            if (request.Speed is { } speed && speed != 1)
            {
                warnings.Add(
                    new UnsupportedWarning(
                        "speed",
                        "AssemblyAI text-to-speech only supports the default speed. The speed option was ignored."
                    )
                );
            }

            if (!string.IsNullOrEmpty(request.Instructions))
            {
                warnings.Add(
                    new UnsupportedWarning(
                        "instructions",
                        "AssemblyAI text-to-speech does not support instructions. Instructions parameter was ignored."
                    )
                );
            }

            return (body, warnings);
        }
    }

    /// <summary>Uploads audio, submits a transcript, and polls until it completes.</summary>
    public sealed class AssemblyAITranscriptionModel : ITranscriptionModel, ITranscriptionCaller
    {
        private const string SpeechModelDocs =
            "https://www.assemblyai.com/docs/pre-recorded-audio/select-the-speech-model";

        // Transcript fields that the segment shape cannot carry, surfaced as provider metadata.
        private static readonly KeyValuePair<string, string>[] MetadataFields =
        {
            new("utterances", "utterances"),
            new("sentiment_analysis_results", "sentimentAnalysisResults"),
            new("entities", "entities"),
            new("content_safety_labels", "contentSafetyLabels"),
            new("iab_categories_result", "iabCategoriesResult"),
            new("auto_highlights_result", "autoHighlightsResult"),
        };

        private readonly AssemblyAIProvider _provider;

        /// <summary>Creates a transcription model.</summary>
        public AssemblyAITranscriptionModel(AssemblyAIProvider provider, string modelId)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            ModelId = modelId ?? string.Empty;
        }

        /// <inheritdoc />
        public string Provider => "assemblyai.transcription";

        /// <inheritdoc />
        public string ModelId { get; }

        /// <inheritdoc />
        public string SpecificationVersion => "v4";

        /// <inheritdoc />
        public bool CanStream => true;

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

        /// <inheritdoc />
        public async Task<TranscriptionModelResult> DoGenerateAsync(
            TranscriptionModelCall call,
            CancellationToken cancellationToken
        )
        {
            call = call ?? throw new ArgumentNullException(nameof(call));
            var providerOptions = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
            if (
                call.ProviderOptionsElement.ValueKind == JsonValueKind.Object
                && call.ProviderOptionsElement.TryGetProperty(
                    AssemblyAIProvider.ProviderId,
                    out var bag
                )
            )
            {
                providerOptions[AssemblyAIProvider.ProviderId] = bag;
            }

            var result = await TranscribeAsync(
                    new AudioInput(call.Audio, call.MediaType, null),
                    new AssemblyAITranscriptionRequest
                    {
                        ProviderOptions = providerOptions,
                        Headers = call.Headers.ToDictionary(pair => pair.Key, pair => pair.Value),
                    },
                    cancellationToken
                )
                .ConfigureAwait(false);
            return new TranscriptionModelResult(
                result.Text,
                result
                    .Segments.Select(segment => new TranscriptSegment(
                        segment.Text,
                        segment.StartSecond,
                        segment.EndSecond
                    ))
                    .ToList(),
                result.Language,
                result.DurationInSeconds,
                result.Warnings.Select(ToOperationWarning).ToList(),
                result.ProviderMetadata,
                new ProviderResponse(
                    result.Response.Headers,
                    SecureJson.Parse(result.Response.Body),
                    timestamp: result.Response.Timestamp.UtcDateTime,
                    modelId: ModelId
                )
            );
        }

        /// <inheritdoc />
        public async Task<TranscriptionStreamStart?> DoStreamAsync(
            TranscriptionStreamCall call,
            CancellationToken cancellationToken
        )
        {
            call = call ?? throw new ArgumentNullException(nameof(call));
            if (!IsStreamingModel)
            {
                throw new UnsupportedFunctionalityException(
                    "streaming transcription with " + ModelId,
                    "'streaming transcription with " + ModelId + "' functionality not supported."
                );
            }

            var options = _provider.Options as AssemblyAIOptions;
            var timestamp = options?.Clock != null ? options.Clock() : DateTimeOffset.UtcNow;
            var assemblyai = AssemblyAITranscriptionModelOptions.Parse(
                call.ProviderOptionsElement.ValueKind == JsonValueKind.Object
                && call.ProviderOptionsElement.TryGetProperty(
                    AssemblyAIProvider.ProviderId,
                    out var bag
                )
                    ? new Dictionary<string, JsonElement> { [AssemblyAIProvider.ProviderId] = bag }
                    : null
            );
            var warnings = new List<OperationWarning>();

            // Iterate the parsed options instead of the raw input: parsing drops unknown keys, so caller-invented
            // option names (which may contain control characters) never reach warning text that the AI SDK logs
            // verbatim.
            foreach (var (option, isSet) in SetOptions(assemblyai))
            {
                if (isSet && option != "streaming")
                {
                    warnings.Add(
                        OperationWarning.Unsupported(
                            "providerOptions.assemblyai." + option,
                            "AssemblyAI streaming transcription does not support "
                                + option
                                + "; use providerOptions.assemblyai.streaming."
                        )
                    );
                }
            }

            var requestConfig = AssemblyAIModelCatalog
                .GetAssemblyAITranscriptionModelEntry(ModelId)
                .RequestConfig!.Transcription!;
            if (requestConfig.ReplacementWarning != null)
            {
                warnings.Add(
                    OperationWarning.Other(
                        requestConfig.ReplacementWarning
                            + " See https://www.assemblyai.com/docs/streaming/select-the-speech-model"
                    )
                );
            }

            var audioFormat = AssemblyAITranscriptionStream.GetAssemblyAIStreamingAudioFormat(
                call.InputAudioFormat
            );
            var url = AssemblyAITranscriptionStream.BuildAssemblyAIStreamingUrl(
                StreamingUrl(),
                ModelId,
                audioFormat,
                assemblyai?.Streaming
            );
            var headers = await _provider
                .CreateHeadersAsync(call.Headers, cancellationToken)
                .ConfigureAwait(false);
            return AssemblyAITranscriptionStream.CreateAssemblyAIStreamingTranscriptionStream(
                call,
                audioFormat,
                headers,
                url,
                warnings,
                options?.WebSocket,
                new ProviderResponse(timestamp: timestamp.UtcDateTime, modelId: ModelId)
            );
        }

        private bool IsStreamingModel =>
            AssemblyAIModelCatalog
                .GetAssemblyAITranscriptionModelEntry(ModelId)
                .Capabilities!.Transcription!.Streaming.IsSupported;

        private string StreamingUrl()
        {
            var baseUrl = _provider.Options.BaseUrl;
            // Streaming transcription runs on its own host.
            return WebSocketUtils
                .ToWebSocketUrl(
                    ApiKeys.Combine(
                        string.Equals(baseUrl, DefaultBaseUrl, StringComparison.Ordinal)
                            ? DefaultStreamingBaseUrl
                            : baseUrl,
                        "/v3/ws"
                    )
                )
                .ToString();
        }

        // The parsed options that are set, in schema order. Maps to iterating `Object.entries(assemblyaiOptions)`.
        private static IEnumerable<(string Option, bool IsSet)> SetOptions(
            AssemblyAITranscriptionModelOptions? options
        )
        {
            if (options is null)
            {
                yield break;
            }

            foreach (
                var property in typeof(AssemblyAITranscriptionModelOptions).GetProperties(
                    System.Reflection.BindingFlags.Public
                        | System.Reflection.BindingFlags.Instance
                        | System.Reflection.BindingFlags.DeclaredOnly
                )
            )
            {
                yield return (
                    char.ToLowerInvariant(property.Name[0]) + property.Name.Substring(1),
                    property.GetValue(options) is not null
                );
            }
        }

        private static OperationWarning ToOperationWarning(ModelWarning warning) =>
            warning switch
            {
                UnsupportedWarning unsupported => new OperationWarning(
                    unsupported.Type,
                    feature: unsupported.Feature,
                    details: unsupported.Details
                ),
                OtherWarning other => new OperationWarning(other.Type, other.Message),
                CompatibilityWarning compatibility => new OperationWarning(
                    compatibility.Type,
                    feature: compatibility.Feature,
                    details: compatibility.Details
                ),
                DeprecatedWarning deprecated => new OperationWarning(
                    deprecated.Type,
                    deprecated.Message,
                    setting: deprecated.Setting
                ),
                _ => new OperationWarning(warning.Type),
            };

        /// <summary>Uploads audio, submits a transcript, and polls until it completes.</summary>
        public async Task<AssemblyAITranscriptionResult> TranscribeAsync(
            AudioInput audio,
            AssemblyAITranscriptionRequest? request,
            CancellationToken cancellationToken
        )
        {
            if (audio == null)
            {
                throw new ArgumentNullException(nameof(audio));
            }

            if (IsStreamingModel)
            {
                throw new UnsupportedFunctionalityException(
                    "non-streaming transcription with " + ModelId,
                    "'non-streaming transcription with "
                        + ModelId
                        + "' functionality not supported."
                );
            }

            var warnings = new List<ModelWarning>();
            var body = Body(
                AssemblyAITranscriptionModelOptions.Parse(request?.ProviderOptions),
                warnings
            );

            var options = _provider.Options as AssemblyAIOptions;
            var started = options?.Clock != null ? options.Clock() : DateTimeOffset.UtcNow;
            var headers = ProviderExchange.Merge(
                await _provider.CreateHeadersAsync(cancellationToken).ConfigureAwait(false),
                request?.Headers
            );
            var uploadContent = new ByteArrayContent(audio.Data);
            uploadContent.Headers.ContentType = new MediaTypeHeaderValue(
                "application/octet-stream"
            );
            var uploaded = await SendAsync(
                    HttpMethod.Post,
                    ApiKeys.Combine(_provider.Options.BaseUrl, "/v2/upload"),
                    uploadContent,
                    headers,
                    audio.Data,
                    cancellationToken
                )
                .ConfigureAwait(false);
            var uploadUrl = ResponseHandlers.ParseJsonResponse(uploaded, ParseUploadResponse);
            body["audio_url"] = uploadUrl;
            var submitted = await SendAsync(
                    HttpMethod.Post,
                    ApiKeys.Combine(_provider.Options.BaseUrl, "/v2/transcript"),
                    ProviderExchange.Json(body.StringifyJson()),
                    headers,
                    body,
                    cancellationToken
                )
                .ConfigureAwait(false);
            var transcriptId = ResponseHandlers.ParseJsonResponse(submitted, value =>
                ReadString(ParseTranscriptStatusResponse(value), "id")!
            );
            var completed = await WaitForCompletionAsync(
                    transcriptId,
                    headers,
                    options,
                    cancellationToken
                )
                .ConfigureAwait(false);
            using (var document = ResponseHandlers.ParseJsonResponseDocument(completed))
            {
                var root = document.RootElement;
                var segments = new List<AssemblyAITranscriptionSegment>();
                if (
                    root.TryGetProperty("words", out var words)
                    && words.ValueKind == JsonValueKind.Array
                )
                {
                    foreach (var word in words.EnumerateArray())
                    {
                        segments.Add(
                            new AssemblyAITranscriptionSegment(
                                ReadString(word, "text") ?? string.Empty,
                                word.GetProperty("start").GetDouble() / 1000,
                                word.GetProperty("end").GetDouble() / 1000
                            )
                        );
                    }
                }

                double? duration =
                    root.TryGetProperty("audio_duration", out var audioDuration)
                    && audioDuration.ValueKind == JsonValueKind.Number
                        ? audioDuration.GetDouble()
                    : segments.Count > 0 ? segments[segments.Count - 1].EndSecond
                    : (double?)null;
                return new AssemblyAITranscriptionResult(
                    ReadString(root, "text") ?? string.Empty,
                    segments,
                    ReadString(root, "language_code"),
                    duration,
                    warnings,
                    Metadata(root),
                    new AssemblyAITranscriptionResponse(
                        started,
                        ModelId,
                        completed.Headers,
                        completed.Body
                    )
                );
            }
        }

        private async Task<ProviderExchangeResult> SendAsync(
            HttpMethod method,
            Uri uri,
            HttpContent? content,
            IReadOnlyDictionary<string, string?> headers,
            object? requestBodyValues,
            CancellationToken cancellationToken
        )
        {
            try
            {
                return await ProviderExchange
                    .SendAsync(
                        _provider._httpClient,
                        method,
                        uri,
                        content,
                        headers,
                        cancellationToken,
                        requestBodyValues: requestBodyValues
                    )
                    .ConfigureAwait(false);
            }
            catch (ApiException exception)
                when (AssemblyAIError.Parse(exception.ResponseBody).Success)
            {
                throw AssemblyAIFailedResponseHandler.Handle(
                    exception.ResponseBody!,
                    exception.StatusCode,
                    uri.ToString(),
                    exception.RequestBodyValues,
                    exception.ResponseHeaders
                );
            }
        }

        private async Task<ProviderExchangeResult> WaitForCompletionAsync(
            string transcriptId,
            IReadOnlyDictionary<string, string?> headers,
            AssemblyAIOptions? options,
            CancellationToken cancellationToken
        )
        {
            var url = ApiKeys.Combine(
                _provider.Options.BaseUrl,
                "/v2/transcript/" + Uri.EscapeDataString(transcriptId)
            );
            while (true)
            {
                var response = await SendAsync(
                        HttpMethod.Get,
                        url,
                        null,
                        headers,
                        null,
                        cancellationToken
                    )
                    .ConfigureAwait(false);
                var transcript = ResponseHandlers.ParseJsonResponse(
                    response.Body,
                    response.StatusCode,
                    url.AbsoluteUri,
                    response.Headers,
                    ParseTranscriptionResponse,
                    response.RequestBodyValues?.Invoke()
                );
                switch (ReadString(transcript, "status"))
                {
                    case "completed":
                        return response;
                    case "error":
                        throw new AiSdkException(
                            "Transcription failed: "
                                + (ReadString(transcript, "error") ?? "Unknown error")
                        );
                }

                if (options?.PollDelay != null)
                {
                    await options.PollDelay(cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    await Task.Delay(3000, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        // Maps to assemblyaiUploadResponseSchema.
        private static string ParseUploadResponse(JsonElement value) =>
            ReadString(value, "upload_url")
            ?? throw new InvalidDataException("The response has no upload_url.");

        // Maps to assemblyaiSubmitResponseSchema.
        private static JsonElement ParseTranscriptStatusResponse(JsonElement value)
        {
            if (
                value.ValueKind != JsonValueKind.Object
                || ReadString(value, "id") is null
                || ReadString(value, "status")
                    is not ("queued" or "processing" or "completed" or "error")
            )
            {
                throw new InvalidDataException("The response is not a transcript.");
            }

            return value;
        }

        // Maps to assemblyaiTranscriptionResponseSchema.
        private static JsonElement ParseTranscriptionResponse(JsonElement value)
        {
            ParseTranscriptStatusResponse(value);
            ZodFields.NullishString(value, "text");
            ZodFields.NullishString(value, "language_code");
            ZodFields.NullishString(value, "speech_model_used");
            ZodFields.NullishArray(value, "words", ParseWord);
            ZodFields.NullishArray(value, "utterances", static (utterance, name) =>
            {
                ParseWord(utterance, name);
                ZodFields.NullishArray(utterance, "words", ParseWord);
            });
            ZodFields.NullishArray(value, "sentiment_analysis_results", static (result, name) =>
            {
                ZodFields.Object(result, name);
                ZodFields.String(result, "text");
                ZodFields.NullishNumber(result, "start");
                ZodFields.NullishNumber(result, "end");
                ZodFields.String(result, "sentiment");
                ZodFields.NullishNumber(result, "confidence");
                ZodFields.NullishString(result, "speaker");
            });
            ZodFields.NullishArray(value, "entities", static (entity, name) =>
            {
                ZodFields.Object(entity, name);
                ZodFields.String(entity, "entity_type");
                ZodFields.String(entity, "text");
                ZodFields.NullishNumber(entity, "start");
                ZodFields.NullishNumber(entity, "end");
            });
            ZodFields.NullishObject(value, "content_safety_labels");
            ZodFields.NullishObject(value, "iab_categories_result");
            ZodFields.NullishObject(value, "auto_highlights_result");
            ZodFields.NullishNumber(value, "audio_duration");
            ZodFields.NullishString(value, "error");
            return value;
        }

        // Maps to assemblyaiWordSchema.
        private static void ParseWord(JsonElement word, string name)
        {
            ZodFields.Object(word, name);
            ZodFields.Number(word, "start");
            ZodFields.Number(word, "end");
            ZodFields.String(word, "text");
            ZodFields.NullishNumber(word, "confidence");
            ZodFields.NullishString(word, "speaker");
            ZodFields.NullishString(word, "channel");
        }

        private JsonObject Body(
            AssemblyAITranscriptionModelOptions? assemblyai,
            List<ModelWarning> warnings
        )
        {
            var body = new JsonObject();

            // Every model id, including ones AssemblyAI no longer accepts, goes in speech_models unchanged.
            body["speech_models"] = new JsonArray(ModelId);
            var requestConfig = AssemblyAIModelCatalog
                .GetAssemblyAITranscriptionModelEntry(ModelId)
                .RequestConfig!.Transcription!;
            if (requestConfig.Deprecated)
            {
                warnings.Add(
                    new DeprecatedWarning(
                        "model '" + ModelId + "'",
                        "AssemblyAI has deprecated '"
                            + ModelId
                            + "'. Use 'assemblyai-stt-3-7' instead. See documentation: "
                            + SpeechModelDocs
                    )
                );
            }

            if (requestConfig.ReplacementWarning != null)
            {
                warnings.Add(
                    new OtherWarning(requestConfig.ReplacementWarning + " See " + SpeechModelDocs)
                );
            }

            if (assemblyai?.Streaming != null)
            {
                warnings.Add(
                    new UnsupportedWarning(
                        "providerOptions.assemblyai.streaming",
                        "AssemblyAI pre-recorded transcription does not support streaming options."
                    )
                );
            }

            if (assemblyai == null)
            {
                return body;
            }

            Set(body, "audio_end_at", assemblyai.AudioEndAt);
            Set(body, "audio_start_from", assemblyai.AudioStartFrom);
            Set(body, "auto_chapters", assemblyai.AutoChapters);
            Set(body, "auto_highlights", assemblyai.AutoHighlights);
            Set(body, "boost_param", assemblyai.BoostParam);
            Set(body, "content_safety", assemblyai.ContentSafety);
            Set(body, "content_safety_confidence", assemblyai.ContentSafetyConfidence);
            if (assemblyai.CustomSpelling != null)
            {
                var spellings = new JsonArray();
                foreach (var spelling in assemblyai.CustomSpelling)
                {
                    spellings.Add(
                        new JsonObject
                        {
                            ["from"] = StringArray(spelling.From),
                            ["to"] = spelling.To,
                        }
                    );
                }

                body["custom_spelling"] = spellings;
            }

            Set(body, "disfluencies", assemblyai.Disfluencies);
            Set(body, "entity_detection", assemblyai.EntityDetection);
            Set(body, "filter_profanity", assemblyai.FilterProfanity);
            Set(body, "format_text", assemblyai.FormatText);
            Set(body, "iab_categories", assemblyai.IabCategories);
            Set(body, "language_code", assemblyai.LanguageCode);
            Set(body, "language_confidence_threshold", assemblyai.LanguageConfidenceThreshold);
            Set(body, "language_detection", assemblyai.LanguageDetection);
            Set(body, "multichannel", assemblyai.Multichannel);
            Set(body, "punctuate", assemblyai.Punctuate);
            Set(body, "redact_pii", assemblyai.RedactPii);
            Set(body, "redact_pii_audio", assemblyai.RedactPiiAudio);
            Set(body, "redact_pii_audio_quality", assemblyai.RedactPiiAudioQuality);
            if (assemblyai.RedactPiiPolicies != null)
            {
                body["redact_pii_policies"] = StringArray(assemblyai.RedactPiiPolicies);
            }

            Set(body, "redact_pii_sub", assemblyai.RedactPiiSub);
            Set(body, "sentiment_analysis", assemblyai.SentimentAnalysis);
            Set(body, "speaker_labels", assemblyai.SpeakerLabels);
            Set(body, "speakers_expected", assemblyai.SpeakersExpected);
            Set(body, "speech_threshold", assemblyai.SpeechThreshold);
            Set(body, "summarization", assemblyai.Summarization);
            Set(body, "summary_model", assemblyai.SummaryModel);
            Set(body, "summary_type", assemblyai.SummaryType);
            Set(body, "webhook_auth_header_name", assemblyai.WebhookAuthHeaderName);
            Set(body, "webhook_auth_header_value", assemblyai.WebhookAuthHeaderValue);
            Set(body, "webhook_url", assemblyai.WebhookUrl);
            if (assemblyai.WordBoost != null)
            {
                body["word_boost"] = StringArray(assemblyai.WordBoost);
            }

            if (assemblyai.KeytermsPrompt != null)
            {
                body["keyterms_prompt"] = StringArray(assemblyai.KeytermsPrompt);
            }

            Set(body, "prompt", assemblyai.Prompt);
            Set(body, "temperature", assemblyai.Temperature);
            Set(body, "remove_audio_tags", assemblyai.RemoveAudioTags);
            Set(body, "domain", assemblyai.Domain);
            Set(body, "redact_pii_return_unredacted", assemblyai.RedactPiiReturnUnredacted);
            if (assemblyai.RedactStaticEntities != null)
            {
                var entities = new JsonObject();
                foreach (var entity in assemblyai.RedactStaticEntities)
                {
                    entities[entity.Key] = StringArray(entity.Value);
                }

                body["redact_static_entities"] = entities;
            }

            if (assemblyai.SpeakerOptions is { } speakerOptions)
            {
                var target = new JsonObject();
                Set(target, "min_speakers_expected", speakerOptions.MinSpeakersExpected);
                Set(target, "max_speakers_expected", speakerOptions.MaxSpeakersExpected);
                body["speaker_options"] = target;
            }

            if (assemblyai.LanguageDetectionOptions is { } detection)
            {
                var target = new JsonObject();
                if (detection.ExpectedLanguages != null)
                {
                    target["expected_languages"] = StringArray(detection.ExpectedLanguages);
                }

                Set(target, "fallback_language", detection.FallbackLanguage);
                Set(target, "code_switching", detection.CodeSwitching);
                Set(
                    target,
                    "code_switching_confidence_threshold",
                    detection.CodeSwitchingConfidenceThreshold
                );
                body["language_detection_options"] = target;
            }

            if (assemblyai.RedactPiiAudioOptions is { } audioOptions)
            {
                var target = new JsonObject();
                Set(
                    target,
                    "return_redacted_no_speech_audio",
                    audioOptions.ReturnRedactedNoSpeechAudio
                );
                Set(
                    target,
                    "override_audio_redaction_method",
                    audioOptions.OverrideAudioRedactionMethod
                );
                body["redact_pii_audio_options"] = target;
            }

            var deprecatedBoost = new List<string>();
            if (assemblyai.WordBoost != null)
            {
                deprecatedBoost.Add("wordBoost");
            }

            if (assemblyai.BoostParam != null)
            {
                deprecatedBoost.Add("boostParam");
            }

            if (deprecatedBoost.Count > 0)
            {
                warnings.Add(
                    new DeprecatedWarning(
                        string.Join(", ", deprecatedBoost),
                        "'wordBoost' and 'boostParam' are deprecated and are rejected by 'assemblyai-stt-3-7' and 'universal-3-5-pro'. Use 'keytermsPrompt' instead."
                    )
                );
            }

            // These options only work alongside a prerequisite option. Warn rather than change the request.
            if (
                (
                    assemblyai.RedactPiiReturnUnredacted != null
                    || assemblyai.RedactStaticEntities != null
                )
                && assemblyai.RedactPii != true
            )
            {
                warnings.Add(
                    new OtherWarning(
                        "'redactPiiReturnUnredacted' and 'redactStaticEntities' require 'redactPii' to be enabled; AssemblyAI rejects the request otherwise."
                    )
                );
            }

            if (assemblyai.RedactPiiAudioOptions != null && assemblyai.RedactPiiAudio != true)
            {
                warnings.Add(
                    new OtherWarning(
                        "'redactPiiAudioOptions' only applies when 'redactPiiAudio' is enabled; it is otherwise ignored."
                    )
                );
            }

            if (assemblyai.LanguageCode != null && assemblyai.LanguageDetection == true)
            {
                warnings.Add(
                    new OtherWarning(
                        "'languageDetection' cannot be combined with an explicit 'languageCode'; AssemblyAI rejects requests that set both."
                    )
                );
            }

            return body;
        }

        private static void Set<T>(JsonObject target, string name, T? value)
            where T : struct
        {
            if (value.HasValue)
            {
                target[name] = JsonValue.Create(value.Value);
            }
        }

        private static void Set(JsonObject target, string name, string? value)
        {
            if (value != null)
            {
                target[name] = value;
            }
        }

        private static JsonArray StringArray(IEnumerable<string> values)
        {
            var array = new JsonArray();
            foreach (var value in values)
            {
                array.Add(value);
            }

            return array;
        }

        private static JsonElement? Metadata(JsonElement root)
        {
            var assemblyai = new JsonObject();
            foreach (var field in MetadataFields)
            {
                if (Present(root, field.Key, out var value))
                {
                    assemblyai[field.Value] = value.ToNode();
                }
            }

            if (assemblyai.Count == 0)
            {
                return null;
            }

#pragma warning disable RS0030 // JSON the SDK wrote.
            using (
                var document = JsonStrings.ParseDocument(
                    new JsonObject { ["assemblyai"] = assemblyai }.StringifyJson()
                )
#pragma warning restore RS0030
            )
            {
                return document.RootElement.Clone();
            }
        }

        private static bool Present(JsonElement element, string name, out JsonElement value)
        {
            return element.TryGetProperty(name, out value) && value.ValueKind != JsonValueKind.Null;
        }

        private static string? ReadString(JsonElement element, string name)
        {
            if (
                element.ValueKind == JsonValueKind.Object
                && element.TryGetProperty(name, out var value)
                && value.ValueKind == JsonValueKind.String
            )
            {
                return value.GetStringValue();
            }

            return null;
        }
    }
}

/// <summary>Registers AssemblyAI.</summary>
public static class AssemblyAIServiceCollectionExtensions
{
    /// <summary>Adds the provider.</summary>
    public static IServiceCollection AddAssemblyAI(
        this IServiceCollection services,
        Action<OpenAICompatibleOptions>? configure = null
    )
    {
        services.AddHttpClient(AssemblyAIProvider.ProviderId);
        services.AddSingleton(sp =>
        {
            var options = new OpenAICompatibleOptions();
            configure?.Invoke(options);
            return new AssemblyAIProvider(
                sp.GetRequiredService<IHttpClientFactory>()
                    .CreateClient(AssemblyAIProvider.ProviderId),
                options
            );
        });
        return services;
    }
}
