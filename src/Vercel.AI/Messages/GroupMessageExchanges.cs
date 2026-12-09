// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Compaction;

/// <summary>Classification of an atomic exchange group returned by <see cref="MessageExchanges.GroupMessageExchanges"/>. Maps to <c>MessageExchangeKind</c>.</summary>
public enum MessageExchangeKind
{
    /// <summary>A system message.</summary>
    System,

    /// <summary>An assistant message that has only provider <c>custom</c> parts.</summary>
    Custom,

    /// <summary>A user message.</summary>
    User,

    /// <summary>An assistant message with no tool activity.</summary>
    Assistant,

    /// <summary>An assistant tool call or approval request with the tool messages that answer it.</summary>
    ToolExchange,
}

/// <summary>An atomic unit of messages that should not be split apart when slicing or compacting conversation history. Maps to <c>MessageExchange</c>.</summary>
public sealed class MessageExchange
{
    internal MessageExchange(
        MessageExchangeKind kind,
        IReadOnlyList<ModelMessage> messages,
        int startIndex,
        int endIndex
    )
    {
        Kind = kind;
        Messages = messages;
        StartIndex = startIndex;
        EndIndex = endIndex;
    }

    /// <summary>The kind of exchange.</summary>
    public MessageExchangeKind Kind { get; }

    /// <summary>The messages of the exchange.</summary>
    public IReadOnlyList<ModelMessage> Messages { get; }

    /// <summary>Inclusive start index in the original message list.</summary>
    public int StartIndex { get; }

    /// <summary>Exclusive end index in the original message list.</summary>
    public int EndIndex { get; }
}

/// <summary>Options of <see cref="MessageExchanges.SplitMessages"/>. Maps to <c>SplitMessagesOptions</c>.</summary>
public sealed class SplitMessagesOptions
{
    /// <summary>The conversation messages to partition.</summary>
    public IReadOnlyList<ModelMessage> Messages { get; init; } = Array.Empty<ModelMessage>();

    /// <summary>
    /// When true (default), keeps the current in-progress user turn (starting at the last non-summary user message through the end of history) intact in
    /// <see cref="SplitMessagesResult.Recent"/>, even if it exceeds <see cref="KeepRecentExchanges"/> or <see cref="MaxRecentTokens"/>.
    /// </summary>
    public bool KeepCurrentTurn { get; init; } = true;

    /// <summary>
    /// Number of trailing atomic exchanges to retain in <see cref="SplitMessagesResult.Recent"/>. Required without <see cref="MaxRecentTokens"/>.
    /// With <see cref="MaxRecentTokens"/> it is an optional upper bound on how many trailing exchanges to retain within the budget.
    /// </summary>
    public int? KeepRecentExchanges { get; init; }

    /// <summary>Maximum token budget for the recent exchanges, measured with <see cref="CountTokens"/>.</summary>
    public int? MaxRecentTokens { get; init; }

    /// <summary>Deterministic token counter for a message slice. Required with <see cref="MaxRecentTokens"/>.</summary>
    public Func<IReadOnlyList<ModelMessage>, int>? CountTokens { get; init; }
}

/// <summary>
/// Lossless partition of a message list along atomic exchange boundaries.
/// <c>[..System, ..Custom, ..Older, ..Recent]</c> preserves the exact input message order and references. Maps to <c>SplitMessagesResult</c>.
/// </summary>
public sealed class SplitMessagesResult
{
    internal SplitMessagesResult(
        IReadOnlyList<ModelMessage> system,
        IReadOnlyList<ModelMessage> custom,
        IReadOnlyList<ModelMessage> older,
        IReadOnlyList<ModelMessage> recent
    )
    {
        System = system;
        Custom = custom;
        Older = older;
        Recent = recent;
    }

    /// <summary>Leading <c>system</c> messages at the start of the messages.</summary>
    public IReadOnlyList<ModelMessage> System { get; }

    /// <summary>
    /// Leading assistant messages that have only <c>custom</c> parts (for example OpenAI or Anthropic native compaction items)
    /// that must remain ahead of any text summary.
    /// </summary>
    public IReadOnlyList<ModelMessage> Custom { get; }

    /// <summary>Older conversation messages safe to summarize, prune, or drop.</summary>
    public IReadOnlyList<ModelMessage> Older { get; }

    /// <summary>Recent conversation messages kept verbatim along atomic exchange boundaries.</summary>
    public IReadOnlyList<ModelMessage> Recent { get; }
}

