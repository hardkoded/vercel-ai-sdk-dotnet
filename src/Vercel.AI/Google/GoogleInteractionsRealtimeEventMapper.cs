// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>
/// Builds the <c>interaction.create</c> payload and holds the helpers shared by the Gemini Live Interactions API
/// serializer and parser. Maps to the free functions of <c>google-interactions-realtime-event-mapper.ts</c>.
/// </summary>
public static class GoogleInteractionsRealtimeEventMapper
{
    private static readonly HashSet<string> ThinkingLevels = new(StringComparer.Ordinal)
    {
        "minimal",
        "low",
        "medium",
        "high",
    };

    /// <summary>
    /// Builds the <c>interaction.create</c> payload for a normalized session config. <c>store: false</c> is always sent
    /// because live interactions require it. Maps to <c>buildGoogleInteractionsRealtimeCreate</c>.
    /// </summary>
    public static JsonObject BuildGoogleInteractionsRealtimeCreate(
        RealtimeModelV4SessionConfig config,
        string modelId,
        GoogleInteractionsRealtimeConversation conversation
    )
    {
        var google = GetGoogleOptions(config);
        var generationConfig = new JsonObject();

        var language = GetString(google, "language");
        if (config.Voice != null || language != null)
        {
            var speech = new JsonObject();
            if (config.Voice != null)
            {
                speech["voice"] = config.Voice;
            }

            if (language != null)
            {
                speech["language"] = language;
            }

            generationConfig["speech_config"] = new JsonArray(speech);
        }

        if (
            google?["thinkingConfig"] is JsonObject thinkingConfig
            && thinkingConfig["thinkingLevel"] is { } thinkingLevelNode
        )
        {
            var thinkingLevel = GetString(thinkingConfig, "thinkingLevel")
                ?? thinkingLevelNode.ToJsonString();
            if (!ThinkingLevels.Contains(thinkingLevel))
            {
                throw new InvalidArgumentException(
                    "providerOptions.google.thinkingConfig.thinkingLevel",
                    thinkingLevel,
                    "Unsupported thinking level '"
                        + thinkingLevel
                        + "'; use minimal, low, medium, or high."
                );
            }

            generationConfig["thinking_level"] = thinkingLevel;
        }

        var audioConfig = new JsonObject();
        var turnDetection = config.TurnDetection;
        if (IsManualVad(config))
        {
            if (conversation == GoogleInteractionsRealtimeConversation.Continuous)
            {
                throw Unsupported(
                    "manual turn detection in continuous conversations; turn-taking is automatic"
                );
            }

            audioConfig["vad_mode"] = "manual";
        }
        else if (turnDetection?.SilenceDurationMs != null || turnDetection?.PrefixPaddingMs != null)
        {
            if (conversation == GoogleInteractionsRealtimeConversation.Continuous)
            {
                throw Unsupported(
                    "turn detection tuning in continuous conversations; turn-taking is automatic"
                );
            }

            if (turnDetection!.SilenceDurationMs is { } silence)
            {
                audioConfig["silence_duration_ms"] = silence;
            }

            if (turnDetection.PrefixPaddingMs is { } prefix)
            {
                audioConfig["prefix_padding_ms"] = prefix;
            }
        }

        if (config.InputAudioFormatType != null)
        {
            if (config.InputAudioFormatType != "audio/pcm")
            {
                throw Unsupported(
                    "input audio format " + config.InputAudioFormatType + "; use audio/pcm"
                );
            }

            if (config.InputAudioFormatRate is { } rate)
            {
                audioConfig["input_stream"] =
                    "audio/pcm;rate=" + rate.ToString(CultureInfo.InvariantCulture);
            }
        }

        if (
            config.OutputAudioFormatType != null
            && (
                config.OutputAudioFormatType != "audio/pcm"
                || (config.OutputAudioFormatRate != null && config.OutputAudioFormatRate != 24000)
            )
        )
        {
            throw Unsupported(
                "output audio format "
                    + config.OutputAudioFormatType
                    + " at "
                    + (
                        config.OutputAudioFormatRate?.ToString(CultureInfo.InvariantCulture)
                        ?? "an unspecified"
                    )
                    + " Hz; output is audio/pcm at 24000 Hz"
            );
        }

        if (audioConfig.Count > 0)
        {
            generationConfig["audio_config"] = audioConfig;
        }

        var tools = BuildTools(config);
        var result = new JsonObject
        {
            ["event_type"] = "interaction.create",
            ["model"] = modelId,
            ["store"] = false,
        };
        if (config.Instructions != null)
        {
            result["system_instruction"] = config.Instructions;
        }

        if (tools.Count > 0)
        {
            result["tools"] = tools;
        }

        if (generationConfig.Count > 0)
        {
            result["generation_config"] = generationConfig;
        }

        return result;
    }

