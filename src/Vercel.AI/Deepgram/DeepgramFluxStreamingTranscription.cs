// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Deepgram;

/// <summary>
/// Live transcription over the turn-based Deepgram Flux <c>/v2/listen</c> WebSocket. Maps to
/// <c>deepgram-flux-streaming-transcription.ts</c>.
/// </summary>
internal static class DeepgramFluxStreamingTranscription
{
    /// <summary>
    /// Time without audio after which a keepalive is sent, ahead of the server's 60 s inactivity timeout. Maps to
    /// <c>KEEPALIVE_INTERVAL_MS</c>.
    /// </summary>
    internal static readonly TimeSpan KeepaliveInterval = TimeSpan.FromMilliseconds(30_000);

    // Flux always punctuates and transcribes filler words, so turning these off has no effect.
    private static readonly string[] AlwaysOnOptions = { "punctuate", "fillerWords" };

    private static readonly Dictionary<string, string> Mappings = new Dictionary<string, string>
    {
        ["redact"] = "redact",
        ["keyterm"] = "keyterm",
        ["mipOptOut"] = "mip_opt_out",
        ["redactUsage"] = "redact_usage",
    };

    private static readonly (string Option, string Parameter)[] StreamingMappings =
    {
        ("eotThreshold", "eot_threshold"),
        ("eagerEotThreshold", "eager_eot_threshold"),
        ("eotTimeoutMs", "eot_timeout_ms"),
    };

    /// <summary>
    /// Flux models are served only by the turn-based <c>/v2/listen</c> WebSocket; the <c>/v1/listen</c> batch and live
    /// endpoints reject them. Maps to <c>isDeepgramFluxTranscriptionModelId</c>.
    /// </summary>
    internal static bool IsDeepgramFluxTranscriptionModelId(string modelId)
    {
        return DeepgramModelCatalog.GetDeepgramTranscriptionModelEntry(modelId).Flux;
    }

