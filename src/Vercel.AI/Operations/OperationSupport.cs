// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Operations;

/// <summary>Package version used in the <c>ai/</c> user-agent suffix.</summary>
public static class AiSdkVersion
{
    /// <summary>Package version from the assembly informational version, without the <c>+commit</c> suffix.</summary>
    public static readonly string Version = typeof(AiSdkVersion)
        .Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!
        .InformationalVersion.Split('+')[0];

    /// <summary>User-agent token appended to provider requests.</summary>
    public static readonly string UserAgent = "ai/" + Version;
}

/// <summary>A warning returned by a model call.</summary>
public sealed class OperationWarning
{
    /// <summary>Creates a warning.</summary>
    public OperationWarning(
        string type,
        string? message = null,
        string? feature = null,
        string? details = null,
        string? setting = null
    )
    {
        Type = type ?? throw new ArgumentNullException(nameof(type));
        Message = message;
        Feature = feature;
        Details = details;
        Setting = setting;
    }

    internal CallWarning ToCallWarning()
    {
        return Feature != null
            ? new CallWarning(Type, Feature, Details ?? Message)
            : new CallWarning(Type, Message ?? Details ?? Type);
    }

    /// <summary>Warning type: <c>unsupported</c>, <c>compatibility</c>, <c>deprecated</c>, or <c>other</c>.</summary>
    public string Type { get; }

    /// <summary>Human-readable message for <c>other</c> warnings.</summary>
    public string? Message { get; }

    /// <summary>Feature name for unsupported or compatibility warnings.</summary>
    public string? Feature { get; }

    /// <summary>Extra detail for unsupported or compatibility warnings.</summary>
    public string? Details { get; }

    /// <summary>Setting name for deprecated warnings.</summary>
    public string? Setting { get; }

    /// <summary>Creates an <c>other</c> warning.</summary>
    public static OperationWarning Other(string message)
    {
        return new OperationWarning("other", message: message);
    }

    /// <summary>Creates an <c>unsupported</c> warning.</summary>
    public static OperationWarning Unsupported(string feature, string? details = null)
    {
        return new OperationWarning("unsupported", feature: feature, details: details);
    }
}

/// <summary>Arguments passed to the warning logger.</summary>
public sealed class WarningLogContext
{
    /// <summary>Creates a log context.</summary>
    public WarningLogContext(
        IReadOnlyList<OperationWarning> warnings,
        string? provider,
        string? model
    )
    {
        Warnings = warnings ?? Array.Empty<OperationWarning>();
        Provider = provider;
        Model = model;
    }

    /// <summary>Warnings from the call.</summary>
    public IReadOnlyList<OperationWarning> Warnings { get; }

    /// <summary>Provider id.</summary>
    public string? Provider { get; }

    /// <summary>Model id.</summary>
    public string? Model { get; }
}

/// <summary>
/// Warning logger. <see cref="Observer"/> sees every call, including empty warning lists.
/// <see cref="Logger"/> maps to <c>globalThis.AI_SDK_LOG_WARNINGS</c>.
/// </summary>
public static class WarningLog
{
    /// <summary>Receives every log attempt, including an empty warning list.</summary>
    public static Action<WarningLogContext>? Observer { get; set; }

    /// <summary>
    /// Custom logger. <c>false</c> suppresses logging. A delegate receives nonempty warnings.
    /// </summary>
    public static object? Logger { get; set; }

    /// <summary>Records warnings for one model call.</summary>
    public static void Write(
        IReadOnlyList<OperationWarning>? warnings,
        string? provider,
        string? model
    )
    {
        var context = new WarningLogContext(
            warnings ?? Array.Empty<OperationWarning>(),
            provider,
            model
        );
        var observer = Observer;
        if (observer != null)
        {
            observer(context);
        }

        if (context.Warnings.Count == 0)
        {
            return;
        }

        if (Logger is bool suppressed && suppressed == false)
        {
            return;
        }

        if (Logger is Action<WarningLogContext> logger)
        {
            logger(context);
        }
    }
}

/// <summary>Invalid caller argument. Maps to <c>InvalidArgumentError</c>.</summary>
public sealed class InvalidArgumentException : AiSdkException
{
    /// <summary>Creates the exception.</summary>
    public InvalidArgumentException(string parameter, object? value, string message)
        : base("Invalid argument for parameter " + parameter + ": " + message)
    {
        Parameter = parameter;
        Value = value;
    }

