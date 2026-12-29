// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Cohere;

/// <summary>
/// Cohere speech-to-text model, over <c>POST /v2/audio/transcriptions</c>. Maps to <c>CohereTranscriptionModel</c>. Cohere's
/// documented API has no audio URL parameter and no streaming transcription, so neither is implemented.
/// </summary>
public sealed class CohereTranscriptionModel : ITranscriptionModel, ITranscriptionCaller
{
    private readonly CohereProvider _provider;
    private readonly Func<DateTimeOffset>? _clock;

    /// <summary>
    /// Creates a transcription model. <paramref name="clock"/> sets the response timestamp (upstream
    /// <c>_internal.currentDate</c>) and defaults to UTC now.
    /// </summary>
    public CohereTranscriptionModel(
        CohereProvider provider,
        string modelId,
        Func<DateTimeOffset>? clock = null
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _clock = clock;
    }

    /// <inheritdoc />
    public string Provider => "cohere.transcription";

    /// <inheritdoc />
    public string ModelId { get; }

    /// <inheritdoc />
    public string SpecificationVersion => "v4";

    /// <inheritdoc />
    public bool CanStream => false;

    /// <summary>
    /// Serializes the model id and config for a workflow boundary. Maps to <c>[WORKFLOW_SERIALIZE]</c>. The API key and
    /// headers are not part of the serialized config. Pass the key to <see cref="Deserialize"/>.
    /// </summary>
    public SerializedModelOptions Serialize()
    {
        var config = new Dictionary<string, object?>
        {
            ["provider"] = Provider,
            ["baseURL"] = _provider.Options.BaseUrl,
        };
        return ModelOptionsSerialization.SerializeModelOptions(ModelId, config);
    }

    /// <summary>Restores a model from <see cref="Serialize"/>. Maps to <c>[WORKFLOW_DESERIALIZE]</c>.</summary>
    /// <param name="serialized">The serialized model id and config.</param>
    /// <param name="apiKey">API key. Defaults to the <c>COHERE_API_KEY</c> environment variable.</param>
    /// <param name="handler">HTTP handler. Pass one from tests.</param>
    public static CohereTranscriptionModel Deserialize(
        SerializedModelOptions serialized,
        string? apiKey = null,
        HttpMessageHandler? handler = null
    )
    {
        serialized = serialized ?? throw new ArgumentNullException(nameof(serialized));
        var options = new CohereOptions { ApiKey = apiKey };
        if (
            serialized.Config.TryGetValue("baseURL", out var element)
            && element is JsonElement { ValueKind: JsonValueKind.String } json
        )
        {
            options.BaseUrl = json.GetStringValue()!;
        }
        else if (serialized.Config.TryGetValue("baseURL", out var value) && value is string text)
        {
            options.BaseUrl = text;
        }

        return new CohereTranscriptionModel(
            CohereProvider.Create(options, handler),
            serialized.ModelId
        );
    }

    /// <inheritdoc />
    public async Task<TranscriptionResult> DoTranscribeAsync(
        AudioInput audio,
        CancellationToken cancellationToken
    )
    {
        audio = audio ?? throw new ArgumentNullException(nameof(audio));
        var result = await DoGenerateAsync(
                new TranscriptionModelCall(
                    audio.Data,
                    string.IsNullOrEmpty(audio.MediaType) ? "audio/wav" : audio.MediaType,
                    OperationJson.ToDictionary(JsonValues.EmptyObject()),
                    new Dictionary<string, string>(),
                    cancellationToken
                ),
                cancellationToken
            )
            .ConfigureAwait(false);
        return new TranscriptionResult(result.Text ?? string.Empty);
    }

    /// <inheritdoc />
    /// <remarks>Maps to <c>doGenerate</c>, https://docs.cohere.com/reference/create-audio-transcription.</remarks>
    public async Task<TranscriptionModelResult> DoGenerateAsync(
        TranscriptionModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var timestamp = _clock?.Invoke() ?? DateTimeOffset.UtcNow;
        using var form = new MultipartFormDataContent();
        var warnings = GetArgs(call, form);

        var response = await PostToApi
            .PostFormDataToApiAsync(
                ApiKeys.Combine(_provider.Options.BaseUrl, "audio/transcriptions").ToString(),
                form,
                async (message, url, requestBodyValues, token) =>
                {
                    var handled = await ResponseHandlers
                        .CreateJsonResponseHandler<bool>(_ => true)(
                            message,
                            url,
                            requestBodyValues,
                            token
                        )
                        .ConfigureAwait(false);
                    ResponseHandlers.ParseJsonResponse(
                        handled.RawValue.SourceText(),
                        (int)message.StatusCode,
                        url,
                        handled.ResponseHeaders,
                        ValidateResponse,
                        requestBodyValues
                    );
                    return handled;
                },
                CohereError.CohereFailedResponseHandler,
                await _provider
                    .HeadersAsync(
                        call.Headers.ToDictionary(pair => pair.Key, pair => (string?)pair.Value),
                        cancellationToken
                    )
                    .ConfigureAwait(false),
                cancellationToken,
                _provider.Http.ToFetchFunction()
            )
            .ConfigureAwait(false);

        var root = response.RawValue;
        List<TranscriptSegment>? words = null;
        if (
            root.TryGetProperty("words", out var wordItems)
            && wordItems.ValueKind == JsonValueKind.Array
        )
        {
            words = [];
            foreach (var word in wordItems.EnumerateArray())
            {
                words.Add(
                    new TranscriptSegment(
                        word.GetProperty("word").GetStringValue()!,
                        word.GetProperty("start").GetDouble(),
                        word.GetProperty("end").GetDouble()
                    )
                );
            }
        }

        // The response repeats the requested language. `auto` is not a language code, and the language that the model
        // detected is not reported.
        var language =
            root.TryGetProperty("language", out var languageElement)
            && languageElement.ValueKind == JsonValueKind.String
            && languageElement.GetStringValue() is { } code
            && code != "auto"
                ? code
                : null;
        double? duration =
            root.TryGetProperty("duration", out var durationElement)
            && durationElement.ValueKind == JsonValueKind.Number
                ? durationElement.GetDouble()
                : null;

        return new TranscriptionModelResult(
            root.GetProperty("text").GetStringValue()!,
            new List<TranscriptSegment>(),
            language,
            duration,
            warnings,
            null,
            new ProviderResponse(
                response.ResponseHeaders,
                root,
                timestamp: timestamp.UtcDateTime,
                modelId: ModelId
            ),
            words is { Count: > 0 } ? words : null
        );
    }

