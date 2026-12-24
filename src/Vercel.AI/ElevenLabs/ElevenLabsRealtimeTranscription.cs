// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.ElevenLabs;

/// <summary>
/// Realtime Scribe transcription over WebSocket. Maps to the module-level functions <c>getElevenLabsRealtimeAudioFormat</c>,
/// <c>buildElevenLabsRealtimeTranscriptionUrl</c> and <c>createElevenLabsRealtimeTranscriptionStream</c> of
/// <c>elevenlabs-transcription-model.ts</c>. They live in their own file because the port's transcription model is nested
/// in <c>ElevenLabsProvider.cs</c>.
/// </summary>
internal static class ElevenLabsRealtimeTranscription
{
    private static readonly HashSet<string> RealtimeErrorTypes = new HashSet<string>
    {
        "auth_error",
        "chunk_size_exceeded",
        "commit_throttled",
        "error",
        "input_error",
        "insufficient_audio_activity",
        "invalid_request",
        "queue_overflow",
        "quota_exceeded",
        "rate_limited",
        "resource_exhausted",
        "session_time_limit_exceeded",
        "transcriber_error",
        "unaccepted_terms",
    };

    private static readonly HashSet<string> LateFinalizationErrorTypes = new HashSet<string>
    {
        "commit_throttled",
        "input_error",
        "insufficient_audio_activity",
    };

    private static readonly double[] SupportedPcmRates =
    {
        8000,
        16000,
        22050,
        24000,
        44100,
        48000,
    };

    // Error types that ElevenLabs describes as capacity limits or server-side failures, where the same request can
    // succeed later. Like a 5xx response, the generic error is retryable.
    private static readonly HashSet<string> RetryableRealtimeErrorTypes = new HashSet<string>
    {
        "error",
        "queue_overflow",
        "rate_limited",
        "resource_exhausted",
        "transcriber_error",
    };

    private const int FinalCommitGracePeriodMs = 250;

    // Diarized, entity, redacted, and edited transcripts follow their committed transcript as separate events. An edit
    // that cannot be produced is never sent, so the wait for the final commit's events is bounded.
    private const int FollowUpEventTimeoutMs = 5000;

    /// <summary>Maps to <c>getElevenLabsRealtimeAudioFormat</c>.</summary>
    internal static (string AudioFormat, double SampleRate) GetElevenLabsRealtimeAudioFormat(
        AudioFormat inputAudioFormat
    )
    {
        var type = inputAudioFormat.Type.ToLowerInvariant();
        var rate = inputAudioFormat.Rate;

        if (type == "audio/pcmu")
        {
            if (rate is not null && rate != 8000)
            {
                throw new InvalidArgumentException(
                    "inputAudioFormat",
                    null,
                    "ElevenLabs only supports audio/pcmu at 8000 Hz"
                );
            }

            return ("ulaw_8000", 8000);
        }

        var pcmRate = rate ?? 16000;
        if (type != "audio/pcm" || System.Array.IndexOf(SupportedPcmRates, pcmRate) < 0)
        {
            throw new InvalidArgumentException(
                "inputAudioFormat",
                null,
                "ElevenLabs realtime transcription supports audio/pcm at 8000, 16000, 22050, 24000, 44100, or 48000 Hz, and audio/pcmu at 8000 Hz"
            );
        }

        return ("pcm_" + Number(pcmRate), pcmRate);
    }

    /// <summary>Maps to <c>buildElevenLabsRealtimeTranscriptionUrl</c>.</summary>
    internal static Uri BuildElevenLabsRealtimeTranscriptionUrl(
        Uri baseUrl,
        string inputFormat,
        string? languageCode,
        string modelId,
        JsonElement? streamingOptions
    )
    {
        var includeTimestamps = Bool(streamingOptions, "includeTimestamps");
        var includeDetailedCommit =
            includeTimestamps == true || Bool(streamingOptions, "includeLanguageDetection") == true;

        var query = new List<(string Name, string? Value)>
        {
            ("model_id", modelId),
            ("audio_format", inputFormat),
            ("commit_strategy", Text(streamingOptions, "commitStrategy")),
            ("diarize", Flag(Bool(streamingOptions, "diarize"))),
            ("enable_logging", Flag(Bool(streamingOptions, "enableLogging"))),
            ("entity_redaction_mode", Text(streamingOptions, "entityRedactionMode")),
            ("filter_background_audio", Flag(Bool(streamingOptions, "filterBackgroundAudio"))),
            (
                "include_language_detection",
                Flag(Bool(streamingOptions, "includeLanguageDetection"))
            ),
            ("include_timestamps", includeDetailedCommit ? "true" : Flag(includeTimestamps)),
            ("language_code", languageCode),
            ("min_silence_duration_ms", Digits(streamingOptions, "minSilenceDurationMs")),
            ("min_speech_duration_ms", Digits(streamingOptions, "minSpeechDurationMs")),
            ("multilang_mode", Flag(Bool(streamingOptions, "multilangMode"))),
            ("no_verbatim", Flag(Bool(streamingOptions, "noVerbatim"))),
            ("transcript_edit", Text(streamingOptions, "transcriptEdit")),
            ("vad_silence_threshold_secs", Digits(streamingOptions, "vadSilenceThresholdSecs")),
            ("vad_threshold", Digits(streamingOptions, "vadThreshold")),
        };
        foreach (var keyterm in Texts(streamingOptions, "keyterms"))
        {
            query.Add(("keyterms", keyterm));
        }

        foreach (var secondaryLanguage in Texts(streamingOptions, "secondaryLanguages"))
        {
            query.Add(("secondary_languages", secondaryLanguage));
        }

        foreach (var entity in TextOrTexts(streamingOptions, "entityDetection"))
        {
            query.Add(("entity_detection", entity));
        }

        foreach (var entity in TextOrTexts(streamingOptions, "entityRedaction"))
        {
            query.Add(("entity_redaction", entity));
        }

        var builder = new UriBuilder(baseUrl)
        {
            Query = string.Join(
                "&",
                query
                    .Where(entry => entry.Value is not null)
                    .Select(entry => FormEncode(entry.Name) + "=" + FormEncode(entry.Value!))
            ),
        };
        return builder.Uri;
    }

