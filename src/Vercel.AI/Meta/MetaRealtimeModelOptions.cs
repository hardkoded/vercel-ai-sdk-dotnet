// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Meta;

/// <summary>The <c>meta</c> provider options of a realtime session. Maps to <c>metaRealtimeModelOptionsSchema</c>.</summary>
internal sealed class MetaRealtimeModelOptions
{
    private static readonly IReadOnlyDictionary<string, OptionValidator> ClientDelegationShape =
        new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
        {
            ["type"] = ProviderOptionShape.Literal("client"),
        };

    private static readonly IReadOnlyDictionary<string, OptionValidator> WebSearchToolShape =
        new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
        {
            ["type"] = ProviderOptionShape.Literal("web_search"),
        };

    private static readonly IReadOnlyDictionary<string, OptionValidator> ResponsesDelegationShape =
        new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
        {
            ["type"] = ProviderOptionShape.Literal("responses"),
            ["model"] = ProviderOptionShape.String(1),
            ["instructions"] = ProviderOptionShape.String(),
            ["reasoningEffort"] = ProviderOptionShape.Enum("low", "medium", "high", "xhigh", "max"),
            ["tools"] = ProviderOptionShape.ArrayOf(
                ProviderOptionShape.ObjectOf(WebSearchToolShape, true, "type")
            ),
        };

    private static readonly IReadOnlyDictionary<string, OptionValidator> HistoryEntryShape =
        new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
        {
            ["role"] = ProviderOptionShape.Enum("user", "assistant", "developer"),
            ["text"] = ProviderOptionShape.String(),
        };

    private static readonly IReadOnlyDictionary<string, OptionValidator> Shape = new Dictionary<
        string,
        OptionValidator
    >(StringComparer.Ordinal)
    {
        ["createResponse"] = ProviderOptionShape.Boolean(),
        ["delegation"] = ProviderOptionShape.Union(
            ProviderOptionShape.ObjectOf(ClientDelegationShape, true, "type"),
            ProviderOptionShape.ObjectOf(ResponsesDelegationShape, true, "type")
        ),
        ["delegationInstructions"] = ProviderOptionShape.String(),
        ["maxOutputTokens"] = ProviderOptionShape.Number(min: 1, integer: true),
        ["preseededHistory"] = ProviderOptionShape.ArrayOf(
            ProviderOptionShape.ObjectOf(HistoryEntryShape, true, "role", "text")
        ),
        ["safetyIdentifier"] = ProviderOptionShape.String(1),
    };

    /// <summary>Whether the model replies as soon as a user turn ends. Defaults to <c>true</c>.</summary>
    public bool? CreateResponse { get; private set; }

    /// <summary>The <c>client</c> or <c>responses</c> delegation, as the parsed JSON object.</summary>
    public JsonObject? Delegation { get; private set; }

    /// <summary>What the delegated backend can do, as shown to the voice model.</summary>
    public string? DelegationInstructions { get; private set; }

    /// <summary>A cap on the length of each reply, in tokens.</summary>
    public long? MaxOutputTokens { get; private set; }

    /// <summary>Earlier turns to start the conversation from.</summary>
    public JsonArray? PreseededHistory { get; private set; }

    /// <summary>Stable end-user identifier for abuse detection.</summary>
    public string? SafetyIdentifier { get; private set; }

