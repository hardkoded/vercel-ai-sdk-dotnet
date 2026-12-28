// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using Vercel.AI.Util;

namespace Vercel.AI.AspNetCore;

public static partial class UIMessageStreamConverter
{
    /// <summary>
    /// Injects the response message id into the <c>start</c> chunk, tracks the message state, and calls the step and stream end callbacks.
    /// Maps to <c>handleUIMessageStreamFinish</c>.
    /// </summary>
    /// <remarks>
    /// As upstream, this chains three <c>pipeThrough</c> stages when a callback is set, and one without. Each stage reads one
    /// chunk ahead of the consumer. A cancel waits for <paramref name="onEnd"/> and fails with its error.
    /// </remarks>
    internal static ReadableStream<JsonObject> HandleUIMessageStreamFinish(
        ReadableStream<JsonObject> stream,
        string? messageId,
        IReadOnlyList<UIMessage>? originalMessages,
        Func<UIMessageStreamOnStepEndEvent, Task>? onStepEnd,
        Func<UIMessageStreamOnEndEvent, Task>? onEnd,
        Action<Exception> onError,
        Func<UIMessageStreamOutcome>? getOutcome
    )
    {
        var finish = new StreamFinish(
            messageId,
            originalMessages,
            onStepEnd,
            onEnd,
            onError,
            getOutcome
        );

        var idInjectedStream = stream.PipeThrough<JsonObject>(
            (chunk, write) => write(finish.InjectId(chunk))
        );

        // Only process the stream if we need to track state for callbacks
        if (!finish.HasCallbacks)
        {
            return idInjectedStream;
        }

        // the stage of processUIMessageStream, which holds its own chunk read ahead
        var processInput = new AsyncIterableStream<JsonObject>(
            idInjectedStream.PipeThrough<JsonObject>(static (chunk, write) => write(chunk))
        )
        {
            Pipes = true,
        };
        var processed = ReadableStream<JsonObject>.From(
            finish.Process(processInput, CancellationToken.None),
            reason =>
            {
                processInput.CancelFromWrapper(reason).Observe();
                return Task.CompletedTask;
            }
        );

        return processed.PipeThroughAsync<JsonObject>(
            async (chunk, write) =>
            {
                await finish.CallOnStepEndAsync(chunk).ConfigureAwait(false);
                write(chunk);
            },
            flush: _ => finish.CallOnEndAsync(isCancelled: false),
            cancel: async (reader, reason) =>
            {
                try
                {
                    await finish.CallOnEndAsync(isCancelled: true).ConfigureAwait(false);
                }
                finally
                {
                    await reader.CancelFromPipeAsync(reason).ConfigureAwait(false);
                }
            },
            // a stream that fails ends without a flush
            abort: () => finish.CallOnEndAsync(isCancelled: true)
        );
    }

    /// <summary>
    /// <c>handleUIMessageStreamFinish</c> over an <see cref="IAsyncEnumerable{T}"/>, which reads its source only for a read.
    /// </summary>
    internal static IAsyncEnumerable<JsonObject> HandleUIMessageStreamFinish(
        IAsyncEnumerable<JsonObject> stream,
        string? messageId,
        IReadOnlyList<UIMessage>? originalMessages,
        Func<UIMessageStreamOnStepEndEvent, Task>? onStepEnd,
        Func<UIMessageStreamOnEndEvent, Task>? onEnd,
        Action<Exception> onError,
        Func<UIMessageStreamOutcome>? getOutcome,
        CancellationToken cancellationToken = default
    )
    {
        IAsyncEnumerable<JsonObject> Run(bool cancelledUnread) =>
            RunUIMessageStreamFinish(
                stream,
                new StreamFinish(
                    messageId,
                    originalMessages,
                    onStepEnd,
                    onEnd,
                    onError,
                    getOutcome
                ),
                cancelledUnread,
                cancellationToken
            );

        // upstream's TransformStream calls onEnd from its cancel, also when nothing was read
        return new CancelUnreadEnumerable<JsonObject>(Run(cancelledUnread: false), async () =>
        {
            await using var enumerator = Run(cancelledUnread: true).GetAsyncEnumerator();
            await enumerator.MoveNextAsync().ConfigureAwait(false);
        });
    }