    internal static UnsupportedFunctionalityException Unsupported(string functionality)
    {
        var name = "Gemini Live Interactions API " + functionality;
        return new UnsupportedFunctionalityException(
            name,
            "'" + name + "' functionality not supported."
        );
    }

    internal static JsonObject? GetGoogleOptions(RealtimeModelV4SessionConfig? config)
    {
        return config?.ProviderOptions?["google"] as JsonObject;
    }

    internal static bool IsManualVad(RealtimeModelV4SessionConfig config)
    {
        // The spec treats `null` and `{ type: 'disabled' }` as push-to-talk.
        return config.TurnDetectionDisabled || config.TurnDetection?.Type == "disabled";
    }

    internal static JsonArray BuildFunctionTools(RealtimeModelV4SessionConfig config)
    {
        var tools = new JsonArray();
        foreach (var tool in config.Tools ?? [])
        {
            var node = new JsonObject { ["type"] = "function", ["name"] = tool.Name };
            if (tool.Description != null)
            {
                node["description"] = tool.Description;
            }

            node["parameters"] = JsonNode.Parse(tool.Parameters.GetRawText());
            tools.Add(node);
        }

        return tools;
    }

    internal static JsonArray BuildTools(RealtimeModelV4SessionConfig config)
    {
        var tools = BuildFunctionTools(config);
        if (GetGoogleOptions(config)?["googleSearch"] is JsonValue search && IsTrue(search))
        {
            tools.Add(new JsonObject { ["type"] = "google_search" });
        }

        return tools;
    }

    private static bool IsTrue(JsonValue value)
    {
        return value.TryGetValue<bool>(out var flag) && flag;
    }

    private static string? GetString(JsonObject? node, string name)
    {
        return node?[name] is JsonValue value && value.TryGetValue<string>(out var text)
            ? text
            : null;
    }
}

/// <summary>
/// Serializes normalized client events for one live interaction. The first <c>session-update</c> creates the
/// interaction; later ones update it. Maps to <c>GoogleInteractionsRealtimeSerializer</c>.
/// </summary>
public sealed class GoogleInteractionsRealtimeSerializer
{
    private readonly string _modelId;
    private readonly GoogleInteractionsRealtimeConversation _conversation;
    private readonly ConcurrentDictionary<string, string> _callNames;
    private RealtimeModelV4SessionConfig? _config;

    /// <summary>
    /// Creates a serializer. <paramref name="callNames"/> holds the function names by call id, shared with the model's
    /// parser so a <c>function_result</c> can carry the name when the normalized output omits it (maps to
    /// <c>GoogleInteractionsCallNames</c>).
    /// </summary>
    public GoogleInteractionsRealtimeSerializer(
        string modelId,
        GoogleInteractionsRealtimeConversation conversation,
        ConcurrentDictionary<string, string>? callNames = null
    )
    {
        _modelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _conversation = conversation;
        _callNames = callNames ?? new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
    }

    private bool IsManualVad =>
        _config != null && GoogleInteractionsRealtimeEventMapper.IsManualVad(_config);

    /// <summary>Serializes a client event. Returns null when the event has no wire equivalent. Maps to <c>serialize</c>.</summary>
    public JsonObject? Serialize(RealtimeModelV4ClientEvent clientEvent)
    {
        if (clientEvent == null)
        {
            throw new ArgumentNullException(nameof(clientEvent));
        }

        switch (clientEvent.Type)
        {
            case "session-update":
                return SerializeSessionUpdate(
                    clientEvent.Config ?? new RealtimeModelV4SessionConfig()
                );

            case "input-audio-append":
                return new JsonObject
                {
                    ["event_type"] = "input.audio.append",
                    ["data"] = clientEvent.Audio,
                };

            case "input-video-append":
                return new JsonObject
                {
                    ["event_type"] = "input.video.append",
                    ["mime_type"] = clientEvent.MediaType,
                    ["data"] = clientEvent.Frame,
                };

            // With manual turn detection, clear opens a new user turn (barge-in)
            // and commit ends it. Automatic turn detection needs neither.
            case "input-audio-clear":
                return IsManualVad
                    ? new JsonObject { ["event_type"] = "input.audio.activity_start" }
                    : null;

            case "input-audio-commit":
                return IsManualVad
                    ? new JsonObject { ["event_type"] = "input.audio.activity_end" }
                    : null;

            // `interaction.cancel` ends the whole interaction, so a response-level
            // cancel has no wire equivalent.
            case "response-create":
            case "response-cancel":
            case "conversation-item-truncate":
                return null;

            case "conversation-item-create":
                if (clientEvent.Item is { } item)
                {
                    switch (item.Type)
                    {
                        case "text-message":
                            if (_conversation == GoogleInteractionsRealtimeConversation.Continuous)
                            {
                                throw GoogleInteractionsRealtimeEventMapper.Unsupported(
                                    "text input in continuous conversations; stream audio instead"
                                );
                            }

                            return new JsonObject
                            {
                                ["event_type"] = "input",
                                ["content"] = new JsonArray(
                                    new JsonObject { ["type"] = "text", ["text"] = item.Text }
                                ),
                            };

                        case "function-call-output":
                            return SerializeFunctionResult(
                                item,
                                item.Name
                                    ?? (
                                        item.CallId != null
                                        && _callNames.TryGetValue(item.CallId, out var known)
                                            ? known
                                            : null
                                    )
                            );

                        case "audio-message":
                            throw GoogleInteractionsRealtimeEventMapper.Unsupported(
                                "audio message items; stream audio instead"
                            );
                    }
                }

                break;

            // Completes the interaction on the server; `interaction.completed`
            // follows. (`interaction.disconnect` would only detach this client.)
            case "session-close":
                return new JsonObject { ["event_type"] = "interaction.complete" };
        }

        throw GoogleInteractionsRealtimeEventMapper.Unsupported(
            "client event: " + clientEvent.Type
        );
    }