    /// <summary>Maps to <c>createElevenLabsRealtimeTranscriptionStream</c>.</summary>
    internal static Session CreateElevenLabsRealtimeTranscriptionStream(
        TranscriptionStreamCall call,
        IReadOnlyDictionary<string, string?> headers,
        bool includeLanguageDetection,
        bool includeTimestamps,
        string? language,
        string? previousText,
        double sampleRate,
        Uri url,
        IReadOnlyList<OperationWarning> warnings,
        ElevenLabsOptions? options
    )
    {
        var parameters = url.Query.TrimStart('?').Split('&');
        bool Has(string name) =>
            parameters.Any(entry => entry.StartsWith(name + "=", StringComparison.Ordinal));
        var session = new Session(
            new FollowUpEvents(
                DiarizedTranscripts: parameters.Contains("diarize=true"),
                CommittedTranscriptEntities: Has("entity_detection"),
                RedactedTranscripts: Has("entity_redaction"),
                EditedTranscripts: Has("transcript_edit")
            ),
            url,
            options,
            call,
            includeLanguageDetection,
            includeTimestamps,
            language,
            previousText,
            sampleRate,
            warnings
        );
        session.Start(headers, options?.WebSocket);
        return session;
    }

    private static bool? Bool(JsonElement? options, string name)
    {
        return
            options is { ValueKind: JsonValueKind.Object } element
            && element.TryGetProperty(name, out var value)
            && value.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? value.GetBoolean()
            : null;
    }

    private static string? Text(JsonElement? options, string name)
    {
        return
            options is { ValueKind: JsonValueKind.Object } element
            && element.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
    }

    private static string? Digits(JsonElement? options, string name)
    {
        return
            options is { ValueKind: JsonValueKind.Object } element
            && element.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.Number
            ? Number(value.GetDouble())
            : null;
    }

