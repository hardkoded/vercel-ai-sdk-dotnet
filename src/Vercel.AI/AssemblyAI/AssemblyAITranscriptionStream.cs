// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.AssemblyAI;

/// <summary>Audio format of an AssemblyAI streaming session. Maps to <c>AssemblyAIStreamingAudioFormat</c>.</summary>
internal sealed class AssemblyAIStreamingAudioFormat
{
    public string Encoding { get; init; } = string.Empty;

    public int SampleRate { get; init; }

    public int BytesPerSample { get; init; }

    public byte SilenceByte { get; init; }
}

/// <summary>Live transcription over the AssemblyAI <c>/v3/ws</c> WebSocket. Maps to <c>assemblyai-transcription-stream.ts</c>.</summary>
internal static class AssemblyAITranscriptionStream
{
    // AssemblyAI accepts any integer sample rate from 8000 to 96000 Hz.
    private const int MinSampleRate = 8000;
    private const int MaxSampleRate = 96_000;

    // AssemblyAI rejects binary audio messages shorter than 20 ms or longer than 1000 ms, and recommends 50-100 ms per
    // message for turn latency.
    private const double MinChunkSeconds = 0.02;
    private const double MaxChunkSeconds = 0.1;

    private const int WebSocketOpen = 1;

    private const string TerminateMessage = "{\"type\":\"Terminate\"}";

    /// <summary>Maps to <c>getAssemblyAIStreamingAudioFormat</c>.</summary>
    internal static AssemblyAIStreamingAudioFormat GetAssemblyAIStreamingAudioFormat(
        AudioFormat inputAudioFormat
    )
    {
        var type = inputAudioFormat.Type.ToLowerInvariant();
        var isMulaw = type == "audio/pcmu";
        var rate = inputAudioFormat.Rate ?? (isMulaw ? 8000 : 16_000);

        if (
            (type != "audio/pcm" && !isMulaw)
            || double.IsNaN(rate)
            || double.IsInfinity(rate)
            || rate != Math.Floor(rate)
            || rate < MinSampleRate
            || rate > MaxSampleRate
        )
        {
            throw new InvalidArgumentException(
                "inputAudioFormat",
                inputAudioFormat,
                "AssemblyAI streaming transcription supports audio/pcm (16-bit little-endian) and audio/pcmu at integer sample rates from 8000 to 96000 Hz"
            );
        }

        return isMulaw
            ? new AssemblyAIStreamingAudioFormat
            {
                Encoding = "pcm_mulaw",
                SampleRate = (int)rate,
                BytesPerSample = 1,
                SilenceByte = 0xff,
            }
            : new AssemblyAIStreamingAudioFormat
            {
                Encoding = "pcm_s16le",
                SampleRate = (int)rate,
                BytesPerSample = 2,
                SilenceByte = 0,
            };
    }