    private static async IAsyncEnumerable<JsonObject> RunUIMessageStreamFinish(
        IAsyncEnumerable<JsonObject> stream,
        StreamFinish finish,
        bool cancelledUnread,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        // the consumer cancelled before the first read: onEnd runs, then the source is cancelled
        if (cancelledUnread)
        {
            try
            {
                await finish.CallOnEndAsync(isCancelled: true).ConfigureAwait(false);
            }
            finally
            {
                await CancelUnreadEnumerable.CancelSourceAsync(stream).ConfigureAwait(false);
            }

            yield break;
        }

        async IAsyncEnumerable<JsonObject> InjectId(
            [EnumeratorCancellation] CancellationToken token
        )
        {
            await foreach (
                var chunk in PipedEnumerable.PipeThrough(stream, token).ConfigureAwait(false)
            )
            {
                yield return finish.InjectId(chunk);
            }
        }

        var idInjectedStream = InjectId(cancellationToken);

        // Only process the stream if we need to track state for callbacks
        if (!finish.HasCallbacks)
        {
            await foreach (var chunk in idInjectedStream.ConfigureAwait(false))
            {
                yield return chunk;
            }

            yield break;
        }

        var completed = false;
        try
        {
            await foreach (
                var chunk in finish
                    .Process(idInjectedStream, cancellationToken)
                    .ConfigureAwait(false)
            )
            {
                await finish.CallOnStepEndAsync(chunk).ConfigureAwait(false);
                yield return chunk;
            }

            completed = true;
        }
        finally
        {
            // a consumer that stops early, or a stream that fails, ends the stream without a flush
            await finish.CallOnEndAsync(isCancelled: !completed).ConfigureAwait(false);
        }
    }

    // The state that upstream's handleUIMessageStreamFinish closes over, shared by both forms of it.
    private sealed class StreamFinish
    {
        private readonly IReadOnlyList<UIMessage> _originalMessages;
        private readonly UIMessage? _lastMessage;
        private readonly string? _messageId;
        private readonly Func<UIMessageStreamOnStepEndEvent, Task>? _onStepEnd;
        private readonly Func<UIMessageStreamOnEndEvent, Task>? _onEnd;
        private readonly Action<Exception> _onError;
        private readonly Func<UIMessageStreamOutcome>? _getOutcome;

        // Upstream is single-threaded. Here a cancel can call onEnd while a chunk is still being processed.
        private readonly object _gate = new();
        private readonly SemaphoreSlim _stateLock = new(1, 1);
        private StreamingUIMessageState _state = null!;
        private Task? _ended;
        private bool _isAborted;
        private bool _hasProcessingFailure;
        private Exception? _processingError;

        public StreamFinish(
            string? messageId,
            IReadOnlyList<UIMessage>? originalMessages,
            Func<UIMessageStreamOnStepEndEvent, Task>? onStepEnd,
            Func<UIMessageStreamOnEndEvent, Task>? onEnd,
            Action<Exception> onError,
            Func<UIMessageStreamOutcome>? getOutcome
        )
        {
            _originalMessages = originalMessages ?? [];
            _onStepEnd = onStepEnd;
            _onEnd = onEnd;
            _onError = onError;
            _getOutcome = getOutcome;

            // last message is only relevant for assistant messages
            _lastMessage =
                _originalMessages.Count > 0 ? _originalMessages[_originalMessages.Count - 1] : null;
            if (_lastMessage?.Role != UIMessageRole.Assistant)
            {
                _lastMessage = null;
            }
            else
            {
                // appending to the last message, so we need to use the same id
                messageId = _lastMessage.Id;
            }

            _messageId = messageId;
            if (HasCallbacks)
            {
                _state = UIMessageStreamProcessing.CreateStreamingUIMessageState(
                    _lastMessage != null ? UIMessageJson.ToJson(_lastMessage) : null,
                    messageId ?? string.Empty
                ); // will be overridden by the stream
            }
        }

        public bool HasCallbacks => _onEnd != null || _onStepEnd != null;

        // when there is no messageId in the start chunk, but the user checked for persistence, inject the messageId into the chunk
        public JsonObject InjectId(JsonObject chunk)
        {
            var outputChunk = chunk;
            if (
                (string?)chunk["type"] == "start"
                && chunk["messageId"] == null
                && _messageId != null
            )
            {
                outputChunk = (JsonObject)chunk.DeepClone();
                outputChunk["messageId"] = _messageId;
            }

            if ((string?)chunk["type"] == "abort")
            {
                _isAborted = true;
            }

            return outputChunk;
        }

