// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Util;

namespace Vercel.AI.Operations;

/// <summary>Downloaded media.</summary>
public sealed class DownloadedMedia
{
    /// <summary>Creates a download.</summary>
    public DownloadedMedia(byte[] data, string? mediaType)
    {
        Data = data ?? Array.Empty<byte>();
        MediaType = mediaType;
    }

    /// <summary>Bytes.</summary>
    public byte[] Data { get; }

    /// <summary>Content type reported by the download.</summary>
    public string? MediaType { get; }
}

/// <summary>Arguments for a transcription <c>doGenerate</c>.</summary>
public sealed class TranscriptionModelCall
{
    /// <summary>Creates a call.</summary>
    public TranscriptionModelCall(
        byte[] audio,
        string mediaType,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken cancellationToken
    )
    {
        Audio = audio ?? Array.Empty<byte>();
        MediaType = mediaType;
        ProviderOptions = providerOptions;
        ProviderOptionsElement = OperationJson.ToElement(providerOptions) ?? default;
        Headers = headers;
        CancellationToken = cancellationToken;
    }

    /// <summary>Creates a call whose audio is a base64 string. Maps to upstream's <c>audio: string</c>.</summary>
    public TranscriptionModelCall(
        string audioBase64,
        string mediaType,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken cancellationToken
    )
    {
        AudioBase64 = audioBase64 ?? throw new ArgumentNullException(nameof(audioBase64));
        MediaType = mediaType;
        ProviderOptions = providerOptions;
        ProviderOptionsElement = OperationJson.ToElement(providerOptions) ?? default;
        Headers = headers;
        CancellationToken = cancellationToken;
    }

    /// <summary>
    /// Audio bytes. When the call was created from a base64 string, the string is decoded on first access, so a
    /// provider that forwards the string untouched never decodes it.
    /// </summary>
    public byte[] Audio
    {
        get =>
            field ??= AudioBase64 is null
                ? Array.Empty<byte>()
                : Convert.FromBase64String(AudioBase64);
    }

    /// <summary>The audio as the base64 string the caller passed, or <see langword="null"/> when the call carries bytes.</summary>
    public string? AudioBase64 { get; }

    /// <summary>Detected media type, or <c>audio/wav</c>.</summary>
    public string MediaType { get; }

    /// <summary>
    /// Timing granularities the caller asks for, <c>word</c> and <c>segment</c>. An empty list requests no additional
    /// timing detail and does not suppress timings returned by default. Maps to <c>timestampGranularities</c>.
    /// </summary>
    public IReadOnlyList<string>? TimestampGranularities { get; init; }

    /// <summary>Provider options.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }

    internal JsonElement ProviderOptionsElement { get; }

    /// <summary>Headers including the user-agent suffix.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>Cancellation token.</summary>
    public CancellationToken CancellationToken { get; }
}

/// <summary>Arguments for a native URL transcription <c>doGenerateFromUrl</c>. Carries no audio bytes and no media type.</summary>
public sealed class TranscriptionModelUrlCall
{
    /// <summary>Creates a call.</summary>
    public TranscriptionModelUrlCall(
        Uri audio,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken cancellationToken
    )
    {
        Audio = audio ?? throw new ArgumentNullException(nameof(audio));
        ProviderOptions = providerOptions;
        ProviderOptionsElement = OperationJson.ToElement(providerOptions) ?? default;
        Headers = headers;
        CancellationToken = cancellationToken;
    }

    /// <summary>HTTP(S) URL the provider fetches itself.</summary>
    public Uri Audio { get; }

    /// <summary>Timing granularities the caller asks for. Maps to <c>timestampGranularities</c>.</summary>
    public IReadOnlyList<string>? TimestampGranularities { get; init; }

    /// <summary>Provider options.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }

    internal JsonElement ProviderOptionsElement { get; }

    /// <summary>Headers including the user-agent suffix. They are for the provider API and are not forwarded to the audio host.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>Cancellation token.</summary>
    public CancellationToken CancellationToken { get; }
}

/// <summary>Transcription model response.</summary>
public sealed class TranscriptionModelResult
{
    /// <summary>Creates a result.</summary>
    public TranscriptionModelResult(
        string? text,
        IReadOnlyList<TranscriptSegment>? segments = null,
        string? language = null,
        double? durationInSeconds = null,
        IReadOnlyList<OperationWarning>? warnings = null,
        JsonElement? providerMetadata = null,
        ProviderResponse? response = null,
        IReadOnlyList<TranscriptSegment>? words = null,
        JsonElement? usage = null
    )
    {
        Usage = usage;
        Text = text;
        Words = words;
        Segments = segments ?? Array.Empty<TranscriptSegment>();
        Language = language;
        DurationInSeconds = durationInSeconds;
        Warnings = warnings ?? Array.Empty<OperationWarning>();
        ProviderMetadata = providerMetadata;
        Response = response ?? new ProviderResponse();
    }

    /// <summary>Transcript text, or <see langword="null"/> when the model returned none. An empty string is a valid transcript.</summary>
    public string? Text { get; }

    /// <summary>Segments.</summary>
    public IReadOnlyList<TranscriptSegment> Segments { get; }

    /// <summary>Word-level timings reported by the provider, or <see langword="null"/> when they are unavailable. Maps to <c>words</c>.</summary>
    public IReadOnlyList<TranscriptSegment>? Words { get; }

    /// <summary>Language.</summary>
    public string? Language { get; }

    /// <summary>Duration in seconds.</summary>
    public double? DurationInSeconds { get; }

    /// <summary>Warnings.</summary>
    public IReadOnlyList<OperationWarning> Warnings { get; }

    /// <summary>Provider metadata.</summary>
    public JsonElement? ProviderMetadata { get; }

    /// <summary>Response metadata.</summary>
    public ProviderResponse Response { get; }

    /// <summary>Raw provider usage, such as <c>{ "type": "duration", "seconds": 37 }</c>, when the provider reports one. Maps to <c>usage</c>.</summary>
    public JsonElement? Usage { get; }
}

/// <summary>Arguments for streaming transcription.</summary>
public sealed class TranscriptionStreamCall
{
    /// <summary>Creates a stream call.</summary>
    public TranscriptionStreamCall(
        AudioChunkStream audio,
        AudioFormat inputAudioFormat,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IReadOnlyDictionary<string, string?> headers,
        bool? includeRawChunks,
        CancellationToken cancellationToken
    )
        : this(
            audio,
            inputAudioFormat,
            providerOptions,
            headers,
            includeRawChunks,
            cancellationToken,
            null
        ) { }

