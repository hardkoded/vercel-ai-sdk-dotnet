// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Ui;

namespace UIMessageStreamAnthropicAsyncToolCalling;

/// <summary>A chat whose changes a Blazor component can observe. It does what <c>useChat</c> does for React.</summary>
internal sealed class BlazorChat(ChatInit init, BlazorChatState state) : AbstractChat(init, state)
{
    public event Action? Changed
    {
        add => state.Changed += value;
        remove => state.Changed -= value;
    }
}

/// <summary>The state of a <see cref="BlazorChat"/>. It raises <see cref="Changed"/> after each change.</summary>
internal sealed class BlazorChatState : IChatState
{
    public event Action? Changed;

    public ChatStatus Status
    {
        get;
        set
        {
            field = value;
            Changed?.Invoke();
        }
    } = ChatStatus.Ready;

    public Exception? Error
    {
        get;
        set
        {
            field = value;
            Changed?.Invoke();
        }
    }

    // The list is replaced and never changed, so a render can read it while the response streams in.
    public IReadOnlyList<UIMessage> Messages
    {
        get;
        set
        {
            field = value;
            Changed?.Invoke();
        }
    } = [];

    public void PushMessage(UIMessage message) => Messages = [.. Messages, message];

    public void PopMessage() => Messages = [.. Messages.SkipLast(1)];

    public void ReplaceMessage(int index, UIMessage message) =>
        Messages = [.. Messages.Take(index), message, .. Messages.Skip(index + 1)];

    // Messages and their parts are immutable.
    public UIMessage Snapshot(UIMessage message) => message;
}
