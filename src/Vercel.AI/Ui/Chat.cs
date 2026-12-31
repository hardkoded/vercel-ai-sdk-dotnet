// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Ui;

/// <summary>Per-request options of a chat. Maps to <c>ChatRequestOptions</c> of <c>chat.ts</c>.</summary>
public class ChatRequestOptions
{
    /// <summary>Additional headers to pass to the API endpoint.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; init; }

    /// <summary>Additional body JSON properties to send to the API endpoint.</summary>
    public JsonObject? Body { get; init; }

    /// <summary>Custom metadata to attach to the request.</summary>
    public object? Metadata { get; init; }
}

/// <summary>The status of a chat. Maps to <c>ChatStatus</c>.</summary>
public enum ChatStatus
{
    /// <summary>The message has been sent to the API and the chat awaits the start of the response stream. Maps to <c>'submitted'</c>.</summary>
    Submitted,

    /// <summary>The response is streaming in from the API. Maps to <c>'streaming'</c>.</summary>
    Streaming,

    /// <summary>The full response has been received and processed. Maps to <c>'ready'</c>.</summary>
    Ready,

    /// <summary>An error occurred during the API request. Maps to <c>'error'</c>.</summary>
    Error,
}

/// <summary>
/// The state a chat keeps its status, error and messages in. Maps to <c>ChatState</c>.
/// A UI framework implements it to observe the changes.
/// </summary>
public interface IChatState
{
    /// <summary>The status of the chat.</summary>
    ChatStatus Status { get; set; }

    /// <summary>The error of the last request, if any.</summary>
    Exception? Error { get; set; }

    /// <summary>The messages of the chat.</summary>
    IReadOnlyList<UIMessage> Messages { get; set; }

    /// <summary>Appends a message.</summary>
    void PushMessage(UIMessage message);

    /// <summary>Removes the last message.</summary>
    void PopMessage();

    /// <summary>Replaces the message at <paramref name="index"/>.</summary>
    void ReplaceMessage(int index, UIMessage message);

    /// <summary>Returns a snapshot of <paramref name="message"/> that later changes of the state do not affect.</summary>
    UIMessage Snapshot(UIMessage message);
}

/// <summary>
/// A <see cref="IChatState"/> that keeps the queued messages itself. Maps to the optional
/// <c>experimental_queuedMessages</c> member of <c>ChatState</c>. A state that does not implement it
/// keeps the queue in the chat, without change notifications.
/// </summary>
public interface IQueuedMessagesChatState : IChatState
{
    /// <summary>Experimental. Messages that are waiting to be sent when <see cref="ChatInit.ExperimentalQueue"/> is enabled.</summary>
    IReadOnlyList<UIMessage> ExperimentalQueuedMessages { get; set; }
}

/// <summary>Options of <see cref="ChatInit.OnFinish"/>. Maps to the argument of <c>ChatOnFinishCallback</c>.</summary>
public sealed class ChatOnFinishOptions
{
    /// <summary>The assistant message that was streamed.</summary>
    public UIMessage Message { get; init; } = null!;

    /// <summary>The full chat history, including the assistant message.</summary>
    public IReadOnlyList<UIMessage> Messages { get; init; } = [];

    /// <summary>Whether the request has been aborted.</summary>
    public bool IsAbort { get; init; }

    /// <summary>Whether the request has been ended by a network error.</summary>
    public bool IsDisconnect { get; init; }

    /// <summary>Whether the request has been ended by an error.</summary>
    public bool IsError { get; init; }

    /// <summary>The reason why the generation finished, as the <c>finish</c> chunk carries it.</summary>
    public string? FinishReason { get; init; }
}

/// <summary>Options of <see cref="AbstractChat"/>. Maps to <c>ChatInit</c>.</summary>
public class ChatInit
{
    /// <summary>A unique identifier for the chat. If not provided, a random one is generated when first accessed.</summary>
    public string? Id { get; init; }

    /// <summary>A JSON Schema that the message metadata must match.</summary>
    public JsonNode? MessageMetadataSchema { get; init; }

    /// <summary>JSON Schemas of data parts, keyed by the part name without the <c>data-</c> prefix.</summary>
    public IReadOnlyDictionary<string, JsonNode>? DataPartSchemas { get; init; }

    /// <summary>The initial messages.</summary>
    public IReadOnlyList<UIMessage>? Messages { get; init; }

    /// <summary>Generates the ids of messages and of the chat. The default is the AI SDK id generator.</summary>
    public Func<string>? GenerateId { get; init; }

    /// <summary>The transport of the chat. The default is <see cref="DefaultChatTransport"/>.</summary>
    public IChatTransport? Transport { get; init; }

    /// <summary>Called when an error is encountered.</summary>
    public Action<Exception>? OnError { get; init; }

    /// <summary>
    /// Called when a tool call is received, for automatic client-side tool execution. It receives the tool call chunk.
    /// To add the tool output, call <see cref="AbstractChat.AddToolOutputAsync"/> without awaiting it inside this callback.
    /// </summary>
    public Func<JsonObject, Task>? OnToolCall { get; init; }

    /// <summary>Called when the assistant response has finished streaming.</summary>
    public Action<ChatOnFinishOptions>? OnFinish { get; init; }

    /// <summary>Called when a data part is received.</summary>
    public Action<JsonObject>? OnData { get; init; }

    /// <summary>
    /// Called when the stream is finished or a tool call is added, to determine if the current messages should be resubmitted.
    /// </summary>
    public Func<IReadOnlyList<UIMessage>, Task<bool>>? SendAutomaticallyWhen { get; init; }

    /// <summary>
    /// Experimental. Queue messages that are sent while a response is in progress or while the assistant waits for a tool
    /// result or approval, and send them one at a time after each response finishes. Stopping, an error or an interrupted
    /// response pauses the queue until the next message is sent. Editing a message or regenerating clears the queue.
    /// </summary>
    public bool ExperimentalQueue { get; init; }
}

/// <summary>
/// The message that <see cref="AbstractChat.SendMessageAsync(SendMessageInput?, ChatRequestOptions?, CancellationToken)"/> sends.
/// C# has no union types, so the three upstream shapes (a message with parts, <c>text</c> with files and <c>files</c>) share one class.
/// </summary>
public sealed class SendMessageInput
{
    /// <summary>The id of the message. Maps to <c>CreateUIMessage.id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>The role of the message. The default is <see cref="UIMessageRole.User"/>.</summary>
    public UIMessageRole? Role { get; init; }

    /// <summary>The parts of the message. It cannot be combined with <see cref="Text"/> or <see cref="Files"/>.</summary>
    public IReadOnlyList<UIMessagePart>? Parts { get; init; }

    /// <summary>The text of the message.</summary>
    public string? Text { get; init; }

    /// <summary>The files of the message.</summary>
    public IReadOnlyList<FileUIPart>? Files { get; init; }

    /// <summary>The metadata of the message.</summary>
    public JsonElement? Metadata { get; init; }

    /// <summary>The id of the user message to replace. The messages after it are removed.</summary>
    public string? MessageId { get; init; }
}

/// <summary>Options of <see cref="AbstractChat.RegenerateAsync"/>.</summary>
public sealed class ChatRegenerateOptions : ChatRequestOptions
{
    /// <summary>The id of the message to regenerate. The default is the last message.</summary>
    public string? MessageId { get; init; }
}