    /// <summary>Maps to <c>buildAssemblyAIStreamingUrl</c>.</summary>
    internal static Uri BuildAssemblyAIStreamingUrl(
        string baseUrl,
        string modelId,
        AssemblyAIStreamingAudioFormat audioFormat,
        AssemblyAIStreamingOptions? streamingOptions
    )
    {
        var query = new List<KeyValuePair<string, string>>
        {
            new("speech_model", modelId),
            new("encoding", audioFormat.Encoding),
            new("sample_rate", audioFormat.SampleRate.ToString(CultureInfo.InvariantCulture)),
        };

        // List parameters are JSON-encoded strings on the query.
        Add(query, "agent_context", streamingOptions?.AgentContext);
        Add(query, "domain", streamingOptions?.Domain);
        Add(query, "filter_profanity", Bool(streamingOptions?.FilterProfanity));
        Add(query, "inactivity_timeout", Number(streamingOptions?.InactivityTimeout));
        Add(query, "include_partial_turns", Bool(streamingOptions?.IncludePartialTurns));
        Add(query, "interruption_delay", Number(streamingOptions?.InterruptionDelay));
        Add(query, "keyterms_prompt", ToJsonParameter(streamingOptions?.KeytermsPrompt));
        Add(query, "language_codes", ToJsonParameter(streamingOptions?.LanguageCodes));
        Add(query, "language_detection", Bool(streamingOptions?.LanguageDetection));
        Add(query, "max_speakers", Number(streamingOptions?.MaxSpeakers));
        Add(query, "max_turn_silence", Number(streamingOptions?.MaxTurnSilence));
        Add(query, "min_turn_silence", Number(streamingOptions?.MinTurnSilence));
        Add(query, "mode", streamingOptions?.Mode);
        Add(query, "previous_context_n_turns", Number(streamingOptions?.PreviousContextNTurns));
        Add(query, "prompt", streamingOptions?.Prompt);
        Add(query, "redact_pii", Bool(streamingOptions?.RedactPii));
        Add(query, "redact_pii_policies", ToJsonParameter(streamingOptions?.RedactPiiPolicies));
        Add(query, "redact_pii_sub", streamingOptions?.RedactPiiSub);
        Add(query, "speaker_labels", Bool(streamingOptions?.SpeakerLabels));
        Add(query, "vad_threshold", Number(streamingOptions?.VadThreshold));
        Add(query, "voice_focus", streamingOptions?.VoiceFocus);
        Add(query, "voice_focus_threshold", Number(streamingOptions?.VoiceFocusThreshold));

        return new UriBuilder(baseUrl)
        {
            Query = string.Join(
                "&",
                query.Select(pair =>
                    Uri.EscapeDataString(pair.Key) + "=" + Uri.EscapeDataString(pair.Value)
                )
            ),
        }.Uri;
    }

    /// <summary>Maps to <c>createAssemblyAIStreamingTranscriptionStream</c>.</summary>
    internal static TranscriptionStreamStart CreateAssemblyAIStreamingTranscriptionStream(
        TranscriptionStreamCall options,
        AssemblyAIStreamingAudioFormat audioFormat,
        IReadOnlyDictionary<string, string?> headers,
        Uri url,
        IReadOnlyList<OperationWarning> warnings,
        WebSocketFactory? webSocket,
        ProviderResponse response
    )
    {
        var session = new Session(options, audioFormat, warnings);
        session.Start(url, headers, webSocket);
        return new TranscriptionStreamStart(
            new ModelPartStream(session.Queue, session.Cancel),
            response,
            new ProviderRequest(url.ToString())
        );
    }

    private static void Add(List<KeyValuePair<string, string>> query, string key, string? value)
    {
        if (value is not null)
        {
            query.Add(new KeyValuePair<string, string>(key, value));
        }
    }

    private static string? Bool(bool? value)
    {
        return value is { } flag ? (flag ? "true" : "false") : null;
    }

    private static string? Number(int? value)
    {
        return value?.ToString(CultureInfo.InvariantCulture);
    }

    private static string? Number(double? value)
    {
        return value?.ToString("R", CultureInfo.InvariantCulture);
    }

    private static string? ToJsonParameter(IReadOnlyList<string>? value)
    {
        return value is null ? null : JsonSerializer.Serialize(value);
    }

    private sealed class Session
    {
        private readonly TranscriptionStreamCall _options;
        private readonly AssemblyAIStreamingAudioFormat _audioFormat;
        private readonly IReadOnlyList<OperationWarning> _warnings;
        private readonly int _minChunkBytes;
        private readonly int _maxChunkBytes;
        private readonly object _gate = new object();
        private readonly HashSet<int> _finalizedTurns = new HashSet<int>();
        private readonly List<string> _finalTexts = new List<string>();
        private readonly List<TranscriptSegment> _segments = new List<TranscriptSegment>();
        private WebSocketConnection? _connection;
        private AudioChunkReader? _reader;
        private bool _finished;
        private bool _audioStarted;
        private bool _sessionEnded;
        private long _audioBytesSent;
        private string? _language;
        private string? _sessionId;

