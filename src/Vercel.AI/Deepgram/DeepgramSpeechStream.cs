// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Deepgram;

/// <summary>
/// Streams speech for streamed text input, choosing the WebSocket by model. Maps to <c>deepgram-speech-stream.ts</c>.
/// </summary>
/// <remarks>
/// Flux TTS uses the turn-based <c>/v2/speak</c> WebSocket: text parts are forwarded as they arrive, the end of the text
/// ends the turn, and raw audio frames are emitted until the server reports the session totals. Aura uses the
/// <c>/v1/speak</c> WebSocket: text parts are sent as <c>Speak</c> messages, the end of the text sends <c>Flush</c>,
/// <c>Close</c> follows the server's <c>Flushed</c>, and the stream finishes when the server then closes. The server
/// reports no character count, so usage is the count of the text sent.
/// </remarks>
internal static class DeepgramSpeechStream
{
    /// <summary>
    /// Time of send inactivity after which a keepalive is sent, ahead of the Flux server's 60 s inactivity timeout. The
    /// Aura socket has no such timeout and no keepalive message, so Aura sessions send none. Maps to
    /// <c>KEEPALIVE_INTERVAL_MS</c>.
    /// </summary>
    internal static readonly TimeSpan KeepaliveInterval = TimeSpan.FromMilliseconds(30_000);

    /// <summary>
    /// Bytes of audio the stream may queue ahead of the consumer before it stops submitting more text. Text that has
    /// already been sent cannot be recalled, so a stalled consumer still retains the audio the server synthesizes for it.
    /// Retained audio is therefore bounded by this budget plus the audio of the text submitted before the queue filled.
    /// 1 MiB is roughly 21 s of 24 kHz 16-bit PCM. Maps to <c>AUDIO_BACKPRESSURE_BUDGET_BYTES</c>.
    /// </summary>
    internal const long AudioBackpressureBudgetBytes = 1024 * 1024;

    // The /v2/speak WebSocket emits raw (non-containerized) audio only.
    private static readonly Dictionary<string, OutputFormat> FluxOutputFormats = new Dictionary<
        string,
        OutputFormat
    >(StringComparer.Ordinal)
    {
        ["audio/pcm"] = new OutputFormat(
            "linear16",
            new[] { 8000, 16000, 24000, 32000, 44100, 48000 },
            24000
        ),
        ["audio/pcmu"] = new OutputFormat("mulaw", new[] { 8000, 16000 }, 8000),
        ["audio/pcma"] = new OutputFormat("alaw", new[] { 8000, 16000 }, 8000),
    };

    // The Aura /v1/speak WebSocket emits raw linear16, mulaw, or alaw audio, and has no 44.1 kHz rate.
    private static readonly Dictionary<string, OutputFormat> AuraOutputFormats = new Dictionary<
        string,
        OutputFormat
    >(StringComparer.Ordinal)
    {
        ["audio/pcm"] = new OutputFormat(
            "linear16",
            new[] { 8000, 16000, 24000, 32000, 48000 },
            24000
        ),
        ["audio/pcmu"] = new OutputFormat("mulaw", new[] { 8000, 16000 }, 8000),
        ["audio/pcma"] = new OutputFormat("alaw", new[] { 8000, 16000 }, 8000),
    };