    private JsonObject? SerializeSessionUpdate(RealtimeModelV4SessionConfig config)
    {
        var current = _config;
        if (current == null)
        {
            var create =
                GoogleInteractionsRealtimeEventMapper.BuildGoogleInteractionsRealtimeCreate(
                    config,
                    _modelId,
                    _conversation
                );
            _config = config;
            return create;
        }

        var continuous = _conversation == GoogleInteractionsRealtimeConversation.Continuous;
        var updatable = continuous
            ? "only custom function tools can be updated"
            : "only instructions and tools can be updated";

        var currentFields = DefinedFields(current);
        foreach (var field in DefinedFields(config))
        {
            if (
                field.Key == "tools"
                || field.Key == "providerOptions"
                || (field.Key == "instructions" && !continuous)
            )
            {
                continue;
            }

            if (
                !currentFields.TryGetValue(field.Key, out var existing)
                || !string.Equals(existing, field.Value, StringComparison.Ordinal)
            )
            {
                throw GoogleInteractionsRealtimeEventMapper.Unsupported(
                    "mid-session change of " + field.Key + "; " + updatable
                );
            }
        }

        var currentGoogle = GoogleInteractionsRealtimeEventMapper.GetGoogleOptions(current);
        var nextGoogle = GoogleInteractionsRealtimeEventMapper.GetGoogleOptions(config);
        if (nextGoogle != null)
        {
            foreach (var entry in nextGoogle)
            {
                if ((entry.Key == "googleSearch" && !continuous) || entry.Value == null)
                {
                    continue;
                }

                if (
                    !string.Equals(
                        entry.Value.ToJsonString(),
                        currentGoogle?[entry.Key]?.ToJsonString(),
                        StringComparison.Ordinal
                    )
                )
                {
                    throw GoogleInteractionsRealtimeEventMapper.Unsupported(
                        "mid-session change of providerOptions.google."
                            + entry.Key
                            + "; "
                            + updatable
                    );
                }
            }
        }

        var nextSearch = nextGoogle?["googleSearch"];
        var googleSearchChanged =
            nextSearch != null
            && !string.Equals(
                nextSearch.ToJsonString(),
                currentGoogle?["googleSearch"]?.ToJsonString(),
                StringComparison.Ordinal
            );

        var mergedGoogle =
            currentGoogle != null ? (JsonObject)currentGoogle.DeepClone() : new JsonObject();
        if (googleSearchChanged)
        {
            mergedGoogle["googleSearch"] = nextSearch!.DeepClone();
        }

        var mergedOptions =
            current.ProviderOptions != null
                ? (JsonObject)current.ProviderOptions.DeepClone()
                : new JsonObject();
        mergedOptions["google"] = mergedGoogle;
        var merged = Copy(current);
        if (config.Instructions != null)
        {
            merged.Instructions = config.Instructions;
        }

        if (config.Tools != null)
        {
            merged.Tools = config.Tools;
        }

        merged.ProviderOptions = mergedOptions;
        _config = merged;

        var update = new JsonObject { ["event_type"] = "interaction.update" };
        if (continuous)
        {
            // Continuous conversations accept custom-function-only tool updates.
            if (config.Tools != null)
            {
                update["tools"] = GoogleInteractionsRealtimeEventMapper.BuildFunctionTools(merged);
            }
        }
        else
        {
            if (config.Instructions != null)
            {
                update["system_instruction"] = config.Instructions;
            }

            if (config.Tools != null || googleSearchChanged)
            {
                update["tools"] = GoogleInteractionsRealtimeEventMapper.BuildTools(merged);
            }
        }

        return update.Count > 1 ? update : null;
    }