/// <summary>Groups messages into atomic exchanges and splits them for compaction. Maps to <c>group-message-exchanges.ts</c>.</summary>
public static class MessageExchanges
{
    /// <summary>
    /// Returns true when <paramref name="message"/> is an assistant message that has only provider <c>custom</c> parts (such as native compaction checkpoints).
    /// Maps to <c>isCustomMessage</c>.
    /// </summary>
    public static bool IsCustomMessage(ModelMessage message)
    {
        if (message is null)
        {
            throw new ArgumentNullException(nameof(message));
        }

        return message is AssistantModelMessage { Parts.Count: > 0 } assistant
            && assistant.Parts.All(part => part.Type == "custom");
    }

    /// <summary>
    /// Groups <paramref name="messages"/> into atomic exchanges so callers never split an assistant tool call or approval request away from its corresponding
    /// tool results or approval responses. The grouping is lossless: the messages of the exchanges, in order, are the input messages. Maps to <c>groupMessageExchanges</c>.
    /// </summary>
    public static IReadOnlyList<MessageExchange> GroupMessageExchanges(
        IReadOnlyList<ModelMessage> messages
    )
    {
        if (messages is null)
        {
            throw new ArgumentNullException(nameof(messages));
        }

        var lastResultIndexByToolCallId = CollectLastToolResultIndices(messages);
        var exchanges = new List<MessageExchange>();
        var i = 0;

        while (i < messages.Count)
        {
            var message = messages[i];

            if (message.Role == "system")
            {
                exchanges.Add(Single(MessageExchangeKind.System, message, i));
                i++;
                continue;
            }

            if (message.Role == "user")
            {
                exchanges.Add(Single(MessageExchangeKind.User, message, i));
                i++;
                continue;
            }

            if (IsCustomMessage(message))
            {
                exchanges.Add(Single(MessageExchangeKind.Custom, message, i));
                i++;
                continue;
            }

            if (message.Role == "tool")
            {
                var toolStart = i;
                var toolGroup = new List<ModelMessage> { message };
                i++;
                while (i < messages.Count && messages[i].Role == "tool")
                {
                    toolGroup.Add(messages[i]);
                    i++;
                }

                exchanges.Add(
                    new MessageExchange(MessageExchangeKind.ToolExchange, toolGroup, toolStart, i)
                );
                continue;
            }

            // assistant message
            var pendingToolCalls = new HashSet<string>(StringComparer.Ordinal);
            var pendingApprovals = new HashSet<string>(StringComparer.Ordinal);
            var hasToolActivity = CollectPendingIds(
                message,
                i,
                pendingToolCalls,
                pendingApprovals,
                lastResultIndexByToolCallId
            );

            var nextIsTool = i + 1 < messages.Count && messages[i + 1].Role == "tool";

            if (!hasToolActivity && !nextIsTool)
            {
                exchanges.Add(Single(MessageExchangeKind.Assistant, message, i));
                i++;
                continue;
            }

            var startIndex = i;
            var group = new List<ModelMessage> { message };
            i++;

            while (i < messages.Count)
            {
                var next = messages[i];
                if (
                    next.Role == "tool"
                    || (
                        next.Role == "assistant"
                        && (pendingToolCalls.Count > 0 || pendingApprovals.Count > 0)
                    )
                )
                {
                    group.Add(next);
                    CollectPendingIds(
                        next,
                        i,
                        pendingToolCalls,
                        pendingApprovals,
                        lastResultIndexByToolCallId
                    );
                    i++;
                    continue;
                }

                break;
            }

            exchanges.Add(
                new MessageExchange(MessageExchangeKind.ToolExchange, group, startIndex, i)
            );
        }

        return exchanges;
    }