    /// <summary>Creates a stream call that fails with <paramref name="abortReason"/> when cancelled.</summary>
    public TranscriptionStreamCall(
        AudioChunkStream audio,
        AudioFormat inputAudioFormat,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IReadOnlyDictionary<string, string?> headers,
        bool? includeRawChunks,
        CancellationToken cancellationToken,
        Exception? abortReason
    )
    {
        Audio = audio;
        InputAudioFormat = inputAudioFormat;
        ProviderOptions = providerOptions;
        ProviderOptionsElement = OperationJson.ToElement(providerOptions) ?? default;
        Headers = headers;
        IncludeRawChunks = includeRawChunks;
        CancellationToken = cancellationToken;
        AbortReason = abortReason;
    }

    /// <summary>Audio stream.</summary>
    public AudioChunkStream Audio { get; }

    /// <summary>Input audio format.</summary>
    public AudioFormat InputAudioFormat { get; }

    /// <summary>Provider options.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }

    internal JsonElement ProviderOptionsElement { get; }

    /// <summary>Headers including the user-agent suffix.</summary>
    public IReadOnlyDictionary<string, string?> Headers { get; }

    /// <summary>When true, raw parts are requested.</summary>
    public bool? IncludeRawChunks { get; }

    /// <summary>Cancellation token shared with <c>fullStream</c> cancellation.</summary>
    public CancellationToken CancellationToken { get; }

    /// <summary>Error the stream fails with when <see cref="CancellationToken"/> is cancelled. Maps to <c>abortSignal.reason</c>.</summary>
    public Exception? AbortReason { get; }
}

/// <summary>A started transcription stream.</summary>
public sealed class TranscriptionStreamStart
{
    /// <summary>Creates a start payload.</summary>
    public TranscriptionStreamStart(
        ModelPartStream stream,
        ProviderResponse? response = null,
        ProviderRequest? request = null
    )
    {
        Stream = stream;
        Response = response;
        Request = request;
    }

    /// <summary>Request metadata. <see cref="ProviderRequest.Body"/> never carries credentials.</summary>
    public ProviderRequest? Request { get; }

    /// <summary>Model parts.</summary>
    public ModelPartStream Stream { get; }

    /// <summary>Initial response metadata.</summary>
    public ProviderResponse? Response { get; }
}

/// <summary>Transcription model used by <see cref="Transcribe"/>.</summary>
public interface ITranscriptionCaller
{
    /// <summary>Provider id.</summary>
    string Provider { get; }

    /// <summary>Model id.</summary>
    string ModelId { get; }

    /// <summary>Specification version.</summary>
    string SpecificationVersion { get; }

    /// <summary>True when <see cref="DoStreamAsync"/> is implemented.</summary>
    bool CanStream { get; }

    /// <summary>Transcribes audio.</summary>
    Task<TranscriptionModelResult> DoGenerateAsync(
        TranscriptionModelCall call,
        CancellationToken cancellationToken
    );

    /// <summary>Starts a stream, or null when streaming is unsupported.</summary>
    Task<TranscriptionStreamStart?> DoStreamAsync(
        TranscriptionStreamCall call,
        CancellationToken cancellationToken
    );
}

/// <summary>
/// Optional native URL transcription. Its presence signals that HTTP(S) audio URLs can be sent to the provider without
/// downloading them locally. Maps to the optional <c>doGenerateFromUrl</c> of <c>TranscriptionModelV4</c>. It is a separate
/// interface because <c>netstandard2.0</c> has no default interface members.
/// </summary>
public interface ITranscriptionUrlCaller : ITranscriptionCaller
{
    /// <summary>
    /// Transcribes audio the provider fetches from <see cref="TranscriptionModelUrlCall.Audio"/>. Returns <see langword="null"/>
    /// when the provider cannot fetch this URL and the SDK should download it locally and call <see cref="ITranscriptionCaller.DoGenerateAsync"/>.
    /// Throws for other errors, such as authentication or invalid audio.
    /// </summary>
    Task<TranscriptionModelResult?> DoGenerateFromUrlAsync(
        TranscriptionModelUrlCall call,
        CancellationToken cancellationToken
    );
}

/// <summary>Transcription result.</summary>
public sealed class TranscribeResult
{
    /// <summary>Creates a result.</summary>
    public TranscribeResult(
        string text,
        IReadOnlyList<TranscriptSegment> segments,
        string? language,
        double? durationInSeconds,
        IReadOnlyList<OperationWarning> warnings,
        IReadOnlyList<ProviderResponse> responses,
        JsonElement providerMetadata,
        IReadOnlyList<TranscriptSegment>? words = null
    )
    {
        Text = text;
        Segments = segments ?? Array.Empty<TranscriptSegment>();
        Words = words;
        Language = language;
        DurationInSeconds = durationInSeconds;
        Warnings = warnings ?? Array.Empty<OperationWarning>();
        Responses = responses ?? Array.Empty<ProviderResponse>();
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Transcript.</summary>
    public string Text { get; }

    /// <summary>Segments. They keep the provider's behavior and may represent individual words.</summary>
    public IReadOnlyList<TranscriptSegment> Segments { get; }

    /// <summary>
    /// Word-level timings returned by the provider, whether explicitly requested or returned by default.
    /// <see langword="null"/> when the provider does not return them. Maps to <c>words</c>.
    /// </summary>
    public IReadOnlyList<TranscriptSegment>? Words { get; }

    /// <summary>Language.</summary>
    public string? Language { get; }

    /// <summary>Duration in seconds.</summary>
    public double? DurationInSeconds { get; }

    /// <summary>Warnings.</summary>
    public IReadOnlyList<OperationWarning> Warnings { get; }

    /// <summary>Responses.</summary>
    public IReadOnlyList<ProviderResponse> Responses { get; }

    /// <summary>Provider metadata.</summary>
    public JsonElement ProviderMetadata { get; }
}

/// <summary>Metadata about the input audio on a transcription telemetry event.</summary>
public sealed class TranscriptionAudioInfo
{
    /// <summary>Creates the metadata.</summary>
    public TranscriptionAudioInfo(int? byteLength, string? mediaType)
    {
        ByteLength = byteLength;
        MediaType = mediaType;
    }

    /// <summary>Byte length. Unknown for native URL transcription and for inputs that fail to prepare.</summary>
    public int? ByteLength { get; }