    /// <summary>Parameter name.</summary>
    public string Parameter { get; }

    /// <summary>Rejected value.</summary>
    public object? Value { get; }
}

/// <summary>The provider response did not match the expected shape.</summary>
public sealed class InvalidResponseDataException : AiSdkException
{
    /// <summary>Creates the exception.</summary>
    public InvalidResponseDataException(object? data, string message)
        : base(message)
    {
        Data = data;
    }

    /// <summary>Response payload that failed validation.</summary>
    public new object? Data { get; }
}

/// <summary>The provider does not implement the requested operation.</summary>
public sealed class UnsupportedFunctionalityException : AiSdkException
{
    /// <summary>Creates the exception.</summary>
    public UnsupportedFunctionalityException(string functionality, string message)
        : base(message)
    {
        Functionality = functionality;
    }

    /// <summary>Short functionality name.</summary>
    public string Functionality { get; }
}

/// <summary>One embedding call got more values than the model accepts. Maps to <c>TooManyEmbeddingValuesForCallError</c>.</summary>
public sealed class TooManyEmbeddingValuesForCallException : AiSdkException
{
    /// <summary>Creates the exception.</summary>
    public TooManyEmbeddingValuesForCallException(
        string provider,
        string modelId,
        int maxEmbeddingsPerCall,
        IReadOnlyList<string> values
    )
        : base(
            "Too many values for a single embedding call. The "
                + provider
                + " model \""
                + modelId
                + "\" can only embed up to "
                + maxEmbeddingsPerCall.ToString(CultureInfo.InvariantCulture)
                + " values per call, but "
                + (values?.Count ?? 0).ToString(CultureInfo.InvariantCulture)
                + " values were provided."
        )
    {
        Provider = provider;
        ModelId = modelId;
        MaxEmbeddingsPerCall = maxEmbeddingsPerCall;
        Values = values ?? Array.Empty<string>();
    }

    /// <summary>Provider id.</summary>
    public string Provider { get; }

    /// <summary>Model id.</summary>
    public string ModelId { get; }

    /// <summary>Maximum values the model accepts in one call.</summary>
    public int MaxEmbeddingsPerCall { get; }

    /// <summary>Values of the rejected call.</summary>
    public IReadOnlyList<string> Values { get; }
}

/// <summary>The model specification version is not supported.</summary>
public sealed class UnsupportedModelVersionException : AiSdkException
{
    /// <summary>Creates the exception.</summary>
    public UnsupportedModelVersionException(string version, string provider, string modelId)
        : base(
            "Unsupported model version "
                + version
                + " for provider \""
                + provider
                + "\" and model \""
                + modelId
                + "\". AI SDK 5 only supports models that implement specification version \"v2\"."
        )
    {
        Version = version;
        Provider = provider;
        ModelId = modelId;
    }

    /// <summary>Rejected specification version.</summary>
    public string Version { get; }

    /// <summary>Provider id.</summary>
    public string Provider { get; }

    /// <summary>Model id.</summary>
    public string ModelId { get; }
}

/// <summary>A provider HTTP failure that may be retried.</summary>
public class RetryableCallException : AiSdkException
{
    /// <summary>Creates a retryable provider error.</summary>
    public RetryableCallException(
        string message,
        int? statusCode,
        IReadOnlyDictionary<string, string>? responseHeaders,
        bool? isRetryable = null
    )
        : base(message)
    {
        StatusCode = statusCode;
        ResponseHeaders = responseHeaders;
        IsRetryable = isRetryable
            ?? (
                statusCode == 408
                || statusCode == 409
                || statusCode == 429
                || (statusCode != null && statusCode >= 500)
            );
    }

    /// <summary>HTTP status, when the failure came from HTTP.</summary>
    public int? StatusCode { get; }

    /// <summary>Response headers, including <c>retry-after-ms</c> when present.</summary>
    public IReadOnlyDictionary<string, string>? ResponseHeaders { get; }

    /// <summary>Whether the operation retry loop should try again.</summary>
    public bool IsRetryable { get; }
}