    /// <summary>Splits messages into system, custom, older, and recent messages without breaking tool-call and tool-result or approval exchanges. Maps to <c>splitMessages</c>.</summary>
    public static SplitMessagesResult SplitMessages(SplitMessagesOptions options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        if (options.MaxRecentTokens is not null && options.CountTokens is null)
        {
            throw new ArgumentException(
                "CountTokens is required with MaxRecentTokens.",
                nameof(options)
            );
        }

        if (options.MaxRecentTokens is null && options.KeepRecentExchanges is null)
        {
            throw new ArgumentException(
                "KeepRecentExchanges or MaxRecentTokens is required.",
                nameof(options)
            );
        }

        var exchanges = GroupMessageExchanges(options.Messages);

        var system = new List<ModelMessage>();
        var custom = new List<ModelMessage>();
        var cursor = 0;

        while (cursor < exchanges.Count && exchanges[cursor].Kind == MessageExchangeKind.System)
        {
            system.AddRange(exchanges[cursor].Messages);
            cursor++;
        }

        while (cursor < exchanges.Count && exchanges[cursor].Kind == MessageExchangeKind.Custom)
        {
            custom.AddRange(exchanges[cursor].Messages);
            cursor++;
        }

        var conversation = exchanges.Skip(cursor).ToList();
        if (conversation.Count == 0)
        {
            return new SplitMessagesResult(system, custom, [], []);
        }

        var recentStart = conversation.Count;

        if (options.MaxRecentTokens is { } maxRecentTokens)
        {
            var maxTokens = Math.Max(0, maxRecentTokens);
            var maxExchanges = options.KeepRecentExchanges is { } keep
                ? Math.Max(0, keep)
                : conversation.Count;

            var keptExchanges = 0;
            var candidateRecent = new List<ModelMessage>();

            for (var i = conversation.Count - 1; i >= 0; i--)
            {
                if (keptExchanges >= maxExchanges)
                {
                    break;
                }

                var nextSlice = new List<ModelMessage>(conversation[i].Messages);
                nextSlice.AddRange(candidateRecent);
                if (options.CountTokens!(nextSlice) > maxTokens)
                {
                    break;
                }

                candidateRecent.InsertRange(0, conversation[i].Messages);
                keptExchanges++;
                recentStart = i;
            }
        }
        else
        {
            var keepCount = Math.Max(0, options.KeepRecentExchanges!.Value);
            recentStart = Math.Max(0, conversation.Count - keepCount);
        }

        if (options.KeepCurrentTurn)
        {
            var currentTurnStart = -1;
            for (var i = conversation.Count - 1; i >= 0; i--)
            {
                var exchange = conversation[i];
                if (
                    exchange.Kind == MessageExchangeKind.User
                    && !SummaryMessages.IsSummaryMessage(exchange.Messages[0])
                )
                {
                    currentTurnStart = i;
                    break;
                }
            }

            if (currentTurnStart != -1)
            {
                recentStart = Math.Min(recentStart, currentTurnStart);
            }
        }

        var older = conversation.Take(recentStart).SelectMany(exchange => exchange.Messages);
        var recent = conversation.Skip(recentStart).SelectMany(exchange => exchange.Messages);

        return new SplitMessagesResult(system, custom, older.ToList(), recent.ToList());
    }

    private static MessageExchange Single(MessageExchangeKind kind, ModelMessage message, int index)
    {
        return new MessageExchange(kind, [message], index, index + 1);
    }

    private static Dictionary<string, int> CollectLastToolResultIndices(
        IReadOnlyList<ModelMessage> messages
    )
    {
        var lastResultIndex = new Dictionary<string, int>(StringComparer.Ordinal);

        for (var i = 0; i < messages.Count; i++)
        {
            switch (messages[i])
            {
                case AssistantModelMessage assistant:
                    foreach (var part in assistant.Parts)
                    {
                        if (part is AssistantToolResultPart result)
                        {
                            lastResultIndex[result.ToolCallId] = i;
                        }
                    }

                    break;
                case ToolModelMessage tool:
                    foreach (var result in tool.Results)
                    {
                        lastResultIndex[result.ToolCallId] = i;
                    }

                    break;
                case ToolApprovalResponseModelMessage { DeniedToolResult: { } denied }:
                    lastResultIndex[denied.ToolCallId] = i;
                    break;
            }
        }

        return lastResultIndex;
    }

    private static bool CollectPendingIds(
        ModelMessage message,
        int messageIndex,
        HashSet<string> pendingToolCalls,
        HashSet<string> pendingApprovals,
        IReadOnlyDictionary<string, int> lastResultIndexByToolCallId
    )
    {
        var hasToolActivity = false;

        switch (message)
        {
            case AssistantModelMessage assistant:
                foreach (var part in assistant.Parts)
                {
                    switch (part)
                    {
                        case AssistantToolCallPart call:
                            var toolCallId = call.ToolCall.ToolCallId;
                            var hasDeferredResult =
                                call.ToolCall.ProviderExecuted
                                && lastResultIndexByToolCallId.TryGetValue(toolCallId, out var last)
                                && last > messageIndex;

                            if (!call.ToolCall.ProviderExecuted || hasDeferredResult)
                            {
                                pendingToolCalls.Add(toolCallId);
                                hasToolActivity = true;
                            }

                            break;
                        case AssistantToolApprovalRequestPart request:
                            pendingApprovals.Add(request.ApprovalId);
                            hasToolActivity = true;
                            break;
                        case AssistantToolResultPart result:
                            pendingToolCalls.Remove(result.ToolCallId);
                            break;
                    }
                }

                break;
            case ToolModelMessage tool:
                foreach (var response in tool.ApprovalResponses)
                {
                    pendingApprovals.Remove(response.ApprovalId);
                }

                foreach (var result in tool.Results)
                {
                    pendingToolCalls.Remove(result.ToolCallId);
                }

                break;
            case ToolApprovalResponseModelMessage approval:
                pendingApprovals.Remove(approval.ApprovalId);
                if (approval.DeniedToolResult is { } denied)
                {
                    pendingToolCalls.Remove(denied.ToolCallId);
                }

                break;
        }

        return hasToolActivity;
    }
}