    /// <summary>Reads the <c>meta</c> entry of <paramref name="providerOptions"/>. Maps to <c>parseProviderOptions</c> with <c>metaRealtimeModelOptionsSchema</c>.</summary>
    /// <exception cref="InvalidArgumentException">A known option has the wrong type or value.</exception>
    public static MetaRealtimeModelOptions Parse(JsonObject? providerOptions)
    {
        if (
            providerOptions is null
            || !providerOptions.TryGetPropertyValue(MetaProvider.ProviderId, out var node)
            || node is null
        )
        {
            return new MetaRealtimeModelOptions();
        }

        var meta = JsonSerializer.SerializeToElement(node);
        var parsed = ProviderOptionShape.Parse(meta, Shape, true, out var error);
        if (error != null || parsed is not { } values)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                meta,
                "invalid meta provider options: " + error
            );
        }

        return new MetaRealtimeModelOptions
        {
            CreateResponse =
                values.TryGetProperty("createResponse", out var create)
                && create.ValueKind is JsonValueKind.True or JsonValueKind.False
                    ? create.GetBoolean()
                    : null,
            Delegation = Node(values, "delegation") as JsonObject,
            DelegationInstructions = Text(values, "delegationInstructions"),
            MaxOutputTokens = values.TryGetProperty("maxOutputTokens", out var max)
                ? max.GetInt64()
                : null,
            PreseededHistory = Node(values, "preseededHistory") as JsonArray,
            SafetyIdentifier = Text(values, "safetyIdentifier"),
        };
    }

    private static JsonNode? Node(JsonElement values, string name) =>
        values.TryGetProperty(name, out var value) ? JsonNode.Parse(value.GetRawText()) : null;

    private static string? Text(JsonElement values, string name) =>
        values.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}

/// <summary>Builds the <c>session</c> of the Muse Realtime Voice handshake. Maps to <c>meta-realtime-model-options.ts</c>.</summary>
internal static class MetaRealtimeSessionConfig
{
    // Muse Realtime Voice accepts 16-bit PCM at 24 kHz in both directions.
    private const string PcmType = "audio/pcm";
    private const int PcmRate = 24000;

    // `endpointing_delay_ms` accepts only these values.
    private static readonly int[] EndpointingDelaysMs = [200, 400, 600, 800, 1000];

    /// <summary>Builds the session settings, which are fixed for the life of the session. Maps to <c>buildMetaRealtimeSessionConfig</c>.</summary>
    public static JsonObject Build(RealtimeModelV4SessionConfig config)
    {
        // Meta always transcribes both sides, so only a custom transcription setup is unsupported.
        foreach (
            var (key, transcription) in new[]
            {
                ("inputAudioTranscription", config.InputAudioTranscription),
                ("outputAudioTranscription", config.OutputAudioTranscription),
            }
        )
        {
            if (
                transcription != null
                && (
                    transcription.Model != null
                    || transcription.Language != null
                    || transcription.Prompt != null
                )
            )
            {
                throw Unsupported(
                    "Meta realtime " + key + " settings; both sides are always transcribed"
                );
            }
        }

        if (config.Tools is { Count: > 0 })
        {
            throw Unsupported(
                "Meta realtime tools; the voice model delegates work instead of calling tools, so use providerOptions.meta.delegation"
            );
        }

        if (
            config.OutputModalities != null
            && (config.OutputModalities.Count != 1 || config.OutputModalities[0] != "audio")
        )
        {
            throw Unsupported(
                "Meta realtime output modalities other than audio; replies are audio with a transcript"
            );
        }

        AssertPcm("inputAudioFormat", config.InputAudioFormatType, config.InputAudioFormatRate);
        AssertPcm("outputAudioFormat", config.OutputAudioFormatType, config.OutputAudioFormatRate);

        var options = MetaRealtimeModelOptions.Parse(config.ProviderOptionsNode);
        var turnDetection = BuildTurnDetection(config, options.CreateResponse);

        var input = new JsonObject { ["format"] = Format() };
        if (turnDetection != null)
        {
            input["turn_detection"] = turnDetection;
        }

        var output = new JsonObject { ["format"] = Format() };
        if (config.Voice != null)
        {
            output["voice"] = config.Voice;
        }

        var session = new JsonObject();
        if (config.Instructions != null)
        {
            session["instructions"] = config.Instructions;
        }

        session["audio"] = new JsonObject { ["input"] = input, ["output"] = output };
        if (options.MaxOutputTokens is { } maxOutputTokens)
        {
            session["max_output_tokens"] = maxOutputTokens;
        }

        var delegation = options.Delegation;
        var delegationType = delegation?["type"]?.GetValue<string>();
        if (delegationType == "client")
        {
            session["delegation"] = new JsonObject { ["type"] = "CLIENT" };
        }
        else if (delegationType == "responses")
        {
            var responses = new JsonObject();
            if (delegation!["model"] != null)
            {
                responses["model"] = delegation["model"]!.DeepClone();
            }

            if (delegation["instructions"] != null)
            {
                responses["instructions"] = delegation["instructions"]!.DeepClone();
            }

            if (delegation["reasoningEffort"] != null)
            {
                responses["reasoning"] = new JsonObject
                {
                    ["effort"] = delegation["reasoningEffort"]!.DeepClone(),
                };
            }

            if (delegation["tools"] != null)
            {
                responses["tools"] = delegation["tools"]!.DeepClone();
            }

            session["delegation"] = new JsonObject
            {
                ["type"] = "RESPONSES",
                ["responses"] = responses,
            };
        }

        if (options.DelegationInstructions != null)
        {
            session["delegation_instructions"] = options.DelegationInstructions;
        }

        if (options.PreseededHistory != null)
        {
            session["preseeded_history"] = options.PreseededHistory.DeepClone();
        }

        if (options.SafetyIdentifier != null)
        {
            session["safety_identifier"] = options.SafetyIdentifier;
        }

        return session;
    }