/// <summary>Retries were exhausted. <see cref="LastError"/> is the final attempt.</summary>
public sealed class OperationRetryException : AiSdkException
{
    /// <summary>Creates a retry failure.</summary>
    public OperationRetryException(string message, string reason, IReadOnlyList<Exception> errors)
        : base(message)
    {
        Reason = reason;
        Errors = errors ?? Array.Empty<Exception>();
        LastError = Errors.Count == 0 ? null : Errors[Errors.Count - 1];
    }

    /// <summary><c>maxRetriesExceeded</c> or <c>errorNotRetryable</c>.</summary>
    public string Reason { get; }

    /// <summary>Errors from each attempt.</summary>
    public IReadOnlyList<Exception> Errors { get; }

    /// <summary>The last attempt's error.</summary>
    public Exception? LastError { get; }
}

/// <summary>No speech audio was produced.</summary>
public sealed class NoSpeechGeneratedException : AiSdkException
{
    /// <summary>Creates the exception.</summary>
    public NoSpeechGeneratedException(IReadOnlyList<ProviderResponse> responses)
        : this(responses, null) { }

    /// <summary>Creates the exception with the provider error that caused it.</summary>
    public NoSpeechGeneratedException(IReadOnlyList<ProviderResponse> responses, Exception? cause)
        : base("No speech audio generated.", cause!)
    {
        Responses = responses ?? Array.Empty<ProviderResponse>();
    }

    /// <summary>Provider responses included with the failure.</summary>
    public IReadOnlyList<ProviderResponse> Responses { get; }
}

/// <summary>No transcript text was produced.</summary>
public sealed class NoTranscriptGeneratedException : AiSdkException
{
    /// <summary>Creates the exception.</summary>
    /// <param name="responses">Provider responses included with the failure.</param>
    /// <param name="cause">The provider error reported in the stream before it ended without a transcript, if any.</param>
    public NoTranscriptGeneratedException(
        IReadOnlyList<ProviderResponse> responses,
        Exception? cause = null
    )
        : base("No transcript generated.", cause!)
    {
        Responses = responses ?? Array.Empty<ProviderResponse>();
    }

    /// <summary>Provider responses included with the failure.</summary>
    public IReadOnlyList<ProviderResponse> Responses { get; }
}

/// <summary>No translation text or audio was produced.</summary>
public sealed class NoTranslationGeneratedException : AiSdkException
{
    /// <summary>Creates the exception.</summary>
    /// <param name="response">Provider response included with the failure.</param>
    /// <param name="cause">The provider error reported in the stream before it ended without a translation, if any.</param>
    public NoTranslationGeneratedException(ProviderResponse response, Exception? cause = null)
        : base("No translation generated.", cause!)
    {
        Response = response;
    }

    /// <summary>Provider response included with the failure.</summary>
    public ProviderResponse Response { get; }
}

/// <summary>No video was produced.</summary>
public sealed class NoVideoGeneratedException : AiSdkException
{
    /// <summary>Creates the exception.</summary>
    public NoVideoGeneratedException(IReadOnlyList<ProviderResponse> responses)
        : this(responses, null) { }

    /// <summary>Creates the exception with a custom message.</summary>
    public NoVideoGeneratedException(IReadOnlyList<ProviderResponse> responses, string? message)
        : base(message ?? "No video generated.")
    {
        Responses = responses ?? Array.Empty<ProviderResponse>();
    }

    /// <summary>Provider responses included with the failure.</summary>
    public IReadOnlyList<ProviderResponse> Responses { get; }
}

/// <summary>Downloading generated media failed.</summary>
public sealed class DownloadException : AiSdkException
{
    /// <summary>Creates the exception.</summary>
    public DownloadException(string url, int statusCode, string? statusText)
        : base(
            "Failed to download "
                + url
                + ": "
                + statusCode.ToString(CultureInfo.InvariantCulture)
                + " "
                + (statusText ?? string.Empty).Trim()
        )
    {
        Url = url;
        StatusCode = statusCode;
    }

    /// <summary>URL that failed.</summary>
    public string Url { get; }

    /// <summary>HTTP status.</summary>
    public int StatusCode { get; }
}