    /// <summary>Media type, when it is known before input preparation completes.</summary>
    public string? MediaType { get; }
}

/// <summary>Event passed to telemetry when <see cref="Transcribe.TranscribeAsync"/> begins. Maps to <c>TranscriptionStartEvent</c>.</summary>
public sealed class TranscriptionStartEvent : IOperationStartEvent
{
    /// <summary>Creates the event.</summary>
    public TranscriptionStartEvent(
        string callId,
        string provider,
        string modelId,
        TranscriptionAudioInfo audio,
        int? maxRetries,
        IReadOnlyDictionary<string, string>? headers,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IReadOnlyList<string>? timestampGranularities,
        AudioFormat? inputAudioFormat = null,
        bool? recordInputs = null,
        bool? recordOutputs = null,
        string? functionId = null
    )
    {
        CallId = callId;
        Provider = provider;
        ModelId = modelId;
        Audio = audio;
        InputAudioFormat = inputAudioFormat;
        MaxRetries = maxRetries;
        Headers = headers;
        ProviderOptions = providerOptions;
        ProviderOptionsElement = OperationJson.ToElement(providerOptions) ?? default;
        TimestampGranularities = timestampGranularities;
        RecordInputs = recordInputs;
        RecordOutputs = recordOutputs;
        FunctionId = functionId;
    }

    /// <summary>Unique identifier for this call.</summary>
    public string CallId { get; }

    /// <summary><c>ai.transcribe</c>.</summary>
    public string OperationId => "ai.transcribe";

    /// <summary>Provider id.</summary>
    public string Provider { get; }

    /// <summary>Model id.</summary>
    public string ModelId { get; }

    /// <summary>Input audio metadata.</summary>
    public TranscriptionAudioInfo Audio { get; }

    /// <summary>Raw input format. Always <see langword="null"/> for non-streaming transcription.</summary>
    public AudioFormat? InputAudioFormat { get; }

    /// <summary>Resolved retry limit.</summary>
    public int? MaxRetries { get; }

    /// <summary>Caller headers, without the user-agent suffix.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; }

    /// <summary>Provider options.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }

    internal JsonElement ProviderOptionsElement { get; }

    /// <summary>Requested shared timing granularities, when specified.</summary>
    public IReadOnlyList<string>? TimestampGranularities { get; }

    /// <summary>Copied from <see cref="TelemetryOptions.RecordInputs"/>.</summary>
    public bool? RecordInputs { get; }

    /// <summary>Copied from <see cref="TelemetryOptions.RecordOutputs"/>.</summary>
    public bool? RecordOutputs { get; }

    /// <summary>Copied from <see cref="TelemetryOptions.FunctionId"/>.</summary>
    public string? FunctionId { get; }

    /// <summary>The version of the SDK that emitted the event. Set only on events sent to telemetry integrations. Maps to <c>aiVersion</c>.</summary>
    public string? AiVersion { get; init; }
}

/// <summary>Event passed to telemetry when <see cref="Transcribe.TranscribeAsync"/> completes. Raw audio is not included. Maps to <c>TranscriptionEndEvent</c>.</summary>
public sealed class TranscriptionEndEvent : IOperationEndEvent
{
    /// <summary>Creates the event.</summary>
    public TranscriptionEndEvent(
        string callId,
        string provider,
        string modelId,
        TranscriptionAudioInfo audio,
        string text,
        IReadOnlyList<TranscriptSegment> segments,
        IReadOnlyList<TranscriptSegment>? words,
        string? language,
        double? durationInSeconds,
        JsonElement? usage,
        IReadOnlyList<OperationWarning> warnings,
        JsonElement? providerMetadata,
        ProviderResponse response,
        bool? recordInputs = null,
        bool? recordOutputs = null,
        string? functionId = null
    )
    {
        CallId = callId;
        Provider = provider;
        ModelId = modelId;
        Audio = audio;
        Text = text;
        Segments = segments;
        Words = words;
        Language = language;
        DurationInSeconds = durationInSeconds;
        Usage = usage;
        Warnings = warnings;
        ProviderMetadata = providerMetadata;
        Response = response;
        RecordInputs = recordInputs;
        RecordOutputs = recordOutputs;
        FunctionId = functionId;
    }

    /// <summary>Unique identifier for this call.</summary>
    public string CallId { get; }

    /// <summary><c>ai.transcribe</c>.</summary>
    public string OperationId => "ai.transcribe";

    /// <summary>Provider id.</summary>
    public string Provider { get; }

    /// <summary>Model id.</summary>
    public string ModelId { get; }

    /// <summary>Input audio metadata. Byte length and media type are unknown for native URL transcription.</summary>
    public TranscriptionAudioInfo Audio { get; }

    /// <summary>The complete transcript.</summary>
    public string Text { get; }

    /// <summary>Segments with timing information.</summary>
    public IReadOnlyList<TranscriptSegment> Segments { get; }

    /// <summary>Word timings returned by the provider, whether requested or returned by default.</summary>
    public IReadOnlyList<TranscriptSegment>? Words { get; }

    /// <summary>Detected language.</summary>
    public string? Language { get; }

    /// <summary>Duration of the input audio, when available.</summary>
    public double? DurationInSeconds { get; }

    /// <summary>Usage reported by the provider, when available.</summary>
    public JsonElement? Usage { get; }

    /// <summary>Warnings from the transcription model.</summary>
    public IReadOnlyList<OperationWarning> Warnings { get; }

    /// <summary>Provider metadata. Hidden when inputs or outputs are not recorded.</summary>
    public JsonElement? ProviderMetadata { get; }

    /// <summary>Response metadata.</summary>
    public ProviderResponse Response { get; }

    /// <summary>Copied from <see cref="TelemetryOptions.RecordInputs"/>.</summary>
    public bool? RecordInputs { get; }

    /// <summary>Copied from <see cref="TelemetryOptions.RecordOutputs"/>.</summary>
    public bool? RecordOutputs { get; }

    /// <summary>Copied from <see cref="TelemetryOptions.FunctionId"/>.</summary>
    public string? FunctionId { get; }

    /// <summary>The version of the SDK that emitted the event. Set only on events sent to telemetry integrations. Maps to <c>aiVersion</c>.</summary>
    public string? AiVersion { get; init; }
}

/// <summary>Event passed to telemetry when <see cref="StreamTranscription.Start"/> begins. Maps to <c>StreamTranscriptionStartEvent</c>.</summary>
public sealed class StreamTranscriptionStartEvent
{
    /// <summary>Creates the event.</summary>
    public StreamTranscriptionStartEvent(
        string callId,
        string provider,
        string modelId,
        TranscriptionAudioInfo audio,
        AudioFormat? inputAudioFormat,
        int? maxRetries,
        IReadOnlyDictionary<string, string>? headers,
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        CallId = callId;
        Provider = provider;
        ModelId = modelId;
        Audio = audio;
        InputAudioFormat = inputAudioFormat;
        MaxRetries = maxRetries;
        Headers = headers;
        ProviderOptions = providerOptions;
        ProviderOptionsElement = OperationJson.ToElement(providerOptions) ?? default;
    }