    private static JsonObject Format() => new() { ["type"] = PcmType, ["rate"] = PcmRate };

    private static void AssertPcm(string argument, string? type, int? rate)
    {
        if (type == null && rate == null)
        {
            return;
        }

        if (type != PcmType || (rate != null && rate != PcmRate))
        {
            throw new InvalidArgumentException(
                argument,
                type,
                "Meta realtime supports only audio/pcm at 24000 Hz."
            );
        }
    }

    private static JsonObject? BuildTurnDetection(
        RealtimeModelV4SessionConfig config,
        bool? createResponse
    )
    {
        var turnDetection = config.TurnDetection;
        if (turnDetection == null && !config.TurnDetectionDisabled)
        {
            return createResponse == null
                ? null
                : new JsonObject
                {
                    ["create_response"] = createResponse,
                    ["vad_settings"] = new JsonObject { ["type"] = "native_vad" },
                };
        }

        if (config.TurnDetectionDisabled || turnDetection!.Type == "disabled")
        {
            return new JsonObject
            {
                ["create_response"] = createResponse ?? true,
                ["vad_settings"] = new JsonObject { ["type"] = "manual_endpointing" },
            };
        }

        if (turnDetection.Type != "server-vad")
        {
            throw Unsupported("Meta realtime turn detection: " + turnDetection.Type);
        }

        if (turnDetection.Threshold != null || turnDetection.PrefixPaddingMs != null)
        {
            throw Unsupported(
                "Meta realtime turn detection threshold and prefix padding; only silenceDurationMs is supported"
            );
        }

        var delay = turnDetection.SilenceDurationMs;
        if (delay is { } value && Array.IndexOf(EndpointingDelaysMs, value) < 0)
        {
            throw new InvalidArgumentException(
                "turnDetection.silenceDurationMs",
                value,
                "Meta realtime supports a silence duration of "
                    + string.Join(", ", EndpointingDelaysMs)
                    + " ms."
            );
        }

        var vad = new JsonObject { ["type"] = "native_vad" };
        if (delay != null)
        {
            vad["endpointing_delay_ms"] = delay;
        }

        return new JsonObject
        {
            ["create_response"] = createResponse ?? true,
            ["vad_settings"] = vad,
        };
    }

    internal static UnsupportedFunctionalityException Unsupported(string functionality) =>
        new(functionality, "'" + functionality + "' functionality not supported.");
}
