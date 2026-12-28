// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Inworld.InworldProvider;

namespace Vercel.AI.Inworld;

/// <summary>Inworld transcription model. Maps to <c>InworldTranscriptionModel</c> in <c>inworld-transcription-model.ts</c>. Posts JSON to <c>/stt/v1/transcribe</c>.</summary>
public sealed class InworldTranscriptionModel : ITranscriptionModel, ITranscriptionCaller
{
    private readonly InworldProvider _provider;
    private readonly Func<DateTime>? _clock;

    /// <summary>Creates a transcription model. <paramref name="clock"/> sets the response timestamp.</summary>
    public InworldTranscriptionModel(
        InworldProvider provider,
        string modelId,
        Func<DateTime>? clock = null
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _clock = clock;
    }

    /// <inheritdoc cref="ITranscriptionCaller.SpecificationVersion" />
    public string SpecificationVersion => "v4";

    /// <inheritdoc cref="ITranscriptionModel.Provider" />
    public string Provider => "inworld.transcription";

    /// <inheritdoc cref="ITranscriptionModel.ModelId" />
    public string ModelId { get; }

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
    /// <param name="apiKey">Base64 API key. Defaults to the <c>INWORLD_API_KEY</c> environment variable.</param>
    /// <param name="handler">HTTP handler. Pass one from tests.</param>
    public static InworldTranscriptionModel Deserialize(
        SerializedModelOptions serialized,
        string? apiKey = null,
        HttpMessageHandler? handler = null
    )
    {
        serialized = serialized ?? throw new ArgumentNullException(nameof(serialized));
        return new InworldTranscriptionModel(
            InworldSpeechModel.Create(serialized, apiKey, handler),
            string.IsNullOrEmpty(serialized.ModelId)
                ? DefaultTranscriptionModelId
                : serialized.ModelId
        );
    }

    /// <inheritdoc />
    public async Task<TranscriptionResult> DoTranscribeAsync(
        AudioInput audio,
        CancellationToken cancellationToken
    )
    {
        if (audio is null)
        {
            throw new ArgumentNullException(nameof(audio));
        }

        var call = new TranscriptionModelCall(
            audio.Data,
            audio.MediaType,
            OperationJson.ToDictionary(JsonValues.EmptyObject()),
            new Dictionary<string, string>(),
            cancellationToken
        );
        var result = await DoGenerateAsync(call, cancellationToken).ConfigureAwait(false);
        return new TranscriptionResult(result.Text ?? string.Empty);
    }

    /// <inheritdoc />
    public async Task<TranscriptionModelResult> DoGenerateAsync(
        TranscriptionModelCall call,
        CancellationToken cancellationToken
    )
    {
        if (call is null)
        {
            throw new ArgumentNullException(nameof(call));
        }

        var timestamp = _clock?.Invoke() ?? DateTime.UtcNow;
        var warnings = new List<OperationWarning>();
        var body = GetArgs(call);
        var response = await PostToApi
            .PostJsonToApiAsync(
                ApiKeys.Combine(_provider.Options.BaseUrl, "/stt/v1/transcribe").ToString(),
                body,
                ResponseHandlers.CreateSchemaResponseHandler(ParseTranscriptionResponse),
                InworldFailedResponseHandler.Instance,
                await _provider.HeadersAsync(call.Headers, cancellationToken).ConfigureAwait(false),
                cancellationToken,
                _provider.Http.ToFetchFunction()
            )
            .ConfigureAwait(false);
        var root = response.RawValue;
        var transcription = Option(root, "transcription");

        var segments = new List<TranscriptSegment>();
        if (Option(transcription, "wordTimestamps") is { ValueKind: JsonValueKind.Array } words)
        {
            foreach (var word in words.EnumerateArray())
            {
                segments.Add(
                    new TranscriptSegment(
                        StringOption(word, "word") ?? string.Empty,
                        (NumberOption(word, "startTimeMs") ?? 0) / 1000,
                        (NumberOption(word, "endTimeMs") ?? 0) / 1000
                    )
                );
            }
        }

        var usage = Option(root, "usage");
        var durationInSeconds = Option(usage, "transcribedAudioMs")
            is { ValueKind: JsonValueKind.Number } audioMs
            ? audioMs.GetDouble() / 1000
            : (double?)null;
        var responseModelId = StringOption(usage, "modelId");

        JsonElement? metadata = null;
        if (Option(transcription, "voiceProfile") is { } voiceProfile)
        {
            metadata = new JsonObject
            {
                [ProviderOptionsKey] = new JsonObject { ["voiceProfile"] = voiceProfile.ToNode() },
            }.ToElement();
        }

        return new TranscriptionModelResult(
            StringOption(transcription, "transcript") ?? string.Empty,
            segments,
            null,
            durationInSeconds,
            warnings,
            metadata,
            new ProviderResponse(
                response.ResponseHeaders,
                root.Clone(),
                timestamp: timestamp,
                modelId: responseModelId ?? ModelId
            ),
            usage: durationInSeconds is { } seconds
                ? new JsonObject { ["seconds"] = seconds }.ToElement()
                : null
        );
    }