    private static RealtimeModelV4SessionConfig Copy(RealtimeModelV4SessionConfig source)
    {
        return new RealtimeModelV4SessionConfig
        {
            Instructions = source.Instructions,
            Voice = source.Voice,
            OutputModalities = source.OutputModalities,
            InputAudioFormatType = source.InputAudioFormatType,
            InputAudioFormatRate = source.InputAudioFormatRate,
            OutputAudioFormatType = source.OutputAudioFormatType,
            OutputAudioFormatRate = source.OutputAudioFormatRate,
            InputAudioTranscription = source.InputAudioTranscription,
            OutputAudioTranscription = source.OutputAudioTranscription,
            TurnDetection = source.TurnDetection,
            TurnDetectionDisabled = source.TurnDetectionDisabled,
            Tools = source.Tools,
            ProviderOptions = source.ProviderOptions,
        };
    }

    /// <summary>
    /// The session config fields that are set, keyed by their upstream names, with their canonical JSON. A field that
    /// is not set is undefined upstream and skipped; <c>turnDetection: null</c> is set.
    /// </summary>
    private static Dictionary<string, string> DefinedFields(RealtimeModelV4SessionConfig config)
    {
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        if (config.Instructions != null)
        {
            fields["instructions"] = Json(config.Instructions);
        }

        if (config.Voice != null)
        {
            fields["voice"] = Json(config.Voice);
        }

        if (config.OutputModalities != null)
        {
            fields["outputModalities"] = Json(config.OutputModalities);
        }

        if (config.InputAudioFormatType != null)
        {
            fields["inputAudioFormat"] = Json(
                new JsonObject
                {
                    ["type"] = config.InputAudioFormatType,
                    ["rate"] = config.InputAudioFormatRate,
                }
            );
        }

        if (config.OutputAudioFormatType != null)
        {
            fields["outputAudioFormat"] = Json(
                new JsonObject
                {
                    ["type"] = config.OutputAudioFormatType,
                    ["rate"] = config.OutputAudioFormatRate,
                }
            );
        }

        if (config.InputAudioTranscription is { } input)
        {
            fields["inputAudioTranscription"] = Json(Transcription(input));
        }

        if (config.OutputAudioTranscription is { } output)
        {
            fields["outputAudioTranscription"] = Json(Transcription(output));
        }

        if (config.TurnDetectionDisabled)
        {
            fields["turnDetection"] = "null";
        }
        else if (config.TurnDetection is { } turn)
        {
            fields["turnDetection"] = Json(
                new JsonObject
                {
                    ["type"] = turn.Type,
                    ["threshold"] = turn.Threshold,
                    ["silenceDurationMs"] = turn.SilenceDurationMs,
                    ["prefixPaddingMs"] = turn.PrefixPaddingMs,
                }
            );
        }

        if (config.Tools != null)
        {
            var tools = new JsonArray();
            foreach (var tool in config.Tools)
            {
                tools.Add(
                    new JsonObject
                    {
                        ["name"] = tool.Name,
                        ["description"] = tool.Description,
                        ["parameters"] = JsonNode.Parse(tool.Parameters.GetRawText()),
                    }
                );
            }

            fields["tools"] = Json(tools);
        }

        if (config.ProviderOptions != null)
        {
            fields["providerOptions"] = Json(config.ProviderOptions);
        }

        return fields;
    }

    private static JsonObject Transcription(RealtimeModelV4AudioTranscription value)
    {
        return new JsonObject
        {
            ["model"] = value.Model,
            ["language"] = value.Language,
            ["prompt"] = value.Prompt,
        };
    }

    private static string Json(JsonNode node)
    {
        return node.ToJsonString();
    }

    private static string Json(string value)
    {
        return JsonValue.Create(value)!.ToJsonString();
    }

    private static string Json(IReadOnlyList<string> values)
    {
        var array = new JsonArray();
        foreach (var value in values)
        {
            array.Add(JsonValue.Create(value));
        }

        return array.ToJsonString();
    }

    private static JsonObject SerializeFunctionResult(
        RealtimeModelV4ConversationItem item,
        string? name
    )
    {
        JsonNode? value;
        try
        {
            value = JsonNode.Parse(item.Output ?? string.Empty);
        }
        catch (JsonException)
        {
            value = JsonValue.Create(item.Output);
        }

        // Objects pass through; strings, numbers, arrays and null are wrapped.
        var result = value is JsonObject obj ? obj : new JsonObject { ["output"] = value };
        var wire = new JsonObject { ["event_type"] = "function_result", ["call_id"] = item.CallId };
        if (name != null)
        {
            wire["name"] = name;
        }

        wire["is_error"] = false;
        wire["result"] = result;
        return wire;
    }
}