    // The model list of Deepgram's `/v1/speak` socket: Aura-1 `aura-<voice>-en` and Aura-2 `aura-2-<voice>-<language>`,
    // lower case. Checked against the ID that is dialed, so the family IDs are checked after composition.
    private static readonly Regex AuraVoiceModelId = new Regex(
        @"^aura-(?:2-)?[a-z]+-[a-z]{2}\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    // The voice segment of `<family>-<voice>-<language>`, for the families `flux`, `aura-2`, and `aura`.
    private static readonly Regex Family = new Regex(
        @"^(flux|aura-2|aura)-",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    /// <summary>Maps to <c>streamDeepgramSpeech</c>.</summary>
    internal static async Task<SpeechModelStreamResult> StreamDeepgramSpeechAsync(
        string modelId,
        DeepgramProvider provider,
        SpeechModelStreamCall options,
        CancellationToken cancellationToken
    )
    {
        var flux = DeepgramSpeechModelId.IsDeepgramFluxSpeechModelId(modelId);
        var deepgram =
            options.ProviderOptionsElement.ValueKind == JsonValueKind.Object
            && options.ProviderOptionsElement.TryGetProperty("deepgram", out var bag)
            && bag.ValueKind == JsonValueKind.Object
                ? bag
                : (JsonElement?)null;
        if (deepgram is { } speechOptions)
        {
            DeepgramSpeechModelOptions.ValidateProviderOptions(speechOptions);
        }

        if (Child(deepgram, "callback") is { } callback)
        {
            throw new InvalidArgumentException(
                "providerOptions.deepgram.callback",
                callback.ValueKind == JsonValueKind.String
                    ? callback.GetString()
                    : callback.ToString(),
                "Deepgram streaming speech delivers audio over the WebSocket, so `providerOptions.deepgram.callback` is not supported."
            );
        }

        var composeWarnings = new List<ModelWarning>();
        var upstreamModelId = DeepgramSpeechModelId.ComposeDeepgramSpeechModelId(
            modelId,
            options.Voice,
            options.Language,
            composeWarnings
        );
        var warnings = new List<OperationWarning>();
        foreach (var warning in composeWarnings)
        {
            warnings.Add(ToOperationWarning(warning));
        }

        if (!flux && !AuraVoiceModelId.IsMatch(upstreamModelId))
        {
            throw new UnsupportedFunctionalityException(
                "streaming speech with " + modelId,
                "Deepgram streaming speech requires a Flux TTS or Aura voice (e.g. 'flux' or 'aura-2' with a voice); \""
                    + upstreamModelId
                    + "\" is not one. Use generateSpeech instead."
            );
        }

        foreach (
            var warning in new[]
            {
                DeepgramSpeechModelId.GetIgnoredVoiceWarning(
                    modelId,
                    upstreamModelId,
                    options.Voice
                ),
                DeepgramSpeechModelId.GetIgnoredLanguageWarning(
                    modelId,
                    upstreamModelId,
                    options.Language
                ),
            }
        )
        {
            if (warning is not null)
            {
                warnings.Add(ToOperationWarning(warning));
            }
        }

        var outputType = options.OutputFormat?.Type ?? "audio/pcm";
        var formats = flux ? FluxOutputFormats : AuraOutputFormats;
        formats.TryGetValue(outputType, out var output);
        var rate = options.OutputFormat?.Rate ?? output?.DefaultRate;
        if (output is null || rate is null || Array.IndexOf(output.Rates, rate.Value) < 0)
        {
            throw new InvalidArgumentException(
                "outputFormat",
                options.OutputFormat,
                flux
                    ? "Deepgram streaming speech emits raw audio only: audio/pcm (16-bit little-endian at 8000, 16000, 24000, 32000, 44100, or 48000 Hz), audio/pcmu, or audio/pcma (8000 or 16000 Hz)."
                    : "Deepgram streaming speech emits raw audio only: audio/pcm (16-bit little-endian at 8000, 16000, 24000, 32000, or 48000 Hz for Aura), audio/pcmu, or audio/pcma (8000 or 16000 Hz)."
            );
        }

        var audioFormat = new SpeechAudioFormat(outputType, rate.Value);

        // The socket rejects the batch-only media and callback parameters.
        foreach (
            var key in new[] { "encoding", "container", "sampleRate", "bitRate", "callbackMethod" }
        )
        {
            if (Child(deepgram, key) is not null)
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "providerOptions.deepgram." + key,
                        "This option is not supported for Deepgram streaming speech. The audio format is selected with `outputFormat`."
                    )
                );
            }
        }