    /// <inheritdoc />
    public Task<TranscriptionStreamStart?> DoStreamAsync(
        TranscriptionStreamCall call,
        CancellationToken cancellationToken
    )
    {
        return Task.FromResult<TranscriptionStreamStart?>(null);
    }

    // Maps to inworldTranscriptionResponseSchema.
    private static bool ParseTranscriptionResponse(JsonElement value)
    {
        ZodFields.Object(value, "response");
        if (ZodFields.NullishObject(value, "transcription") is { } transcription)
        {
            ZodFields.NullishString(transcription, "transcript");
            ZodFields.NullishBoolean(transcription, "isFinal");
            ZodFields.NullishArray(transcription, "wordTimestamps", static (word, name) =>
            {
                ZodFields.Object(word, name);
                ZodFields.NullishString(word, "word");
                ZodFields.NullishNumber(word, "confidence");
                ZodFields.NullishNumber(word, "startTimeMs");
                ZodFields.NullishNumber(word, "endTimeMs");
                ZodFields.NullishNumber(word, "speaker");
            });
            if (ZodFields.NullishObject(transcription, "voiceProfile") is { } profile)
            {
                foreach (var label in new[] { "age", "gender", "emotion", "vocalStyle", "accent" })
                {
                    ZodFields.NullishArray(profile, label, ParseVoiceProfileLabel);
                }
            }
        }

        if (ZodFields.NullishObject(value, "usage") is { } usage)
        {
            ZodFields.NullishNumber(usage, "transcribedAudioMs");
            ZodFields.NullishString(usage, "modelId");
        }

        return true;
    }

    private static void ParseVoiceProfileLabel(JsonElement label, string name)
    {
        ZodFields.Object(label, name);
        ZodFields.NullishString(label, "label");
        ZodFields.NullishNumber(label, "confidence");
    }

    private JsonObject GetArgs(TranscriptionModelCall call)
    {
        var inworld = ParseInworldOptions(
            call.ProviderOptionsElement,
            InworldTranscriptionModelOptions.InworldTranscriptionModelOptionsShape()
        );

        // Request word timestamps by default so that `segments` is populated, matching how callers expect
        // transcription results to carry timings.
        var includeWordTimestamps = BooleanProviderOption(inworld, "includeWordTimestamps")
            ?? InworldModelCatalog
                .GetInworldTranscriptionModelEntry(ModelId)
                .RequestConfig!.Transcription!.IncludeWordTimestamps;

        var config = new JsonObject
        {
            ["modelId"] = ModelId,
            ["audioEncoding"] = Option(inworld, "audioEncoding") is { } encoding
                ? encoding.ToNode()
                : "AUTO_DETECT",
            ["includeWordTimestamps"] = includeWordTimestamps,
        };
        Copy(inworld, config, "language", "language");
        Copy(inworld, config, "sampleRate", "sampleRateHertz");
        Copy(inworld, config, "numberOfChannels", "numberOfChannels");
        Copy(inworld, config, "prompts", "prompts");
        Copy(inworld, config, "voiceProfile", "voiceProfileConfig");

        return new JsonObject
        {
            ["transcribeConfig"] = config,
            ["audioData"] = new JsonObject
            {
                ["content"] = call.AudioBase64 ?? ByteEncoding.ToBase64(call.Audio),
            },
        };
    }

    private static void Copy(JsonElement? options, JsonObject body, string option, string field)
    {
        if (Option(options, option) is { } value)
        {
            body[field] = value.ToNode();
        }
    }
}