    /// <summary>Unique identifier for this call.</summary>
    public string CallId { get; }

    /// <summary><c>ai.streamTranscribe</c>.</summary>
    public string OperationId => "ai.streamTranscribe";

    /// <summary>Provider id.</summary>
    public string Provider { get; }

    /// <summary>Model id.</summary>
    public string ModelId { get; }

    /// <summary>Input audio metadata.</summary>
    public TranscriptionAudioInfo Audio { get; }

    /// <summary>Raw input format of the audio stream.</summary>
    public AudioFormat? InputAudioFormat { get; }

    /// <summary>Resolved retry limit.</summary>
    public int? MaxRetries { get; }

    /// <summary>Caller headers, without the user-agent suffix.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; }

    /// <summary>Provider options.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }

    internal JsonElement ProviderOptionsElement { get; }

    /// <summary>Copied from <see cref="TelemetryOptions.RecordInputs"/>. Set only on events sent to telemetry integrations.</summary>
    public bool? RecordInputs { get; init; }

    /// <summary>Copied from <see cref="TelemetryOptions.RecordOutputs"/>. Set only on events sent to telemetry integrations.</summary>
    public bool? RecordOutputs { get; init; }

    /// <summary>Copied from <see cref="TelemetryOptions.FunctionId"/>. Set only on events sent to telemetry integrations.</summary>
    public string? FunctionId { get; init; }

    /// <summary>The version of the SDK that emitted the event. Set only on events sent to telemetry integrations. Maps to <c>aiVersion</c>.</summary>
    public string? AiVersion { get; init; }
}

/// <summary>Event passed to telemetry when <see cref="StreamTranscription.Start"/> completes. Maps to <c>StreamTranscriptionEndEvent</c>.</summary>
public sealed class StreamTranscriptionEndEvent
{
    /// <summary>Creates the event.</summary>
    public StreamTranscriptionEndEvent(
        string callId,
        string provider,
        string modelId,
        TranscriptionAudioInfo audio,
        string text,
        IReadOnlyList<TranscriptSegment> segments,
        string? language,
        double? durationInSeconds,
        JsonElement? usage,
        IReadOnlyList<OperationWarning> warnings,
        JsonElement? providerMetadata,
        ProviderResponse response
    )
    {
        CallId = callId;
        Provider = provider;
        ModelId = modelId;
        Audio = audio;
        Text = text;
        Segments = segments;
        Language = language;
        DurationInSeconds = durationInSeconds;
        Usage = usage;
        Warnings = warnings;
        ProviderMetadata = providerMetadata;
        Response = response;
    }

    /// <summary>Unique identifier for this call.</summary>
    public string CallId { get; }

    /// <summary><c>ai.streamTranscribe</c>.</summary>
    public string OperationId => "ai.streamTranscribe";

    /// <summary>Provider id.</summary>
    public string Provider { get; }

    /// <summary>Model id.</summary>
    public string ModelId { get; }

    /// <summary>Input audio metadata.</summary>
    public TranscriptionAudioInfo Audio { get; }

    /// <summary>The complete transcript.</summary>
    public string Text { get; }

    /// <summary>Segments with timing information.</summary>
    public IReadOnlyList<TranscriptSegment> Segments { get; }

    /// <summary>Detected language.</summary>
    public string? Language { get; }

    /// <summary>Duration of the input audio, when available.</summary>
    public double? DurationInSeconds { get; }

    /// <summary>Usage reported by the provider, when available.</summary>
    public JsonElement? Usage { get; }

    /// <summary>Warnings from the transcription model.</summary>
    public IReadOnlyList<OperationWarning> Warnings { get; }

    /// <summary>Provider metadata. Hidden when inputs or outputs are not recorded.</summary>
    public JsonElement? ProviderMetadata { get; }

    /// <summary>Response metadata.</summary>
    public ProviderResponse Response { get; }

    /// <summary>Copied from <see cref="TelemetryOptions.RecordInputs"/>. Set only on events sent to telemetry integrations.</summary>
    public bool? RecordInputs { get; init; }

    /// <summary>Copied from <see cref="TelemetryOptions.RecordOutputs"/>. Set only on events sent to telemetry integrations.</summary>
    public bool? RecordOutputs { get; init; }

    /// <summary>Copied from <see cref="TelemetryOptions.FunctionId"/>. Set only on events sent to telemetry integrations.</summary>
    public string? FunctionId { get; init; }

    /// <summary>The version of the SDK that emitted the event. Set only on events sent to telemetry integrations. Maps to <c>aiVersion</c>.</summary>
    public string? AiVersion { get; init; }
}

/// <summary>Options for <see cref="Transcribe.TranscribeAsync"/>.</summary>
public sealed class TranscribeRequest : OperationRequest
{
    /// <summary>Model instance. Takes precedence over <see cref="ModelId"/>.</summary>
    public ITranscriptionCaller? Model { get; set; }

    /// <summary>Model id resolved through the default provider, or Gateway when none is set.</summary>
    public string? ModelId { get; set; }

    /// <summary>Audio bytes.</summary>
    public byte[]? Audio { get; set; }

    /// <summary>Audio URL. HTTP(S) URLs go straight to models with native URL support unless <see cref="Download"/> is set. Otherwise the audio is downloaded.</summary>
    public string? AudioUrl { get; set; }

    /// <summary>Downloads URL audio. Setting it forces local downloading, even for models with native URL support.</summary>
    public Func<string, CancellationToken, Task<DownloadedMedia>>? Download { get; set; }

    /// <summary>Timing granularities to request, <c>word</c> and <c>segment</c>. Maps to <c>timestampGranularities</c>.</summary>
    public IReadOnlyList<string>? TimestampGranularities { get; set; }

    /// <summary>Telemetry callbacks.</summary>
    public TelemetryOptions? Telemetry { get; set; }
}

/// <summary>Options for <see cref="StreamTranscription.Start"/>.</summary>
public class StreamTranscriptionRequest : OperationRequest
{
    /// <summary>Model instance. Takes precedence over <see cref="ModelId"/>.</summary>
    public ITranscriptionCaller? Model { get; set; }

    /// <summary>Model id resolved through the default provider, or Gateway when none is set.</summary>
    public string? ModelId { get; set; }