        public Session(
            TranscriptionStreamCall options,
            AssemblyAIStreamingAudioFormat audioFormat,
            IReadOnlyList<OperationWarning> warnings
        )
        {
            _options = options;
            _audioFormat = audioFormat;
            _warnings = warnings;
            _minChunkBytes =
                (int)Math.Ceiling(audioFormat.SampleRate * MinChunkSeconds)
                * audioFormat.BytesPerSample;
            _maxChunkBytes =
                (int)Math.Floor(audioFormat.SampleRate * MaxChunkSeconds)
                * audioFormat.BytesPerSample;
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
            IReadOnlyDictionary<string, string?> headers,
            WebSocketFactory? webSocket
        )
        {
            var connection = ConnectToWebSocket.Connect(
                new ConnectToWebSocketOptions
                {
                    Url = url,
                    Headers = headers,
                    WebSocket = webSocket,
                    AbortSignal = _options.CancellationToken,
                    AbortReason = _options.AbortReason,
                    OnAbort = FinishWithError,
                    OnClose = OnClose,
                    OnMessageText = OnMessageTextAsync,
                    OnProcessingError = FinishWithError,
                    OnSocketError = () =>
                        FinishWithError(
                            new AiSdkException(
                                "AssemblyAI streaming transcription WebSocket error."
                            )
                        ),
                }
            );
            bool finished;
            lock (_gate)
            {
                _connection = connection;
                finished = _finished;
            }

            // The session can end before Connect returns, when cleanup has no connection to close yet.
            if (finished)
            {
                connection.Close(null);
            }
        }

