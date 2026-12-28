// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;
using static Vercel.AI.Inworld.InworldProvider;

namespace Vercel.AI.Inworld;

/// <summary>Inworld speech model. Maps to <c>InworldSpeechModel</c> in <c>inworld-speech-model.ts</c>. Posts to <c>/tts/v1/voice</c>.</summary>
public sealed class InworldSpeechModel : ISpeechModel
{
    // Maps to OUTPUT_FORMAT_TO_ENCODING.
    private static readonly KeyValuePair<string, string>[] OutputFormatToEncoding =
    [
        new("mp3", "MP3"),
        new("wav", "WAV"),
        new("pcm", "PCM"),
        new("opus", "OGG_OPUS"),
        new("ogg", "OGG_OPUS"),
        new("flac", "FLAC"),
        new("mulaw", "MULAW"),
        new("alaw", "ALAW"),
    ];

    private const string DefaultEncoding = "MP3";

    private readonly InworldProvider _provider;
    private readonly Func<DateTime>? _clock;

    /// <summary>Creates a speech model. <paramref name="clock"/> sets the response timestamp.</summary>
    public InworldSpeechModel(
        InworldProvider provider,
        string modelId,
        Func<DateTime>? clock = null
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _clock = clock;
    }

    /// <summary>Specification version.</summary>
    public string SpecificationVersion => "v4";

    /// <inheritdoc cref="ISpeechModel.Provider" />
    public string Provider => "inworld.speech";

    /// <inheritdoc cref="ISpeechModel.ModelId" />
    public string ModelId { get; }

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
    public static InworldSpeechModel Deserialize(
        SerializedModelOptions serialized,
        string? apiKey = null,
        HttpMessageHandler? handler = null
    )
    {
        serialized = serialized ?? throw new ArgumentNullException(nameof(serialized));
        return new InworldSpeechModel(Create(serialized, apiKey, handler), serialized.ModelId);
    }

    /// <inheritdoc />
    public async Task<SpeechResult> DoGenerateAsync(
        SpeechCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var call = new SpeechModelCall(
            options.Text,
            options.Voice,
            null,
            null,
            null,
            null,
            OperationJson.ToDictionary(JsonValues.EmptyObject()),
            new Dictionary<string, string>(),
            cancellationToken
        );
        var result = await DoGenerateAsync(call, cancellationToken).ConfigureAwait(false);
        return new SpeechResult(result.Audio, "audio/mpeg");
    }

    /// <inheritdoc />
    public async Task<SpeechModelResult> DoGenerateAsync(
        SpeechModelCall call,
        CancellationToken cancellationToken
    )
    {
        if (call is null)
        {
            throw new ArgumentNullException(nameof(call));
        }

        var timestamp = _clock?.Invoke() ?? DateTime.UtcNow;
        var (body, warnings) = GetArgs(call);
        var requestBody = body.StringifyJson();
        var response = await PostToApi
            .PostJsonToApiAsync(
                ApiKeys.Combine(_provider.Options.BaseUrl, "/tts/v1/voice").ToString(),
                body,
                ResponseHandlers.CreateSchemaResponseHandler(ParseSpeechResponse),
                InworldFailedResponseHandler.Instance,
                await _provider.HeadersAsync(call.Headers, cancellationToken).ConfigureAwait(false),
                cancellationToken,
                _provider.Http.ToFetchFunction()
            )
            .ConfigureAwait(false);
        var root = response.RawValue;
        var audioContent = response.Value;
        var usage = Option(root, "usage");
        var processedCharactersCount = Option(usage, "processedCharactersCount")
            is { ValueKind: JsonValueKind.Number } count
            ? count.Clone()
            : (JsonElement?)null;
        var responseModelId = StringOption(usage, "modelId");

        var metadata = new JsonObject();
        if (processedCharactersCount is { } characters)
        {
            metadata["processedCharactersCount"] = characters.ToNode();
        }

        if (Option(root, "timestampInfo") is { } timestampInfo)
        {
            metadata["timestampInfo"] = timestampInfo.ToNode();
        }

        if (Option(root, "reasoningInstruction") is { } reasoningInstruction)
        {
            metadata["reasoningInstruction"] = reasoningInstruction.ToNode();
        }

        return new SpeechModelResult(
            ByteEncoding.FromBase64(audioContent),
            warnings,
            metadata.Count > 0
                ? new JsonObject { [ProviderOptionsKey] = metadata }.ToElement()
                : null,
            new ProviderResponse(
                response.ResponseHeaders,
                root.Clone(),
                timestamp: timestamp,
                modelId: responseModelId ?? ModelId
            ),
            new ProviderRequest(requestBody),
            processedCharactersCount is { } used
                ? new JsonObject { ["characters"] = used.ToNode() }.ToElement()
                : null
        );
    }