/// <summary>
/// The decision model does not support a question type. It carries the
/// <see cref="DecisionUnsupportedQuestionTypeError.ErrorMarker"/> marker, so
/// <see cref="DecisionUnsupportedQuestionTypeError.IsInstance(object)"/> recognizes it.
/// </summary>
public class DecisionUnsupportedQuestionTypeException : AiSdkException, IErrorMarkers
{
    /// <summary>Creates the exception.</summary>
    public DecisionUnsupportedQuestionTypeException(
        string questionId,
        string questionType,
        string provider,
        string modelId
    )
        : base("Question \"" + questionId + "\" has unsupported type \"" + questionType + "\".")
    {
        QuestionId = questionId;
        QuestionType = questionType;
        Provider = provider;
        ModelId = modelId;
    }

    /// <summary>Question id.</summary>
    public string QuestionId { get; }

    /// <summary>Rejected question type.</summary>
    public string QuestionType { get; }

    /// <summary>Provider id.</summary>
    public string Provider { get; }

    /// <summary>Model id.</summary>
    public string ModelId { get; }

    /// <summary>Upstream error name, <c>AI_DecisionUnsupportedQuestionTypeError</c>.</summary>
    public string ErrorName => "AI_DecisionUnsupportedQuestionTypeError";

    /// <inheritdoc />
    public bool HasMarker(string marker)
    {
        return marker == AiSdkError.Marker
            || marker == DecisionUnsupportedQuestionTypeError.ErrorMarker;
    }
}

/// <summary>Request metadata returned by a provider call.</summary>
public sealed class ProviderRequest
{
    /// <summary>Creates request metadata.</summary>
    public ProviderRequest(string? body = null)
    {
        Body = body;
    }

    /// <summary>Request body, or the request URL for a WebSocket call.</summary>
    public string? Body { get; }
}

/// <summary>Headers and body returned by one provider call.</summary>
public sealed class ProviderResponse
{
    /// <summary>Creates response metadata.</summary>
    public ProviderResponse(
        IReadOnlyDictionary<string, string>? headers = null,
        JsonElement? body = null,
        string? id = null,
        DateTime? timestamp = null,
        string? modelId = null,
        JsonElement? providerMetadata = null
    )
    {
        Headers = headers;
        Body = body;
        Id = id;
        Timestamp = timestamp;
        ModelId = modelId;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Response headers.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; }

    /// <summary>Response body.</summary>
    public JsonElement? Body { get; }

    /// <summary>Provider response id.</summary>
    public string? Id { get; }

    /// <summary>Provider timestamp.</summary>
    public DateTime? Timestamp { get; }

    /// <summary>Model id reported by the provider.</summary>
    public string? ModelId { get; }

    /// <summary>Provider metadata stored on the response, when the call includes it there.</summary>
    public JsonElement? ProviderMetadata { get; }
}

/// <summary>Token counts for an image or evaluation call.</summary>
public sealed class OperationUsage
{
    /// <summary>Creates usage. Unset counts stay null.</summary>
    public OperationUsage(
        int? inputTokens = null,
        int? outputTokens = null,
        int? totalTokens = null,
        double? tokens = null,
        double? seconds = null,
        double? inputAudioSeconds = null,
        int? inputAudioTokens = null,
        int? outputAudioTokens = null,
        int? inputTextTokens = null,
        int? outputTextTokens = null
    )
    {
        InputAudioSeconds = inputAudioSeconds;
        InputAudioTokens = inputAudioTokens;
        OutputAudioTokens = outputAudioTokens;
        InputTextTokens = inputTextTokens;
        OutputTextTokens = outputTextTokens;
        InputTokens = inputTokens;
        OutputTokens = outputTokens;
        TotalTokens = totalTokens;
        Tokens = tokens;
        Seconds = seconds;
    }

    /// <summary>Prompt tokens.</summary>
    public int? InputTokens { get; }

    /// <summary>Generated tokens.</summary>
    public int? OutputTokens { get; }

    /// <summary>Input plus output, when both are known.</summary>
    public int? TotalTokens { get; }

    /// <summary>Embedding token count. <see cref="double.NaN"/> when the provider omitted usage.</summary>
    public double? Tokens { get; }

    /// <summary>Seconds of audio processed. Reported by streaming transcription.</summary>
    public double? Seconds { get; }