        public void Cancel()
        {
            if (!TryFinish())
            {
                return;
            }

            Queue.Complete(null);
            Cleanup();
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

        // AssemblyAI keeps a session that was not explicitly terminated open, so a session the server has not ended
        // gets a best-effort `Terminate` before the socket closes (cancel, abort, or a local error).
        private void TerminateSession()
        {
            var socket = _connection?.Socket;
            lock (_gate)
            {
                if (_sessionEnded || !_audioStarted || socket?.ReadyState != WebSocketOpen)
                {
                    return;
                }

                _sessionEnded = true;
            }

            try
            {
                socket.Send(TerminateMessage);
            }
            catch (Exception)
            {
                // The socket is closing.
            }
        }

        private void Cleanup()
        {
            AudioChunkReader? reader;
            lock (_gate)
            {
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

            TerminateSession();
            _connection?.Close(1000);
        }

        private void FinishWithError(Exception error)
        {
            if (!TryFinish())
            {
                return;
            }

            Queue.Complete(error);
            Cleanup();
        }

        private void Finish(JsonElement? usage)
        {
            if (!TryFinish())
            {
                return;
            }

            Queue.Enqueue(
                new ModelStreamPart
                {
                    Type = "finish",
                    Text = string.Join(" ", _finalTexts),
                    Segments = _segments.ToList(),
                    Language = _language,
                    // Exact duration of the audio sent, excluding silence padding; AssemblyAI reports whole seconds in
                    // `usage`.
                    DurationInSeconds =
                        (double)Interlocked.Read(ref _audioBytesSent)
                        / (_audioFormat.SampleRate * _audioFormat.BytesPerSample),
                    UsageValue = usage,
                }
            );
            Queue.Complete(null);
            Cleanup();
        }

        private void OnClose(int? code, string? reason)
        {
            FinishWithError(
                new AiSdkException(
                    "AssemblyAI streaming transcription closed before the session terminated"
                        + (
                            code != null
                                ? " (code "
                                    + code.Value.ToString(CultureInfo.InvariantCulture)
                                    + (string.IsNullOrEmpty(reason) ? string.Empty : ": " + reason)
                                    + ")"
                                : string.Empty
                        )
                )
            );
        }

        // Each binary message must carry 20-100 ms of audio, so client chunks are regrouped on sample boundaries. A
        // final remainder shorter than 20 ms is padded with silence.
        private async Task SendAudioAsync(IWebSocketLike socket)
        {
            var reader = _options.Audio.GetReader();
            lock (_gate)
            {
                _reader = reader;
            }

            var pending = Array.Empty<byte>();
            try
            {
                while (true)
                {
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

                    var combined = new byte[pending.Length + bytes.Length];
                    Buffer.BlockCopy(pending, 0, combined, 0, pending.Length);
                    Buffer.BlockCopy(bytes, 0, combined, pending.Length, bytes.Length);
                    pending = combined;
                    while (pending.Length >= _minChunkBytes)
                    {
                        if (IsFinishedOrCancelled)
                        {
                            return;
                        }

                        var size = Math.Min(pending.Length, _maxChunkBytes);
                        var alignedSize = size - (size % _audioFormat.BytesPerSample);
                        var chunk = new byte[alignedSize];
                        Buffer.BlockCopy(pending, 0, chunk, 0, alignedSize);
                        await SendAsync(socket, chunk, alignedSize).ConfigureAwait(false);
                        var rest = new byte[pending.Length - alignedSize];
                        Buffer.BlockCopy(pending, alignedSize, rest, 0, rest.Length);
                        pending = rest;
                    }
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

            if (IsFinishedOrCancelled)
            {
                return;
            }

            if (pending.Length > 0)
            {
                var padded = new byte[_minChunkBytes];
                if (_audioFormat.SilenceByte != 0)
                {
                    for (var index = 0; index < padded.Length; index++)
                    {
                        padded[index] = _audioFormat.SilenceByte;
                    }
                }

                Buffer.BlockCopy(pending, 0, padded, 0, Math.Min(pending.Length, padded.Length));
                await SendAsync(socket, padded, pending.Length).ConfigureAwait(false);
            }

            if (IsFinishedOrCancelled)
            {
                return;
            }

            lock (_gate)
            {
                _sessionEnded = true;
            }

            socket.Send(TerminateMessage);
        }

        private async Task SendAsync(IWebSocketLike socket, byte[] bytes, int audioBytes)
        {
            socket.Send(bytes);
            Interlocked.Add(ref _audioBytesSent, audioBytes);
            await WebSocketUtils.WaitForWebSocketBufferDrainAsync(socket).ConfigureAwait(false);
        }

        private Task OnMessageTextAsync(string text)
        {
            JsonDocument document;
            try
            {
                document = JsonStrings.ParseDocument(text);
            }
            catch (JsonException)
            {
                // Upstream ignores frames that are not JSON.
                return Task.CompletedTask;
            }

            using (document)
            {
                HandleEvent(document.RootElement);
            }

            return Task.CompletedTask;
        }

        private void HandleEvent(JsonElement root)
        {
            if (root.ValueKind != JsonValueKind.Object)
            {
                return;
            }

            if (_options.IncludeRawChunks == true)
            {
                Queue.Enqueue(new ModelStreamPart { Type = "raw", Raw = root.Clone() });
            }

            switch (ReadString(root, "type"))
            {
                case "Begin":
                    HandleBegin(root);
                    break;
                case "Turn":
                    HandleTurn(root);
                    break;
                case "Termination":
                    HandleTermination(root);
                    break;
                case "Error":
                    HandleError(root);
                    break;
            }
        }

        private void HandleBegin(JsonElement root)
        {
            lock (_gate)
            {
                if (_audioStarted)
                {
                    return;
                }

                _audioStarted = true;
                _sessionId = ReadString(root, "id");
            }

            Queue.Enqueue(new ModelStreamPart { Type = "stream-start", Warnings = _warnings });
            var socket = _connection?.Socket;
            if (socket is null)
            {
                FinishWithError(new AiSdkException("WebSocket is not connected."));
                return;
            }

            _ = WebSocketUtils.FailOnSendErrorAsync(
                SendAudioAsync(socket),
                FinishWithError,
                _options.CancellationToken
            );
        }

        private void HandleTurn(JsonElement root)
        {
            var turnOrder = ReadInt(root, "turn_order") ?? 0;
            var id =
                (_sessionId ?? "session") + ":" + turnOrder.ToString(CultureInfo.InvariantCulture);
            var transcript = (ReadString(root, "transcript") ?? string.Empty).Trim();

            if (
                !(
                    root.TryGetProperty("end_of_turn", out var end)
                    && end.ValueKind == JsonValueKind.True
                )
            )
            {
                Queue.Enqueue(
                    new ModelStreamPart
                    {
                        Type = "transcript-partial",
                        Id = id,
                        Text = transcript,
                    }
                );
                return;
            }

            if (!_finalizedTurns.Add(turnOrder))
            {
                return;
            }

            _language = ReadString(root, "language_code") ?? _language;
            if (transcript.Length == 0)
            {
                return;
            }

            // Word timings are in milliseconds.
            var words = new List<(string Text, double Start, double End)>();
            if (
                root.TryGetProperty("words", out var wordList)
                && wordList.ValueKind == JsonValueKind.Array
            )
            {
                foreach (var word in wordList.EnumerateArray())
                {
                    if (
                        word.ValueKind == JsonValueKind.Object
                        && word.TryGetProperty("start", out var start)
                        && start.ValueKind == JsonValueKind.Number
                        && word.TryGetProperty("end", out var endTime)
                        && endTime.ValueKind == JsonValueKind.Number
                    )
                    {
                        words.Add(
                            (
                                ReadString(word, "text") ?? string.Empty,
                                start.GetDouble(),
                                endTime.GetDouble()
                            )
                        );
                    }
                }
            }

            _finalTexts.Add(transcript);
            _segments.AddRange(
                words.Select(word => new TranscriptSegment(
                    word.Text,
                    word.Start / 1000,
                    word.End / 1000
                ))
            );
            var part = new ModelStreamPart
            {
                Type = "transcript-final",
                Id = id,
                Text = transcript,
            };
            if (words.Count > 0)
            {
                part.StartSecond = words[0].Start / 1000;
                part.EndSecond = words[words.Count - 1].End / 1000;
            }

            if (ReadString(root, "speaker_label") is { } speakerLabel)
            {
                part.ProviderMetadata = JsonSerializer.SerializeToElement(
                    new Dictionary<string, object>
                    {
                        ["assemblyai"] = new Dictionary<string, object>
                        {
                            ["speakerLabel"] = speakerLabel,
                        },
                    }
                );
            }

            Queue.Enqueue(part);
        }

        private void HandleTermination(JsonElement root)
        {
            lock (_gate)
            {
                _sessionEnded = true;
            }

            // AssemblyAI reports the session duration (time the WebSocket was open) separately from the audio
            // duration.
            var usage = new Dictionary<string, double>();
            if (ReadNumber(root, "audio_duration_seconds") is { } audio)
            {
                usage["audio_duration_seconds"] = audio;
            }

            if (ReadNumber(root, "session_duration_seconds") is { } session)
            {
                usage["session_duration_seconds"] = session;
            }

            Finish(usage.Count > 0 ? JsonSerializer.SerializeToElement(usage) : null);
        }

        private void HandleError(JsonElement root)
        {
            lock (_gate)
            {
                _sessionEnded = true;
            }

            var code = ReadInt(root, "error_code");
            var error = ReadString(root, "error");

            // `inactivityTimeout` elapsing ends the session with this error instead of `Termination`; the finalized
            // turns are kept. A turn still in progress has no final transcript and is dropped.
            if (
                code == 3006
                && error is not null
                && error.IndexOf("inactivity", StringComparison.OrdinalIgnoreCase) >= 0
            )
            {
                Finish(null);
                return;
            }

            FinishWithError(
                new AiSdkException(
                    "AssemblyAI streaming transcription error"
                        + (
                            code != null
                                ? " (code "
                                    + code.Value.ToString(CultureInfo.InvariantCulture)
                                    + ")"
                                : string.Empty
                        )
                        + ": "
                        + (error ?? "unknown error")
                )
            );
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

        private static int? ReadInt(JsonElement element, string name)
        {
            return ReadNumber(element, name) is { } number ? (int)number : (int?)null;
        }
    }
}