    /// <summary>Audio stream.</summary>
    public AudioChunkStream? Audio { get; set; }

    /// <summary>Input audio format.</summary>
    public AudioFormat InputAudioFormat { get; set; } = new AudioFormat(string.Empty);

    /// <summary>Requests raw provider chunks.</summary>
    public bool? IncludeRawChunks { get; set; }

    /// <summary>True when the model was resolved from <see cref="ModelId"/>.</summary>
    public bool ModelWasString { get; set; }

    /// <summary>Telemetry callbacks.</summary>
    public TelemetryOptions? Telemetry { get; set; }
}

/// <summary>Streaming transcription result.</summary>
public class StreamTranscriptionResult
{
    private readonly PendingPromise<string> _text = new PendingPromise<string>();
    private readonly PendingPromise<IReadOnlyList<TranscriptSegment>> _segments =
        new PendingPromise<IReadOnlyList<TranscriptSegment>>();
    private readonly PendingPromise<string?> _language = new PendingPromise<string?>();
    private readonly PendingPromise<double?> _duration = new PendingPromise<double?>();
    private readonly PendingPromise<IReadOnlyList<OperationWarning>> _warnings =
        new PendingPromise<IReadOnlyList<OperationWarning>>();
    private readonly PendingPromise<IReadOnlyList<ProviderResponse>> _responses =
        new PendingPromise<IReadOnlyList<ProviderResponse>>();
    private readonly PendingPromise<JsonElement> _metadata = new PendingPromise<JsonElement>();
    private readonly PartQueue<ModelStreamPart> _queue = new PartQueue<ModelStreamPart>();
    private readonly CancellationTokenSource _pipe = new CancellationTokenSource();
    private readonly object _gate = new object();
    private string _owner = "unclaimed";
    private ProviderResponse? _response;
    private readonly ITranscriptionCaller _model;
    private readonly DateTime _startedAt;
    private readonly string _callId;
    private readonly TelemetryDispatcher _telemetry;
    private IReadOnlyList<OperationWarning> _resolvedWarnings = Array.Empty<OperationWarning>();
    private bool _telemetrySettled;

    // The latest provider error part, attached as the cause when the stream ends
    // without a transcript so that result promise consumers can inspect it.
    private Exception? _providerError;
    private long _audioByteLength;

    internal StreamTranscriptionResult(
        ITranscriptionCaller model,
        StreamTranscriptionRequest request,
        CancellationToken cancellationToken
    )
    {
        _model = model;
        _startedAt = request.Now?.Invoke() ?? DateTime.UtcNow;
        _callId = (request.GenerateCallId ?? (() => "call-" + Guid.NewGuid().ToString("N")))();
        _telemetry = TelemetryDispatcher.Create(request.Telemetry);
        var linked = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            _pipe.Token
        );
        FullStreamCore = new OperationFullStream<ModelStreamPart>(
            token => new QueueEnumerator(this, token),
            CancelPipe
        );
        _ = PumpAsync(model, request, linked);
    }

    /// <summary>Final transcript. Accessing it claims the stream.</summary>
    public Task<string> Text
    {
        get
        {
            Claim();
            return _text.Task;
        }
    }

    /// <summary>Segments. Accessing it claims the stream.</summary>
    public Task<IReadOnlyList<TranscriptSegment>> Segments
    {
        get
        {
            Claim();
            return _segments.Task;
        }
    }

    /// <summary>Language. Accessing it claims the stream.</summary>
    public Task<string?> Language
    {
        get
        {
            Claim();
            return _language.Task;
        }
    }

    /// <summary>Duration. Accessing it claims the stream.</summary>
    public Task<double?> DurationInSeconds
    {
        get
        {
            Claim();
            return _duration.Task;
        }
    }

    /// <summary>Warnings. Accessing it claims the stream.</summary>
    public Task<IReadOnlyList<OperationWarning>> Warnings
    {
        get
        {
            Claim();
            return _warnings.Task;
        }
    }

    /// <summary>Responses. Accessing it claims the stream.</summary>
    public Task<IReadOnlyList<ProviderResponse>> Responses
    {
        get
        {
            Claim();
            return _responses.Task;
        }
    }

    /// <summary>Provider metadata. Accessing it claims the stream.</summary>
    public Task<JsonElement> ProviderMetadata
    {
        get
        {
            Claim();
            return _metadata.Task;
        }
    }

    /// <summary>Single-consumer part stream.</summary>
    public OperationFullStream<ModelStreamPart> FullStream
    {
        get
        {
            lock (_gate)
            {
                if (_owner == "full-stream")
                {
                    throw new InvalidOperationException("fullStream can only be accessed once.");
                }

                if (_owner == "result-promises")
                {
                    throw new InvalidOperationException(
                        "fullStream cannot be accessed after a result promise."
                    );
                }

                _owner = "full-stream";
            }

            return FullStreamCore;
        }
    }

    internal OperationFullStream<ModelStreamPart> FullStreamCore { get; }

    private void Claim()
    {
        lock (_gate)
        {
            if (_owner != "unclaimed")
            {
                return;
            }

            _owner = "result-promises";
        }

        _ = DrainAsync();
    }

    private async Task DrainAsync()
    {
        try
        {
            while (await _queue.WaitAsync(CancellationToken.None).ConfigureAwait(false))
            {
                _queue.Dequeue();
            }
        }
        catch (Exception)
        {
            // The pump rejects the promises.
        }
    }