    /// <summary>Seconds of input audio processed by a speech translation model, if reported.</summary>
    public double? InputAudioSeconds { get; }

    /// <summary>Input audio tokens of a speech translation model, if reported.</summary>
    public int? InputAudioTokens { get; }

    /// <summary>Output audio tokens of a speech translation model, if reported.</summary>
    public int? OutputAudioTokens { get; }

    /// <summary>Input text tokens of a speech translation model, if reported.</summary>
    public int? InputTextTokens { get; }

    /// <summary>Output text tokens of a speech translation model, if reported.</summary>
    public int? OutputTextTokens { get; }

    /// <summary>Adds two image usage values. A missing count stays missing until one side reports it.</summary>
    public static OperationUsage AddImage(OperationUsage left, OperationUsage right)
    {
        return new OperationUsage(
            Add(left.InputTokens, right.InputTokens),
            Add(left.OutputTokens, right.OutputTokens),
            Add(left.TotalTokens, right.TotalTokens)
        );
    }

    private static int? Add(int? left, int? right)
    {
        if (left is null && right is null)
        {
            return null;
        }

        return (left ?? 0) + (right ?? 0);
    }
}

/// <summary>Shared request fields for an operation call.</summary>
public class OperationRequest
{
    /// <summary>Maximum retries after the first attempt. Default is 2.</summary>
    public int? MaxRetries { get; set; }

    /// <summary>Cancels the call.</summary>
    public CancellationToken CancellationToken { get; set; }

    /// <summary>Exception thrown when <see cref="CancellationToken"/> is already cancelled.</summary>
    public Exception? AbortReason { get; set; }

    /// <summary>Extra HTTP headers.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; set; }

    /// <summary>
    /// Provider-specific options. Accepts the result of a typed options object's <c>ToProviderOptions()</c>.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }

    internal JsonElement? ProviderOptionsElement => OperationJson.ToElement(ProviderOptions);

    /// <summary>Values copied onto user callbacks. Telemetry receives the filtered copy.</summary>
    public IReadOnlyDictionary<string, object?>? RuntimeContext { get; set; }

    /// <summary>Supplies call ids. Tests pass a constant generator.</summary>
    public Func<string>? GenerateCallId { get; set; }

    /// <summary>Clock used when a provider omits a timestamp.</summary>
    public Func<DateTime>? Now { get; set; }
}

/// <summary>Header and retry helpers shared by the operation types.</summary>
public static class OperationHeaders
{
    /// <summary>Lowercases header names and appends the AI SDK user-agent.</summary>
    public static Dictionary<string, string> WithUserAgent(
        IReadOnlyDictionary<string, string>? headers,
        string suffix
    )
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        if (headers != null)
        {
            foreach (var pair in headers)
            {
                if (pair.Key == null || pair.Value == null)
                {
                    continue;
                }

                result[pair.Key.ToLowerInvariant()] = pair.Value;
            }
        }

        result.TryGetValue("user-agent", out var current);
        var combined = string.IsNullOrEmpty(current) ? suffix : current + " " + suffix;
        if (!string.IsNullOrEmpty(combined))
        {
            result["user-agent"] = combined;
        }

        return result;
    }

    /// <summary>Reads a header, ignoring case and parameters after <c>;</c>.</summary>
    public static string? MediaTypeFromContentType(
        IReadOnlyDictionary<string, string>? headers,
        string requiredPrefix
    )
    {
        if (headers == null)
        {
            return null;
        }

        string? mediaType = null;
        foreach (var pair in headers)
        {
            if (string.Equals(pair.Key, "content-type", StringComparison.OrdinalIgnoreCase))
            {
                mediaType = pair.Value;
            }
        }

        if (string.IsNullOrEmpty(mediaType))
        {
            return null;
        }

        var separator = mediaType!.IndexOf(';');
        var normalized = (separator < 0 ? mediaType : mediaType.Substring(0, separator))
            .Trim()
            .ToLowerInvariant();
        if (
            normalized.Length == 0
            || !normalized.StartsWith(requiredPrefix, StringComparison.Ordinal)
        )
        {
            return null;
        }

        return normalized;
    }
}