/// <summary>The kinds of tool output <see cref="AbstractChat.AddToolOutputAsync"/> records.</summary>
public sealed class ChatAddToolOutputOptions
{
    /// <summary>Name of the tool that was called.</summary>
    public string? Tool { get; init; }

    /// <summary>Identifier of the tool call to add output for.</summary>
    public string ToolCallId { get; init; } = string.Empty;

    /// <summary>Whether to record <c>output-available</c> or <c>output-error</c>. The default is <c>output-available</c>.</summary>
    public ToolUIPartState State { get; init; } = ToolUIPartState.OutputAvailable;

    /// <summary>The output, when the state is <c>output-available</c>.</summary>
    public JsonElement? Output { get; init; }

    /// <summary>The error text, when the state is <c>output-error</c>.</summary>
    public string? ErrorText { get; init; }

    /// <summary>Request options to be used if <see cref="ChatInit.SendAutomaticallyWhen"/> returns true.</summary>
    public ChatRequestOptions? Options { get; init; }
}

/// <summary>Options of <see cref="AbstractChat.AddToolApprovalResponseAsync"/>. Maps to <c>ChatAddToolApproveResponseFunction</c>.</summary>
public sealed class ChatAddToolApprovalResponseOptions
{
    /// <summary>The approval id.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>Whether the approval was granted or denied.</summary>
    public bool Approved { get; init; }

    /// <summary>Optional reason for the approval or denial.</summary>
    public string? Reason { get; init; }

    /// <summary>Request options to be used if <see cref="ChatInit.SendAutomaticallyWhen"/> returns true.</summary>
    public ChatRequestOptions? Options { get; init; }
}

/// <summary>
/// Abstract base of a chat. It holds the state machine of sending, streaming, stopping, resuming and queueing messages.
/// Maps to <c>AbstractChat</c>.
/// </summary>
public abstract class AbstractChat
{
    private const string TriggerResumeStream = "resume-stream";

    private readonly ChatInit _init;
    private readonly IChatTransport _transport;
    private readonly bool _queueEnabled;
    private readonly Dictionary<string, ChatRequestOptions> _queuedMessageOptions = new(
        StringComparer.Ordinal
    );
    private readonly List<int> _pendingAutomaticDecisions = [];

    // set from the moment sendAutomaticallyWhen decides to send until that request is submitted.
    // upstream has no such gap because it runs on one thread, so the queue must still wait here:
    private bool _automaticSendStarting;
    private readonly HashSet<AbortController> _pendingMessagePreparations = [];
    private Task _messagePreparationTail = Task.CompletedTask;
    private readonly HashSet<string> _interruptedMessageIds = new(StringComparer.Ordinal);
    private readonly SerialJobExecutor _jobExecutor = new();
    private readonly object _gate = new();

    private string? _id;
    private IReadOnlyList<UIMessage> _queuedMessagesFallback = [];

    // a stop or an error pauses the queue. a paused response is not waiting for the user,
    // so resuming the queue skips that check:
    private bool _isQueuePaused;

    // a user send that has to wait to send an answered approval first, with the request options of that send:
    private DeferredApprovalSend? _deferredApprovalSend;
    private string? _pendingApprovalMessageId;
    private ActiveResponse? _activeResponse;
    private ActiveResumeRequest? _activeResumeRequest;
    private StreamingUIMessageState? _resumableStreamState;
    private int _activeStopCount;
    private int _stopGeneration;

    /// <summary>Creates a chat. Maps to the constructor of <c>AbstractChat</c>, which receives the state in its options.</summary>
    protected AbstractChat(ChatInit init, IChatState state)
    {
        _init = init ?? throw new ArgumentNullException(nameof(init));
        State = state ?? throw new ArgumentNullException(nameof(state));
        _id = init.Id;
        _transport = init.Transport ?? new DefaultChatTransport();
        GenerateId = init.GenerateId ?? IdGenerator.Generate;
        _queueEnabled = init.ExperimentalQueue;
    }

    // the wait that lets a StopAsync which follows SendMessageAsync run before the message is pushed. It is only
    // as long as this delay, because .NET has no microtask queue. A test sets it to order the two itself:
    internal Func<Task> YieldToStop { get; set; } = static () => Task.Delay(1);

    /// <summary>A unique identifier for the chat. It is generated when first accessed.</summary>
    public string Id
    {
        get
        {
            lock (_gate)
            {
                return _id ??= GenerateId();
            }
        }
    }

    /// <summary>Generates the ids of messages and of the chat.</summary>
    public Func<string> GenerateId { get; }

    /// <summary>
    /// The status of the chat: <see cref="ChatStatus.Submitted"/> while the message waits for the start of the response stream,
    /// <see cref="ChatStatus.Streaming"/> while the response streams in, <see cref="ChatStatus.Ready"/> when the full response
    /// has been processed and <see cref="ChatStatus.Error"/> when the request failed.
    /// </summary>
    public ChatStatus Status => State.Status;

    /// <summary>The error of the last request, if any.</summary>
    public Exception? Error => State.Error;

    /// <summary>The messages of the chat.</summary>
    public IReadOnlyList<UIMessage> Messages
    {
        get => State.Messages;
        set => State.Messages = value;
    }

    /// <summary>The last message of the chat, if any.</summary>
    public UIMessage? LastMessage =>
        State.Messages.Count == 0 ? null : State.Messages[State.Messages.Count - 1];

    /// <summary>Experimental. Messages that wait to be sent when <see cref="ChatInit.ExperimentalQueue"/> is enabled, in the order they will be sent.</summary>
    public IReadOnlyList<UIMessage> ExperimentalQueuedMessages =>
        State is IQueuedMessagesChatState queued
            ? queued.ExperimentalQueuedMessages
            : _queuedMessagesFallback;

    /// <summary>The state of the chat.</summary>
    protected IChatState State { get; }

    /// <summary>Sets the status and the error. Maps to <c>setStatus</c>.</summary>
    protected void SetStatus(ChatStatus status, Exception? error = null)
    {
        if (Status == status)
        {
            if (!ReferenceEquals(Error, error))
            {
                State.Error = error;
            }

            return;
        }

        if (status == ChatStatus.Submitted)
        {
            lock (_gate)
            {
                _automaticSendStarting = false;
            }
        }

        State.Status = status;
        State.Error = error;
    }

    /// <summary>Experimental. Removes a queued message so it is not sent.</summary>
    public void ExperimentalRemoveQueuedMessage(string id)
    {
        _queuedMessageOptions.Remove(id);
        SetQueuedMessages(ExperimentalQueuedMessages.Where(message => message.Id != id).ToList());
    }