    /// <summary>Maps to <c>streamDeepgramFluxTranscription</c>.</summary>
    internal static async Task<TranscriptionStreamStart> StreamAsync(
        string modelId,
        DeepgramProvider provider,
        TranscriptionStreamCall options,
        CancellationToken cancellationToken
    )
    {
        // Raw single-channel formats, so the audio duration follows from the bytes. Silence is one sample of silence
        // in the encoding.
        var format = options.InputAudioFormat.Type switch
        {
            "audio/pcm" => new InputFormat("linear16", 2, new byte[] { 0x00, 0x00 }),
            "audio/pcmu" => new InputFormat("mulaw", 1, new byte[] { 0xff }),
            "audio/pcma" => new InputFormat("alaw", 1, new byte[] { 0xd5 }),
            _ => null,
        };
        var rate = options.InputAudioFormat.Rate;
        if (
            format is null
            || rate is null
            || rate <= 0
            || rate != Math.Floor(rate.Value)
            || double.IsInfinity(rate.Value)
        )
        {
            throw new InvalidArgumentException(
                "inputAudioFormat",
                options.InputAudioFormat,
                "Deepgram streaming requires audio/pcm (16-bit little-endian), audio/pcmu, or audio/pcma and a positive integer sample rate."
            );
        }

        var warnings = new List<OperationWarning>();
        var query = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("model", modelId),
            new KeyValuePair<string, string>("encoding", format.Encoding),
            new KeyValuePair<string, string>(
                "sample_rate",
                rate.Value.ToString("0", CultureInfo.InvariantCulture)
            ),
        };
        var deepgram =
            options.ProviderOptionsElement.ValueKind == JsonValueKind.Object
            && options.ProviderOptionsElement.TryGetProperty("deepgram", out var bag)
            && bag.ValueKind == JsonValueKind.Object
                ? bag
                : (JsonElement?)null;
        string? singleLanguage = null;
        List<string>? streamingHints = null;
        if (deepgram is { } values)
        {
            DeepgramStreamingTranscription.ValidateProviderOptions(values);
            foreach (var key in DeepgramStreamingTranscription.ProviderOptionOrder)
            {
                if (
                    !values.TryGetProperty(key, out var value)
                    || value.ValueKind == JsonValueKind.Null
                )
                {
                    continue;
                }

                if (key == "language")
                {
                    singleLanguage =
                        value.ValueKind == JsonValueKind.String ? value.GetStringValue() : null;
                    continue;
                }

                if (!Mappings.TryGetValue(key, out var parameter))
                {
                    // Disabling a feature that Flux does not have needs no warning.
                    if (value.ValueKind == JsonValueKind.False && !AlwaysOnOptions.Contains(key))
                    {
                        continue;
                    }

                    warnings.Add(
                        OperationWarning.Unsupported(
                            "providerOptions.deepgram."
                                + DeepgramWarningText.SanitizeWarningText(key),
                            value.ValueKind == JsonValueKind.False
                                ? "Deepgram Flux always applies this and it cannot be turned off."
                                : "This option is not supported for Deepgram Flux streaming transcription."
                        )
                    );
                    continue;
                }

                foreach (var entry in DeepgramStreamingTranscription.QueryEntries(key, value))
                {
                    query.Add(
                        new KeyValuePair<string, string>(
                            parameter,
                            DeepgramStreamingTranscription.QueryValue(entry)
                        )
                    );
                }
            }

            if (
                values.TryGetProperty("streaming", out var streaming)
                && streaming.ValueKind == JsonValueKind.Object
            )
            {
                foreach (var property in streaming.EnumerateObject())
                {
                    if (property.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }

                    if (property.Name == "languageHints")
                    {
                        streamingHints = property
                            .Value.EnumerateArray()
                            .Select(entry => entry.GetStringValue()!)
                            .ToList();
                        continue;
                    }

                    var parameter = StreamingMappings
                        .Where(mapping => mapping.Option == property.Name)
                        .Select(mapping => mapping.Parameter)
                        .FirstOrDefault();
                    if (parameter is null)
                    {
                        if (!IsSchemaStreamingOption(property.Name))
                        {
                            continue;
                        }

                        warnings.Add(
                            OperationWarning.Unsupported(
                                "providerOptions.deepgram.streaming."
                                    + DeepgramWarningText.SanitizeWarningText(property.Name),
                                "This option is not supported for Deepgram Flux streaming transcription."
                            )
                        );
                        continue;
                    }

                    query.RemoveAll(pair => pair.Key == parameter);
                    query.Add(
                        new KeyValuePair<string, string>(
                            parameter,
                            DeepgramStreamingTranscription.QueryValue(property.Value)
                        )
                    );
                }
            }
        }

        // A single `language` acts as one hint; Flux has no `language` parameter.
        var languageHints = streamingHints
            ?? (singleLanguage is not null ? [singleLanguage] : new List<string>());
        if (languageHints.Count > 0)
        {
            if (modelId.StartsWith("flux-general-multi", StringComparison.Ordinal))
            {
                foreach (var hint in languageHints)
                {
                    query.Add(new KeyValuePair<string, string>("language_hint", hint));
                }
            }
            else
            {
                // Deepgram rejects the connection when a hint reaches another model.
                warnings.Add(
                    OperationWarning.Unsupported(
                        streamingHints is not null
                            ? "providerOptions.deepgram.streaming.languageHints"
                            : "providerOptions.deepgram.language",
                        "Language hints are only supported by flux-general-multi and were ignored for "
                            + DeepgramWarningText.SanitizeWarningText(modelId)
                            + "."
                    )
                );
            }
        }

        var url = new UriBuilder(
            WebSocketUtils.ToWebSocketUrl(ApiKeys.Combine(provider.Options.BaseUrl, "/v2/listen"))
        )
        {
            Query = string.Join(
                "&",
                query.Select(pair =>
                    DeepgramStreamingTranscription.FormEncode(pair.Key)
                    + "="
                    + DeepgramStreamingTranscription.FormEncode(pair.Value)
                )
            ),
        }.Uri;

