// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway;

/// <summary>
/// Gateway speech model, routed through <c>/speech-model</c>. Maps to <c>GatewaySpeechModel</c> in
/// <c>gateway-speech-model.ts</c>. Streaming speech runs over the <c>/speech-model</c> WebSocket.
/// </summary>
public sealed class GatewaySpeechModel : ISpeechModel, IStreamingSpeechCaller
{
    private readonly GatewayProvider _provider;

    /// <summary>Creates a Gateway speech model.</summary>
    public GatewaySpeechModel(GatewayProvider provider, string modelId)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
    }

    /// <inheritdoc cref="ISpeechModel.Provider" />
    public string Provider => GatewayProvider.ProviderId;

    /// <inheritdoc cref="ISpeechModel.ModelId" />
    public string ModelId { get; }

    /// <inheritdoc />
    public async Task<SpeechResult> DoGenerateAsync(
        SpeechCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = options ?? throw new ArgumentNullException(nameof(options));
        var headers = new Dictionary<string, string>();
        if (options.Headers is not null)
        {
            foreach (var pair in options.Headers)
            {
                if (pair.Value is not null)
                {
                    headers[pair.Key] = pair.Value;
                }
            }
        }

        var providerOptions = JsonValues.EmptyObject();
        if (options.ProviderOptions is not null)
        {
            var node = new JsonObject();
            foreach (var pair in options.ProviderOptions)
            {
                node[pair.Key] = JsonNode.Parse(pair.Value.GetRawText());
            }

            providerOptions = JsonDocument.Parse(node.ToJsonString()).RootElement.Clone();
        }

        var result = await DoGenerateAsync(
                new SpeechModelCall(
                    options.Text,
                    options.Voice,
                    options.OutputFormat,
                    options.Instructions,
                    options.Speed,
                    options.Language,
                    OperationJson.ToDictionary(providerOptions),
                    headers,
                    cancellationToken
                ),
                cancellationToken
            )
            .ConfigureAwait(false);
        return new SpeechResult(
            result.Audio,
            MediaTypes.DetectMediaType(result.Audio, "audio") ?? "audio/mpeg"
        );
    }

    /// <inheritdoc />
    public async Task<SpeechModelResult> DoGenerateAsync(
        SpeechModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var body = new JsonObject { ["text"] = call.Text };
        if (!string.IsNullOrEmpty(call.Voice))
        {
            body["voice"] = call.Voice;
        }

        if (!string.IsNullOrEmpty(call.OutputFormat))
        {
            body["outputFormat"] = call.OutputFormat;
        }

        if (!string.IsNullOrEmpty(call.Instructions))
        {
            body["instructions"] = call.Instructions;
        }

        if (call.Speed is { } speed)
        {
            body["speed"] = speed;
        }

        if (!string.IsNullOrEmpty(call.Language))
        {
            body["language"] = call.Language;
        }

        if (call.ProviderOptionsElement.ValueKind == JsonValueKind.Object)
        {
            body["providerOptions"] = JsonNode.Parse(call.ProviderOptionsElement.GetRawText());
        }

        var callHeaders = new Dictionary<string, string?>();
        foreach (var pair in call.Headers)
        {
            callHeaders[pair.Key] = pair.Value;
        }

        var requestHeaders = await _provider
            .HeadersAsync(
                "ai-speech-model-specification-version",
                "4",
                "ai-model-id",
                ModelId,
                null,
                callHeaders,
                cancellationToken
            )
            .ConfigureAwait(false);
        ProviderTextResponse response;
        try
        {
            response = await _provider
                .Http.SendJsonStringAsync(
                    HttpMethod.Post,
                    _provider.Route("speech-model"),
                    body.ToJsonString(),
                    requestHeaders,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
        catch (ApiException exception)
        {
            throw GatewayProvider.MapFailure(exception, requestHeaders, body.ToJsonString());
        }
        catch (ApiTimeoutException exception)
        {
            throw GatewayProvider.MapFailure(exception, requestHeaders, body.ToJsonString());
        }
        catch (ApiConnectionException exception)
        {
            throw GatewayProvider.MapFailure(exception, requestHeaders, body.ToJsonString());
        }

        JsonElement root;
        try
        {
            using var document = JsonDocument.Parse(response.Body);
            root = document.RootElement.Clone();
        }
        catch (JsonException)
        {
            throw new InvalidResponseDataException(
                response.Body,
                "Invalid Gateway speech response: the body is not valid JSON."
            );
        }

        if (
            root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("audio", out var audio)
            || audio.ValueKind != JsonValueKind.String
        )
        {
            throw new InvalidResponseDataException(
                response.Body,
                "Invalid Gateway speech response: expected audio."
            );
        }

        var warnings = new List<OperationWarning>();
        if (
            root.TryGetProperty("warnings", out var warningArray)
            && warningArray.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var warning in warningArray.EnumerateArray())
            {
                warnings.Add(GatewayImageModel.ReadWarning(warning));
            }
        }

        JsonElement? usage =
            root.TryGetProperty("usage", out var usageElement)
            && usageElement.ValueKind == JsonValueKind.Object
                ? usageElement.Clone()
                : null;
        JsonElement? providerMetadata =
            root.TryGetProperty("providerMetadata", out var metadata)
            && metadata.ValueKind == JsonValueKind.Object
                ? metadata.Clone()
                : null;
        return new SpeechModelResult(
            ByteEncoding.FromBase64(audio.GetString()!),
            warnings,
            providerMetadata,
            new ProviderResponse(
                response.Headers,
                root,
                timestamp: DateTime.UtcNow,
                modelId: ModelId
            ),
            null,
            usage
        );
    }

    /// <inheritdoc />
    public async Task<SpeechModelStreamResult> DoStreamAsync(
        SpeechModelStreamCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var currentDate = _provider.Options.CurrentDate?.Invoke().UtcDateTime ?? DateTime.UtcNow;

        var headers = new Dictionary<string, string?>(StringComparer.Ordinal);
        var configHeaders = await _provider
            .GetHeadersAsync(cancellationToken)
            .ConfigureAwait(false);
        foreach (var pair in configHeaders)
        {
            headers[pair.Key] = pair.Value;
        }

        foreach (var pair in call.Headers)
        {
            headers[pair.Key] = pair.Value;
        }

        headers["ai-speech-model-specification-version"] = "4";
        headers["ai-model-id"] = ModelId;
        foreach (var pair in _provider.O11yHeaders())
        {
            headers[pair.Key] = pair.Value;
        }

        var authMethod = GatewayErrors.ParseAuthMethod(headers);

        // First frame after the WebSocket opens, per the speech-stream envelope. Optional keys are omitted so the
        // frame stays minimal.
        var startFrame = new SpeechStreamStartFrame(
            voice: call.Voice,
            outputFormat: call.OutputFormat,
            instructions: call.Instructions,
            speed: call.Speed,
            language: call.Language,
            providerOptions: call.ProviderOptionsElement.ValueKind == JsonValueKind.Object
                ? call.ProviderOptions
                : null,
            includeRawChunks: call.IncludeRawChunks
        );

        var startFrameJson = startFrame.ToJson();
        var startFrameBody = JsonDocument.Parse(startFrameJson).RootElement.Clone();
        var session = new Session(call, authMethod);
        session.Start(
            new Uri(ToGatewaySpeechUrl(_provider.Options.BaseUrl, ModelId)),
            GatewayTranscriptionModel.GetProtocolsFromHeaders(
                headers,
                GatewayRealtimeAuth.GatewaySpeechSubprotocol,
                GatewayRealtimeAuth.GetGatewaySpeechProtocols
            ),
            headers,
            startFrameJson,
            _provider.Options.WebSocket
        );
        return new SpeechModelStreamResult(
            session.Read(),
            new SpeechModelStreamResponse { Timestamp = currentDate, ModelId = ModelId },
            startFrameBody
        )
        {
            // The start frame is annotated like upstream so telemetry never sees providerOptions.gateway.byok values.
            RedactRequestBody = RedactGatewayRequestCredentials
                .WithGatewayRequestTelemetryRedaction(startFrameBody)
                .Redact,
        };
    }

    /// <summary>Keeps text-delta frames under 64 KiB (envelope rule 7) even when JSON escapes every code unit as <c>\uXXXX</c>.</summary>
    private const int MaxTextDeltaCodeUnits = 8 * 1024;

    /// <summary>
    /// Splits a long text delta into pieces of at most 8 Ki UTF-16 code units without separating a surrogate pair.
    /// Maps to <c>splitTextDelta</c>.
    /// </summary>
    public static IReadOnlyList<string> SplitTextDelta(string delta)
    {
        delta = delta ?? throw new ArgumentNullException(nameof(delta));
        var pieces = new List<string>();
        var offset = 0;
        while (offset < delta.Length)
        {
            var end = Math.Min(offset + MaxTextDeltaCodeUnits, delta.Length);
            var lastCodeUnit = delta[end - 1];
            if (end < delta.Length && lastCodeUnit >= '\uD800' && lastCodeUnit <= '\uDBFF')
            {
                end--;
            }

            pieces.Add(delta.Substring(offset, end - offset));
            offset = end;
        }

        return pieces;
    }

    /// <summary>
    /// Gateway streaming speech WebSocket URL: the HTTP(S) base upgraded to WS(S), with the model id in
    /// <c>?ai-model-id=</c> (slash-safe for qualified ids like <c>elevenlabs/eleven-flash-v2.5</c>). Maps to <c>toGatewaySpeechUrl</c>.
    /// </summary>
    public static string ToGatewaySpeechUrl(string baseUrl, string modelId)
    {
        var trimmed = baseUrl.TrimEnd('/');
        var wsBase = trimmed.StartsWith("http", StringComparison.Ordinal)
            ? "ws" + trimmed.Substring(4)
            : trimmed;
        return new Uri(wsBase + "/speech-model").AbsoluteUri
            + "?ai-model-id="
            + GatewayRealtimeModel.FormEncode(modelId);
    }

    // Maps to `createGatewaySpeechStream`.
    private sealed class Session
    {
        private readonly SpeechModelStreamCall _call;
        private readonly string? _authMethod;
        private readonly object _gate = new object();
        private WebSocketConnection? _connection;
        private IAsyncEnumerator<SpeechTextPart>? _textEnumerator;
        private bool _finished;
        private bool _hasServerErrorPart;
        private JsonElement? _lastServerError;
        private bool _textStopped;

        public Session(SpeechModelStreamCall call, string? authMethod)
        {
            _call = call;
            _authMethod = authMethod;
        }

        public PartQueue<SpeechModelStreamPart> Queue { get; } =
            new PartQueue<SpeechModelStreamPart>();

        public void Start(
            Uri url,
            IReadOnlyList<string> protocols,
            IReadOnlyDictionary<string, string?> headers,
            string startFrame,
            WebSocketFactory? webSocket
        )
        {
            var connection = ConnectToWebSocket.Connect(
                new ConnectToWebSocketOptions
                {
                    Url = url,
                    Protocols = protocols,
                    Headers = headers,
                    WebSocket = webSocket,
                    AbortSignal = _call.CancellationToken,
                    AbortReason = _call.AbortReason,
                    OnAbort = FinishWithAbort,
                    OnProcessingError = FinishWithError,
                    OnOpen = socket =>
                    {
                        if (!IsFinishedOrCancelled)
                        {
                            socket.Send(startFrame);
                        }

                        _ = SendTextOrFailAsync(socket);
                    },
                    // Server frames are envelope-serialized stream parts; the codec handles parsing, unknown-part
                    // skipping, and timestamp revival.
                    OnMessageText = OnMessageTextAsync,
                    OnSocketError = () =>
                        FinishWithError(
                            new AiSdkException("Connection error on AI Gateway speech stream")
                        ),
                    OnClose = (code, reason) =>
                    {
                        bool hasServerErrorPart;
                        JsonElement? lastServerError;
                        lock (_gate)
                        {
                            hasServerErrorPart = _hasServerErrorPart;
                            lastServerError = _lastServerError;
                        }

                        if (hasServerErrorPart)
                        {
                            if (IsFinished)
                            {
                                return;
                            }

                            FinishWithError(
                                GatewayStreamErrors.CreateErrorFromServerErrorPart(
                                    lastServerError,
                                    _authMethod,
                                    "speech"
                                )
                            );
                            return;
                        }

                        FinishWithError(
                            new AiSdkException(
                                "AI Gateway speech stream closed before a finish part was received"
                                    + (
                                        code is { } closeCode
                                            ? $" (code {closeCode}"
                                                + (
                                                    string.IsNullOrEmpty(reason)
                                                        ? ")"
                                                        : $": {reason})"
                                                )
                                            : string.Empty
                                    )
                                    + "."
                            )
                        );
                    },
                }
            );

            // An abort during `Connect` finishes the session before the connection exists; close it then.
            bool finished;
            lock (_gate)
            {
                finished = _finished;
                if (!finished)
                {
                    _connection = connection;
                }
            }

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
                while (await Queue.WaitAsync(cancellationToken).ConfigureAwait(false))
                {
                    yield return Queue.Dequeue();
                }
            }
            finally
            {
                // A consumer that stops early, or a cancel, releases the socket and the text stream.
                Cancel();
            }
        }

        public void Cancel()
        {
            if (!TryFinish())
            {
                return;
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

        private bool IsTextStopped
        {
            get
            {
                lock (_gate)
                {
                    return _textStopped;
                }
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

        private void Cleanup(int? closeCode)
        {
            CancelText();
            _connection?.Close(closeCode);
        }

        // Cancels the text enumerator, or the caller's text stream when text sending never took an enumerator
        // (pre-open failure or abort), so an upstream producer piping into it does not hang.
        private void CancelText()
        {
            IAsyncEnumerator<SpeechTextPart>? enumerator;
            lock (_gate)
            {
                enumerator = _textEnumerator;
                _textEnumerator = null;
            }

            try
            {
                if (enumerator is not null)
                {
                    _ = DisposeTextEnumeratorAsync(enumerator);
                }
                else
                {
                    _ = ReleaseTextAsync();
                }
            }
            catch (Exception)
            {
                // A model-owned stream stays with its owner.
            }
        }

        private static async Task DisposeTextEnumeratorAsync(
            IAsyncEnumerator<SpeechTextPart> enumerator
        )
        {
            try
            {
                await enumerator.DisposeAsync().ConfigureAwait(false);
            }
            catch (Exception)
            {
                // The text source is already ending.
            }
        }

        private async Task ReleaseTextAsync()
        {
            try
            {
                await _call.Text.CancelAsync().ConfigureAwait(false);
            }
            catch (Exception)
            {
                // A stream owned by the caller stays with its owner.
            }
        }

        private void StopText()
        {
            lock (_gate)
            {
                _textStopped = true;
            }

            CancelText();
        }

        private void FinishWithAbort(Exception reason)
        {
            if (!TryFinish())
            {
                return;
            }

            Cleanup(null);
            Queue.Complete(reason);
        }

        private void FinishWithError(Exception error)
        {
            if (!TryFinish())
            {
                return;
            }

            Cleanup(null);
            GatewayStreamErrors.ErrorControllerWithGatewayError(Queue, error, _authMethod);
        }

        // The cancellation token also cancels the pending text read; the stream fails with the abort reason, as for
        // `onAbort`.
        private async Task SendTextOrFailAsync(IWebSocketLike socket)
        {
            try
            {
                await SendTextAsync(socket).ConfigureAwait(false);
            }
            catch (Exception error)
            {
                if (
                    error is OperationCanceledException
                    && _call.CancellationToken.IsCancellationRequested
                )
                {
                    FinishWithAbort(_call.AbortReason ?? error);
                    return;
                }

                FinishWithError(error);
            }
        }

        private async Task SendTextAsync(IWebSocketLike socket)
        {
            var enumerator = _call.Text.GetAsyncEnumerator(_call.CancellationToken);
            lock (_gate)
            {
                _textEnumerator = enumerator;
            }

            try
            {
                while (true)
                {
                    if (
                        !await enumerator.MoveNextAsync().ConfigureAwait(false)
                        || IsFinishedOrCancelled
                        || IsTextStopped
                    )
                    {
                        break;
                    }

                    var value = enumerator.Current;
                    var first = true;
                    var pieces = new List<string>(SplitTextDelta(value.Text));
                    // An empty part still carries its voice or provider options.
                    if (
                        pieces.Count == 0
                        && (value.Voice is not null || value.ProviderOptions is not null)
                    )
                    {
                        pieces.Add(string.Empty);
                    }

                    foreach (var delta in pieces)
                    {
                        if (IsFinishedOrCancelled || IsTextStopped)
                        {
                            break;
                        }

                        // The voice applies to every frame of the part; provider options (e.g. a turn break) only
                        // to its first frame.
                        var frame = new JsonObject
                        {
                            ["type"] = SpeechStreamEnvelope.SpeechStreamTextDeltaFrameType,
                            ["delta"] = delta,
                        };
                        if (value.Voice is { } voice)
                        {
                            frame["voice"] = voice;
                        }

                        if (first && value.ProviderOptionsElement is { } options)
                        {
                            frame["providerOptions"] = JsonNode.Parse(options.GetRawText());
                        }

                        first = false;
                        socket.Send(frame.ToJsonString());
                        await WebSocketUtils
                            .WaitForWebSocketBufferDrainAsync(socket)
                            .ConfigureAwait(false);
                    }
                }
            }
            finally
            {
                lock (_gate)
                {
                    // Unlocked again: cleanup must cancel the text stream, not the enumerator.
                    if (ReferenceEquals(_textEnumerator, enumerator))
                    {
                        _textEnumerator = null;
                    }
                }

                await DisposeTextEnumeratorAsync(enumerator).ConfigureAwait(false);
            }

            if (!IsFinishedOrCancelled && !IsTextStopped)
            {
                socket.Send(
                    new JsonObject
                    {
                        ["type"] = SpeechStreamEnvelope.SpeechStreamTextDoneFrameType,
                    }.ToJsonString()
                );
            }
        }

        private Task OnMessageTextAsync(string text)
        {
            if (IsFinished)
            {
                return Task.CompletedTask;
            }

            var part = SpeechStreamEnvelope.ParseSpeechStreamPart(text);
            if (part is null)
            {
                return Task.CompletedTask;
            }

            if (part.Type == "finish")
            {
                if (!TryFinish())
                {
                    return Task.CompletedTask;
                }

                Queue.Enqueue(part);
                Queue.Complete(null);
                Cleanup(1000);
                return Task.CompletedTask;
            }

            if (part.Type == "error")
            {
                // Error parts are terminal (envelope rule 5): stop sending text and surface the server's message
                // when the socket closes. The envelope keeps only a generic exception for the payload, so the raw
                // error element is recovered here for the typed mapping.
                var originalError = ExtractErrorPayload(text);
                lock (_gate)
                {
                    _hasServerErrorPart = true;
                    _lastServerError = originalError;
                }

                StopText();
                if (originalError is { } payload)
                {
                    part.Error = GatewayStreamErrors.CreateErrorFromServerErrorPart(
                        payload,
                        _authMethod,
                        "speech"
                    );
                }

                if (IsFinished)
                {
                    return Task.CompletedTask;
                }
            }

            Queue.Enqueue(part);
            return Task.CompletedTask;
        }

        private static JsonElement? ExtractErrorPayload(string text)
        {
            try
            {
                using var document = JsonDocument.Parse(text);
                return document.RootElement.TryGetProperty("error", out var error)
                    ? error.Clone()
                    : null;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