    private async Task PumpAsync(
        ITranscriptionCaller model,
        StreamTranscriptionRequest request,
        CancellationTokenSource linked
    )
    {
        var cancellationToken = linked.Token;
        var audio = request.Audio ?? new AudioChunkStream();
        var countedAudio =
            _telemetry.OnStreamTranscriptionEnd != null
                ? audio.CreateByteCountingStream(byteLength =>
                    Interlocked.Add(ref _audioByteLength, byteLength)
                )
                : audio;
        ModelPartStream? stream = null;
        try
        {
            var headers = OperationHeaders.WithUserAgent(request.Headers, AiSdkVersion.UserAgent);
            var providerOptions = request.ProviderOptionsElement ?? OperationJson.Parse("{}");
            var startEvent = new StreamTranscriptionStartEvent(
                _callId,
                model.Provider,
                model.ModelId,
                new TranscriptionAudioInfo(null, request.InputAudioFormat.Type),
                request.InputAudioFormat,
                null,
                request.Headers,
                OperationJson.ToDictionary(providerOptions)
            );
            await _telemetry
                .RunInTracingChannelSpan("streamTranscribe", startEvent, async () =>
                {
                    if (_telemetry.OnStreamTranscriptionStart is { } onStart)
                    {
                        await onStart(startEvent, cancellationToken).ConfigureAwait(false);
                    }

                    var start = await model
                        .DoStreamAsync(
                            new TranscriptionStreamCall(
                                countedAudio,
                                request.InputAudioFormat,
                                OperationJson.ToDictionary(providerOptions),
                                (IReadOnlyDictionary<string, string?>)headers,
                                request.IncludeRawChunks,
                                cancellationToken,
                                request.AbortReason
                            ),
                            cancellationToken
                        )
                        .ConfigureAwait(false);
                    if (start == null)
                    {
                        throw Unsupported(model, request.ModelWasString);
                    }

                    stream = start.Stream;
                    _response = new ProviderResponse(
                        start.Response?.Headers,
                        null,
                        start.Response?.Id,
                        start.Response?.Timestamp ?? _startedAt,
                        start.Response?.ModelId ?? model.ModelId
                    );
                    await foreach (
                        var part in start.Stream.ReadAsync(cancellationToken).ConfigureAwait(false)
                    )
                    {
                        Accept(part);
                        if (part.Type == "finish")
                        {
                            await NotifyEndAsync(model, request, part, cancellationToken)
                                .ConfigureAwait(false);
                        }
                    }

                    if (_text.IsPending)
                    {
                        throw CreateNoTranscriptGeneratedException();
                    }

                    return true;
                })
                .ConfigureAwait(false);

            _queue.Complete(null);
        }
        catch (Exception error)
        {
            stream?.Cancel();
            var reason =
                error is OperationCanceledException && request.AbortReason != null
                    ? request.AbortReason
                    : error;
            RejectPending(reason);
            if (!_telemetrySettled)
            {
                _telemetrySettled = true;
                if (_telemetry.OnError is { } onError)
                {
                    try
                    {
                        await onError(
                                new TelemetryErrorEvent(_callId, reason),
                                CancellationToken.None
                            )
                            .ConfigureAwait(false);
                    }
                    catch (Exception)
                    {
                        // A failing integration must not mask the transcription error.
                    }
                }
            }

            if (!audio.Locked)
            {
                try
                {
                    audio.Cancel(reason);
                }
                catch (Exception)
                {
                    // A model-owned stream stays with the model.
                }
            }

            _queue.Complete(reason);
        }
        finally
        {
            linked.Dispose();
            _pipe.Dispose();
        }
    }