/// <summary>Retries a provider call the way <c>prepareRetries</c> does.</summary>
public static class OperationRetry
{
    /// <summary>Validates <paramref name="maxRetries"/> and runs <paramref name="action"/>.</summary>
    public static Task<T> ExecuteAsync<T>(
        int? maxRetries,
        CancellationToken cancellationToken,
        Exception? abortReason,
        Func<CancellationToken, Task<T>> action,
        Func<Exception, bool>? additionalRetryable
    )
    {
        if (action == null)
        {
            throw new ArgumentNullException(nameof(action));
        }

        var resolved = ResolveMaxRetries(maxRetries);
        return ExecuteResolvedAsync(
            resolved,
            cancellationToken,
            abortReason,
            action,
            additionalRetryable
        );
    }

    /// <summary>Returns the retry count after validation. Null becomes <paramref name="defaultMaxRetries"/>.</summary>
    public static int ResolveMaxRetries(
        int? maxRetries,
        string parameter = "maxRetries",
        int defaultMaxRetries = 2
    )
    {
        if (maxRetries is int value)
        {
            if (value < 0)
            {
                throw new InvalidArgumentException(parameter, value, parameter + " must be >= 0");
            }
        }

        return maxRetries ?? defaultMaxRetries;
    }

    private static async Task<T> ExecuteResolvedAsync<T>(
        int maxRetries,
        CancellationToken cancellationToken,
        Exception? abortReason,
        Func<CancellationToken, Task<T>> action,
        Func<Exception, bool>? additionalRetryable
    )
    {
        var retry = new RetryWithExponentialBackoffRespectingRetryHeaders(
            new Vercel.AI.Util.RetryOptions
            {
                MaxRetries = maxRetries,
                AbortSignal = cancellationToken,
                AdditionalRetryableError =
                    additionalRetryable == null
                        ? null
                        : error =>
                            Task.FromResult(
                                error is Exception exception && additionalRetryable(exception)
                            ),
            }
        );
        try
        {
            return await retry
                .ExecuteAsync(() =>
                {
                    ThrowIfAborted(cancellationToken, abortReason);
                    return action(cancellationToken);
                })
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException canceled)
            when (abortReason != null
                && cancellationToken.IsCancellationRequested
                && canceled.CancellationToken == cancellationToken
            )
        {
            throw abortReason;
        }
        catch (RetryError) when (abortReason != null && cancellationToken.IsCancellationRequested)
        {
            throw abortReason;
        }
        catch (RetryError error)
        {
            var errors = new List<Exception>();
            foreach (var item in error.Errors)
            {
                errors.Add(item as Exception ?? new InvalidOperationException(item?.ToString()));
            }

            var reason =
                error.Reason == Vercel.AI.Util.RetryErrorReason.MaxRetriesExceeded
                    ? "maxRetriesExceeded"
                    : "errorNotRetryable";
            throw new OperationRetryException(error.Message, reason, errors);
        }
    }

    /// <summary>Throws <paramref name="reason"/> when the token is cancelled.</summary>
    public static void ThrowIfAborted(CancellationToken cancellationToken, Exception? reason)
    {
        if (!cancellationToken.IsCancellationRequested)
        {
            return;
        }

        if (reason != null)
        {
            throw reason;
        }

        throw new OperationCanceledException(cancellationToken);
    }
}

/// <summary>Invokes callbacks and swallows their exceptions.</summary>
public static class OperationCallbacks
{
    /// <summary>Invokes each callback. A thrown callback does not fail the operation.</summary>
    public static async Task NotifyAsync<T>(T payload, params Func<T, Task>?[] callbacks)
    {
        if (callbacks == null)
        {
            return;
        }

        var pending = new List<Task>();
        foreach (var callback in callbacks)
        {
            if (callback == null)
            {
                continue;
            }

            pending.Add(InvokeAsync(callback, payload));
        }

        if (pending.Count > 0)
        {
            await Task.WhenAll(pending).ConfigureAwait(false);
        }
    }

    private static async Task InvokeAsync<T>(Func<T, Task> callback, T payload)
    {
        try
        {
            await callback(payload).ConfigureAwait(false);
        }
        catch (Exception)
        {
            // Callback failures are isolated from the operation.
        }
    }
}