/// <summary>
/// Stateful server event parser for one live interaction. Interactions events carry no response or item ids, so
/// synthetic ids are derived from <c>interaction.status_update</c> turns and transcript ids. Maps to
/// <c>GoogleInteractionsRealtimeParser</c>.
/// </summary>
public sealed class GoogleInteractionsRealtimeParser
{
    // Statuses that do not end the current response.
    private static readonly HashSet<string> NonTerminalStatuses = new(StringComparer.Ordinal)
    {
        "in_progress",
        "queued",
        "requires_continuation",
    };

    private readonly GoogleInteractionsRealtimeConversation _conversation;
    private readonly ConcurrentDictionary<string, string> _callNames;
    private readonly Dictionary<string, TranscriptState> _transcripts = new(StringComparer.Ordinal);
    private int _responseCounter;
    private bool _responseOpen;
    private bool _audioOpen;
    private RealtimeModelV4Usage? _responseUsage;

    /// <summary>
    /// Creates a parser. <paramref name="callNames"/> holds the function names by call id, shared with the model's
    /// serializer (maps to <c>GoogleInteractionsCallNames</c>).
    /// </summary>
    public GoogleInteractionsRealtimeParser(
        GoogleInteractionsRealtimeConversation conversation,
        ConcurrentDictionary<string, string>? callNames = null
    )
    {
        _conversation = conversation;
        _callNames = callNames ?? new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
    }

    private bool TurnBased => _conversation == GoogleInteractionsRealtimeConversation.TurnBased;

    private string ResponseId =>
        "google-resp-" + _responseCounter.ToString(CultureInfo.InvariantCulture);

    private string ItemId =>
        "google-item-" + _responseCounter.ToString(CultureInfo.InvariantCulture);

    /// <summary>Parses one server frame into normalized events. Maps to <c>parse</c>.</summary>
    public IReadOnlyList<RealtimeModelV4ServerEvent> Parse(JsonElement raw)
    {
        raw = raw.Clone();
        var events = new List<RealtimeModelV4ServerEvent>();
        // The server may batch several events into one `{ events: [...] }` frame.
        if (
            raw.ValueKind == JsonValueKind.Object
            && raw.TryGetProperty("events", out var batch)
            && batch.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var item in batch.EnumerateArray())
            {
                events.AddRange(ParseEvent(item));
            }
        }
        else
        {
            events.AddRange(ParseEvent(raw));
        }