    private async Task NotifyEndAsync(
        ITranscriptionCaller model,
        StreamTranscriptionRequest request,
        ModelStreamPart part,
        CancellationToken cancellationToken
    )
    {
        _telemetrySettled = true;
        if (_telemetry.OnStreamTranscriptionEnd is not { } onEnd)
        {
            return;
        }

        await onEnd(
                new StreamTranscriptionEndEvent(
                    _callId,
                    model.Provider,
                    model.ModelId,
                    new TranscriptionAudioInfo(
                        (int)Interlocked.Read(ref _audioByteLength),
                        request.InputAudioFormat.Type
                    ),
                    part.Text!,
                    part.Segments ?? Array.Empty<TranscriptSegment>(),
                    part.Language,
                    part.DurationInSeconds,
                    part.UsageValue,
                    _resolvedWarnings,
                    part.ProviderMetadata,
                    CurrentResponse()
                ),
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    private void CancelPipe()
    {
        try
        {
            _pipe.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // The pump already ended and released the source.
        }
    }

    private sealed class QueueEnumerator : IAsyncEnumerator<ModelStreamPart>
    {
        private readonly StreamTranscriptionResult _owner;
        private readonly CancellationToken _token;
        private ModelStreamPart? _current;

        public QueueEnumerator(StreamTranscriptionResult owner, CancellationToken token)
        {
            _owner = owner;
            _token = token;
        }

        public ModelStreamPart Current
        {
            get { return _current!; }
        }

        public async ValueTask<bool> MoveNextAsync()
        {
            // The pump completes the queue on every exit, including cancellation with the abort reason.
            if (!await _owner._queue.WaitAsync(_token).ConfigureAwait(false))
            {
                return false;
            }

            _current = _owner._queue.Dequeue();
            return true;
        }

        public ValueTask DisposeAsync()
        {
            if (_owner._text.IsPending)
            {
                _owner.CancelPipe();
            }

            return default;
        }
    }

    private void Accept(ModelStreamPart part)
    {
        switch (part.Type)
        {
            case "stream-start":
                ResolveWarnings(part.Warnings ?? Array.Empty<OperationWarning>());
                break;
            case "response-metadata":
                var current = CurrentResponse();
                _response = new ProviderResponse(
                    part.Headers ?? current.Headers,
                    null,
                    current.Id,
                    part.Timestamp ?? current.Timestamp,
                    part.ModelId ?? current.ModelId
                );
                break;
            case "transcript-delta":
            case "transcript-partial":
            case "transcript-final":
            case "raw":
                _queue.Enqueue(part);
                break;
            case "error":
                _providerError = part.Error;
                _queue.Enqueue(part);
                break;
            case "finish":
                if (_warnings.IsPending)
                {
                    ResolveWarnings(Array.Empty<OperationWarning>());
                }

                if (string.IsNullOrEmpty(part.Text))
                {
                    throw CreateNoTranscriptGeneratedException();
                }

                _text.Resolve(part.Text!);
                _segments.Resolve(part.Segments ?? Array.Empty<TranscriptSegment>());
                _language.Resolve(part.Language);
                _duration.Resolve(part.DurationInSeconds);
                _responses.Resolve(new[] { CurrentResponse() });
                _metadata.Resolve(part.ProviderMetadata ?? OperationJson.Parse("{}"));
                break;
        }
    }

    private void ResolveWarnings(IReadOnlyList<OperationWarning> warnings)
    {
        _resolvedWarnings = warnings;
        _warnings.Resolve(warnings);
        WarningLog.Write(warnings, _model.Provider, _model.ModelId);
    }

    private ProviderResponse CurrentResponse()
    {
        return _response ?? new ProviderResponse(timestamp: _startedAt, modelId: _model.ModelId);
    }

    private NoTranscriptGeneratedException CreateNoTranscriptGeneratedException() =>
        new NoTranscriptGeneratedException(new[] { CurrentResponse() }, _providerError);

    private void RejectPending(Exception error)
    {
        _text.Reject(error);
        _segments.Reject(error);
        _language.Reject(error);
        _duration.Reject(error);
        _warnings.Reject(error);
        _responses.Reject(error);
        _metadata.Reject(error);
    }

    internal static Exception Unsupported(ITranscriptionCaller model, bool modelWasString)
    {
        var message =
            "The "
            + model.Provider
            + " model \""
            + model.ModelId
            + "\" does not support streaming transcription.";
        if (modelWasString)
        {
            message +=
                " String model IDs resolve through the global provider (AI Gateway by default). If that provider does not support streaming transcription, pass a provider model instance instead (e.g. openai.transcription('gpt-realtime-whisper')) or upgrade @ai-sdk/gateway to a version with streaming transcription support.";
        }

        return new UnsupportedFunctionalityException("streaming transcription", message);
    }
}

/// <summary>Transcribes audio. Maps to <c>transcribe</c>.</summary>
public static class Transcribe
{
    /// <summary>Transcribes one audio payload.</summary>
    public static async Task<TranscribeResult> TranscribeAsync(
        TranscribeRequest request,
        CancellationToken cancellationToken = default
    )
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        var model = Resolve(request.Model, request.ModelId);
        var token = request.CancellationToken.CanBeCanceled
            ? request.CancellationToken
            : cancellationToken;
        var headers = OperationHeaders.WithUserAgent(request.Headers, AiSdkVersion.UserAgent);
        var providerOptions = request.ProviderOptionsElement ?? OperationJson.Parse("{}");
        var maxRetries = OperationRetry.ResolveMaxRetries(request.MaxRetries);
        var callId = (request.GenerateCallId ?? (() => "call-" + Guid.NewGuid().ToString("N")))();
        var telemetry = TelemetryDispatcher.Create(request.Telemetry);

        TranscriptionStartEvent CreateStartEvent(int? byteLength, string? startMediaType)
        {
            return new TranscriptionStartEvent(
                callId,
                model.Provider,
                model.ModelId,
                new TranscriptionAudioInfo(byteLength, startMediaType),
                maxRetries,
                request.Headers,
                OperationJson.ToDictionary(providerOptions),
                request.TimestampGranularities
            );
        }

        byte[] audio = Array.Empty<byte>();
        string mediaType = "audio/wav";
        Uri? nativeUrl = null;
        string? downloadedMediaType = null;
        try
        {
            if (!string.IsNullOrEmpty(request.AudioUrl))
            {
                if (
                    model is ITranscriptionUrlCaller
                    && request.Download is null
                    && Uri.TryCreate(request.AudioUrl, UriKind.Absolute, out var parsed)
                    && (parsed.Scheme == Uri.UriSchemeHttps || parsed.Scheme == Uri.UriSchemeHttp)
                )
                {
                    nativeUrl = parsed;
                }
                else
                {
                    var download = request.Download
                        ?? throw new InvalidArgumentException(
                            "download",
                            null,
                            "download is required for URL audio"
                        );
                    var downloadedAudio = await download(request.AudioUrl!, token)
                        .ConfigureAwait(false);
                    audio = downloadedAudio.Data;
                    downloadedMediaType = downloadedAudio.MediaType;
                }
            }
            else
            {
                audio = request.Audio ?? Array.Empty<byte>();
            }
        }
        catch (Exception preparationError)
        {
            // Upstream still reports a start event, with unknown audio metadata, before the error.
            await NotifyStartAsync(telemetry, CreateStartEvent(null, null), token)
                .ConfigureAwait(false);
            await NotifyErrorAsync(telemetry, callId, preparationError, token)
                .ConfigureAwait(false);
            throw;
        }

        if (nativeUrl is null)
        {
            mediaType = GetAudioMediaType(downloadedMediaType)
                ?? MediaTypeDetector.Detect(audio, "audio")
                ?? "audio/wav";
        }

        int? byteLength = nativeUrl is null ? audio.Length : null;
        string? startMediaType = nativeUrl is null ? mediaType : null;
        await NotifyStartAsync(telemetry, CreateStartEvent(byteLength, startMediaType), token)
            .ConfigureAwait(false);
        try
        {
            var result = await OperationRetry
                .ExecuteAsync(
                    request.MaxRetries,
                    token,
                    request.AbortReason,
                    async ct =>
                    {
                        if (nativeUrl is not null)
                        {
                            var native = await ((ITranscriptionUrlCaller)model)
                                .DoGenerateFromUrlAsync(
                                    new TranscriptionModelUrlCall(
                                        nativeUrl,
                                        OperationJson.ToDictionary(providerOptions),
                                        headers,
                                        ct
                                    )
                                    {
                                        TimestampGranularities = request.TimestampGranularities,
                                    },
                                    ct
                                )
                                .ConfigureAwait(false);
                            if (native is not null)
                            {
                                return native;
                            }

                            // A capable provider can decline an unsupported URL (for example, a redirect).
                            // Keep the existing secure download and file path, and retry only the file call.
                            DownloadedMedia downloaded;
                            try
                            {
                                downloaded = await (
                                    (Func<string, CancellationToken, Task<DownloadedMedia>>)
                                        Util.Download.CreateDownload()
                                )(nativeUrl.AbsoluteUri, ct)
                                    .ConfigureAwait(false);
                            }
                            catch (Util.DownloadError) when (ct.IsCancellationRequested)
                            {
                                throw new OperationCanceledException(ct);
                            }

                            audio = downloaded.Data;
                            mediaType = GetAudioMediaType(downloaded.MediaType)
                                ?? MediaTypeDetector.Detect(audio, "audio")
                                ?? "audio/wav";
                            byteLength = audio.Length;
                            startMediaType = mediaType;
                            nativeUrl = null;
                        }

                        return await model
                            .DoGenerateAsync(
                                new TranscriptionModelCall(
                                    audio,
                                    mediaType,
                                    OperationJson.ToDictionary(providerOptions),
                                    headers,
                                    ct
                                )
                                {
                                    TimestampGranularities = request.TimestampGranularities,
                                },
                                ct
                            )
                            .ConfigureAwait(false);
                    },
                    null
                )
                .ConfigureAwait(false);
            WarningLog.Write(result.Warnings, model.Provider, model.ModelId);
            if (result.Text is null)
            {
                throw new NoTranscriptGeneratedException(new[] { result.Response });
            }

            await NotifyEndAsync(
                    telemetry,
                    new TranscriptionEndEvent(
                        callId,
                        model.Provider,
                        model.ModelId,
                        new TranscriptionAudioInfo(byteLength, startMediaType),
                        result.Text,
                        result.Segments,
                        result.Words,
                        result.Language,
                        result.DurationInSeconds,
                        result.Usage,
                        result.Warnings,
                        result.ProviderMetadata,
                        result.Response
                    ),
                    token
                )
                .ConfigureAwait(false);
            return new TranscribeResult(
                result.Text,
                result.Segments,
                result.Language,
                result.DurationInSeconds,
                result.Warnings,
                new[] { result.Response },
                result.ProviderMetadata ?? OperationJson.Parse("{}"),
                result.Words
            );
        }
        catch (Exception error)
        {
            await NotifyErrorAsync(telemetry, callId, error, token).ConfigureAwait(false);
            throw;
        }
    }

    private static Task NotifyStartAsync(
        TelemetryDispatcher telemetry,
        TranscriptionStartEvent payload,
        CancellationToken cancellationToken
    )
    {
        return telemetry.OnStart?.Invoke(payload, cancellationToken) ?? Task.CompletedTask;
    }

    private static Task NotifyEndAsync(
        TelemetryDispatcher telemetry,
        TranscriptionEndEvent payload,
        CancellationToken cancellationToken
    )
    {
        return telemetry.OnEnd?.Invoke(payload, cancellationToken) ?? Task.CompletedTask;
    }

    private static Task NotifyErrorAsync(
        TelemetryDispatcher telemetry,
        string callId,
        Exception error,
        CancellationToken cancellationToken
    )
    {
        return telemetry.OnError?.Invoke(new TelemetryErrorEvent(callId, error), cancellationToken)
            ?? Task.CompletedTask;
    }

    /// <summary>
    /// Normalizes a downloaded <c>Content-Type</c> and returns it only when it is a full <c>audio/&lt;subtype&gt;</c> media type.
    /// Generic or mislabeled types return <see langword="null"/> so the media type is detected from the bytes. Maps to <c>getAudioMediaType</c>.
    /// </summary>
    internal static string? GetAudioMediaType(string? contentType)
    {
        var mediaType = contentType?.Split(';')[0].Trim().ToLowerInvariant();
        if (mediaType is null)
        {
            return null;
        }

        var slash = mediaType.IndexOf('/');
        return
            mediaType.StartsWith("audio/", StringComparison.Ordinal)
            && slash > 0
            && slash < mediaType.Length - 1
            ? mediaType
            : null;
    }

    internal static ITranscriptionCaller Resolve(ITranscriptionCaller? model, string? modelId)
    {
        if (model is { } caller)
        {
            if (
                !string.Equals(
                    caller.SpecificationVersion,
                    "v4",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                throw new UnsupportedModelVersionException(
                    caller.SpecificationVersion,
                    caller.Provider,
                    caller.ModelId
                );
            }

            return caller;
        }

        if (modelId is { } id)
        {
            return ResolveModel.ResolveTranscriptionModel(null, id) as ITranscriptionCaller
                ?? throw new InvalidOperationException(
                    "The default provider does not support transcription models."
                );
        }

        throw new InvalidArgumentException("model", null, "model is required");
    }
}

/// <summary>Streams a transcript. Maps to <c>streamTranscription</c>.</summary>
public static class StreamTranscription
{
    /// <summary>Starts a transcription stream. <c>doStream</c> is invoked immediately.</summary>
    public static StreamTranscriptionResult Start(
        StreamTranscriptionRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var (model, token) = Prepare(request, cancellationToken);
        return new StreamTranscriptionResult(model, request, token);
    }

    internal static (ITranscriptionCaller Model, CancellationToken Token) Prepare(
        StreamTranscriptionRequest request,
        CancellationToken cancellationToken
    )
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        ITranscriptionCaller model;
        if (request.Model is null && request.ModelId is { } id)
        {
            request.ModelWasString = true;
            model =
                ResolveModel.ResolveTranscriptionModel(null, id) as ITranscriptionCaller
                ?? throw StreamTranscriptionResult.Unsupported(
                    new MissingTranscriptionCaller(id),
                    true
                );
        }
        else
        {
            model = request.Model
                ?? throw new InvalidArgumentException("model", null, "model is required");
        }

        if (!model.CanStream)
        {
            throw StreamTranscriptionResult.Unsupported(model, request.ModelWasString);
        }

        var token = request.CancellationToken.CanBeCanceled
            ? request.CancellationToken
            : cancellationToken;
        return (model, token);
    }

    private sealed class MissingTranscriptionCaller : ITranscriptionCaller
    {
        public MissingTranscriptionCaller(string modelId)
        {
            ModelId = modelId;
        }

        public string Provider
        {
            get { return "gateway"; }
        }

        public string ModelId { get; }

        public string SpecificationVersion
        {
            get { return "v4"; }
        }

        public bool CanStream
        {
            get { return false; }
        }

        public Task<TranscriptionModelResult> DoGenerateAsync(
            TranscriptionModelCall call,
            CancellationToken cancellationToken
        )
        {
            throw new NotSupportedException();
        }

        public Task<TranscriptionStreamStart?> DoStreamAsync(
            TranscriptionStreamCall call,
            CancellationToken cancellationToken
        )
        {
            return Task.FromResult<TranscriptionStreamStart?>(null);
        }
    }
}

/// <summary>Deprecated alias of <see cref="StreamTranscription"/>. Maps to <c>experimental_streamTranscribe</c>.</summary>
[Obsolete("Use StreamTranscription instead.")]
public static class StreamTranscribe
{
    /// <summary>Logs a deprecation warning, then starts a transcription stream the way <see cref="StreamTranscription"/> does.</summary>
    public static StreamTranscribeResult Start(
        StreamTranscribeRequest request,
        CancellationToken cancellationToken = default
    )
    {
        LogWarnings.Log(
            new LogWarningsOptions(
                new ModelWarning[]
                {
                    new DeprecatedWarning(
                        "experimental_streamTranscribe",
                        "Use streamTranscription instead."
                    ),
                }
            )
        );

        var (model, token) = StreamTranscription.Prepare(request, cancellationToken);
        return new StreamTranscribeResult(model, request, token);
    }
}

/// <summary>Deprecated alias of <see cref="StreamTranscriptionRequest"/>.</summary>
[Obsolete("Use StreamTranscriptionRequest instead.")]
public sealed class StreamTranscribeRequest : StreamTranscriptionRequest { }

/// <summary>Deprecated alias of <see cref="StreamTranscriptionResult"/>.</summary>
[Obsolete("Use StreamTranscriptionResult instead.")]
public sealed class StreamTranscribeResult : StreamTranscriptionResult
{
    internal StreamTranscribeResult(
        ITranscriptionCaller model,
        StreamTranscriptionRequest request,
        CancellationToken cancellationToken
    )
        : base(model, request, cancellationToken) { }
}