        var auth = await DeepgramWebSocketAuth
            .ResolveDeepgramWebSocketAuthAsync(
                provider,
                options.Headers.Select(pair => new KeyValuePair<string, string?>(
                    pair.Key,
                    pair.Value
                )),
                cancellationToken
            )
            .ConfigureAwait(false);
        var timestamp = provider.Now().UtcDateTime;
        var session = new Session(
            modelId,
            options,
            timestamp,
            warnings,
            format,
            rate.Value,
            provider.FluxKeepaliveInterval
        );
        session.Start(url, auth.Protocols, auth.Headers, provider.WebSocket);
        return new TranscriptionStreamStart(
            new ModelPartStream(session.Queue, session.Cancel),
            new ProviderResponse(timestamp: timestamp, modelId: modelId),
            new ProviderRequest(url.ToString())
        );
    }

    private static bool IsSchemaStreamingOption(string name)
    {
        return name
            is "interimResults"
                or "endpointing"
                or "channels"
                or "multichannel"
                or "vadEvents"
                or "utteranceEndMs";
    }

    private sealed class InputFormat(string encoding, int bytesPerSample, byte[] silence)
    {
        public string Encoding { get; } = encoding;

        public int BytesPerSample { get; } = bytesPerSample;

        public byte[] Silence { get; } = silence;
    }

    private sealed class FluxTurn
    {
        public string Text = string.Empty;
        public double StartSecond;
        public double EndSecond;
        public List<TranscriptSegment> Words = [];
        public bool IsFinal;
        public JsonElement ProviderMetadata;
    }

    private sealed class Session
    {
        private readonly string _modelId;
        private readonly TranscriptionStreamCall _options;
        private readonly DateTime _timestamp;
        private readonly IReadOnlyList<OperationWarning> _warnings;
        private readonly InputFormat _format;
        private readonly double _rate;
        private readonly TimeSpan _keepaliveInterval;
        private readonly object _gate = new object();
        private readonly SortedDictionary<int, FluxTurn> _turns =
            new SortedDictionary<int, FluxTurn>();
        private WebSocketConnection? _connection;
        private AudioChunkReader? _reader;
        private Timer? _keepaliveTimer;
        private bool _finished;
        private bool _inputEnded;
        private long _sentBytes;
        private string? _language;

        public Session(
            string modelId,
            TranscriptionStreamCall options,
            DateTime timestamp,
            IReadOnlyList<OperationWarning> warnings,
            InputFormat format,
            double rate,
            TimeSpan? keepaliveInterval
        )
        {
            _modelId = modelId;
            _options = options;
            _timestamp = timestamp;
            _warnings = warnings;
            _format = format;
            _rate = rate;
            _keepaliveInterval = keepaliveInterval ?? KeepaliveInterval;
            _language = modelId.StartsWith("flux-general-en", StringComparison.Ordinal)
                ? "en"
                : null;
        }

        public PartQueue<ModelStreamPart> Queue { get; } = new PartQueue<ModelStreamPart>();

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
            IsFinished || _options.CancellationToken.IsCancellationRequested;

        public void Start(
            Uri url,
            IReadOnlyList<string>? protocols,
            IReadOnlyDictionary<string, string?> headers,
            WebSocketFactory? webSocket
        )
        {
            _connection = ConnectToWebSocket.Connect(
                new ConnectToWebSocketOptions
                {
                    Url = url,
                    Headers = headers,
                    Protocols = protocols,
                    WebSocket = webSocket,
                    AbortSignal = _options.CancellationToken,
                    AbortReason = _options.AbortReason,
                    OnAbort = Fail,
                    OnProcessingError = Fail,
                    OnOpen = OnOpen,
                    OnMessageText = OnMessageTextAsync,
                    OnSocketError = () =>
                        Fail(new AiSdkException("Deepgram streaming WebSocket error.")),
                    OnClose = OnClose,
                }
            );
        }

        public void Cancel()
        {
            lock (_gate)
            {
                if (_finished)
                {
                    return;
                }

                _finished = true;
            }

            Queue.Complete(null);
            Cleanup();
        }

        private void Cleanup()
        {
            AudioChunkReader? reader;
            lock (_gate)
            {
                _keepaliveTimer?.Dispose();
                _keepaliveTimer = null;
                reader = _reader;
            }

            try
            {
                if (reader is not null)
                {
                    reader.Cancel();
                }
                else
                {
                    _options.Audio.Cancel();
                }
            }
            catch (Exception)
            {
                // A model-owned stream stays with its owner.
            }

            _connection?.Close(1000);
        }

        // Upstream ends the stream and cleans up in one synchronous step, so a reader never sees the end before the
        // socket is closed. Here a reader can run on another thread, so the queue completes last.
        private void CleanupThenComplete(Exception? error)
        {
            try
            {
                Cleanup();
            }
            finally
            {
                Queue.Complete(error);
            }
        }

        private bool TryFinish()
        {
            lock (_gate)
            {
                if (_finished)
                {
                    return false;
                }

                _finished = true;
                return true;
            }
        }

        private void Fail(Exception error)
        {
            if (!TryFinish())
            {
                return;
            }

            CleanupThenComplete(error);
        }

        private void EnqueueFinal(FluxTurn turn)
        {
            turn.IsFinal = true;
            Queue.Enqueue(
                new ModelStreamPart
                {
                    Type = "transcript-final",
                    Text = turn.Text,
                    StartSecond = turn.StartSecond,
                    EndSecond = turn.EndSecond,
                    ProviderMetadata = turn.ProviderMetadata,
                }
            );
        }

        private void Finish()
        {
            if (!TryFinish())
            {
                return;
            }

            List<FluxTurn> orderedTurns;
            long sentBytes;
            lock (_gate)
            {
                orderedTurns = _turns.Values.ToList();
                sentBytes = _sentBytes;
            }

            // `CloseStream` does not finalize the active turn: no `EndOfTurn` follows, so its latest transcript is the
            // final one.
            foreach (var turn in orderedTurns)
            {
                if (!turn.IsFinal && turn.Text.Length > 0)
                {
                    EnqueueFinal(turn);
                }
            }

            Queue.Enqueue(
                new ModelStreamPart
                {
                    Type = "finish",
                    Text = string.Join(
                        " ",
                        orderedTurns.Select(turn => turn.Text).Where(text => text.Length > 0)
                    ),
                    Segments = orderedTurns.SelectMany(turn => turn.Words).ToList(),
                    Language = _language,
                    // Flux reports no audio duration or usage summary.
                    DurationInSeconds = sentBytes / (_rate * _format.BytesPerSample),
                }
            );
            CleanupThenComplete(null);
        }

        // Flux closes a connection that receives no audio for 60 s. Only audio or a WebSocket ping resets that timer
        // (`Configure` does not), and native WebSockets cannot send pings, so one sample of silence keeps the
        // connection open while the audio producer is paused, e.g. a muted microphone. It is not counted as sent
        // audio.
        private void ScheduleKeepalive(IWebSocketLike socket)
        {
            lock (_gate)
            {
                _keepaliveTimer?.Dispose();
                _keepaliveTimer = null;
                if (_finished || _inputEnded)
                {
                    return;
                }

                _keepaliveTimer = new Timer(
                    _ => SendKeepalive(socket),
                    null,
                    _keepaliveInterval,
                    Timeout.InfiniteTimeSpan
                );
            }
        }

        private void SendKeepalive(IWebSocketLike socket)
        {
            try
            {
                // The check and the send share the gate, so no silence follows `CloseStream`.
                lock (_gate)
                {
                    if (IsFinishedOrCancelled || _inputEnded)
                    {
                        return;
                    }

                    socket.Send(_format.Silence);
                }

                ScheduleKeepalive(socket);
            }
            catch (Exception error)
            {
                Fail(error);
            }
        }

        private void OnOpen(IWebSocketLike socket)
        {
            Queue.Enqueue(new ModelStreamPart { Type = "stream-start", Warnings = _warnings });
            ScheduleKeepalive(socket);
            _ = WebSocketUtils.FailOnSendErrorAsync(
                SendAudioAsync(socket),
                Fail,
                _options.CancellationToken
            );
        }

        private async Task SendAudioAsync(IWebSocketLike socket)
        {
            var reader = _options.Audio.GetReader();
            lock (_gate)
            {
                _reader = reader;
            }

            try
            {
                while (true)
                {
                    if (IsFinishedOrCancelled)
                    {
                        break;
                    }

                    var bytes = await reader
                        .ReadAsync(_options.CancellationToken)
                        .ConfigureAwait(false);
                    if (bytes is null || IsFinishedOrCancelled)
                    {
                        break;
                    }

                    if (bytes.Length == 0)
                    {
                        continue;
                    }

                    socket.Send(bytes);
                    lock (_gate)
                    {
                        _sentBytes += bytes.Length;
                    }

                    ScheduleKeepalive(socket);
                    await WebSocketUtils
                        .WaitForWebSocketBufferDrainAsync(
                            socket,
                            cancellationToken: _options.CancellationToken
                        )
                        .ConfigureAwait(false);
                }
            }
            finally
            {
                reader.ReleaseLock();
                lock (_gate)
                {
                    _reader = null;
                }
            }

            var ended = false;
            lock (_gate)
            {
                if (!IsFinishedOrCancelled)
                {
                    _inputEnded = true;
                    _keepaliveTimer?.Dispose();
                    _keepaliveTimer = null;
                    ended = true;
                }
            }

            if (ended)
            {
                socket.Send("{\"type\":\"CloseStream\"}");
            }
        }

        private Task OnMessageTextAsync(string text)
        {
            if (IsFinished)
            {
                return Task.CompletedTask;
            }

            JsonDocument parsed;
            try
            {
                parsed = SecureJson.ParseDocument(text);
            }
            catch (JsonException error)
            {
                throw new JsonParseException(text, error);
            }

            using var document = parsed;
            var root = document.RootElement;
            if (
                root.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("type", out var typeElement)
                || typeElement.ValueKind != JsonValueKind.String
            )
            {
                throw new AiSdkException("Deepgram streaming event is missing a type.");
            }

            if (_options.IncludeRawChunks == true)
            {
                Queue.Enqueue(new ModelStreamPart { Type = "raw", Raw = root.Clone() });
            }

            switch (typeElement.GetStringValue())
            {
                case "Error":
                    Fail(
                        new AiSdkException(
                            ReadString(root, "description")
                                ?? ReadString(root, "code")
                                ?? "Deepgram Flux streaming transcription failed."
                        )
                    );
                    break;
                case "Connected":
                    Queue.Enqueue(
                        new ModelStreamPart
                        {
                            Type = "response-metadata",
                            Timestamp = _timestamp,
                            ModelId = _modelId,
                            Body = root.Clone(),
                        }
                    );
                    break;
                case "TurnInfo":
                    HandleTurnInfo(root);
                    break;
            }

            return Task.CompletedTask;
        }

        private void HandleTurnInfo(JsonElement root)
        {
            var eventName = ReadString(root, "event")
                ?? throw new AiSdkException("Deepgram TurnInfo event is missing an event.");
            var turnIndex = ReadNumber(root, "turn_index")
                ?? throw new AiSdkException("Deepgram TurnInfo event is missing a turn_index.");
            var startSecond = ReadNumber(root, "audio_window_start")
                ?? throw new AiSdkException(
                    "Deepgram TurnInfo event is missing an audio_window_start."
                );
            var endSecond = ReadNumber(root, "audio_window_end")
                ?? throw new AiSdkException(
                    "Deepgram TurnInfo event is missing an audio_window_end."
                );
            var transcript = ReadString(root, "transcript")
                ?? throw new AiSdkException("Deepgram TurnInfo event is missing a transcript.");
            List<string>? languages = null;
            if (
                root.TryGetProperty("languages", out var languageList)
                && languageList.ValueKind == JsonValueKind.Array
            )
            {
                languages = languageList
                    .EnumerateArray()
                    .Where(entry => entry.ValueKind == JsonValueKind.String)
                    .Select(entry => entry.GetStringValue()!)
                    .ToList();
            }

            var words = new List<TranscriptSegment>();
            if (
                root.TryGetProperty("words", out var wordList)
                && wordList.ValueKind == JsonValueKind.Array
            )
            {
                foreach (var word in wordList.EnumerateArray())
                {
                    var start = ReadNumber(word, "start");
                    var end = ReadNumber(word, "end");
                    if (start is not null && end is not null)
                    {
                        words.Add(
                            new TranscriptSegment(
                                ReadString(word, "word") ?? string.Empty,
                                start.Value,
                                end.Value
                            )
                        );
                    }
                }
            }

            var metadata = new Dictionary<string, object>
            {
                ["event"] = eventName,
                ["turnIndex"] = turnIndex,
            };
            if (ReadNumber(root, "end_of_turn_confidence") is { } confidence)
            {
                metadata["endOfTurnConfidence"] = confidence;
            }

            if (ReadString(root, "trigger") is { } trigger)
            {
                metadata["trigger"] = trigger;
            }

            if (languages is not null)
            {
                metadata["languages"] = languages;
            }

            var turn = new FluxTurn
            {
                Text = transcript,
                StartSecond = startSecond,
                EndSecond = endSecond,
                Words = words,
                ProviderMetadata = JsonStrings.SerializeToElement(
                    new Dictionary<string, object> { ["deepgram"] = metadata }
                ),
            };
            lock (_gate)
            {
                _language = languages is { Count: > 0 } ? languages[0] : _language;
                _turns[(int)turnIndex] = turn;
            }

            if (eventName == "EndOfTurn")
            {
                EnqueueFinal(turn);
            }
            else
            {
                Queue.Enqueue(
                    new ModelStreamPart
                    {
                        Type = "transcript-partial",
                        Text = turn.Text,
                        StartSecond = turn.StartSecond,
                        DurationInSeconds = turn.EndSecond - turn.StartSecond,
                        ProviderMetadata = turn.ProviderMetadata,
                    }
                );
            }
        }

        private void OnClose(int? code, string? reason)
        {
            bool ended;
            lock (_gate)
            {
                if (_finished)
                {
                    return;
                }

                ended = _inputEnded;
            }

            // After `CloseStream`, Flux closes the socket without a status code (1005) and sends no closing summary
            // message.
            if (!ended || (code != null && code != 1000 && code != 1005))
            {
                Fail(
                    new AiSdkException(
                        "Deepgram streaming connection closed unexpectedly"
                            + (
                                code != null
                                    ? " (" + code.Value.ToString(CultureInfo.InvariantCulture) + ")"
                                    : string.Empty
                            )
                            + (string.IsNullOrEmpty(reason) ? "." : ": " + reason)
                    )
                );
            }
            else
            {
                Finish();
            }
        }

        private static string? ReadString(JsonElement element, string name)
        {
            return
                element.ValueKind == JsonValueKind.Object
                && element.TryGetProperty(name, out var value)
                && value.ValueKind == JsonValueKind.String
                ? value.GetStringValue()
                : null;
        }

        private static double? ReadNumber(JsonElement element, string name)
        {
            return
                element.ValueKind == JsonValueKind.Object
                && element.TryGetProperty(name, out var value)
                && value.ValueKind == JsonValueKind.Number
                ? value.GetDouble()
                : (double?)null;
        }
    }
}