        public IAsyncEnumerable<JsonObject> Process(
            IAsyncEnumerable<JsonObject> stream,
            CancellationToken cancellationToken
        ) =>
            UIMessageStreamProcessing.ProcessUIMessageStream(
                stream,
                new ProcessUIMessageStreamOptions(RunUpdateMessageJobAsync, _onError),
                cancellationToken
            );

        private async Task RunUpdateMessageJobAsync(Func<UpdateMessageJobContext, Task> job)
        {
            await _stateLock.WaitAsync().ConfigureAwait(false);
            try
            {
                await job(new UpdateMessageJobContext(_state, _ => { })).ConfigureAwait(false);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                _hasProcessingFailure = true;
                _processingError = error;
                throw;
            }
            finally
            {
                _stateLock.Release();
            }
        }

        public async Task CallOnStepEndAsync(JsonObject chunk)
        {
            if (_onStepEnd == null || (string?)chunk["type"] != "finish-step")
            {
                return;
            }

            try
            {
                // a snapshot, because the state keeps changing
                var (responseMessage, _) = await SnapshotAsync().ConfigureAwait(false);
                var isContinuation = responseMessage.Id == _lastMessage?.Id;
                await _onStepEnd(
                        new UIMessageStreamOnStepEndEvent(
                            MessagesWith(_originalMessages, isContinuation, responseMessage),
                            isContinuation,
                            responseMessage
                        )
                    )
                    .ConfigureAwait(false);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                _onError(error);
            }
        }

        // Calls onEnd once. A later call waits for the first one and fails with its error.
        public Task CallOnEndAsync(bool isCancelled)
        {
            lock (_gate)
            {
                // onEnd is user code: it runs neither under this lock nor on the context of a caller that may block on it
                return _ended ??=
                    _onEnd == null ? Task.CompletedTask : Task.Run(() => EndAsync(isCancelled));
            }
        }

        private async Task EndAsync(bool isCancelled)
        {
            var (responseMessage, finishReason) = await SnapshotAsync().ConfigureAwait(false);
            var isContinuation = responseMessage.Id == _lastMessage?.Id;
            var declaredOutcome = _getOutcome?.Invoke()
                ?? new UIMessageStreamOutcome(UIMessageStreamOutcomeStatus.Unknown);
            var outcome =
                _hasProcessingFailure
                    ? new UIMessageStreamOutcome(
                        UIMessageStreamOutcomeStatus.Failed,
                        _processingError
                    )
                : declaredOutcome.Status == UIMessageStreamOutcomeStatus.Unknown && _isAborted
                    ? new UIMessageStreamOutcome(UIMessageStreamOutcomeStatus.Aborted)
                : declaredOutcome;
            var isConsumerCancellation =
                isCancelled && outcome.Status == UIMessageStreamOutcomeStatus.Unknown;

            await _onEnd!(
                new UIMessageStreamOnEndEvent(
                    MessagesWith(_originalMessages, isContinuation, responseMessage),
                    isContinuation,
                    _isAborted || outcome.Status == UIMessageStreamOutcomeStatus.Aborted,
                    outcome,
                    responseMessage
                )
                {
                    IsCancelled = isConsumerCancellation,
                    FinishReason = finishReason,
                }
            )
                .ConfigureAwait(false);
        }

        private async Task<(UIMessage Message, string? FinishReason)> SnapshotAsync()
        {
            await _stateLock.WaitAsync().ConfigureAwait(false);
            try
            {
                return (UIMessageJson.FromJson(_state.Message), _state.FinishReason);
            }
            finally
            {
                _stateLock.Release();
            }
        }
    }

    private static List<UIMessage> MessagesWith(
        IReadOnlyList<UIMessage> originalMessages,
        bool isContinuation,
        UIMessage responseMessage
    )
    {
        var messages = new List<UIMessage>(originalMessages);
        if (isContinuation && messages.Count > 0)
        {
            messages.RemoveAt(messages.Count - 1);
        }

        messages.Add(responseMessage);
        return messages;
    }
}