        if (!string.IsNullOrEmpty(options.Instructions))
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "instructions",
                    "Deepgram TTS does not support instructions. Instructions parameter was ignored."
                )
            );
        }

        var query = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("model", upstreamModelId),
            new KeyValuePair<string, string>("encoding", output.Encoding),
            new KeyValuePair<string, string>(
                "sample_rate",
                rate.Value.ToString(CultureInfo.InvariantCulture)
            ),
        };
        if (options.Speed is { } speed)
        {
            query.Add(
                new KeyValuePair<string, string>(
                    "speed",
                    speed.ToString("R", CultureInfo.InvariantCulture)
                )
            );
        }

        if (Child(deepgram, "expressivity") is { } expressivity)
        {
            if (flux)
            {
                query.Add(
                    new KeyValuePair<string, string>(
                        "expressivity",
                        DeepgramStreamingTranscription.QueryValue(expressivity)
                    )
                );
            }
            else
            {
                // As on the batch path: the option is a Flux feature, not an error.
                warnings.Add(
                    OperationWarning.Unsupported(
                        "providerOptions.deepgram.expressivity",
                        "Expressivity is only supported by Flux TTS models and was ignored for \""
                            + DeepgramWarningText.SanitizeWarningText(modelId)
                            + "\"."
                    )
                );
            }
        }

        if (Child(deepgram, "mipOptOut") is { } mipOptOut)
        {
            query.Add(
                new KeyValuePair<string, string>(
                    "mip_opt_out",
                    DeepgramStreamingTranscription.QueryValue(mipOptOut)
                )
            );
        }

        if (Child(deepgram, "tag") is { } tag)
        {
            foreach (
                var entry in tag.ValueKind == JsonValueKind.Array
                    ? tag.EnumerateArray().ToArray()
                    : new[] { tag }
            )
            {
                query.Add(
                    new KeyValuePair<string, string>(
                        "tag",
                        DeepgramStreamingTranscription.QueryValue(entry)
                    )
                );
            }
        }

        var url = new UriBuilder(
            WebSocketUtils.ToWebSocketUrl(
                ApiKeys.Combine(provider.Options.BaseUrl, flux ? "/v2/speak" : "/v1/speak")
            )
        )
        {
            Query = string.Join(
                "&",
                query.Select(pair =>
                    Uri.EscapeDataString(pair.Key) + "=" + Uri.EscapeDataString(pair.Value)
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
        var family = Family.Match(upstreamModelId);
        var familyLength = family.Success ? family.Length : 0;
        var streamVoice = upstreamModelId.Substring(
            familyLength,
            Math.Max(0, upstreamModelId.LastIndexOf('-') - familyLength)
        );
        var timestamp = provider.Now().UtcDateTime;

        // Either token stops the session: the call's token (also fired when the consumer cancels the result) and the token
        // passed to doStream.
        var abort = CancellationTokenSource.CreateLinkedTokenSource(
            options.CancellationToken,
            cancellationToken
        );
        var session = new Session(
            modelId,
            options,
            flux,
            streamVoice,
            audioFormat,
            timestamp,
            warnings,
            provider.FluxKeepaliveInterval ?? KeepaliveInterval,
            abort
        );
        session.Start(url, auth.Protocols, auth.Headers, provider.WebSocket);
        return new SpeechModelStreamResult(
            session.Read(),
            new SpeechModelStreamResponse { Timestamp = timestamp, ModelId = modelId },
            JsonSerializer.SerializeToElement(url.AbsoluteUri)
        );
    }

    private static JsonElement? Child(JsonElement? parent, string name)
    {
        return
            parent is { ValueKind: JsonValueKind.Object } bag
            && bag.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null
            ? value
            : null;
    }

    /// <summary>Maps a batch <see cref="ModelWarning"/> to the warning of a model call.</summary>
    internal static OperationWarning ToOperationWarning(ModelWarning warning)
    {
        return warning switch
        {
            UnsupportedWarning unsupported => new OperationWarning(
                unsupported.Type,
                feature: unsupported.Feature,
                details: unsupported.Details
            ),
            OtherWarning other => new OperationWarning(other.Type, other.Message),
            CompatibilityWarning compatibility => new OperationWarning(
                compatibility.Type,
                feature: compatibility.Feature,
                details: compatibility.Details
            ),
            _ => new OperationWarning(warning.Type, warning.Type),
        };
    }

    // JSON.stringify of a text message: a lone surrogate is escaped, so a part split inside a surrogate pair still goes out
    // as written. System.Text.Json cannot write one.
    private static string Message(string type, string? text = null)
    {
        var builder = new StringBuilder("{\"type\":");
        AppendJsonString(builder, type);
        if (text is not null)
        {
            builder.Append(",\"text\":");
            AppendJsonString(builder, text);
        }

        return builder.Append('}').ToString();
    }

    private static void AppendJsonString(StringBuilder builder, string value)
    {
        builder.Append('"');
        for (var index = 0; index < value.Length; index++)
        {
            var character = value[index];
            switch (character)
            {
                case '"':
                    builder.Append("\\\"");
                    break;
                case '\\':
                    builder.Append("\\\\");
                    break;
                case '\b':
                    builder.Append("\\b");
                    break;
                case '\f':
                    builder.Append("\\f");
                    break;
                case '\n':
                    builder.Append("\\n");
                    break;
                case '\r':
                    builder.Append("\\r");
                    break;
                case '\t':
                    builder.Append("\\t");
                    break;
                default:
                    if (character < 0x20)
                    {
                        builder
                            .Append("\\u")
                            .Append(((int)character).ToString("x4", CultureInfo.InvariantCulture));
                    }
                    else if (
                        char.IsHighSurrogate(character)
                        && index + 1 < value.Length
                        && char.IsLowSurrogate(value[index + 1])
                    )
                    {
                        builder.Append(character).Append(value[++index]);
                    }
                    else if (char.IsSurrogate(character))
                    {
                        builder
                            .Append("\\u")
                            .Append(((int)character).ToString("x4", CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        builder.Append(character);
                    }

                    break;
            }
        }

        builder.Append('"');
    }

    // `Array.from(text).length`: a lone surrogate counts as one character.
    private static int CountCharacters(string text)
    {
        var count = 0;
        for (var index = 0; index < text.Length; index++)
        {
            if (
                char.IsHighSurrogate(text[index])
                && index + 1 < text.Length
                && char.IsLowSurrogate(text[index + 1])
            )
            {
                index++;
            }

            count++;
        }

        return count;
    }

    private sealed class OutputFormat(string encoding, int[] rates, int defaultRate)
    {
        public string Encoding { get; } = encoding;

        public int[] Rates { get; } = rates;

        public int DefaultRate { get; } = defaultRate;
    }

    private sealed class Session
    {
        private readonly string _modelId;
        private readonly SpeechModelStreamCall _options;
        private readonly bool _flux;
        private readonly string _streamVoice;
        private readonly SpeechAudioFormat _audioFormat;
        private readonly DateTime _timestamp;
        private readonly IReadOnlyList<OperationWarning> _warnings;
        private readonly TimeSpan _keepaliveInterval;
        private readonly CancellationTokenSource _abort;
        private readonly object _gate = new object();
        private readonly object _sendGate = new object();
        private readonly CancellationTokenSource _textCancellation = new CancellationTokenSource();
        private readonly PartQueue<SpeechModelStreamPart> _queue =
            new PartQueue<SpeechModelStreamPart>();
        private WebSocketConnection? _connection;
        private Timer? _keepaliveTimer;
        private TaskCompletionSource<bool>? _audioDrain;
        private bool _finished;
        private bool _textStarted;
        private bool _awaitingTurnEnd;
        private bool _closeSent;
        private long _queuedAudioBytes;
        private int _sentCharacters;
        private string? _requestId;
        private string? _modelName;

        public Session(
            string modelId,
            SpeechModelStreamCall options,
            bool flux,
            string streamVoice,
            SpeechAudioFormat audioFormat,
            DateTime timestamp,
            IReadOnlyList<OperationWarning> warnings,
            TimeSpan keepaliveInterval,
            CancellationTokenSource abort
        )
        {
            _modelId = modelId;
            _options = options;
            _flux = flux;
            _streamVoice = streamVoice;
            _audioFormat = audioFormat;
            _timestamp = timestamp;
            _warnings = warnings;
            _keepaliveInterval = keepaliveInterval;
            _abort = abort;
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
        private bool IsFinishedOrCancelled => IsFinished || _abort.IsCancellationRequested;

        public void Start(
            Uri url,
            IReadOnlyList<string>? protocols,
            IReadOnlyDictionary<string, string?> headers,
            WebSocketFactory? webSocket
        )
        {
            WebSocketConnection connection;
            try
            {
                connection = ConnectToWebSocket.Connect(
                    new ConnectToWebSocketOptions
                    {
                        Url = url,
                        Headers = headers,
                        Protocols = protocols,
                        WebSocket = webSocket,
                        AbortSignal = _abort.Token,
                        AbortReason = _options.AbortReason,
                        OnAbort = Fail,
                        OnProcessingError = Fail,
                        OnOpen = OnOpen,
                        OnMessageBinary = OnMessageBinaryAsync,
                        OnMessageText = OnMessageTextAsync,
                        OnSocketError = () =>
                            Fail(new AiSdkException("Deepgram speech stream WebSocket error.")),
                        OnClose = OnClose,
                    }
                );
            }
            catch (Exception error)
            {
                Fail(error);
                return;
            }

            bool finished;
            lock (_gate)
            {
                finished = _finished;
                if (!finished)
                {
                    _connection = connection;
                }
            }

            // An abort that finished the session first leaves no published connection, so cleanup could not close it.
            if (finished)
            {
                connection.Close(null);
            }
        }

        public async IAsyncEnumerable<SpeechModelStreamPart> Read(
            [System.Runtime.CompilerServices.EnumeratorCancellation]
                CancellationToken cancellationToken = default
        )
        {
            try
            {
                while (await _queue.WaitAsync(cancellationToken).ConfigureAwait(false))
                {
                    var part = _queue.Dequeue();
                    if (part.Type == "audio")
                    {
                        // The consumer took the frame, so there is room for the text submission to resume.
                        Interlocked.Add(ref _queuedAudioBytes, -(part.Audio?.LongLength ?? 0));
                        WakeAudioDrain();
                    }

                    yield return part;
                }
            }
            finally
            {
                // A consumer that stops early, or a cancel, releases the socket and the text stream.
                Cancel();
            }
        }

        // The consumer cancelled the stream.
        private void Cancel()
        {
            if (!TryFinish())
            {
                return;
            }

            Cleanup(null);
            _queue.Complete(null);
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

        private void Cleanup(int? closeCode)
        {
            WebSocketConnection? connection;
            bool textStarted;
            lock (_gate)
            {
                _keepaliveTimer?.Dispose();
                _keepaliveTimer = null;
                connection = _connection;
                textStarted = _textStarted;
            }

            // Wake a paused submission so it does not hang.
            WakeAudioDrain();
            CancelText();
            if (!textStarted)
            {
                // No reader took the text yet: release it, so an upstream producer piping into it does not hang.
                _ = ReleaseTextAsync();
            }

            connection?.Close(closeCode);
            try
            {
                _abort.Dispose();
            }
            catch (ObjectDisposedException)
            {
                // Already released.
            }
        }

        private async Task ReleaseTextAsync()
        {
            try
            {
                await _options.Text.CancelAsync().ConfigureAwait(false);
            }
            catch (Exception)
            {
                // A stream owned by the caller stays with its owner.
            }
        }

        private void CancelText()
        {
            try
            {
                _textCancellation.Cancel();
            }
            catch (Exception)
            {
                // A cancellation callback of the text source threw. The stream is already ending.
            }
        }

        private void Fail(Exception error)
        {
            if (!TryFinish())
            {
                return;
            }

            Cleanup(null);
            _queue.Complete(error);
        }

        private void Enqueue(SpeechModelStreamPart part)
        {
            if (part.Type == "audio")
            {
                Interlocked.Add(ref _queuedAudioBytes, part.Audio?.LongLength ?? 0);
            }

            _queue.Enqueue(part);
        }

        private void WakeAudioDrain()
        {
            TaskCompletionSource<bool>? drain;
            lock (_gate)
            {
                drain = _audioDrain;
                _audioDrain = null;
            }

            drain?.TrySetResult(true);
        }

        // Downstream backpressure: block text submission while the queued audio has reached the budget, until the consumer
        // reads and there is room again. It does nothing once the stream is finished, so it never hangs after the turn is
        // over.
        private async Task WaitForAudioDrainAsync()
        {
            while (true)
            {
                Task wait;
                lock (_gate)
                {
                    if (
                        _finished
                        || Interlocked.Read(ref _queuedAudioBytes) < AudioBackpressureBudgetBytes
                    )
                    {
                        return;
                    }

                    _audioDrain ??= new TaskCompletionSource<bool>(
                        TaskCreationOptions.RunContinuationsAsynchronously
                    );
                    wait = _audioDrain.Task;
                }

                await wait.ConfigureAwait(false);
            }
        }

        // The server closes a session after 60 s without a client message. Native WebSockets cannot send pings, so an empty
        // `Configure` (which changes nothing) resets the timer while the text producer is idle. The idle clock starts when
        // the socket opens (the first text part can be slow too) and restarts on every send. It keeps running while the
        // server synthesizes the rest of the turn after the end of the input, and stops once `Close` is sent.
        private void ScheduleKeepalive(IWebSocketLike socket)
        {
            lock (_gate)
            {
                _keepaliveTimer?.Dispose();
                _keepaliveTimer = null;
                if (!_flux || _finished || _closeSent)
                {
                    return;
                }

                _keepaliveTimer = new Timer(
                    _ =>
                    {
                        try
                        {
                            lock (_sendGate)
                            {
                                if (IsFinished || IsCloseSent)
                                {
                                    return;
                                }

                                Send(socket, Message("Configure"));
                            }
                        }
                        catch (Exception error)
                        {
                            Fail(error);
                        }
                    },
                    null,
                    _keepaliveInterval,
                    Timeout.InfiniteTimeSpan
                );
            }
        }

        private bool IsCloseSent
        {
            get
            {
                lock (_gate)
                {
                    return _closeSent;
                }
            }
        }

        private void Send(IWebSocketLike socket, string message)
        {
            lock (_sendGate)
            {
                if (IsFinishedOrCancelled)
                {
                    return;
                }

                socket.Send(message);
                ScheduleKeepalive(socket);
            }
        }

        // The server reports the session totals and closes.
        private void SendClose(IWebSocketLike socket)
        {
            // Serialized with the keepalive timer, so no keepalive frame follows `Close`.
            lock (_sendGate)
            {
                lock (_gate)
                {
                    _closeSent = true;
                }

                Send(socket, Message("Close"));
            }
        }

        private void OnOpen(IWebSocketLike socket)
        {
            Enqueue(new SpeechModelStreamPart { Type = "stream-start", Warnings = _warnings });
            ScheduleKeepalive(socket);
            _ = SendTextAsync(socket)
                .ContinueWith(
                    task =>
                        Fail(
                            task.Exception?.GetBaseException()
                                ?? new OperationCanceledException("The text stream was cancelled.")
                        ),
                    CancellationToken.None,
                    TaskContinuationOptions.NotOnRanToCompletion,
                    TaskScheduler.Default
                );
        }

        private async Task SendTextAsync(IWebSocketLike socket)
        {
            IAsyncEnumerator<SpeechTextPart> enumerator;
            lock (_gate)
            {
                if (_finished)
                {
                    return;
                }

                _textStarted = true;
                enumerator = _options.Text.GetAsyncEnumerator(_textCancellation.Token);
            }

            // Aura: a surrogate pair split across two parts would go out as two lone halves and be counted as two
            // characters, so a trailing high surrogate waits for the next part.
            var heldHighSurrogate = string.Empty;
            var next = default(Task<bool>);
            try
            {
                while (true)
                {
                    next = enumerator.MoveNextAsync().AsTask();
                    if (!await AwaitReadAsync(next).ConfigureAwait(false) || IsFinished)
                    {
                        // A read that is still pending keeps the enumerator alive until it settles.
                        if (next.IsCompleted)
                        {
                            next = null;
                        }

                        break;
                    }

                    var value = enumerator.Current;
                    next = null;
                    var partVoice = value.Voice?.Trim();
                    if (partVoice is not null && partVoice != _streamVoice)
                    {
                        throw new InvalidArgumentException(
                            "text",
                            partVoice,
                            "Deepgram streaming speech uses a single voice per stream (\""
                                + _streamVoice
                                + "\"); a text part requested \""
                                + partVoice
                                + "\"."
                        );
                    }

                    if (value.Text.Length == 0)
                    {
                        continue;
                    }

                    var partText = value.Text;
                    if (!_flux)
                    {
                        partText = heldHighSurrogate + partText;
                        heldHighSurrogate = string.Empty;
                        if (char.IsHighSurrogate(partText[partText.Length - 1]))
                        {
                            heldHighSurrogate = partText.Substring(partText.Length - 1);
                            partText = partText.Substring(0, partText.Length - 1);
                            if (partText.Length == 0)
                            {
                                continue;
                            }
                        }
                    }

                    // Downstream backpressure: wait for the consumer to drain queued audio before submitting more text.
                    // Otherwise a slow consumer would let the server synthesize the whole unbounded text stream into
                    // memory.
                    await WaitForAudioDrainAsync().ConfigureAwait(false);
                    if (IsFinished)
                    {
                        break;
                    }

                    // The server concatenates `Speak` text verbatim, so parts can split anywhere without client-side
                    // buffering.
                    Send(socket, Message("Speak", partText));
                    Interlocked.Add(ref _sentCharacters, CountCharacters(partText));
                    await WebSocketUtils
                        .WaitForWebSocketBufferDrainAsync(
                            socket,
                            cancellationToken: _textCancellation.Token
                        )
                        .ConfigureAwait(false);
                }
            }
            catch (Exception)
            {
                // Cancel before the enumerator is awaited or disposed, so a source that waits on the token can finish.
                CancelText();
                throw;
            }
            finally
            {
                if (next is null)
                {
                    await enumerator.DisposeAsync().ConfigureAwait(false);
                }
                else
                {
                    // The source ignored the cancel and is still reading: dispose it once the read ends.
                    _ = DisposeAfterAsync(next, enumerator);
                }
            }

            if (IsFinished)
            {
                return;
            }

            if (heldHighSurrogate.Length > 0)
            {
                // The text ended on a lone high surrogate: send it as it is.
                Send(socket, Message("Speak", heldHighSurrogate));
                Interlocked.Increment(ref _sentCharacters);
            }

            if (Volatile.Read(ref _sentCharacters) > 0)
            {
                // `Flush` ends the turn. `Close` waits until the server reports the turn complete (`SpeechMetadata` on
                // Flux, `Flushed` on Aura): on Flux the inactivity timer keeps running while the remaining audio is
                // synthesized, and a long final part can take more than 60 s; on Aura `Close` stops synthesis.
                lock (_gate)
                {
                    _awaitingTurnEnd = true;
                }

                Send(socket, Message("Flush"));
            }
            else
            {
                SendClose(socket);
            }
        }

        private static async Task DisposeAfterAsync(
            Task read,
            IAsyncEnumerator<SpeechTextPart> enumerator
        )
        {
            try
            {
                await read.ConfigureAwait(false);
            }
            catch (Exception)
            {
                // The read failed after the stream ended; nothing is left to report it to.
            }

            try
            {
                await enumerator.DisposeAsync().ConfigureAwait(false);
            }
            catch (Exception)
            {
                // A source owned by the caller stays with its owner.
            }
        }

        // Returns false when the stream ended while the read was pending, so a source that ignores cancellation cannot hang
        // it.
        private async Task<bool> AwaitReadAsync(Task<bool> read)
        {
            var cancelled = new TaskCompletionSource<bool>(
                TaskCreationOptions.RunContinuationsAsynchronously
            );
            using (_textCancellation.Token.Register(() => cancelled.TrySetResult(true)))
            {
                var finished = await Task.WhenAny(read, cancelled.Task).ConfigureAwait(false);
                if (finished != read)
                {
                    return false;
                }
            }

            try
            {
                return await read.ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (_textCancellation.IsCancellationRequested)
            {
                return false;
            }
        }

        private Task OnMessageBinaryAsync(byte[] bytes)
        {
            if (IsFinished || bytes.Length == 0)
            {
                return Task.CompletedTask;
            }

            Enqueue(
                new SpeechModelStreamPart
                {
                    Type = "audio",
                    Audio = bytes,
                    AudioFormat = _audioFormat,
                }
            );
            return Task.CompletedTask;
        }

        private Task OnMessageTextAsync(string text)
        {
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
            catch (JsonException error)
            {
                throw new AiSdkException("Deepgram speech stream received invalid JSON.", error);
            }

            if (
                raw.ValueKind != JsonValueKind.Object
                || !raw.TryGetProperty("type", out var typeElement)
                || typeElement.ValueKind != JsonValueKind.String
            )
            {
                throw new AiSdkException(
                    "Deepgram speech stream received a message without a type."
                );
            }

            if (IsFinished)
            {
                return Task.CompletedTask;
            }

            if (_options.IncludeRawChunks == true)
            {
                Enqueue(new SpeechModelStreamPart { Type = "raw", RawValue = raw });
            }

            var type = typeElement.GetString()!;
            if (!_flux)
            {
                switch (type)
                {
                    case "Metadata":
                        _requestId = Text(raw, "request_id");
                        _modelName = Text(raw, "model_name");
                        Enqueue(ResponseMetadata(raw));
                        break;
                    case "Flushed":
                        // All of the flushed text's audio has been delivered.
                        EndTurn();
                        break;
                    case "Warning":
                        // Warnings do not end the session, e.g. the flush limit.
                        Enqueue(
                            new SpeechModelStreamPart
                            {
                                Type = "error",
                                Error = new AiSdkException(
                                    "Deepgram speech stream warning: "
                                        + (
                                            Text(raw, "description")
                                            ?? Text(raw, "code")
                                            ?? "unknown warning"
                                        )
                                ),
                            }
                        );
                        break;
                    case "Error":
                        // Not in the /v1/speak spec; fails the stream as on Flux.
                        Fail(ErrorOf(raw, "unknown error"));
                        break;
                }

                // Other types (`Cleared`, or one the spec does not list) are ignored, as on Flux; `includeRawChunks` still
                // shows them.
                return Task.CompletedTask;
            }

            switch (type)
            {
                case "Error":
                    Fail(ErrorOf(raw, "unknown error"));
                    break;
                case "Connected":
                    _requestId = Text(raw, "request_id");
                    _modelName = Text(raw, "model_name");
                    Enqueue(ResponseMetadata(raw));
                    break;
                case "SpeechMetadata":
                    // All of the turn's audio has been delivered.
                    EndTurn();
                    break;
                case "SessionMetadata":
                    FinishSession(raw);
                    break;
            }

            return Task.CompletedTask;
        }

        private static AiSdkException ErrorOf(JsonElement raw, string fallback)
        {
            return new AiSdkException(
                "Deepgram speech stream error: "
                    + (Text(raw, "description") ?? Text(raw, "code") ?? fallback)
            );
        }

        private SpeechModelStreamPart ResponseMetadata(JsonElement raw)
        {
            return new SpeechModelStreamPart
            {
                Type = "response-metadata",
                Timestamp = _timestamp,
                ModelId = _modelId,
                Body = raw,
            };
        }

        private void EndTurn()
        {
            bool send;
            lock (_gate)
            {
                send = _awaitingTurnEnd && !_finished;
                _awaitingTurnEnd = false;
            }

            if (!send)
            {
                return;
            }

            IWebSocketLike? socket;
            lock (_gate)
            {
                socket = _connection?.Socket;
            }

            if (socket is not null)
            {
                SendClose(socket);
            }
        }

        // Sent once, after all audio and just before the server closes.
        private void FinishSession(JsonElement raw)
        {
            if (!TryFinish())
            {
                return;
            }

            var billable = Number(raw, "total_billable_character_count");
            var raws = new JsonObject();
            if (Number(raw, "total_audio_duration_ms") is { } duration)
            {
                raws["total_audio_duration_ms"] = duration;
            }

            if (Number(raw, "total_input_character_count") is { } input)
            {
                raws["total_input_character_count"] = input;
            }

            if (billable is { } count)
            {
                raws["total_billable_character_count"] = count;
            }

            var metadata = new JsonObject();
            if (_modelName is not null)
            {
                metadata["modelName"] = _modelName;
            }

            if (billable is { } charCount)
            {
                metadata["charCount"] = charCount;
            }

            if (_requestId is not null)
            {
                metadata["requestId"] = _requestId;
            }

            _queue.Enqueue(
                new SpeechModelStreamPart
                {
                    Type = "finish",
                    Usage = new SpeechStreamUsage
                    {
                        InputCharacters = billable is { } characters
                            ? (int)Math.Min(characters, int.MaxValue)
                            : Volatile.Read(ref _sentCharacters),
                        Raw = JsonSerializer.SerializeToElement(raws),
                    },
                    ProviderMetadata = JsonSerializer.SerializeToElement(
                        new JsonObject { ["deepgram"] = metadata }
                    ),
                }
            );
            _queue.Complete(null);
            Cleanup(1000);
        }

        private void OnClose(int? code, string? reason)
        {
            if (IsFinished)
            {
                return;
            }

            // Aura reports no totals: the server's normal close after `Close` ends the stream, and any other close is a
            // failure.
            if (!_flux && IsCloseSent && code == 1000)
            {
                if (!TryFinish())
                {
                    return;
                }

                var metadata = new JsonObject();
                if (_modelName is not null)
                {
                    metadata["modelName"] = _modelName;
                }

                if (_requestId is not null)
                {
                    metadata["requestId"] = _requestId;
                }

                _queue.Enqueue(
                    new SpeechModelStreamPart
                    {
                        Type = "finish",
                        Usage = new SpeechStreamUsage
                        {
                            InputCharacters = Volatile.Read(ref _sentCharacters),
                        },
                        ProviderMetadata = JsonSerializer.SerializeToElement(
                            new JsonObject { ["deepgram"] = metadata }
                        ),
                    }
                );
                _queue.Complete(null);
                Cleanup(null);
                return;
            }

            Fail(
                new AiSdkException(
                    "Deepgram speech stream closed before completion"
                        + (
                            code is not null
                                ? " (" + code.Value.ToString(CultureInfo.InvariantCulture) + ")"
                                : string.Empty
                        )
                        + (string.IsNullOrEmpty(reason) ? "." : ": " + reason)
                )
            );
        }

        private static string? Text(JsonElement raw, string name)
        {
            return
                raw.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : null;
        }

        private static double? Number(JsonElement raw, string name)
        {
            return
                raw.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
                ? value.GetDouble()
                : null;
        }
    }
}
