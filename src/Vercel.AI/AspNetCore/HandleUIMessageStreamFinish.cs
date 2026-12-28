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
    /// <paramref name="ended"/> completes when a started enumeration has ended, and fails with an error of
    /// <paramref name="onEnd"/>. A caller that cancels while a read is in flight waits for it, as upstream's <c>cancel</c>
    /// waits for <c>onEnd</c>.
    /// </remarks>
    internal static IAsyncEnumerable<JsonObject> HandleUIMessageStreamFinish(
        IAsyncEnumerable<JsonObject> stream,
        string? messageId,
        IReadOnlyList<UIMessage>? originalMessages,
        Func<UIMessageStreamOnStepEndEvent, Task>? onStepEnd,
        Func<UIMessageStreamOnEndEvent, Task>? onEnd,
        Action<Exception> onError,
        Func<UIMessageStreamOutcome>? getOutcome,
        TaskCompletionSource<bool>? ended = null,
        CancellationToken cancellationToken = default
    )
    {
        IAsyncEnumerable<JsonObject> Run(bool cancelledUnread) =>
            RunUIMessageStreamFinish(
                stream,
                messageId,
                originalMessages,
                onStepEnd,
                onEnd,
                onError,
                getOutcome,
                ended,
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
        string? messageId,
        IReadOnlyList<UIMessage>? originalMessages,
        Func<UIMessageStreamOnStepEndEvent, Task>? onStepEnd,
        Func<UIMessageStreamOnEndEvent, Task>? onEnd,
        Action<Exception> onError,
        Func<UIMessageStreamOutcome>? getOutcome,
        TaskCompletionSource<bool>? ended,
        bool cancelledUnread,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        originalMessages ??= [];

        // last message is only relevant for assistant messages
        UIMessage? lastMessage =
            originalMessages.Count > 0 ? originalMessages[originalMessages.Count - 1] : null;
        if (lastMessage?.Role != UIMessageRole.Assistant)
        {
            lastMessage = null;
        }
        else
        {
            // appending to the last message, so we need to use the same id
            messageId = lastMessage.Id;
        }

        var isAborted = false;
        var hasProcessingFailure = false;
        Exception? processingError = null;

        void RecordProcessingFailure(Exception error)
        {
            hasProcessingFailure = true;
            processingError = error;
        }

        async IAsyncEnumerable<JsonObject> InjectId(
            [EnumeratorCancellation] CancellationToken token
        )
        {
            await foreach (
                var chunk in PipedEnumerable.PipeThrough(stream, token).ConfigureAwait(false)
            )
            {
                var outputChunk = chunk;

                // when there is no messageId in the start chunk, but the user checked for persistence, inject the messageId into the chunk
                if (
                    (string?)chunk["type"] == "start"
                    && chunk["messageId"] == null
                    && messageId != null
                )
                {
                    outputChunk = (JsonObject)chunk.DeepClone();
                    outputChunk["messageId"] = messageId;
                }

                if ((string?)chunk["type"] == "abort")
                {
                    isAborted = true;
                }

                yield return outputChunk;
            }
        }

        var idInjectedStream = InjectId(cancellationToken);

        // the consumer cancelled before the first read: onEnd runs, then the source is cancelled
        async Task CancelAsync(Func<bool, Task>? callOnEnd)
        {
            try
            {
                if (callOnEnd != null)
                {
                    await callOnEnd(true).ConfigureAwait(false);
                }
            }
            finally
            {
                await CancelUnreadEnumerable.CancelSourceAsync(stream).ConfigureAwait(false);
            }
        }

        // Only process the stream if we need to track state for callbacks
        if (onEnd == null && onStepEnd == null)
        {
            if (cancelledUnread)
            {
                await CancelAsync(null).ConfigureAwait(false);
                yield break;
            }

            await foreach (var chunk in idInjectedStream.ConfigureAwait(false))
            {
                yield return chunk;
            }

            yield break;
        }

        var state = UIMessageStreamProcessing.CreateStreamingUIMessageState(
            lastMessage != null ? UIMessageJson.ToJson(lastMessage) : null,
            messageId ?? string.Empty
        ); // will be overridden by the stream

        async Task RunUpdateMessageJob(Func<UpdateMessageJobContext, Task> job)
        {
            try
            {
                await job(new UpdateMessageJobContext(state, _ => { })).ConfigureAwait(false);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                RecordProcessingFailure(error);
                throw;
            }
        }

        var endCalled = false;

        async Task CallOnEnd(bool isCancelled)
        {
            if (endCalled || onEnd == null)
            {
                return;
            }

            endCalled = true;

            var isContinuation = (string?)state.Message["id"] == lastMessage?.Id;
            var declaredOutcome = getOutcome?.Invoke()
                ?? new UIMessageStreamOutcome(UIMessageStreamOutcomeStatus.Unknown);
            var outcome =
                hasProcessingFailure
                    ? new UIMessageStreamOutcome(
                        UIMessageStreamOutcomeStatus.Failed,
                        processingError
                    )
                : declaredOutcome.Status == UIMessageStreamOutcomeStatus.Unknown && isAborted
                    ? new UIMessageStreamOutcome(UIMessageStreamOutcomeStatus.Aborted)
                : declaredOutcome;
            var isConsumerCancellation =
                isCancelled && outcome.Status == UIMessageStreamOutcomeStatus.Unknown;

            var responseMessage = UIMessageJson.FromJson(state.Message);
            await onEnd(
                    new UIMessageStreamOnEndEvent(
                        MessagesWith(originalMessages, isContinuation, responseMessage),
                        isContinuation,
                        isAborted || outcome.Status == UIMessageStreamOutcomeStatus.Aborted,
                        outcome,
                        responseMessage
                    )
                    {
                        IsCancelled = isConsumerCancellation,
                        FinishReason = state.FinishReason,
                    }
                )
                .ConfigureAwait(false);
        }

        async Task CallOnStepEnd()
        {
            if (onStepEnd == null)
            {
                return;
            }

            var isContinuation = (string?)state.Message["id"] == lastMessage?.Id;

            try
            {
                // a snapshot, because the state keeps changing
                var responseMessage = UIMessageJson.FromJson(state.Message);
                await onStepEnd(
                        new UIMessageStreamOnStepEndEvent(
                            MessagesWith(originalMessages, isContinuation, responseMessage),
                            isContinuation,
                            responseMessage
                        )
                    )
                    .ConfigureAwait(false);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                onError(error);
            }
        }

        if (cancelledUnread)
        {
            await CancelAsync(CallOnEnd).ConfigureAwait(false);
            yield break;
        }

        var completed = false;
        try
        {
            await foreach (
                var chunk in UIMessageStreamProcessing
                    .ProcessUIMessageStream(
                        idInjectedStream,
                        new ProcessUIMessageStreamOptions(RunUpdateMessageJob, onError),
                        cancellationToken
                    )
                    .ConfigureAwait(false)
            )
            {
                if ((string?)chunk["type"] == "finish-step")
                {
                    await CallOnStepEnd().ConfigureAwait(false);
                }

                yield return chunk;
            }

            completed = true;
        }
        finally
        {
            // a consumer that stops early, or a stream that fails, ends the stream without a flush
            try
            {
                await CallOnEnd(isCancelled: !completed).ConfigureAwait(false);
                ended?.TrySetResult(true);
            }
            catch (Exception error)
            {
                ended?.TrySetException(error);
                throw;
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