    // Maps to inworldSpeechResponseSchema.
    private static string ParseSpeechResponse(JsonElement value)
    {
        ZodFields.Object(value, "response");
        var audioContent = ZodFields.String(value, "audioContent");
        if (ZodFields.NullishObject(value, "usage") is { } usage)
        {
            ZodFields.NullishNumber(usage, "processedCharactersCount");
            ZodFields.NullishString(usage, "modelId");
        }

        if (ZodFields.NullishObject(value, "timestampInfo") is { } timestampInfo)
        {
            if (ZodFields.NullishObject(timestampInfo, "wordAlignment") is { } words)
            {
                ZodFields.NullishArray(words, "words", ZodFields.StringItem);
                ZodFields.NullishArray(words, "wordStartTimeSeconds", ZodFields.NumberItem);
                ZodFields.NullishArray(words, "wordEndTimeSeconds", ZodFields.NumberItem);
                ZodFields.NullishArray(words, "phoneticDetails", ParsePhoneticDetail);
            }

            if (ZodFields.NullishObject(timestampInfo, "characterAlignment") is { } characters)
            {
                ZodFields.NullishArray(characters, "characters", ZodFields.StringItem);
                ZodFields.NullishArray(
                    characters,
                    "characterStartTimeSeconds",
                    ZodFields.NumberItem
                );
                ZodFields.NullishArray(characters, "characterEndTimeSeconds", ZodFields.NumberItem);
            }

            if (ZodFields.NullishObject(timestampInfo, "lipsyncAlignment") is { } lipsync)
            {
                ZodFields.NullishArray(lipsync, "visemes", ZodFields.StringItem);
                ZodFields.NullishArray(lipsync, "visemeStartTimeSeconds", ZodFields.NumberItem);
                ZodFields.NullishArray(lipsync, "visemeEndTimeSeconds", ZodFields.NumberItem);
            }
        }

        ZodFields.NullishString(value, "reasoningInstruction");
        return audioContent;
    }

    private static void ParsePhoneticDetail(JsonElement detail, string name)
    {
        ZodFields.Object(detail, name);
        ZodFields.NullishNumber(detail, "wordIndex");
        ZodFields.NullishArray(detail, "phones", static (phone, phones) =>
        {
            ZodFields.Object(phone, phones);
            ZodFields.NullishString(phone, "phoneSymbol");
            ZodFields.NullishNumber(phone, "startTimeSeconds");
            ZodFields.NullishNumber(phone, "durationSeconds");
            ZodFields.NullishString(phone, "visemeSymbol");
        });
        ZodFields.NullishBoolean(detail, "isPartial");
    }

    internal static InworldProvider Create(
        SerializedModelOptions serialized,
        string? apiKey,
        HttpMessageHandler? handler
    )
    {
        var options = new OpenAICompatibleOptions
        {
            ApiKey = apiKey is null ? null : Resolvable<string>.From(apiKey),
        };
        if (
            serialized.Config.TryGetValue("baseURL", out var baseUrl)
            && baseUrl is string text
            && text.Length > 0
        )
        {
            options.BaseUrl = text;
        }
        else if (
            serialized.Config.TryGetValue("baseURL", out var element)
            && element is JsonElement { ValueKind: JsonValueKind.String } json
        )
        {
            options.BaseUrl = json.GetStringValue()!;
        }

        return InworldProvider.Create(options, handler);
    }