    /// <summary>
    /// Experimental. Stops the response in progress and sends the queued message with the given id next.
    /// The rest of the queue is sent after it.
    /// </summary>
    public async Task ExperimentalSendQueuedMessageNowAsync(string id)
    {
        var message = ExperimentalQueuedMessages.FirstOrDefault(queued => queued.Id == id);
        if (message == null)
        {
            return;
        }

        SetQueuedMessages([
            message,
            .. ExperimentalQueuedMessages.Where(queued => queued.Id != id),
        ]);

        var stopGeneration = Volatile.Read(ref _stopGeneration) + 1;
        await StopAsync().ConfigureAwait(false);

        if (stopGeneration != Volatile.Read(ref _stopGeneration))
        {
            return;
        }

        _queuedMessageOptions.TryGetValue(id, out var options);
        await ResumeQueueAsync(stopGeneration, skipWaitForUser: true, options)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a message, or the answered tool approvals when <paramref name="message"/> is null. This triggers the API call
    /// to fetch the assistant's response. If <see cref="SendMessageInput.MessageId"/> is provided, the message is replaced.
    /// Maps to <c>sendMessage</c>.
    /// </summary>
    public async Task SendMessageAsync(
        SendMessageInput? message = null,
        ChatRequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        // upstream starts a request in one synchronous step. here a stop on another thread can run in
        // between, so a stop from this point on cancels the request of this send:
        var stopGeneration = Volatile.Read(ref _stopGeneration);

        if (message == null)
        {
            await SendApprovalResponsesAsync(options, stopGeneration, cancellationToken)
                .ConfigureAwait(false);
            return;
        }

        if (message.Parts != null && (message.Text != null || message.Files != null))
        {
            throw new ArgumentException(
                "A message cannot have parts together with text or files.",
                nameof(message)
            );
        }

        // Upstream continues each sendMessage() in a microtask, after the caller's synchronous code and in call
        // order. A stop() right after sendMessage() therefore lands before the message is pushed, and a message
        // sent right after another one sees that request in progress. Each text send takes a turn here: YieldToStop
        // gives a following StopAsync the time to run first, and the turn is released once the previous send has
        // started its request.
        TaskCompletionSource<bool>? turn = null;

        try
        {
            IReadOnlyList<UIMessagePart> parts;
            if (message.Text != null || message.Files != null)
            {
                var abortController = new AbortController();
                Task previousTurn;
                turn = new TaskCompletionSource<bool>(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                lock (_gate)
                {
                    _pendingMessagePreparations.Add(abortController);
                    previousTurn = _messagePreparationTail;
                    _messagePreparationTail = turn.Task;
                }

                try
                {
                    if (message.Files == null)
                    {
                        // upstream awaits convertFileListToFileUIParts here, which yields to a stop
                        await YieldToStop().ConfigureAwait(false);
                    }

                    await previousTurn.ConfigureAwait(false);

                    parts =
                    [
                        .. message.Files ?? [],
                        .. message.Text != null
                            ? new UIMessagePart[] { new TextUIPart(message.Text) }
                            : [],
                    ];
                }
                finally
                {
                    lock (_gate)
                    {
                        _pendingMessagePreparations.Remove(abortController);
                    }
                }

                if (abortController.Signal.Aborted)
                {
                    return;
                }
            }
            else
            {
                parts = message.Parts ?? [];
            }

            if (
                _queueEnabled
                && message.MessageId == null
                && (
                    IsRequestInProgress()
                    || IsWaitingForUser()
                    || ExperimentalQueuedMessages.Count > 0
                )
            )
            {
                var queuedMessage = new UIMessage(message.Role ?? UIMessageRole.User, parts)
                {
                    Id = message.Id ?? GenerateId(),
                    Metadata = message.Metadata,
                };

                if (options != null)
                {
                    _queuedMessageOptions[queuedMessage.Id] = options;
                }

                SetQueuedMessages([.. ExperimentalQueuedMessages, queuedMessage]);

                turn?.TrySetResult(true);

                // a stopped response is not waiting for the user anymore, so resuming a
                // paused queue skips that check:
                await ResumeQueueAsync(stopGeneration, skipWaitForUser: _isQueuePaused, options)
                    .ConfigureAwait(false);
                return;
            }

            if (message.MessageId != null)
            {
                var stopTask = ClearQueueForHistoryChangeAsync();
                if (stopTask != null)
                {
                    await stopTask.ConfigureAwait(false);
                    // the stop of this edit does not cancel its own request. like upstream, neither
                    // does another stop that runs while that one is waited for:
                    stopGeneration = Volatile.Read(ref _stopGeneration);
                }

                var messageIndex = IndexOfMessage(message.MessageId);

                if (messageIndex == -1)
                {
                    throw new InvalidArgumentError(
                        "message.messageId",
                        message.MessageId,
                        "message with id " + message.MessageId + " not found"
                    );
                }

                if (State.Messages[messageIndex].Role != UIMessageRole.User)
                {
                    throw new InvalidArgumentError(
                        "message.messageId",
                        message.MessageId,
                        "message with id " + message.MessageId + " is not a user message"
                    );
                }

                // remove all messages after the message with the given id
                State.Messages = State.Messages.Take(messageIndex + 1).ToList();

                // update the message with the new content
                State.ReplaceMessage(
                    messageIndex,
                    new UIMessage(message.Role ?? UIMessageRole.User, parts)
                    {
                        Id = message.Id ?? message.MessageId,
                        Metadata = message.Metadata,
                    }
                );
            }
            else
            {
                State.PushMessage(
                    new UIMessage(message.Role ?? UIMessageRole.User, parts)
                    {
                        Id = message.Id ?? GenerateId(),
                        Metadata = message.Metadata,
                    }
                );
            }

            // sending a new message is the user taking over after a stop or an error:
            _isQueuePaused = false;

            // the request has set its status when MakeRequestAsync returns its task, so the next send sees it
            var request = MakeRequestAsync(
                new MakeRequestOptions(
                    "submit-message",
                    message.MessageId,
                    options,
                    stopGeneration
                ),
                cancellationToken
            );
            turn?.TrySetResult(true);
            await request.ConfigureAwait(false);
        }
        finally
        {
            turn?.TrySetResult(true);
        }
    }

    /// <summary>
    /// Regenerates the assistant message with the provided message id.
    /// If no message id is provided, the last assistant message is regenerated.
    /// </summary>
    public async Task RegenerateAsync(
        ChatRegenerateOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var stopTask = ClearQueueForHistoryChangeAsync();
        if (stopTask != null)
        {
            await stopTask.ConfigureAwait(false);
        }

        // the stop of this regeneration does not cancel its own request:
        var stopGeneration = Volatile.Read(ref _stopGeneration);

        var messageId = options?.MessageId;
        var messageIndex = messageId == null ? State.Messages.Count - 1 : IndexOfMessage(messageId);

        if (messageIndex == -1)
        {
            throw new InvalidArgumentError(
                "messageId",
                messageId,
                "message " + messageId + " not found"
            );
        }

        // set the messages to the message before the assistant message
        State.Messages = State
            .Messages.Take(
                // if the message is a user message, we need to include it in the request:
                Messages[messageIndex].Role == UIMessageRole.Assistant
                    ? messageIndex
                    : messageIndex + 1
            )
            .ToList();

        await MakeRequestAsync(
                new MakeRequestOptions("regenerate-message", messageId, options, stopGeneration),
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    /// <summary>Attempts to resume an ongoing streaming response.</summary>
    public Task ResumeStreamAsync(
        ChatRequestOptions? options = null,
        CancellationToken cancellationToken = default
    ) =>
        MakeRequestAsync(
            new MakeRequestOptions(
                TriggerResumeStream,
                null,
                options,
                Volatile.Read(ref _stopGeneration)
            ),
            cancellationToken
        );

    /// <summary>
    /// Resumes the stream if the latest response ended with a resumable network disconnect. If a response is still active,
    /// it waits for it to settle first so disconnects reported shortly after the caller's trigger are handled.
    /// Maps to <c>~resumeStreamIfDisconnected</c>.
    /// </summary>
    public async Task ResumeStreamIfDisconnectedAsync(
        Func<bool>? shouldResume = null,
        CancellationToken cancellationToken = default
    )
    {
        var activeResponse = _activeResponse;

        if (_resumableStreamState == null && activeResponse != null)
        {
            await activeResponse.CompletionTask.ConfigureAwait(false);

            if (!ReferenceEquals(_resumableStreamState, activeResponse.State))
            {
                return;
            }
        }

        if (_resumableStreamState != null && (shouldResume?.Invoke() ?? true))
        {
            await ResumeStreamAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Clears the error state and sets the status to ready if the chat is in an error state.</summary>
    public void ClearError()
    {
        if (Status == ChatStatus.Error)
        {
            State.Error = null;
            SetStatus(ChatStatus.Ready);
        }
    }

    /// <summary>Adds a tool approval response to the chat. Maps to <c>addToolApprovalResponse</c>.</summary>
    public Task AddToolApprovalResponseAsync(ChatAddToolApprovalResponseOptions response) =>
        _jobExecutor.RunAsync(async () =>
        {
            var stopGeneration = Volatile.Read(ref _stopGeneration);
            var messages = State.Messages;

            var messageIndex = -1;
            for (var i = 0; i < messages.Count && messageIndex == -1; i++)
            {
                if (messages[i].Parts.Any(part => IsApprovalRequested(part, response.Id)))
                {
                    messageIndex = i;
                }
            }

            if (messageIndex != -1)
            {
                var message = messages[messageIndex];

                // update the message to trigger an immediate UI update
                State.ReplaceMessage(messageIndex, UpdateApprovalParts(message, response));
                _pendingApprovalMessageId = message.Id;
            }

            // update the active response if it exists
            if (_activeResponse is { } active)
            {
                active.State.Message = UIMessageJson.ToJson(
                    UpdateApprovalParts(UIMessageJson.FromJson(active.State.Message), response)
                );
            }

            // automatically send the message if the sendAutomaticallyWhen function returns true
            if (
                messageIndex != -1
                && Status != ChatStatus.Streaming
                && Status != ChatStatus.Submitted
                && _init.SendAutomaticallyWhen != null
            )
            {
                var shouldSend = await ShouldSendAutomaticallyAsync(messages[messageIndex].Id)
                    .ConfigureAwait(false);

                if (shouldSend)
                {
                    // no await to avoid deadlocking
                    FireAndForget(
                        RunAutomaticRequestAsync(
                            generation =>
                                MakeRequestForToolApprovalAsync(
                                    messages[messageIndex].Id,
                                    messageIndex,
                                    response.Options,
                                    generation,
                                    CancellationToken.None
                                ),
                            shouldSend
                        )
                    );
                    return;
                }
            }

            // no await to avoid deadlocking
            FireAndForget(SettleQueueAsync(stopGeneration));
        });

    /// <summary>Adds a tool output to the chat. Maps to <c>addToolOutput</c>.</summary>
    public Task AddToolOutputAsync(ChatAddToolOutputOptions output) =>
        _jobExecutor.RunAsync(async () =>
        {
            var stopGeneration = Volatile.Read(ref _stopGeneration);
            var messages = State.Messages;

            var messageIndex = -1;
            for (var i = 0; i < messages.Count && messageIndex == -1; i++)
            {
                if (
                    messages[i]
                        .Parts.Any(part =>
                            part is ToolUIPart tool && tool.ToolCallId == output.ToolCallId
                        )
                )
                {
                    messageIndex = i;
                }
            }

            if (messageIndex != -1)
            {
                // update the message to trigger an immediate UI update
                State.ReplaceMessage(
                    messageIndex,
                    UpdateOutputParts(messages[messageIndex], output)
                );
            }

            // update the active response if it exists
            if (_activeResponse is { } active)
            {
                active.State.Message = UIMessageJson.ToJson(
                    UpdateOutputParts(UIMessageJson.FromJson(active.State.Message), output)
                );
            }

            // automatically send the message if the sendAutomaticallyWhen function returns true
            if (
                messageIndex != -1
                && Status != ChatStatus.Streaming
                && Status != ChatStatus.Submitted
                && _init.SendAutomaticallyWhen != null
            )
            {
                var shouldSend = await ShouldSendAutomaticallyAsync(messages[messageIndex].Id)
                    .ConfigureAwait(false);

                if (shouldSend)
                {
                    // no await to avoid deadlocking
                    FireAndForget(
                        RunAutomaticRequestAsync(
                            generation =>
                                MakeRequestAsync(
                                    new MakeRequestOptions(
                                        "submit-message",
                                        messages[messageIndex].Id,
                                        output.Options,
                                        generation
                                    ),
                                    CancellationToken.None
                                ),
                            shouldSend
                        )
                    );
                    return;
                }
            }

            // the tool result can be what the queue was waiting for. no await to avoid deadlocking:
            FireAndForget(SettleQueueAsync(stopGeneration));
        });

    /// <summary>
    /// Aborts the current request, keeps the generated tokens if any, and waits for the request pipeline to finish.
    /// Maps to <c>stop</c>.
    /// </summary>
    public async Task StopAsync()
    {
        Interlocked.Increment(ref _activeStopCount);
        ActiveResumeRequest? activeResumeRequest;
        ActiveResponse? activeResponse;
        lock (_gate)
        {
            Interlocked.Increment(ref _stopGeneration);
            _deferredApprovalSend = null;
            activeResumeRequest = _activeResumeRequest;
            activeResponse = _activeResponse;
        }

        try
        {
            AbortController[] preparations;
            lock (_gate)
            {
                preparations = [.. _pendingMessagePreparations];
            }

            foreach (var controller in preparations)
            {
                controller.Abort();
            }

            activeResumeRequest?.AbortController.Abort();
            activeResponse?.AbortController.Abort();

            if (activeResumeRequest != null)
            {
                await activeResumeRequest.CompletionTask.ConfigureAwait(false);
            }

            if (activeResponse != null)
            {
                await activeResponse.CompletionTask.ConfigureAwait(false);
            }

            // Stream cancellation can complete while a processing job is still blocked in onToolCall.
            // Drain that job and any message update it queued.
            await _jobExecutor.WaitForIdleAsync().ConfigureAwait(false);

            // a stop pauses the queue even when no response was running, e.g. while
            // the assistant waits for a tool approval:
            _isQueuePaused = true;
        }
        finally
        {
            Interlocked.Decrement(ref _activeStopCount);
        }
    }

    /// <summary>Stops active work and releases resources owned by the chat transport. Maps to <c>dispose</c>.</summary>
    public async Task DisposeAsync()
    {
        await StopAsync().ConfigureAwait(false);
        _transport.Close();
    }

    private static bool IsApprovalRequested(UIMessagePart part, string approvalId) =>
        part is ToolUIPart { State: ToolUIPartState.ApprovalRequested, Approval: { } approval }
        && approval.Id == approvalId;

    private static string StateName(ToolUIPartState state) =>
        state switch
        {
            ToolUIPartState.InputStreaming => "input-streaming",
            ToolUIPartState.InputAvailable => "input-available",
            ToolUIPartState.ApprovalRequested => "approval-requested",
            ToolUIPartState.ApprovalResponded => "approval-responded",
            ToolUIPartState.OutputAvailable => "output-available",
            ToolUIPartState.OutputError => "output-error",
            _ => "output-denied",
        };

    private static UIMessage UpdateApprovalParts(
        UIMessage message,
        ChatAddToolApprovalResponseOptions response
    )
    {
        var json = UIMessageJson.ToJson(message);
        foreach (var node in (JsonArray)json["parts"]!)
        {
            if (
                node is JsonObject part
                && UIMessageJson.IsToolPart(part)
                && (string?)part["state"] == "approval-requested"
                && part["approval"] is JsonObject approval
                && (string?)approval["id"] == response.Id
            )
            {
                part["state"] = "approval-responded";
                approval["id"] = response.Id;
                approval["approved"] = response.Approved;
                if (response.Reason != null)
                {
                    approval["reason"] = response.Reason;
                }
                else
                {
                    approval.Remove("reason");
                }
            }
        }

        return UIMessageJson.FromJson(json);
    }

    private static UIMessage UpdateOutputParts(UIMessage message, ChatAddToolOutputOptions output)
    {
        var json = UIMessageJson.ToJson(message);
        foreach (var node in (JsonArray)json["parts"]!)
        {
            if (
                node is not JsonObject part
                || !UIMessageJson.IsToolPart(part)
                || (string?)part["toolCallId"] != output.ToolCallId
            )
            {
                continue;
            }

            // Output states can only retain approvals that were granted.
            if (
                part["approval"] is JsonObject approval
                && approval["approved"] is JsonValue approved
            )
            {
                if (!(approved.TryGetValue<bool>(out var granted) && granted))
                {
                    part.Remove("approval");
                }
            }
            else
            {
                part.Remove("approval");
            }

            if (output.State == ToolUIPartState.OutputError)
            {
                part["state"] = "output-error";
                part.Remove("output");
                part["errorText"] = output.ErrorText;
            }
            else
            {
                part["state"] = "output-available";
                part.Remove("errorText");
                if (output.Output is { } value)
                {
                    part["output"] = value.ToNode();
                }
                else
                {
                    part.Remove("output");
                }
            }
        }

        return UIMessageJson.FromJson(json);
    }

    private static bool IsAbortOrCancellation(Exception error) =>
        error is OperationCanceledException;

    private static bool IsDisconnectError(Exception error) =>
        error is HttpRequestException or IOException
        || error.InnerException is HttpRequestException or IOException;

    private static void FireAndForget(Task task) =>
        _ = task.ContinueWith(
            static t => _ = t.Exception,
            CancellationToken.None,
            TaskContinuationOptions.OnlyOnFaulted,
            TaskScheduler.Default
        );

    private int IndexOfMessage(string id)
    {
        var messages = State.Messages;
        for (var i = 0; i < messages.Count; i++)
        {
            if (messages[i].Id == id)
            {
                return i;
            }
        }

        return -1;
    }

    private int LastIndexOfMessage(string id)
    {
        var messages = State.Messages;
        for (var i = messages.Count - 1; i >= 0; i--)
        {
            if (messages[i].Id == id)
            {
                return i;
            }
        }

        return -1;
    }

    private void SetQueuedMessages(IReadOnlyList<UIMessage> queuedMessages)
    {
        if (State is IQueuedMessagesChatState queued)
        {
            queued.ExperimentalQueuedMessages = queuedMessages;
        }
        else
        {
            _queuedMessagesFallback = queuedMessages;
        }
    }

    // the user sending a message resumes a paused queue (after a stop, an error
    // or an interruption). an answered approval that was not sent yet goes
    // first, the queue continues when its response finishes. a stop that happened
    // after the caller captured `stopGeneration` cancels the resume:
    private async Task ResumeQueueAsync(
        int stopGeneration,
        bool skipWaitForUser,
        ChatRequestOptions? options
    )
    {
        var hasUnsentApprovalResponse = HasUnsentApprovalResponse();
        var isRequestInProgress = IsRequestInProgress();

        lock (_gate)
        {
            if (stopGeneration != Volatile.Read(ref _stopGeneration))
            {
                return;
            }

            _isQueuePaused = false;

            // a pending sendAutomaticallyWhen decision can still send the approval.
            // if it does not, the queue sends it first when it settles:
            if (hasUnsentApprovalResponse && isRequestInProgress)
            {
                _deferredApprovalSend = new DeferredApprovalSend(options);
            }
        }

        if (hasUnsentApprovalResponse && !isRequestInProgress)
        {
            await SendApprovalResponsesAsync(options, stopGeneration, CancellationToken.None)
                .ConfigureAwait(false);
            return;
        }

        await SettleQueueAsync(stopGeneration, skipWaitForUser).ConfigureAwait(false);
    }

    // editing a message or regenerating rewrites the history that the queued
    // messages were sent after, so they are dropped together with the response
    // in progress:
    private Task? ClearQueueForHistoryChangeAsync()
    {
        if (!_queueEnabled)
        {
            return null;
        }

        _queuedMessageOptions.Clear();
        SetQueuedMessages([]);
        _deferredApprovalSend = null;

        return IsRequestInProgress() ? StopAsync() : null;
    }

    // a pending sendAutomaticallyWhen decision can still start a request, so the
    // queue waits for it like for a response in progress. a stop invalidates the
    // decisions that were pending, so they no longer hold the queue:
    private bool IsStoppedSince(int stopGeneration) =>
        stopGeneration != Volatile.Read(ref _stopGeneration);

    private bool IsRequestInProgress()
    {
        lock (_gate)
        {
            return _automaticSendStarting
                || _pendingAutomaticDecisions.Contains(Volatile.Read(ref _stopGeneration))
                || _activeResponse != null
                || Status == ChatStatus.Submitted
                || Status == ChatStatus.Streaming;
        }
    }

    // the assistant waits for the user when the last message has a tool call
    // without a result or an approval that has not been sent yet:
    private bool IsWaitingForUser()
    {
        var lastMessage = LastMessage;

        return lastMessage is { Role: UIMessageRole.Assistant }
            && lastMessage.Parts.Any(part =>
                part is ToolUIPart tool
                && (
                    tool.State
                        is ToolUIPartState.ApprovalRequested
                            or ToolUIPartState.ApprovalResponded
                    || (
                        tool.ProviderExecuted != true
                        && tool.State
                            is ToolUIPartState.InputStreaming
                                or ToolUIPartState.InputAvailable
                    )
                )
            );
    }

    // an answered approval has to reach the model before the next user message,
    // otherwise its tool call is left without a result:
    private bool HasUnsentApprovalResponse()
    {
        var lastMessage = LastMessage;

        return lastMessage is { Role: UIMessageRole.Assistant }
            && lastMessage.Parts.Any(part =>
                part is ToolUIPart { State: ToolUIPartState.ApprovalResponded }
            )
            && !lastMessage.Parts.Any(part =>
                part is ToolUIPart tool
                && (
                    tool.State == ToolUIPartState.ApprovalRequested
                    || (
                        tool.ProviderExecuted != true
                        && tool.State
                            is ToolUIPartState.InputStreaming
                                or ToolUIPartState.InputAvailable
                    )
                )
            );
    }

    // every path that can leave the chat idle ends here. the queue then either
    // sends its next message, stays paused until the user sends again, or waits
    // for the user to answer a tool call. a stop that happened after the caller
    // captured `stopGeneration` cancels the send:
    private async Task SettleQueueAsync(int? stopGeneration = null, bool skipWaitForUser = false)
    {
        var expected = stopGeneration ?? Volatile.Read(ref _stopGeneration);

        if (
            _isQueuePaused
            || IsRequestInProgress()
            || Volatile.Read(ref _activeStopCount) > 0
            || expected != Volatile.Read(ref _stopGeneration)
        )
        {
            return;
        }

        var deferredApprovalSend = _deferredApprovalSend;
        _deferredApprovalSend = null;
        if (deferredApprovalSend != null && HasUnsentApprovalResponse())
        {
            await SendApprovalResponsesAsync(
                    deferredApprovalSend.Options,
                    expected,
                    CancellationToken.None
                )
                .ConfigureAwait(false);
            return;
        }

        var queue = ExperimentalQueuedMessages;
        if (queue.Count == 0 || (!skipWaitForUser && IsWaitingForUser()))
        {
            return;
        }

        var message = queue[0];
        _queuedMessageOptions.TryGetValue(message.Id, out var options);
        _queuedMessageOptions.Remove(message.Id);
        SetQueuedMessages(queue.Skip(1).ToList());

        State.PushMessage(message);

        await MakeRequestAsync(
                new MakeRequestOptions("submit-message", null, options, expected),
                CancellationToken.None
            )
            .ConfigureAwait(false);
    }

    // sendMessage() without a message sends the answered tool approvals:
    private async Task SendApprovalResponsesAsync(
        ChatRequestOptions? options,
        int stopGeneration,
        CancellationToken cancellationToken
    )
    {
        var messageId = _pendingApprovalMessageId;

        if (messageId == null)
        {
            messageId = LastMessage?.Id;

            // When hydrating a chat with an already-responded approval, continue the most recent
            // matching assistant message so result chunks can resolve its tool invocation.
            for (var i = State.Messages.Count - 1; i >= 0; i--)
            {
                var candidate = State.Messages[i];
                if (
                    candidate.Role == UIMessageRole.Assistant
                    && candidate.Parts.Any(part =>
                        part is ToolUIPart { State: ToolUIPartState.ApprovalResponded }
                    )
                )
                {
                    messageId = candidate.Id;
                    break;
                }
            }
        }

        var consumesPendingApproval = messageId != null && messageId == _pendingApprovalMessageId;
        var pendingApprovalMessageIndex = consumesPendingApproval ? IndexOfMessage(messageId!) : -1;

        await MakeRequestForToolApprovalAsync(
                messageId,
                pendingApprovalMessageIndex,
                options,
                stopGeneration,
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    private async Task<bool> ShouldSendAutomaticallyAsync(string? messageId = null)
    {
        messageId ??= LastMessage?.Id;

        bool IsInterrupted(string? id)
        {
            if (id == null)
            {
                return false;
            }

            lock (_gate)
            {
                return _interruptedMessageIds.Contains(id);
            }
        }

        if (
            _init.SendAutomaticallyWhen == null
            || IsInterrupted(messageId)
            || IsInterrupted(LastMessage?.Id)
        )
        {
            return false;
        }

        var stopGeneration = Volatile.Read(ref _stopGeneration);
        lock (_gate)
        {
            _pendingAutomaticDecisions.Add(stopGeneration);
        }

        bool result;
        try
        {
            result = await _init.SendAutomaticallyWhen(State.Messages).ConfigureAwait(false);
        }
        catch
        {
            lock (_gate)
            {
                _pendingAutomaticDecisions.Remove(stopGeneration);
            }

            throw;
        }

        // the decision stops holding the queue and the send starting takes over in one step:
        lock (_gate)
        {
            _pendingAutomaticDecisions.Remove(stopGeneration);
            result = result && !IsInterrupted(messageId) && !IsInterrupted(LastMessage?.Id);
            _automaticSendStarting |= result;
        }

        return result;
    }

    private async Task<bool> RunAutomaticRequestAsync(
        Func<int, Task<bool>> request,
        bool? shouldSend = null
    )
    {
        var stopGeneration = Volatile.Read(ref _stopGeneration);
        var startedWhileStopping = Volatile.Read(ref _activeStopCount) > 0;

        if (!(shouldSend ?? await ShouldSendAutomaticallyAsync().ConfigureAwait(false)))
        {
            return false;
        }

        var isRefused = false;
        bool isSent;
        try
        {
            isSent = await StartAutomaticRequestAsync(
                    async generation =>
                        isRefused = !await request(generation).ConfigureAwait(false),
                    stopGeneration,
                    startedWhileStopping
                )
                .ConfigureAwait(false);
        }
        finally
        {
            lock (_gate)
            {
                _automaticSendStarting = false;
            }
        }

        // a refused request never settles the queue itself, and a message sent after the stop may wait in it:
        if (isRefused)
        {
            await SettleQueueAsync().ConfigureAwait(false);
        }

        return isSent;
    }

    private async Task<bool> StartAutomaticRequestAsync(
        Func<int, Task> request,
        int stopGeneration,
        bool startedWhileStopping
    )
    {
        // A stop invalidates automatic requests that were pending when it started,
        // including requests queued by callback-driven tool updates.
        if (
            startedWhileStopping
            || stopGeneration != Volatile.Read(ref _stopGeneration)
            || Volatile.Read(ref _activeStopCount) > 0
        )
        {
            return false;
        }

        await request(stopGeneration).ConfigureAwait(false);
        return true;
    }

    private async Task<bool> MakeRequestForToolApprovalAsync(
        string? messageId,
        int messageIndex,
        ChatRequestOptions? options,
        int stopGeneration,
        CancellationToken cancellationToken
    )
    {
        _deferredApprovalSend = null;

        // checked and cleared in one step, so a newer pending approval is never cleared. the exchange compares
        // references, so it takes the instance that was checked:
        var pending = _pendingApprovalMessageId;
        var consumesPendingApproval =
            messageId != null
            && messageId == pending
            && ReferenceEquals(
                Interlocked.CompareExchange(ref _pendingApprovalMessageId, null, pending),
                pending
            );

        var isStarted = await MakeRequestAsync(
                new MakeRequestOptions("submit-message", messageId, options, stopGeneration),
                cancellationToken
            )
            .ConfigureAwait(false);

        if (consumesPendingApproval && (!isStarted || Status == ChatStatus.Error))
        {
            // restore only while no newer approval is pending, checked and written in one step:
            Interlocked.CompareExchange(
                ref _pendingApprovalMessageId,
                messageIndex >= 0 && messageIndex < State.Messages.Count
                    ? State.Messages[messageIndex].Id
                    : messageId,
                null
            );
        }

        return isStarted;
    }

    // false when a stop refused the request before it started:
    private async Task<bool> MakeRequestAsync(
        MakeRequestOptions options,
        CancellationToken cancellationToken
    )
    {
        var completion = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );

        try
        {
            await MakeRequestImplAsync(options, completion.Task, cancellationToken)
                .ConfigureAwait(false);
            return !options.IsRefused;
        }
        finally
        {
            completion.TrySetResult(true);
        }
    }

    private async Task MakeRequestImplAsync(
        MakeRequestOptions request,
        Task completionTask,
        CancellationToken cancellationToken
    )
    {
        var trigger = request.Trigger;
        var messageId = request.MessageId;
        var isResume = trigger == TriggerResumeStream;

        // a stop on another thread came after the caller decided to start this request:
        if (IsStoppedSince(request.StopGeneration))
        {
            request.IsRefused = true;
            return;
        }

        if (!isResume)
        {
            _resumableStreamState = null;
        }

        var abortController = new AbortController();
        using var callerRegistration = cancellationToken.CanBeCanceled
            ? cancellationToken.Register(() => abortController.Abort())
            : default;
        var activeResumeRequest = isResume
            ? new ActiveResumeRequest(abortController, completionTask)
            : null;

        if (activeResumeRequest != null)
        {
            ActiveResumeRequest? previousResumeRequest;
            lock (_gate)
            {
                if (IsStoppedSince(request.StopGeneration))
                {
                    request.IsRefused = true;
                    return;
                }

                previousResumeRequest = _activeResumeRequest;
                _activeResumeRequest = activeResumeRequest;
            }

            previousResumeRequest?.AbortController.Abort();
        }

        bool IsCurrentRequest() =>
            activeResumeRequest == null
            || ReferenceEquals(_activeResumeRequest, activeResumeRequest);

        void ClearActiveResumeRequest()
        {
            lock (_gate)
            {
                if (ReferenceEquals(_activeResumeRequest, activeResumeRequest))
                {
                    _activeResumeRequest = null;
                }
            }
        }

        // For resume-stream, check if there's an active stream before changing status. This avoids a
        // brief flash of 'submitted' status when there is no stream to resume (e.g. on page load).
        IAsyncEnumerable<JsonObject>? resumeStream = null;
        if (isResume)
        {
            try
            {
                var reconnect = await _transport
                    .ReconnectToStreamAsync(
                        new ChatTransportReconnectToStreamOptions
                        {
                            ChatId = Id,
                            AbortSignal = abortController.Signal,
                            Metadata = request.Options?.Metadata,
                            Headers = request.Options?.Headers,
                            Body = request.Options?.Body,
                        },
                        CancellationToken.None
                    )
                    .ConfigureAwait(false);

                if (abortController.Signal.Aborted || !IsCurrentRequest())
                {
                    await CancelStreamAsync(reconnect).ConfigureAwait(false);
                    if (IsCurrentRequest())
                    {
                        SetStatus(ChatStatus.Ready);
                        _resumableStreamState = null;
                    }

                    ClearActiveResumeRequest();
                    return;
                }

                if (reconnect == null)
                {
                    SetStatus(ChatStatus.Ready);
                    _resumableStreamState = null;
                    ClearActiveResumeRequest();
                    return; // no active stream found, so we do not resume
                }

                resumeStream = reconnect;
            }
            catch (Exception error)
            {
                if (abortController.Signal.Aborted || error is OperationCanceledException)
                {
                    if (IsCurrentRequest())
                    {
                        SetStatus(ChatStatus.Ready);
                        _resumableStreamState = null;
                    }

                    ClearActiveResumeRequest();
                    return;
                }

                if (!IsCurrentRequest())
                {
                    return;
                }

                _init.OnError?.Invoke(error);
                SetStatus(ChatStatus.Error, error);
                ClearActiveResumeRequest();
                return;
            }
        }

        var lastMessage = LastMessage;
        var responseMessageIndex =
            trigger == "submit-message" && messageId != null
                ? IndexOfMessage(messageId)
                : State.Messages.Count - 1;
        var responseMessage =
            responseMessageIndex == -1 ? lastMessage : State.Messages[responseMessageIndex];
        var originalResponseMessageId = responseMessage?.Id;

        // The continued stream can start with input deltas or a tool result.
        // Keep unfinished tool parts so result chunks can find their tool call.
        var resumableResponseMessage =
            isResume
            && responseMessage is { Role: UIMessageRole.Assistant }
            && responseMessage.Parts.Any(part =>
                part is ToolUIPart tool
                && (
                    tool.State == ToolUIPartState.InputStreaming
                    || (
                        tool.State == ToolUIPartState.InputAvailable
                        && tool.ProviderExecuted == true
                    )
                    || tool.State == ToolUIPartState.ApprovalResponded
                )
            )
                ? State.Snapshot(responseMessage)
                : null;
        var usesEarlierAssistantMessage =
            responseMessageIndex != -1
            && responseMessageIndex < State.Messages.Count - 1
            && responseMessage is { Role: UIMessageRole.Assistant };

        var isAbort = false;
        var isDisconnect = false;
        var isError = false;
        ActiveResponse? activeResponse = null;

        try
        {
            JsonObject? lastForState = null;
            if (isResume)
            {
                lastForState =
                    resumableResponseMessage != null
                        ? UIMessageJson.ToJson(resumableResponseMessage)
                        : null;
            }
            else if (trigger != "regenerate-message" && responseMessage != null)
            {
                lastForState = UIMessageJson.ToJson(State.Snapshot(responseMessage));
            }

            var response = new ActiveResponse(
                isResume && _resumableStreamState != null
                    ? _resumableStreamState
                    : UIMessageStreamProcessing.CreateStreamingUIMessageState(
                        lastForState,
                        GenerateId()
                    ),
                abortController,
                completionTask
            );

            response.AbortController.Signal.AddAbortHandler(() => isAbort = true);

            // StopAsync raises the generation and reads the response under this lock, so it either finds this
            // response or this request sees the stop. upstream sets the status before this, but the response
            // has to be known first: a stop must not miss a request that shows as submitted
            lock (_gate)
            {
                if (!isResume && IsStoppedSince(request.StopGeneration))
                {
                    request.IsRefused = true;
                    return;
                }

                activeResponse = response;
                _activeResponse = response;
            }

            SetStatus(ChatStatus.Submitted);

            IAsyncEnumerable<JsonObject> stream;

            if (isResume)
            {
                stream = resumeStream!;
            }
            else if (IsStoppedSince(request.StopGeneration))
            {
                // stopped while the status changed, so the request never reaches the transport
                abortController.Abort();
                throw new OperationCanceledException();
            }
            else
            {
                stream = await _transport
                    .SendMessagesAsync(
                        new ChatTransportSendMessagesOptions
                        {
                            ChatId = Id,
                            Messages = State.Messages,
                            AbortSignal = response.AbortController.Signal,
                            Metadata = request.Options?.Metadata,
                            Headers = request.Options?.Headers,
                            Body = request.Options?.Body,
                            Trigger = trigger,
                            MessageId = messageId,
                        },
                        CancellationToken.None
                    )
                    .ConfigureAwait(false);
            }

            Task RunUpdateMessageJob(Func<UpdateMessageJobContext, Task> job) =>
                // serialize the job execution to avoid race conditions:
                _jobExecutor.RunAsync(() =>
                {
                    if (response.AbortController.Signal.Aborted)
                    {
                        return Task.CompletedTask;
                    }

                    return job(new UpdateMessageJobContext(response.State, writeOptions =>
                        {
                            if (response.AbortController.Signal.Aborted)
                            {
                                return;
                            }

                            if (writeOptions?.UpdateStatus ?? true)
                            {
                                SetStatus(ChatStatus.Streaming);
                            }

                            var message = UIMessageJson.FromJson(response.State.Message);
                            var existingMessageIndex = LastIndexOfMessage(message.Id);

                            if (existingMessageIndex != -1)
                            {
                                State.ReplaceMessage(existingMessageIndex, message);
                            }
                            else if (usesEarlierAssistantMessage)
                            {
                                var originalMessageIndex = LastIndexOfMessage(
                                    originalResponseMessageId!
                                );

                                if (originalMessageIndex != -1)
                                {
                                    State.ReplaceMessage(originalMessageIndex, message);
                                }
                                else
                                {
                                    State.PushMessage(message);
                                }
                            }
                            else
                            {
                                State.PushMessage(message);
                            }
                        }));
                });

            using var consumption = new CancellationTokenSource();
            Action cancelConsumption = () => consumption.Cancel();
            response.AbortController.Signal.AddAbortHandler(cancelConsumption);

            try
            {
                await foreach (
                    var _ in UIMessageStreamProcessing
                        .ProcessUIMessageStream(
                            stream,
                            new ProcessUIMessageStreamOptions(RunUpdateMessageJob, static error =>
                                throw error
                            )
                            {
                                ResetStateOnMessageIdChange = isResume,
                                ResetStateOnFirstMessageStart =
                                    isResume && _transport.ResumeStreamIsReplay,
                                OnToolCall = _init.OnToolCall,
                                OnData = _init.OnData,
                                MessageMetadataSchema = _init.MessageMetadataSchema,
                                DataPartSchemas = _init.DataPartSchemas,
                            },
                            consumption.Token
                        )
                        .WithCancellation(consumption.Token)
                        .ConfigureAwait(false)
                ) { }
            }
            finally
            {
                response.AbortController.Signal.RemoveAbortHandler(cancelConsumption);
            }

            if (!isAbort)
            {
                FlushStreamedMessage(response);
            }

            if (isAbort)
            {
                if (IsCurrentRequest())
                {
                    SetStatus(ChatStatus.Ready);
                    if (ReferenceEquals(_resumableStreamState, response.State))
                    {
                        _resumableStreamState = null;
                    }
                }

                return;
            }

            if (IsCurrentRequest())
            {
                SetStatus(ChatStatus.Ready);
                if (ReferenceEquals(_resumableStreamState, response.State))
                {
                    _resumableStreamState = null;
                }
            }
        }
        catch (Exception error)
        {
            // Ignore abort errors as they are expected.
            if (isAbort || IsAbortOrCancellation(error))
            {
                isAbort = true;
                if (IsCurrentRequest())
                {
                    SetStatus(ChatStatus.Ready);
                    if (ReferenceEquals(_resumableStreamState, activeResponse?.State))
                    {
                        _resumableStreamState = null;
                    }
                }

                return;
            }

            if (!IsCurrentRequest())
            {
                return;
            }

            isError = true;
            isDisconnect = IsDisconnectError(error);

            if (isDisconnect)
            {
                _resumableStreamState = activeResponse?.State;
            }
            else if (ReferenceEquals(_resumableStreamState, activeResponse?.State))
            {
                _resumableStreamState = null;
            }

            _init.OnError?.Invoke(error);

            SetStatus(ChatStatus.Error, error);
        }
        finally
        {
            try
            {
                if (activeResponse != null)
                {
                    var finishReason = activeResponse.State.FinishReason;
                    var message = UIMessageJson.FromJson(activeResponse.State.Message);
                    lock (_gate)
                    {
                        if (finishReason == "interrupted")
                        {
                            _interruptedMessageIds.Add(message.Id);
                        }
                        else if (!isAbort && !isError)
                        {
                            _interruptedMessageIds.Remove(message.Id);
                        }
                    }

                    _init.OnFinish?.Invoke(
                        new ChatOnFinishOptions
                        {
                            Message = message,
                            Messages = State.Messages,
                            IsAbort = isAbort,
                            IsDisconnect = isDisconnect,
                            IsError = isError,
                            FinishReason = finishReason,
                        }
                    );
                }
            }
            finally
            {
                // a response that did not finish (stopped, failed or interrupted)
                // pauses the queue until the user sends again. a response that finishes
                // on its own (e.g. an automatic resume) never clears the pause:
                if (isAbort || isError || activeResponse?.State.FinishReason == "interrupted")
                {
                    _isQueuePaused = true;
                }

                lock (_gate)
                {
                    if (ReferenceEquals(_activeResponse, activeResponse))
                    {
                        _activeResponse = null;
                    }
                }

                ClearActiveResumeRequest();
            }
        }

        // automatically send the message if the sendAutomaticallyWhen function returns true
        if (!isAbort && !isError && activeResponse?.State.FinishReason != "interrupted")
        {
            var stopGeneration = Volatile.Read(ref _stopGeneration);
            var sentAutomatically = await RunAutomaticRequestAsync(generation =>
                    MakeRequestAsync(
                        new MakeRequestOptions(
                            "submit-message",
                            LastMessage?.Id,
                            request.Options,
                            generation
                        ),
                        CancellationToken.None
                    )
                )
                .ConfigureAwait(false);

            // the automatic request settles the queue when it finishes. a stop while
            // sendAutomaticallyWhen was pending cancels the send too, so a stopped or
            // replaced chat never sends queued messages on its own:
            if (!sentAutomatically)
            {
                await SettleQueueAsync(stopGeneration).ConfigureAwait(false);
            }
        }
    }

    // upstream mutates the message of the chat in place, so a chunk that does not write (such as
    // start-step) is still visible in the messages. a copy of the message needs this flush:
    private void FlushStreamedMessage(ActiveResponse response)
    {
        var message = UIMessageJson.FromJson(response.State.Message);
        var index = LastIndexOfMessage(message.Id);
        if (
            index != -1
            && !JsonNode.DeepEquals(
                UIMessageJson.ToJson(State.Messages[index]),
                response.State.Message
            )
        )
        {
            State.ReplaceMessage(index, message);
        }
    }

    private static async Task CancelStreamAsync(IAsyncEnumerable<JsonObject>? stream)
    {
        if (stream == null)
        {
            return;
        }

        try
        {
            await stream.GetAsyncEnumerator().DisposeAsync().ConfigureAwait(false);
        }
        catch
        {
            // ignored, as upstream ignores a failed cancel
        }
    }

    private sealed class ActiveResponse(
        StreamingUIMessageState state,
        AbortController abortController,
        Task completionTask
    )
    {
        public StreamingUIMessageState State { get; } = state;

        public AbortController AbortController { get; } = abortController;

        public Task CompletionTask { get; } = completionTask;
    }

    private sealed class ActiveResumeRequest(AbortController abortController, Task completionTask)
    {
        public AbortController AbortController { get; } = abortController;

        public Task CompletionTask { get; } = completionTask;
    }

    private sealed class DeferredApprovalSend(ChatRequestOptions? options)
    {
        public ChatRequestOptions? Options { get; } = options;
    }

    private sealed class MakeRequestOptions(
        string trigger,
        string? messageId,
        ChatRequestOptions? options,
        int stopGeneration
    )
    {
        public string Trigger { get; } = trigger;

        public string? MessageId { get; } = messageId;

        public ChatRequestOptions? Options { get; } = options;

        // a stop after this generation cancels the request:
        public int StopGeneration { get; } = stopGeneration;

        public bool IsRefused { get; set; }
    }
}