    private static IEnumerable<string> Texts(JsonElement? options, string name)
    {
        if (
            options is { ValueKind: JsonValueKind.Object } element
            && element.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var item in value.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.String)
                {
                    yield return item.GetString()!;
                }
            }
        }
    }

    // `[value ?? []].flat()`.
    private static IEnumerable<string> TextOrTexts(JsonElement? options, string name)
    {
        return Text(options, name) is { } single ? [single] : Texts(options, name);
    }

    private static string? Flag(bool? value) =>
        value is null ? null
        : value.Value ? "true"
        : "false";

    private static string Number(double value) => value.ToString("R", CultureInfo.InvariantCulture);

    // Matches `URLSearchParams` serialization (application/x-www-form-urlencoded).
    private static string FormEncode(string value)
    {
        var builder = new StringBuilder();
        foreach (var b in Encoding.UTF8.GetBytes(value))
        {
            var c = (char)b;
            if (
                c is >= 'a' and <= 'z'
                || c is >= 'A' and <= 'Z'
                || c is >= '0' and <= '9'
                || c is '*' or '-' or '.' or '_'
            )
            {
                builder.Append(c);
            }
            else if (c == ' ')
            {
                builder.Append('+');
            }
            else
            {
                builder.Append('%').Append(b.ToString("X2", CultureInfo.InvariantCulture));
            }
        }

        return builder.ToString();
    }

    /// <summary>The <c>followUpEvents</c> argument: which events follow each committed transcript.</summary>
    internal sealed record FollowUpEvents(
        bool DiarizedTranscripts,
        bool CommittedTranscriptEntities,
        bool RedactedTranscripts,
        bool EditedTranscripts
    );

    /// <summary>The stream controller of <c>createElevenLabsRealtimeTranscriptionStream</c>.</summary>
    internal sealed class Session
    {
        private readonly FollowUpEvents _followUpEvents;
        private readonly Uri _url;
        private readonly Action<Action, int>? _scheduleTimeout;
        private readonly Func<long> _now;
        private readonly TranscriptionStreamCall _call;
        private readonly bool _includeTimestamps;
        private readonly bool _includeLanguageDetection;
        private readonly bool _expectDetailedCommit;
        private readonly string? _previousText;
        private readonly double _sampleRate;
        private readonly IReadOnlyList<OperationWarning> _warnings;
        private readonly object _gate = new object();
        private readonly List<TranscriptSegment> _finalSegments = new List<TranscriptSegment>();
        private readonly List<string> _finalTexts = new List<string>();
        private WebSocketConnection? _connection;
        private AudioChunkReader? _reader;
        private Timer? _finalCommitGracePeriod;
        private string? _detectedLanguage;
        private string? _sessionId;
        private bool _finished;
        private bool _endOfInput;
        private bool _receivedPostInputCommit;
        private int _segmentIndex;
        private int _committedEventCount;
        private int _committedEventsAtEndOfInput;
        private int? _finalCommitEventCount;
        private int _timestampedCommitCount;
        private bool _hasWebSocketFactory;
        private int _nonEmptyCommittedEventCount;

        // committed_transcript events still waiting for their timestamped event.
        private int _unpairedCommitCount;
        private long? _followUpEventDeadline;
        private int _timerGeneration;
        private string? _lastCommitText;

        // The wait after the final commit is for every commit's redacted transcript, which Finish requires, and for the
        // final commit's own entity and edited events. These carry no segment index, so they are matched by text and
        // counted per text: the final commit is the k-th commit with its text, and its event of a kind has arrived once
        // k events of that kind carry that text. ElevenLabs may send no edit for an earlier segment, and sends none of
        // these for a commit without text.
        private readonly Dictionary<string, int> _commitTextCounts = new(StringComparer.Ordinal);
        private readonly Dictionary<string, int> _entityTextCounts = new(StringComparer.Ordinal);
        private readonly Dictionary<string, int> _editedTextCounts = new(StringComparer.Ordinal);
        private readonly List<(
            JsonElement? SegmentIndex,
            string Text,
            List<JsonNode?> Words
        )> _diarizedTranscripts = [];
        private readonly JsonArray _committedTranscriptsWithTimestamps = [];
        private readonly List<string> _providerWarnings = [];
        private readonly JsonArray _committedTranscriptEntities = [];
        private readonly JsonArray _redactedTranscripts = [];
        private readonly JsonArray _editedTranscripts = [];

        internal Session(
            FollowUpEvents followUpEvents,
            Uri url,
            ElevenLabsOptions? options,
            TranscriptionStreamCall call,
            bool includeLanguageDetection,
            bool includeTimestamps,
            string? language,
            string? previousText,
            double sampleRate,
            IReadOnlyList<OperationWarning> warnings
        )
        {
            _followUpEvents = followUpEvents;
            _url = url;
            _scheduleTimeout = options?.ScheduleTimeout;
            _now = options?.MonotonicMilliseconds ?? MonotonicMilliseconds;
            _call = call;
            _includeTimestamps = includeTimestamps;
            _includeLanguageDetection = includeLanguageDetection;
            _expectDetailedCommit = includeTimestamps || includeLanguageDetection;
            _detectedLanguage = language;
            _previousText = previousText;
            _sampleRate = sampleRate;
            _warnings = warnings;
        }

        internal PartQueue<ModelStreamPart> Queue { get; } = new PartQueue<ModelStreamPart>();

        private static long MonotonicMilliseconds() =>
            (long)(Stopwatch.GetTimestamp() * 1000.0 / Stopwatch.Frequency);

        internal void Start(
            IReadOnlyDictionary<string, string?> headers,
            WebSocketFactory? webSocket
        )
        {
            _hasWebSocketFactory = webSocket is not null;
            var connection = ConnectToWebSocket.Connect(
                new ConnectToWebSocketOptions
                {
                    Url = _url,
                    Headers = headers,
                    WebSocket = webSocket,
                    AbortSignal = _call.CancellationToken,
                    AbortReason = _call.AbortReason,
                    OnAbort = FinishWithError,
                    OnProcessingError = FinishWithError,
                    OnMessageText = OnMessageTextAsync,
                    OnSocketError = () =>
                        FinishWithError(
                            new AiSdkException(
                                "ElevenLabs realtime transcription error."
                                    + (
                                        _hasWebSocketFactory
                                            ? string.Empty
                                            : " Note: ClientWebSocket may not be able to send the xi-api-key header required by ElevenLabs on every runtime."
                                                + " Pass a header-capable WebSocket implementation via ElevenLabsOptions.WebSocket."
                                    )
                            )
                        ),
                    OnClose = OnClose,
                }
            );
            lock (_gate)
            {
                _connection = connection;
            }

            // A factory throw or an already-cancelled token finished the session before the connection existed.
            bool alreadyFinished;
            lock (_gate)
            {
                alreadyFinished = _finished;
            }

            if (alreadyFinished)
            {
                connection.Close(null);
            }
        }

        /// <summary>The <c>cancel</c> callback of the <c>ReadableStream</c>.</summary>
        internal void Cancel()
        {
            lock (_gate)
            {
                if (_finished)
                {
                    return;
                }

                _finished = true;
            }

            Cleanup(null);
            Queue.Complete(null);
        }

        private bool IsFinished
        {
            get
            {
                lock (_gate)
                {
                    return _finished;
                }
            }
        }

        // A slow cancel callback of the caller can delay the abort handler, so the token is checked too.
        private bool IsFinishedOrCancelled =>
            IsFinished || _call.CancellationToken.IsCancellationRequested;

        private void Cleanup(int? closeCode)
        {
            AudioChunkReader? reader;
            WebSocketConnection? connection;
            lock (_gate)
            {
                _finalCommitGracePeriod?.Dispose();
                _finalCommitGracePeriod = null;
                reader = _reader;
                connection = _connection;
            }

            try
            {
                if (reader is not null)
                {
                    reader.Cancel();
                }
                else
                {
                    // Pre-open failure or abort: cancel the caller's audio stream so an upstream producer piping into it does not hang.
                    _call.Audio.Cancel();
                }
            }
            catch (Exception)
            {
                // A model-owned stream stays with its owner.
            }

            connection?.Close(closeCode);
        }

        private void FinishWithError(Exception error)
        {
            lock (_gate)
            {
                if (_finished)
                {
                    return;
                }

                _finished = true;
            }

            Cleanup(null);
            Queue.Complete(error);
        }

        // `generation` names the timer that fired; a re-armed or cancelled timer whose callback was already queued does
        // nothing.
        private void Finish(int? generation = null)
        {
            var unredacted = false;
            lock (_gate)
            {
                if (_finished || (generation is not null && generation != _timerGeneration))
                {
                    return;
                }

                // ElevenLabs sends a redacted transcript for every commit with text, even with nothing to redact.
                // Without one, the caller would get only the unredacted text, so the stream fails instead.
                if (
                    _followUpEvents.RedactedTranscripts
                    && _redactedTranscripts.Count < _nonEmptyCommittedEventCount
                )
                {
                    unredacted = true;
                }
                else
                {
                    _finished = true;
                    Queue.Enqueue(
                        new ModelStreamPart
                        {
                            Type = "finish",
                            Text = string.Join(" ", _finalTexts).Trim(),
                            Segments = _finalSegments.ToList(),
                            Language = _detectedLanguage,
                            DurationInSeconds =
                                _finalSegments.Count > 0
                                    ? _finalSegments[_finalSegments.Count - 1].EndSecond
                                    : null,
                            ProviderMetadata = FinishMetadata(),
                        }
                    );
                }
            }

            if (unredacted)
            {
                FinishWithError(
                    new AiSdkException(
                        "ElevenLabs realtime transcription ended without a redacted transcript for every committed transcript, so the result is not returned unredacted."
                    )
                );
                return;
            }

            // Close the socket before the stream ends: a consumer that sees the end must see the close (upstream does both synchronously).
            Cleanup(1000);
            Queue.Complete(null);
        }

        // Called under _gate.
        private JsonElement? FinishMetadata()
        {
            var metadata = new JsonObject();
            if (_sessionId is not null)
            {
                metadata["sessionId"] = _sessionId;
            }

            if (_providerWarnings.Count > 0)
            {
                metadata["warnings"] = new JsonArray(
                    _providerWarnings.Select(warning => (JsonNode?)warning).ToArray()
                );
            }

            if (_includeLanguageDetection)
            {
                metadata["committedTranscriptsWithTimestamps"] =
                    _committedTranscriptsWithTimestamps.DeepClone();
            }

            if (_followUpEvents.DiarizedTranscripts)
            {
                var transcripts = new JsonArray();
                foreach (
                    var (segmentIndex, text, words) in _diarizedTranscripts.Where(entry =>
                        entry.Text.Length > 0
                    )
                )
                {
                    var transcript = new JsonObject();
                    if (segmentIndex is { } index)
                    {
                        transcript["segment_index"] = JsonNode.Parse(index.GetRawText());
                    }

                    transcript["text"] = text;
                    transcript["words"] = new JsonArray(
                        words.Select(word => word?.DeepClone()).ToArray()
                    );
                    transcripts.Add((JsonNode)transcript);
                }

                metadata["diarizedTranscripts"] = transcripts;
            }

            if (_followUpEvents.CommittedTranscriptEntities)
            {
                metadata["committedTranscriptEntities"] = _committedTranscriptEntities.DeepClone();
            }

            if (_followUpEvents.RedactedTranscripts)
            {
                metadata["redactedTranscripts"] = _redactedTranscripts.DeepClone();
            }

            if (_followUpEvents.EditedTranscripts)
            {
                metadata["editedTranscripts"] = _editedTranscripts.DeepClone();
            }

            return metadata.Count > 0
                ? JsonSerializer.SerializeToElement(new JsonObject { ["elevenlabs"] = metadata })
                : null;
        }

        // Called under _gate.
        private bool IsPending(bool requested, Dictionary<string, int> counts) =>
            requested
            && _lastCommitText is not null
            && Count(counts, _lastCommitText) < Count(_commitTextCounts, _lastCommitText);

        private static int Count(Dictionary<string, int> counts, string text) =>
            counts.TryGetValue(text, out var count) ? count : 0;

        // Called under _gate.
        private bool HasPendingFollowUpEvents() =>
            IsPending(_followUpEvents.CommittedTranscriptEntities, _entityTextCounts)
            || (
                _followUpEvents.RedactedTranscripts
                && _redactedTranscripts.Count < _nonEmptyCommittedEventCount
            )
            || IsPending(_followUpEvents.EditedTranscripts, _editedTextCounts);

        // Called under _gate.
        private void CommittedText(string text)
        {
            _lastCommitText = text;
            _commitTextCounts[text] = Count(_commitTextCounts, text) + 1;
        }

        // Called under _gate.
        private void StartFinishTimer(long deadline)
        {
            if (_finished)
            {
                return;
            }

            var remainingMs = (int)System.Math.Max(deadline - _now(), 0);
            _finalCommitGracePeriod?.Dispose();
            _finalCommitGracePeriod = null;
            var generation = ++_timerGeneration;

            // ElevenLabs can send speakers_merged at any point of a diarized session, so a diarized stream waits out the
            // deadline for late merges.
            var delay =
                HasPendingFollowUpEvents() || _followUpEvents.DiarizedTranscripts
                    ? remainingMs
                    : System.Math.Min(FinalCommitGracePeriodMs, remainingMs);
            if (_scheduleTimeout is not null)
            {
                _scheduleTimeout(() => Finish(generation), delay);
                return;
            }

            _finalCommitGracePeriod = new Timer(
                _ => Finish(generation),
                null,
                delay,
                Timeout.Infinite
            );
        }

        // Called under _gate.
        private void ScheduleFinish()
        {
            _followUpEventDeadline = _now() + FollowUpEventTimeoutMs;
            StartFinishTimer(_followUpEventDeadline.Value);
        }

        // Re-arms the timer against the deadline set by the final commit, so a follow-up event cannot extend the wait for
        // the ones still pending. Called under _gate.
        private void ReceivedFollowUpEvent(
            Dictionary<string, int>? counts = null,
            string? text = null
        )
        {
            if (counts is not null && text is not null)
            {
                counts[text] = Count(counts, text) + 1;
            }

            if (_followUpEventDeadline is { } deadline)
            {
                StartFinishTimer(deadline);
            }
        }

        private void OnClose(int? code, string? reason)
        {
            bool completed;
            lock (_gate)
            {
                if (_finished)
                {
                    return;
                }

                completed = _endOfInput && _receivedPostInputCommit;
            }

            if (completed)
            {
                Finish();
                return;
            }

            var closeInfo = string.Join(
                ": ",
                new[]
                {
                    code is null
                        ? null
                        : "code " + code.Value.ToString(CultureInfo.InvariantCulture),
                    string.IsNullOrEmpty(reason) ? null : reason,
                }.Where(part => part is not null)
            );
            FinishWithError(
                new AiSdkException(
                    "ElevenLabs realtime transcription stream closed before completion"
                        + (closeInfo.Length == 0 ? string.Empty : $" ({closeInfo})")
                        + "."
                )
            );
        }

        private async Task SendAudioAsync(IWebSocketLike socket)
        {
            var reader = _call.Audio.GetReader();
            lock (_gate)
            {
                _reader = reader;
            }

            var firstChunk = true;
            try
            {
                while (true)
                {
                    var bytes = await reader
                        .ReadAsync(_call.CancellationToken)
                        .ConfigureAwait(false);
                    if (bytes is null || IsFinishedOrCancelled)
                    {
                        break;
                    }

                    var message = new JsonObject
                    {
                        ["message_type"] = "input_audio_chunk",
                        ["audio_base_64"] = Convert.ToBase64String(bytes),
                        ["commit"] = false,
                        ["sample_rate"] = _sampleRate,
                    };
                    if (firstChunk && _previousText is not null)
                    {
                        message["previous_text"] = _previousText;
                    }

                    socket.Send(message.ToJsonString());
                    firstChunk = false;

                    // Backpressure: pause reads while the socket buffer is full.
                    await WebSocketUtils
                        .WaitForWebSocketBufferDrainAsync(socket)
                        .ConfigureAwait(false);
                }
            }
            finally
            {
                reader.ReleaseLock();
                lock (_gate)
                {
                    // Unlocked again: cleanup must cancel the audio stream, not the reader.
                    _reader = null;
                }
            }

            bool send;
            lock (_gate)
            {
                send = !IsFinishedOrCancelled;
                if (send)
                {
                    _committedEventsAtEndOfInput = _committedEventCount;
                    _endOfInput = true;
                }
            }

            if (send)
            {
                socket.Send(
                    new JsonObject
                    {
                        ["message_type"] = "input_audio_chunk",
                        ["audio_base_64"] = string.Empty,
                        ["commit"] = true,
                        ["sample_rate"] = _sampleRate,
                    }.ToJsonString()
                );
            }
        }

        private Task OnMessageTextAsync(string text)
        {
            // Events can still arrive after a cancel or finish.
            if (IsFinished)
            {
                return Task.CompletedTask;
            }

            JsonElement raw;
            try
            {
                using var document = JsonDocument.Parse(text);
                raw = document.RootElement.Clone();
            }
            catch (JsonException)
            {
                return Task.CompletedTask;
            }

            if (raw.ValueKind != JsonValueKind.Object)
            {
                return Task.CompletedTask;
            }

            if (_call.IncludeRawChunks == true)
            {
                Queue.Enqueue(new ModelStreamPart { Type = "raw", Raw = raw });
            }

            // A message_type this provider does not know yet still fails the stream when it carries an error message.
            var messageType = ReadString(raw, "message_type");
            if (
                messageType is not null
                && (
                    RealtimeErrorTypes.Contains(messageType) || ReadString(raw, "error") is not null
                )
            )
            {
                OnError(raw, messageType, text);
                return Task.CompletedTask;
            }

            switch (messageType)
            {
                case "session_started":
                    OnSessionStarted(raw);
                    break;

                case "partial_transcript":
                    OnPartial(raw);
                    break;

                case "warning":
                    if (ReadString(raw, "warning") is { } warning)
                    {
                        lock (_gate)
                        {
                            _providerWarnings.Add(warning);
                        }
                    }

                    break;

                case "diarized_transcript":
                    OnDiarized(raw);
                    break;

                case "speakers_merged":
                    OnSpeakersMerged(raw);
                    break;

                case "committed_transcript_entities":
                case "redacted_transcript":
                case "edited_transcript":
                    OnFollowUp(raw, messageType);
                    break;

                case "final_transcript":
                case "committed_transcript":
                    OnCommitted(raw, messageType);
                    break;

                case "final_transcript_with_timestamps":
                case "committed_transcript_with_timestamps":
                    OnCommittedWithTimestamps(raw);
                    break;
            }

            return Task.CompletedTask;
        }

        private void OnError(JsonElement raw, string messageType, string text)
        {
            lock (_gate)
            {
                if (
                    _endOfInput
                    && (_committedEventCount > 0 || _timestampedCommitCount > 0)
                    && LateFinalizationErrorTypes.Contains(messageType)
                )
                {
                    _receivedPostInputCommit = true;

                    // Earlier commits can still have follow-up events pending.
                    if (_followUpEventDeadline is { } deadline)
                    {
                        StartFinishTimer(deadline);
                    }
                    else
                    {
                        ScheduleFinish();
                    }

                    return;
                }
            }

            // The event is the provider's error response: its message_type tells apart e.g. auth_error, rate_limited, and
            // invalid_request. The URL is without its query, which holds caller-supplied values such as keyterms and
            // transcript_edit.
            FinishWithError(
                new ApiException(
                    ReadString(raw, "error") ?? "ElevenLabs realtime transcription error",
                    _url.GetLeftPart(UriPartial.Path),
                    requestBodyValues: null,
                    responseBody: text,
                    isRetryable: RetryableRealtimeErrorTypes.Contains(messageType),
                    data: raw
                )
            );
        }

        private void OnPartial(JsonElement raw)
        {
            // Scribe v3 Live reports the probability that the speaker has finished their turn and, with diarization, draft
            // speaker labels.
            var elevenlabs = new JsonObject();
            if (ReadValue(raw, "words") is { } words)
            {
                elevenlabs["words"] = JsonNode.Parse(words.GetRawText());
            }

            if (ReadValue(raw, "turn_probability") is { } turnProbability)
            {
                elevenlabs["turnProbability"] = JsonNode.Parse(turnProbability.GetRawText());
            }

            lock (_gate)
            {
                // The finish timer can fire on another thread; nothing may follow `finish`.
                if (_finished)
                {
                    return;
                }

                Queue.Enqueue(
                    new ModelStreamPart
                    {
                        Type = "transcript-partial",
                        Id = (_sessionId ?? "session") + ":" + _segmentIndex,
                        Text = ReadString(raw, "text") ?? string.Empty,
                        ProviderMetadata =
                            elevenlabs.Count > 0 ? ElevenLabsMetadata(elevenlabs) : null,
                    }
                );
            }
        }

        private static JsonElement ElevenLabsMetadata(JsonObject elevenlabs) =>
            JsonSerializer.SerializeToElement(new JsonObject { ["elevenlabs"] = elevenlabs });

        private static JsonElement? SegmentIndexMetadata(JsonElement raw) =>
            ReadValue(raw, "segment_index") is { } segmentIndex
                ? ElevenLabsMetadata(
                    new JsonObject { ["segmentIndex"] = JsonNode.Parse(segmentIndex.GetRawText()) }
                )
                : null;

        private void OnDiarized(JsonElement raw)
        {
            // ElevenLabs sends `characters: null` on these words; the field is dropped, as the words are held for the
            // whole session.
            var words = new List<JsonNode?>();
            if (ReadValue(raw, "words") is { ValueKind: JsonValueKind.Array } items)
            {
                foreach (var item in items.EnumerateArray())
                {
                    var word = JsonNode.Parse(item.GetRawText());
                    (word as JsonObject)?.Remove("characters");
                    words.Add(word);
                }
            }

            lock (_gate)
            {
                _diarizedTranscripts.Add(
                    (
                        ReadValue(raw, "segment_index"),
                        ReadString(raw, "text") ?? string.Empty,
                        words
                    )
                );
                ReceivedFollowUpEvent();
            }
        }

        private void OnSpeakersMerged(JsonElement raw)
        {
            var from = raw.TryGetProperty("from_speaker_id", out var fromValue)
                ? JsonNode.Parse(fromValue.GetRawText())
                : null;
            var hasTo = raw.TryGetProperty("to_speaker_id", out var toValue);
            lock (_gate)
            {
                foreach (var word in _diarizedTranscripts.SelectMany(entry => entry.Words))
                {
                    if (
                        word is not JsonObject item
                        || item.ContainsKey("speaker_id")
                            != (fromValue.ValueKind != JsonValueKind.Undefined)
                        || !JsonNode.DeepEquals(item["speaker_id"], from)
                    )
                    {
                        continue;
                    }

                    if (hasTo)
                    {
                        item["speaker_id"] = JsonNode.Parse(toValue.GetRawText());
                    }
                    else
                    {
                        item.Remove("speaker_id");
                    }
                }
            }
        }

        private void OnFollowUp(JsonElement raw, string messageType)
        {
            var text = ReadString(raw, "text") ?? string.Empty;
            var followUpText = text.Trim();
            if (followUpText.Length == 0)
            {
                return;
            }

            var entry = new JsonObject { ["text"] = text };
            lock (_gate)
            {
                switch (messageType)
                {
                    case "committed_transcript_entities":
                        entry["entities"] = ReadValue(raw, "entities") is { } entities
                            ? JsonNode.Parse(entities.GetRawText())
                            : new JsonArray();
                        _committedTranscriptEntities.Add((JsonNode)entry);
                        ReceivedFollowUpEvent(_entityTextCounts, followUpText);
                        break;

                    case "redacted_transcript":
                        entry["redacted_text"] = ReadString(raw, "redacted_text") ?? string.Empty;
                        _redactedTranscripts.Add((JsonNode)entry);
                        ReceivedFollowUpEvent();
                        break;

                    default:
                        entry["edited_text"] = ReadString(raw, "edited_text") ?? string.Empty;
                        _editedTranscripts.Add((JsonNode)entry);
                        ReceivedFollowUpEvent(_editedTextCounts, followUpText);
                        break;
                }
            }
        }

        private void OnSessionStarted(JsonElement raw)
        {
            lock (_gate)
            {
                _sessionId = ReadString(raw, "session_id");
            }

            Queue.Enqueue(new ModelStreamPart { Type = "stream-start", Warnings = _warnings });
            WebSocketConnection? connection;
            lock (_gate)
            {
                connection = _connection;
            }

            var socket = connection?.Socket;
            if (socket is null)
            {
                FinishWithError(new AiSdkException("WebSocket is not connected."));
                return;
            }

            _ = WebSocketUtils.FailOnSendErrorAsync(
                SendAudioAsync(socket),
                FinishWithError,
                _call.CancellationToken
            );
        }

        private void OnCommitted(JsonElement raw, string messageType)
        {
            lock (_gate)
            {
                // The finish timer can fire on another thread; nothing may follow `finish`.
                if (_finished)
                {
                    return;
                }

                _committedEventCount++;
                _unpairedCommitCount++;
                var text = (ReadString(raw, "text") ?? string.Empty).Trim();
                var id = (_sessionId ?? "session") + ":" + _segmentIndex;

                if (text.Length > 0)
                {
                    _nonEmptyCommittedEventCount++;
                    CommittedText(text);
                    _finalTexts.Add(text);
                    _segmentIndex++;
                    Queue.Enqueue(
                        new ModelStreamPart
                        {
                            Type = "transcript-final",
                            Id = id,
                            Text = text,
                            // With diarization, matches the segment_index of the diarized transcript that follows.
                            ProviderMetadata = SegmentIndexMetadata(raw),
                        }
                    );
                }

                // When timestamps are requested, ElevenLabs follows this event with
                // committed_transcript_with_timestamps for the same commit.
                if (_endOfInput && _committedEventCount > _committedEventsAtEndOfInput)
                {
                    _receivedPostInputCommit = true;
                    _finalCommitEventCount = _committedEventCount;
                    if (!_expectDetailedCommit || messageType == "final_transcript")
                    {
                        ScheduleFinish();
                    }
                }
            }
        }

        private void OnCommittedWithTimestamps(JsonElement raw)
        {
            lock (_gate)
            {
                // The finish timer can fire on another thread; nothing may follow `finish`.
                if (_finished)
                {
                    return;
                }

                var text = (ReadString(raw, "text") ?? string.Empty).Trim();
                var timestampedWords = new List<(string Text, double Start, double End)>();
                if (
                    raw.TryGetProperty("words", out var words)
                    && words.ValueKind == JsonValueKind.Array
                )
                {
                    foreach (var word in words.EnumerateArray())
                    {
                        if (
                            word.ValueKind == JsonValueKind.Object
                            && ReadDouble(word, "start") is { } start
                            && ReadDouble(word, "end") is { } end
                        )
                        {
                            timestampedWords.Add(
                                (ReadString(word, "text") ?? string.Empty, start, end)
                            );
                        }
                    }
                }

                var languageCode = ReadString(raw, "language_code");
                _detectedLanguage = languageCode ?? _detectedLanguage;

                // Word timing is already returned as segments, so only the per-commit language is kept for the finish
                // metadata.
                if (_includeLanguageDetection && text.Length > 0)
                {
                    _committedTranscriptsWithTimestamps.Add(
                        (JsonNode)
                            new JsonObject { ["text"] = text, ["language_code"] = languageCode }
                    );
                }

                // Normally this is paired with the preceding committed_transcript.
                // Still handle a timestamp-only server response defensively.
                var pairedWithCommit = _unpairedCommitCount > 0;
                if (pairedWithCommit)
                {
                    _unpairedCommitCount--;
                }

                if (!pairedWithCommit && text.Length > 0)
                {
                    var id = (_sessionId ?? "session") + ":" + _segmentIndex++;

                    // Entity, redacted, and edited events follow this commit too.
                    _nonEmptyCommittedEventCount++;
                    CommittedText(text);
                    _finalTexts.Add(text);
                    var part = new ModelStreamPart
                    {
                        Type = "transcript-final",
                        Id = id,
                        Text = text,
                        ProviderMetadata = SegmentIndexMetadata(raw),
                    };
                    if (_includeTimestamps)
                    {
                        part.StartSecond =
                            timestampedWords.Count > 0 ? timestampedWords[0].Start : null;
                        part.EndSecond =
                            timestampedWords.Count > 0
                                ? timestampedWords[timestampedWords.Count - 1].End
                                : null;
                    }

                    Queue.Enqueue(part);
                }

                _timestampedCommitCount++;
                if (_includeTimestamps)
                {
                    _finalSegments.AddRange(
                        timestampedWords.Select(word => new TranscriptSegment(
                            word.Text,
                            word.Start,
                            word.End
                        ))
                    );
                }

                if (
                    _endOfInput
                    && _timestampedCommitCount > _committedEventsAtEndOfInput
                    && (
                        _finalCommitEventCount is null
                        || _timestampedCommitCount >= _finalCommitEventCount
                    )
                )
                {
                    _receivedPostInputCommit = true;
                    ScheduleFinish();
                }
            }
        }

        // A property that is present and not null (`!= null`).
        private static JsonElement? ReadValue(JsonElement element, string name)
        {
            return
                element.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null
                ? value
                : null;
        }

        private static string? ReadString(JsonElement element, string name)
        {
            return
                element.TryGetProperty(name, out var value)
                && value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : null;
        }

        private static double? ReadDouble(JsonElement element, string name)
        {
            return
                element.TryGetProperty(name, out var value)
                && value.ValueKind == JsonValueKind.Number
                ? value.GetDouble()
                : null;
        }
    }
}