/// <summary>Detects media types from file signatures.</summary>
public static class MediaTypeDetector
{
    /// <summary>Returns a media type for <paramref name="data"/>, or null when no signature matches.</summary>
    public static string? Detect(byte[]? data, string? topLevelType)
    {
        return data == null || data.Length == 0
            ? null
            : MediaTypes.DetectMediaType(data, topLevelType);
    }

    /// <summary>Decodes a base64 payload or returns the bytes unchanged.</summary>
    public static byte[] ToBytes(object? data)
    {
        if (data is byte[] bytes)
        {
            return bytes;
        }

        if (data is string text)
        {
            if (text.StartsWith("data:", StringComparison.Ordinal))
            {
                var comma = text.IndexOf(',');
                text = comma >= 0 ? text.Substring(comma + 1) : string.Empty;
            }

            return Convert.FromBase64String(text);
        }

        return Array.Empty<byte>();
    }
}

/// <summary>JSON helpers used while normalizing provider options.</summary>
public static class OperationJson
{
    /// <summary>Parses a JSON string.</summary>
    public static JsonElement Parse(string json)
    {
#pragma warning disable RS0030 // The caller's own JSON.
        using (var document = JsonStrings.ParseDocument(json))
#pragma warning restore RS0030
        {
            return document.RootElement.Clone();
        }
    }

    /// <summary>Converts a provider options dictionary to a JSON object, or null when there are none.</summary>
    internal static JsonElement? ToElement(IReadOnlyDictionary<string, JsonElement>? options)
    {
        if (options is null)
        {
            return null;
        }

        if (!options.Values.Any(HoldsSurrogateEscape))
        {
            return Serialize(options);
        }

        // Serialize cannot write a lone surrogate. JsonStrings keeps it.
        var node = new JsonObject();
        foreach (var pair in options)
        {
            node[pair.Key] = pair.Value.ToNode();
        }

        return node.ToElement();
    }

    private static bool HoldsSurrogateEscape(JsonElement value) =>
        value.ValueKind != JsonValueKind.Undefined
        && value.GetRawText().IndexOf("\\ud", StringComparison.OrdinalIgnoreCase) >= 0;

    /// <summary>
    /// Converts a JSON object to a provider options dictionary. An undefined element is no options, and any other value
    /// has no entries.
    /// </summary>
    internal static IReadOnlyDictionary<string, JsonElement>? ToDictionary(JsonElement options)
    {
        if (options.ValueKind == JsonValueKind.Undefined)
        {
            return null;
        }

        var entries = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        if (options.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in options.EnumerateObject())
            {
                entries[property.Name] = property.Value.Clone();
            }
        }

        return entries;
    }

    /// <summary>Converts a JSON object to a provider options dictionary, or null when there is none.</summary>
    internal static IReadOnlyDictionary<string, JsonElement>? ToDictionary(JsonElement? options) =>
        options is { } value ? ToDictionary(value) : null;

    /// <summary>Converts a JSON node object to a provider options dictionary, or null when there is none.</summary>
    internal static IReadOnlyDictionary<string, JsonElement>? ToDictionary(JsonObject? options) =>
        options is null ? null : ToDictionary(Serialize(options));

    /// <summary>Converts a provider options dictionary to a JSON node, or null when there are none.</summary>
    internal static JsonObject? ToNode(IReadOnlyDictionary<string, JsonElement>? options) =>
        options is null ? null : JsonStrings.SerializeToNode(options)!.AsObject();

    /// <summary>Serializes a value.</summary>
    public static JsonElement Serialize<T>(T value)
    {
#pragma warning disable RS0030 // JSON the SDK wrote.
        using var document = JsonStrings.ParseDocument(JsonStrings.Serialize(value));
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }

    /// <summary>Reads a property or returns null.</summary>
    public static JsonElement? Get(JsonElement? element, string name)
    {
        if (
            element is JsonElement value
            && value.ValueKind == JsonValueKind.Object
            && value.TryGetProperty(name, out var property)
        )
        {
            return property;
        }

        return null;
    }

    /// <summary>UTF-8 size of a string.</summary>
    public static int Utf8Length(string value)
    {
        return Encoding.UTF8.GetByteCount(value ?? string.Empty);
    }
}