    private (JsonObject Body, List<OperationWarning> Warnings) GetArgs(SpeechModelCall call)
    {
        var warnings = new List<OperationWarning>();
        var inworld = ParseInworldOptions(
            call.ProviderOptionsElement,
            InworldSpeechModelOptions.InworldSpeechModelOptionsShape()
        );

        if (string.IsNullOrWhiteSpace(call.Voice))
        {
            throw new InvalidArgumentError(
                "voice",
                call.Voice,
                "Inworld speech synthesis requires `voice` to be set (for example, `voice: \"Ashley\"`)."
            );
        }

        var audioConfig = new JsonObject
        {
            ["audioEncoding"] = ResolveAudioEncoding(call.OutputFormat, warnings),
        };
        if (call.Speed is { } speed)
        {
            audioConfig["speakingRate"] = speed;
        }

        if (Option(inworld, "sampleRate") is { } sampleRate)
        {
            audioConfig["sampleRateHertz"] = sampleRate.ToNode();
        }

        if (Option(inworld, "bitRate") is { } bitRate)
        {
            audioConfig["bitRate"] = bitRate.ToNode();
        }

        var body = new JsonObject
        {
            ["text"] = call.Text,
            ["voiceId"] = call.Voice,
            ["modelId"] = ModelId,
            ["audioConfig"] = audioConfig,
        };

        // Omitting `language` lets Inworld auto-detect the language from the text.
        if (
            call.Language != null
            && !string.Equals(call.Language, "auto", StringComparison.OrdinalIgnoreCase)
        )
        {
            body["language"] = call.Language;
        }

        if (call.Instructions != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "instructions",
                    "Inworld does not support the instructions parameter. For inworld-tts-2, write steering instructions inline in the text as [tags]. The instructions option was ignored."
                )
            );
        }

        if (inworld is null)
        {
            return (body, warnings);
        }

        var capabilities = (InworldSpeechCapabilities)
            InworldModelCatalog.GetInworldSpeechModelEntry(ModelId).Capabilities.Speech!;

        if (Option(inworld, "deliveryMode") is { } deliveryMode)
        {
            if (IsUnsupported(capabilities.DeliveryMode))
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "providerOptions.inworld.deliveryMode",
                        "Inworld ignores deliveryMode on "
                            + ModelId
                            + ". It is only supported by inworld-tts-2."
                    )
                );
            }
            else
            {
                body["deliveryMode"] = deliveryMode.ToNode();
            }
        }

        if (Option(inworld, "temperature") is { } temperature)
        {
            if (IsUnsupported(capabilities.Temperature))
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "providerOptions.inworld.temperature",
                        "Inworld ignores temperature on " + ModelId + ". Use deliveryMode instead."
                    )
                );
            }
            else
            {
                body["temperature"] = temperature.ToNode();
            }
        }

        CopyOption(inworld, body, "timestampType");
        CopyOption(inworld, body, "applyTextNormalization");
        CopyOption(inworld, body, "enhanceGeneration");

        if (Option(inworld, "synthesisContext") is { } context)
        {
            var synthesisContext = new JsonObject();
            if (Option(context, "previousRequests") is { } previousRequests)
            {
                synthesisContext["previousRequests"] = previousRequests.ToNode();
            }

            if (
                Option(context, "reasoning") is { } reasoning
                && IsSupportedOption(capabilities.Reasoning, "synthesisContext.reasoning", warnings)
            )
            {
                synthesisContext["reasoning"] = reasoning.ToNode();
            }

            if (
                Option(context, "reasoningContext") is { } reasoningContext
                && IsSupportedOption(
                    capabilities.Reasoning,
                    "synthesisContext.reasoningContext",
                    warnings
                )
            )
            {
                synthesisContext["reasoningContext"] = reasoningContext.ToNode();
            }

            if (synthesisContext.Count > 0)
            {
                body["synthesisContext"] = synthesisContext;
            }
        }

        if (
            Option(inworld, "enableCustomPronunciation") is { } enableCustomPronunciation
            && IsSupportedOption(
                capabilities.CustomPronunciation,
                "enableCustomPronunciation",
                warnings
            )
        )
        {
            body["enableCustomPronunciation"] = enableCustomPronunciation.ToNode();
        }

        if (
            Option(inworld, "pronunciationDictionarySettings") is { } dictionarySettings
            && IsSupportedOption(
                capabilities.CustomPronunciation,
                "pronunciationDictionarySettings",
                warnings
            )
        )
        {
            body["pronunciationDictionarySettings"] = dictionarySettings.ToNode();
        }

        CopyOption(inworld, body, "lipsyncConfig");
        return (body, warnings);
    }

    // Upstream compares a capability to the literal `false`: 'unknown' is not false and is sent.
    private static bool IsUnsupported(ModelCapability capability) =>
        !capability.IsSupported && !capability.IsUnknown;

    // Returns whether an inworld-tts-2-only option can be sent, and warns when the model is known not to support it.
    private bool IsSupportedOption(
        ModelCapability supported,
        string option,
        List<OperationWarning> warnings
    )
    {
        if (IsUnsupported(supported))
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "providerOptions.inworld." + option,
                    option
                        + " is only supported by inworld-tts-2 and was not sent for "
                        + ModelId
                        + "."
                )
            );
            return false;
        }

        return true;
    }

    private static void CopyOption(JsonElement? options, JsonObject body, string name)
    {
        if (Option(options, name) is { } value)
        {
            body[name] = value.ToNode();
        }
    }

    private static string ResolveAudioEncoding(
        string? outputFormat,
        List<OperationWarning> warnings
    )
    {
        if (outputFormat == null)
        {
            return DefaultEncoding;
        }

        var normalized = outputFormat.ToLowerInvariant();
        foreach (var pair in OutputFormatToEncoding)
        {
            if (pair.Key == normalized)
            {
                return pair.Value;
            }
        }

        warnings.Add(
            OperationWarning.Unsupported(
                "outputFormat",
                "Inworld does not support the output format \""
                    + outputFormat
                    + "\". Falling back to mp3. Supported formats are "
                    + string.Join(", ", OutputFormatToEncoding.Select(pair => pair.Key))
                    + "."
            )
        );
        return DefaultEncoding;
    }
}