    /// <inheritdoc />
    public Task<TranscriptionStreamStart?> DoStreamAsync(
        TranscriptionStreamCall call,
        CancellationToken cancellationToken
    ) => Task.FromResult<TranscriptionStreamStart?>(null);

    // The checks of upstream's cohereTranscriptionResponseSchema that the port makes.
    private static bool ValidateResponse(JsonElement root)
    {
        if (
            root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("text", out var textElement)
            || textElement.ValueKind != JsonValueKind.String
        )
        {
            throw new InvalidDataException("Invalid Cohere transcription response: expected text.");
        }

        if (
            root.TryGetProperty("words", out var words)
            && words.ValueKind == JsonValueKind.Array
            && words
                .EnumerateArray()
                .Any(word =>
                    word.ValueKind != JsonValueKind.Object
                    || !word.TryGetProperty("word", out var text)
                    || text.ValueKind != JsonValueKind.String
                    || !word.TryGetProperty("start", out var start)
                    || start.ValueKind != JsonValueKind.Number
                    || !word.TryGetProperty("end", out var end)
                    || end.ValueKind != JsonValueKind.Number
                )
        )
        {
            throw new InvalidDataException(
                "Invalid Cohere transcription response: a word is malformed."
            );
        }

        return true;
    }

    // Maps to `getArgs`. Fills the form and returns the warnings.
    private List<OperationWarning> GetArgs(
        TranscriptionModelCall call,
        MultipartFormDataContent form
    )
    {
        var warnings = new List<OperationWarning>();
        var cohereOptions = CohereTranscriptionModelOptions.Parse(call.ProviderOptionsElement);
        var entry = CohereModelCatalog.GetCohereTranscriptionModelEntry(ModelId);
        var capabilities = (CohereTranscriptionCapabilities)entry.Capabilities.Transcription!;
        var requestConfig = entry.RequestConfig!.Transcription!;

        var language = cohereOptions?.Language ?? requestConfig.Language;
        if (language is null)
        {
            throw new InvalidArgumentError(
                "providerOptions",
                null,
                "providerOptions.cohere.language is required for "
                    + ModelId
                    + ", which does not detect the language of the audio."
            );
        }

        var granularities = call.TimestampGranularities;
        if (granularities?.Contains("segment") == true)
        {
            warnings.Add(
                new OperationWarning(
                    "unsupported",
                    feature: "timestampGranularities",
                    details: "Cohere transcription does not provide segment timestamps."
                )
            );
        }

        var wantsWords = granularities?.Contains("word") == true;
        var unsupportedWords =
            !capabilities.WordTimestamps.IsSupported
            && !capabilities.WordTimestamps.IsUnknown
            && capabilities.WordTimestamps.Condition is null;
        var wordTimestamps = wantsWords && !unsupportedWords;
        if (wantsWords && !wordTimestamps)
        {
            warnings.Add(
                new OperationWarning(
                    "unsupported",
                    feature: "timestampGranularities",
                    details: ModelId + " does not support word timestamps."
                )
            );
        }

        // Word timestamps are only returned in the verbose response format.
        var responseFormat = wordTimestamps ? "verbose_json" : requestConfig.ResponseFormat;

        form.Add(new StringContent(ModelId), "model");
        form.Add(new StringContent(language), "language");
        if (cohereOptions?.Temperature is { } temperature)
        {
            form.Add(
                new StringContent(temperature.ToString("R", CultureInfo.InvariantCulture)),
                "temperature"
            );
        }

        if (cohereOptions?.TranscriptMode is { } transcriptMode)
        {
            form.Add(
                new StringContent(transcriptMode.ToString().ToLowerInvariant()),
                "transcript_mode"
            );
        }

        if (responseFormat is not null)
        {
            form.Add(new StringContent(responseFormat), "response_format");
        }

        if (wordTimestamps)
        {
            form.Add(new StringContent("word"), "timestamp_granularities[]");
        }

        // Cohere rejects requests that have form fields after the file part, so `file` has to be the final multipart field.
        var mediaType = string.IsNullOrEmpty(call.MediaType) ? "audio/wav" : call.MediaType;
        var file = new ByteArrayContent(call.Audio);
        file.Headers.ContentType = MediaTypeHeaderValue.Parse(mediaType);
        form.Add(file, "file", "audio." + ProviderValues.MediaTypeToExtension(mediaType));
        return warnings;
    }
}
