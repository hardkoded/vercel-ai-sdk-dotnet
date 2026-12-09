// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Compaction;

/// <summary>Result of <see cref="SummaryMessages.ExtractSummary{TMessage}"/>. Maps to <c>ExtractSummaryResult</c>.</summary>
public sealed class ExtractSummaryResult<TMessage>
    where TMessage : ModelMessage
{
    internal ExtractSummaryResult(
        TMessage? summary,
        int summaryIndex,
        IReadOnlyList<TMessage> messages
    )
    {
        Summary = summary;
        SummaryIndex = summaryIndex;
        Messages = messages;
    }

    /// <summary>The most recent marked summary message found, or null if none exist.</summary>
    public TMessage? Summary { get; }

    /// <summary>The index of <see cref="Summary"/> in the input list, or -1 if none exist.</summary>
    public int SummaryIndex { get; }

    /// <summary>All messages excluding any marked summary messages, preserving order.</summary>
    public IReadOnlyList<TMessage> Messages { get; }
}

/// <summary>Summary message helpers for compaction. Maps to <c>summary-message.ts</c>.</summary>
public static class SummaryMessages
{
    /// <summary>
    /// Marks any model message as a compaction summary by setting <see cref="ModelMessage.Summary"/> to true on a copy of the message.
    /// <c>Summary</c> is never forwarded to model providers. Preserves the message type and its provider options. Maps to <c>markSummaryMessage</c>.
    /// </summary>
    public static TMessage MarkSummaryMessage<TMessage>(TMessage message)
        where TMessage : ModelMessage
    {
        if (message is null)
        {
            throw new ArgumentNullException(nameof(message));
        }

        return (TMessage)message.CopyWithSummary(true);
    }

    /// <summary>Creates a <c>user</c> model message marked as a compaction summary. Maps to <c>createSummaryMessage</c>.</summary>
    public static UserModelMessage CreateSummaryMessage(string content)
    {
        return MarkSummaryMessage(new UserModelMessage(content));
    }

    /// <summary>Creates a <c>user</c> model message from content parts, marked as a compaction summary. Maps to <c>createSummaryMessage</c>.</summary>
    public static UserModelMessage CreateSummaryMessage(IReadOnlyList<UserContentPart> content)
    {
        return MarkSummaryMessage(new UserModelMessage(content));
    }

    /// <summary>Returns true when <paramref name="message"/> has <see cref="ModelMessage.Summary"/> set to true. Maps to <c>isSummaryMessage</c>.</summary>
    public static bool IsSummaryMessage(ModelMessage message)
    {
        if (message is null)
        {
            throw new ArgumentNullException(nameof(message));
        }

        return message.Summary == true;
    }

    /// <summary>
    /// Extracts marked summary messages from <paramref name="messages"/> so a compaction strategy can fold the previous summary into an updated summary in place.
    /// Maps to <c>extractSummary</c>.
    /// </summary>
    public static ExtractSummaryResult<TMessage> ExtractSummary<TMessage>(
        IReadOnlyList<TMessage> messages
    )
        where TMessage : ModelMessage
    {
        if (messages is null)
        {
            throw new ArgumentNullException(nameof(messages));
        }

        TMessage? summary = null;
        var summaryIndex = -1;
        var remaining = new List<TMessage>();

        for (var i = 0; i < messages.Count; i++)
        {
            var message = messages[i];
            if (IsSummaryMessage(message))
            {
                summary = message;
                summaryIndex = i;
            }
            else
            {
                remaining.Add(message);
            }
        }

        return new ExtractSummaryResult<TMessage>(summary, summaryIndex, remaining);
    }
}