        return events;
    }

    private List<RealtimeModelV4ServerEvent> OpenResponse(JsonElement raw)
    {
        if (_responseOpen)
        {
            return [];
        }

        _responseCounter++;
        _responseOpen = true;
        _audioOpen = false;
        _responseUsage = null;
        return
        [
            new RealtimeModelV4ServerEvent("response-created")
            {
                ResponseId = ResponseId,
                Raw = raw,
            },
        ];
    }

    private List<RealtimeModelV4ServerEvent> CloseResponse(string status, JsonElement raw)
    {
        if (!_responseOpen)
        {
            return [];
        }

        var events = new List<RealtimeModelV4ServerEvent>();
        if (_audioOpen)
        {
            events.Add(
                new RealtimeModelV4ServerEvent("audio-done")
                {
                    ResponseId = ResponseId,
                    ItemId = ItemId,
                    Raw = raw,
                }
            );
        }

        events.Add(
            new RealtimeModelV4ServerEvent("response-done")
            {
                ResponseId = ResponseId,
                Status = status,
                Usage = _responseUsage,
                Raw = raw,
            }
        );
        _responseOpen = false;
        _audioOpen = false;
        _responseUsage = null;
        return events;
    }

    private static RealtimeModelV4ServerEvent Custom(string eventType, JsonElement raw)
    {
        return new RealtimeModelV4ServerEvent("custom") { RawType = eventType, Raw = raw };
    }

    private List<RealtimeModelV4ServerEvent> ParseEvent(JsonElement raw)
    {
        var eventType = Str(raw, "event_type") ?? "unknown";
        var interaction = Obj(raw, "interaction");
        var sessionId = Str(raw, "interaction_id") ?? Str(interaction, "id");

        switch (eventType)
        {
            case "interaction.created":
            case "interaction.connected":
            {
                // `session-started` lets session-close finalization track the
                // interaction; `session-created` marks the session ready.
                var events = new List<RealtimeModelV4ServerEvent>
                {
                    new("session-created") { SessionId = sessionId, Raw = raw },
                };
                if (sessionId != null)
                {
                    events.Add(
                        new RealtimeModelV4ServerEvent("session-started")
                        {
                            SessionId = sessionId,
                            Raw = raw,
                        }
                    );
                }

                return events;
            }

            case "interaction.status_update":
            {
                var status = Str(raw, "status") ?? "unknown";
                var events =
                    status == "in_progress" ? OpenResponse(raw)
                    : NonTerminalStatuses.Contains(status) ? []
                    : CloseResponse(status == "idle" ? "completed" : status, raw);
                if (GetSessionSeconds(raw) is { } seconds)
                {
                    events.Add(
                        new RealtimeModelV4ServerEvent("session-usage")
                        {
                            Usage = new RealtimeModelV4Usage { Seconds = seconds },
                            Raw = raw,
                        }
                    );
                }

                return events.Count > 0 ? events : [Custom(eventType, raw)];
            }

            case "interaction.completed":
            case "interaction.cancelled":
            case "interaction.canceled":
            {
                if (Str(interaction, "status") == "requires_continuation")
                {
                    return [Custom(eventType, raw)];
                }

                var reason = eventType == "interaction.completed" ? "completed" : "cancelled";
                var events = CloseResponse(reason, raw);
                events.Add(
                    new RealtimeModelV4ServerEvent("session-closed")
                    {
                        SessionId = sessionId,
                        // Only duration-billed models report session time.
                        Usage = new RealtimeModelV4Usage { Seconds = GetSessionSeconds(raw) ?? 0 },
                        Reason = reason,
                        Raw = raw,
                    }
                );
                return events;
            }

            // Per-turn token deltas: summed onto the open response's response-done.
            case "usage_update":
            {
                var usage = MapInteractionsUsage(
                    Obj(raw, "usage") is { } usageObject ? usageObject : raw
                );
                if (usage == null)
                {
                    return [Custom(eventType, raw)];
                }

                if (_responseOpen)
                {
                    _responseUsage = AddUsage(_responseUsage, usage);
                    return [Custom(eventType, raw)];
                }

                return
                [
                    new RealtimeModelV4ServerEvent("custom")
                    {
                        RawType = eventType,
                        Usage = usage,
                        Raw = raw,
                    },
                ];
            }

            case "output.audio.start":
            {
                var events = TurnBased ? OpenResponse(raw) : [];
                return events.Count > 0 ? events : [Custom(eventType, raw)];
            }

            case "output.audio.append":
            {
                var data = Str(raw, "data");
                if (string.IsNullOrEmpty(data))
                {
                    return [Custom(eventType, raw)];
                }

                if (!TurnBased)
                {
                    return
                    [
                        new RealtimeModelV4ServerEvent("audio-chunk") { Delta = data, Raw = raw },
                    ];
                }

                var events = OpenResponse(raw);
                _audioOpen = true;
                events.Add(
                    new RealtimeModelV4ServerEvent("audio-delta")
                    {
                        ResponseId = ResponseId,
                        ItemId = ItemId,
                        Delta = data,
                        Raw = raw,
                    }
                );
                return events;
            }

            case "output.audio.stop":
            {
                if (!TurnBased || !_audioOpen)
                {
                    return [Custom(eventType, raw)];
                }

                _audioOpen = false;
                return
                [
                    new RealtimeModelV4ServerEvent("audio-done")
                    {
                        ResponseId = ResponseId,
                        ItemId = ItemId,
                        Raw = raw,
                    },
                ];
            }

            case "output.transcript.start":
            {
                var transcriptId = Str(raw, "transcript_id");
                if (transcriptId == null)
                {
                    return [Custom(eventType, raw)];
                }

                var (events, _) = StartTranscript(transcriptId, Str(raw, "source"), raw);
                return events.Count > 0 ? events : [Custom(eventType, raw)];
            }

            case "output.transcript.delta":
            {
                var transcriptId = Str(raw, "transcript_id");
                var text = Str(raw, "text");
                if (
                    transcriptId == null
                    || string.IsNullOrEmpty(text)
                    || string.Equals(
                        Str(raw, "transcription_type"),
                        "interim",
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                {
                    return [Custom(eventType, raw)];
                }

                List<RealtimeModelV4ServerEvent> events;
                TranscriptState transcript;
                if (_transcripts.TryGetValue(transcriptId, out var existing))
                {
                    events = [];
                    transcript = existing;
                }
                else
                {
                    (events, transcript) = StartTranscript(transcriptId, Str(raw, "source"), raw);
                }

                transcript.Text += text;
                events.Add(
                    transcript.Source == "user"
                        ? new RealtimeModelV4ServerEvent("input-transcription-completed")
                        {
                            ItemId = transcript.ItemId,
                            Transcript = transcript.Text,
                            Raw = raw,
                        }
                        : new RealtimeModelV4ServerEvent("audio-transcript-delta")
                        {
                            ResponseId = transcript.ResponseId,
                            ItemId = transcript.ItemId,
                            Delta = text,
                            Raw = raw,
                        }
                );
                return events;
            }

            case "output.transcript.stop":
            {
                var transcriptId = Str(raw, "transcript_id");
                if (
                    transcriptId == null
                    || !_transcripts.TryGetValue(transcriptId, out var transcript)
                )
                {
                    return [Custom(eventType, raw)];
                }

                _transcripts.Remove(transcriptId);
                if (transcript.Source == "user")
                {
                    return transcript.Text.Length == 0
                        ? [Custom(eventType, raw)]
                        :
                        [
                            new RealtimeModelV4ServerEvent("input-transcription-completed")
                            {
                                ItemId = transcript.ItemId,
                                Transcript = transcript.Text,
                                Raw = raw,
                            },
                        ];
                }

                return
                [
                    new RealtimeModelV4ServerEvent("audio-transcript-done")
                    {
                        ResponseId = transcript.ResponseId,
                        ItemId = transcript.ItemId,
                        Transcript = transcript.Text,
                        Raw = raw,
                    },
                ];
            }

            case "function_call":
            {
                var callId = Str(raw, "call_id");
                var name = Str(raw, "name");
                if (callId == null || name == null)
                {
                    return [Custom(eventType, raw)];
                }

                _callNames[callId] = name;
                var events = TurnBased ? OpenResponse(raw) : [];
                string arguments;
                if (
                    raw.TryGetProperty("arguments", out var argumentsElement)
                    && argumentsElement.ValueKind != JsonValueKind.Null
                )
                {
                    arguments =
                        argumentsElement.ValueKind == JsonValueKind.String
                            ? argumentsElement.GetString()!
                            : JsonSerializer.Serialize(argumentsElement);
                }
                else
                {
                    arguments = "{}";
                }

                events.Add(
                    new RealtimeModelV4ServerEvent("function-call-arguments-delta")
                    {
                        ResponseId = ResponseId,
                        ItemId = ItemId,
                        CallId = callId,
                        Delta = arguments,
                        Raw = raw,
                    }
                );
                events.Add(
                    new RealtimeModelV4ServerEvent("function-call-arguments-done")
                    {
                        ResponseId = ResponseId,
                        ItemId = ItemId,
                        CallId = callId,
                        Name = name,
                        Arguments = arguments,
                        Raw = raw,
                    }
                );
                return events;
            }

            case "output.interrupted":
                return [new RealtimeModelV4ServerEvent("speech-started") { Raw = raw }];

            case "error":
            {
                var error = Obj(raw, "error");
                var code = Scalar(error, "code") ?? Scalar(raw, "code") ?? Scalar(error, "status");
                return
                [
                    new RealtimeModelV4ServerEvent("error")
                    {
                        Message = Str(error, "message")
                            ?? Str(raw, "message")
                            ?? "Gemini Live Interactions error",
                        Code = code,
                        Raw = raw,
                    },
                ];
            }

            // Includes `interaction.requires_reconnection` (the client reconnects
            // with `interaction.connect`) and informational `step.*` events.
            default:
                return [Custom(eventType, raw)];
        }
    }

    private (List<RealtimeModelV4ServerEvent> Events, TranscriptState Transcript) StartTranscript(
        string transcriptId,
        string? source,
        JsonElement raw
    )
    {
        var isUser = source == "user";
        var events = !isUser && TurnBased ? OpenResponse(raw) : [];
        var transcript = isUser
            ? new TranscriptState("user", ResponseId, "google-input-" + transcriptId)
            : new TranscriptState(
                "model",
                ResponseId,
                TurnBased ? ItemId : "google-transcript-" + transcriptId
            );
        _transcripts[transcriptId] = transcript;
        return (events, transcript);
    }

    private sealed class TranscriptState(string source, string responseId, string itemId)
    {
        public string Source { get; } = source;

        public string ResponseId { get; } = responseId;

        public string ItemId { get; } = itemId;

        public string Text { get; set; } = string.Empty;
    }

    /// <summary>
    /// Cumulative session time of duration-billed models. Seconds with video are billed at the audio and video rate
    /// instead of the audio rate, so the two counters are disjoint and their sum is the connected session time.
    /// </summary>
    private static double? GetSessionSeconds(JsonElement raw)
    {
        if (raw.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var interaction = Obj(raw, "interaction");
        foreach (var source in new[] { Obj(raw, "usage"), Obj(interaction, "usage"), raw })
        {
            if (source is not { ValueKind: JsonValueKind.Object } usage)
            {
                continue;
            }

            var audio = Num(usage, "total_audio_seconds");
            var audioVideo = Num(usage, "total_audio_video_seconds");
            if (audio == null && audioVideo == null)
            {
                continue;
            }

            return (audio ?? 0) + (audioVideo ?? 0);
        }

        return null;
    }

    private static (int? Text, int? Audio) SumByModality(JsonElement? details)
    {
        int? text = null;
        int? audio = null;
        if (details is not { ValueKind: JsonValueKind.Array } array)
        {
            return (text, audio);
        }

        foreach (var detail in array.EnumerateArray())
        {
            if (detail.ValueKind != JsonValueKind.Object || Num(detail, "tokens") is not { } tokens)
            {
                continue;
            }

            var modality = (Str(detail, "modality") ?? string.Empty).ToUpperInvariant();
            if (modality == "AUDIO")
            {
                audio = (audio ?? 0) + (int)tokens;
            }
            else if (modality == "TEXT")
            {
                text = (text ?? 0) + (int)tokens;
            }
        }

        return (text, audio);
    }

    /// <summary>Maps token usage in the Interactions API shape (<c>total_*_tokens</c>, <c>*_tokens_by_modality</c>).</summary>
    private static RealtimeModelV4Usage? MapInteractionsUsage(JsonElement usage)
    {
        if (usage.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        int? Count(string key) => Num(usage, key) is { } value ? (int)value : null;

        var totalInput = Count("total_input_tokens");
        var totalOutput = Count("total_output_tokens");
        var input = SumByModality(Prop(usage, "input_tokens_by_modality"));
        var output = SumByModality(Prop(usage, "output_tokens_by_modality"));
        var cached = SumByModality(Prop(usage, "cached_tokens_by_modality"));

        var result = new RealtimeModelV4Usage
        {
            InputTokens =
                totalInput != null ? totalInput + (Count("total_tool_use_tokens") ?? 0) : null,
            OutputTokens =
                totalOutput != null ? totalOutput + (Count("total_thought_tokens") ?? 0) : null,
            CachedInputTokens = Count("total_cached_tokens"),
            InputTextTokens = input.Text,
            InputAudioTokens = input.Audio,
            OutputTextTokens = output.Text,
            OutputAudioTokens = output.Audio,
            CachedInputTextTokens = cached.Text,
            CachedInputAudioTokens = cached.Audio,
        };

        // Drop empty fields; return null when nothing is observable.
        return
            result.InputTokens == null
            && result.OutputTokens == null
            && result.CachedInputTokens == null
            && result.InputTextTokens == null
            && result.InputAudioTokens == null
            && result.OutputTextTokens == null
            && result.OutputAudioTokens == null
            && result.CachedInputTextTokens == null
            && result.CachedInputAudioTokens == null
            ? null
            : result;
    }

    private static RealtimeModelV4Usage AddUsage(RealtimeModelV4Usage? a, RealtimeModelV4Usage b)
    {
        if (a == null)
        {
            return b;
        }

        static int? Sum(int? x, int? y) => y == null ? x : (x ?? 0) + y;

        return new RealtimeModelV4Usage
        {
            InputTokens = Sum(a.InputTokens, b.InputTokens),
            OutputTokens = Sum(a.OutputTokens, b.OutputTokens),
            CachedInputTokens = Sum(a.CachedInputTokens, b.CachedInputTokens),
            InputTextTokens = Sum(a.InputTextTokens, b.InputTextTokens),
            InputAudioTokens = Sum(a.InputAudioTokens, b.InputAudioTokens),
            OutputTextTokens = Sum(a.OutputTextTokens, b.OutputTextTokens),
            OutputAudioTokens = Sum(a.OutputAudioTokens, b.OutputAudioTokens),
            CachedInputTextTokens = Sum(a.CachedInputTextTokens, b.CachedInputTextTokens),
            CachedInputAudioTokens = Sum(a.CachedInputAudioTokens, b.CachedInputAudioTokens),
            Seconds = a.Seconds,
        };
    }

    private static JsonElement? Prop(JsonElement? element, string name)
    {
        return
            element is { ValueKind: JsonValueKind.Object } obj
            && obj.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null
            ? value
            : null;
    }

    private static JsonElement? Obj(JsonElement? element, string name)
    {
        return Prop(element, name) is { ValueKind: JsonValueKind.Object } value ? value : null;
    }

    private static string? Str(JsonElement? element, string name)
    {
        return Prop(element, name) is { ValueKind: JsonValueKind.String } value
            ? value.GetString()
            : null;
    }

    private static double? Num(JsonElement? element, string name)
    {
        return Prop(element, name) is { ValueKind: JsonValueKind.Number } value
            ? value.GetDouble()
            : null;
    }

    /// <summary>A string or number property as text, as <c>String(code)</c> does for an error code.</summary>
    private static string? Scalar(JsonElement? element, string name)
    {
        return Prop(element, name) is { } value
            ? value.ValueKind switch
            {
                JsonValueKind.String => value.GetString(),
                JsonValueKind.Number => value.GetRawText(),
                _ => null,
            }
            : null;
    }
}
