// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Compaction;

/// <summary>Context passed to the <see cref="ToolResultMapping.MapToolResults"/> transform callback for each <c>tool-result</c> part. Maps to <c>MapToolResultContext</c>.</summary>
public sealed class MapToolResultContext
{
    internal MapToolResultContext(
        string toolName,
        string toolCallId,
        ToolModelMessage output,
        string role,
        int messageIndex,
        int partIndex,
        int exchangesFromEnd
    )
    {
        ToolName = toolName;
        ToolCallId = toolCallId;
        Output = output;
        Role = role;
        MessageIndex = messageIndex;
        PartIndex = partIndex;
        ExchangesFromEnd = exchangesFromEnd;
    }

    /// <summary>The tool name from the <c>tool-result</c> part.</summary>
    public string ToolName { get; }

    /// <summary>The tool call ID from the <c>tool-result</c> part.</summary>
    public string ToolCallId { get; }

    /// <summary>The current tool result output. Read <see cref="ToolModelMessage.OutputType"/>, <see cref="ToolModelMessage.OutputJson"/>, and <see cref="ToolModelMessage.OutputContent"/>.</summary>
    public ToolModelMessage Output { get; }

    /// <summary>Whether the <c>tool-result</c> lives in a client <c>tool</c> message or a provider-executed <c>assistant</c> message.</summary>
    public string Role { get; }

    /// <summary>Index of the message in the input <c>messages</c> list.</summary>
    public int MessageIndex { get; }

    /// <summary>Index of the part inside the message content.</summary>
    public int PartIndex { get; }

    /// <summary>
    /// Distance from the most recent exchange that contains a <c>tool-result</c>:
    /// 0 for the latest tool-result exchange, 1 for the one before it, and so on.
    /// </summary>
    public int ExchangesFromEnd { get; }
}

/// <summary>Transforms tool results in a message list. Maps to <c>map-tool-results.ts</c>.</summary>
public static class ToolResultMapping
{
    /// <summary>
    /// Transforms <c>tool-result</c> outputs in <paramref name="messages"/> without deleting tool exchanges. Useful for truncating oversized outputs or
    /// swapping them for external storage references. Returning null from <paramref name="transform"/> leaves that part untouched. A replacement is a
    /// <see cref="ToolModelMessage"/> that carries the new output, for example <c>new ToolModelMessage(id, name, "text", false, "text")</c>.
    /// Messages with no modified parts are returned by their original reference. Maps to <c>mapToolResults</c>.
    /// </summary>
    public static IReadOnlyList<ModelMessage> MapToolResults(
        IReadOnlyList<ModelMessage> messages,
        Func<MapToolResultContext, ToolModelMessage?> transform
    )
    {
        if (messages is null)
        {
            throw new ArgumentNullException(nameof(messages));
        }

        if (transform is null)
        {
            throw new ArgumentNullException(nameof(transform));
        }

        var exchanges = MessageExchanges.GroupMessageExchanges(messages);

        // Map each message index to its tool-result exchange ordinal.
        var messageIndexToToolOrdinal = new Dictionary<int, int>();
        var totalToolExchanges = 0;

        foreach (var exchange in exchanges)
        {
            if (exchange.Messages.Any(HasToolResultPart))
            {
                for (var idx = exchange.StartIndex; idx < exchange.EndIndex; idx++)
                {
                    messageIndexToToolOrdinal[idx] = totalToolExchanges;
                }

                totalToolExchanges++;
            }
        }

        var mapped = new ModelMessage[messages.Count];
        for (var messageIndex = 0; messageIndex < messages.Count; messageIndex++)
        {
            var message = messages[messageIndex];
            mapped[messageIndex] = messageIndexToToolOrdinal.TryGetValue(
                messageIndex,
                out var toolOrdinal
            )
                ? MapMessage(message, messageIndex, totalToolExchanges - 1 - toolOrdinal, transform)
                : message;
        }

        return mapped;
    }

    private static bool HasToolResultPart(ModelMessage message)
    {
        return message switch
        {
            AssistantModelMessage assistant => assistant.Parts.Any(part =>
                part is AssistantToolResultPart
            ),
            ToolModelMessage tool => tool.Results.Count > 0,
            _ => false,
        };
    }

    private static ModelMessage MapMessage(
        ModelMessage message,
        int messageIndex,
        int exchangesFromEnd,
        Func<MapToolResultContext, ToolModelMessage?> transform
    )
    {
        switch (message)
        {
            case AssistantModelMessage assistant:
            {
                var changed = false;
                var parts = new AssistantContentPart[assistant.Parts.Count];
                for (var partIndex = 0; partIndex < parts.Length; partIndex++)
                {
                    var part = assistant.Parts[partIndex];
                    parts[partIndex] = part;
                    if (part is not AssistantToolResultPart result)
                    {
                        continue;
                    }

                    var next = transform(
                        new MapToolResultContext(
                            result.ToolName,
                            result.ToolCallId,
                            result.Output,
                            "assistant",
                            messageIndex,
                            partIndex,
                            exchangesFromEnd
                        )
                    );
                    if (next is null || ReferenceEquals(next, result.Output))
                    {
                        continue;
                    }

                    changed = true;
                    parts[partIndex] = new AssistantToolResultPart(
                        result.ToolCallId,
                        result.ToolName,
                        WithOutput(result.Output, next),
                        result.ProviderOptions
                    );
                }

                return changed
                    ? new AssistantModelMessage(parts)
                    {
                        ProviderOptions = assistant.ProviderOptions,
                        Summary = assistant.Summary,
                    }
                    : message;
            }

            case ToolModelMessage tool when tool.Results.Count > 0:
            {
                var changed = false;
                var results = new ToolModelMessage[tool.Results.Count];
                for (var partIndex = 0; partIndex < results.Length; partIndex++)
                {
                    var result = tool.Results[partIndex];
                    results[partIndex] = result;

                    var next = transform(
                        new MapToolResultContext(
                            result.ToolName,
                            result.ToolCallId,
                            result,
                            "tool",
                            messageIndex,
                            tool.ApprovalResponses.Count(response =>
                                response.PrecedingResults <= partIndex
                            ) + partIndex,
                            exchangesFromEnd
                        )
                    );
                    if (next is null || ReferenceEquals(next, result))
                    {
                        continue;
                    }

                    changed = true;
                    results[partIndex] = WithOutput(result, next);
                }

                if (!changed)
                {
                    return message;
                }

                if (tool.Results.Count == 1 && ReferenceEquals(tool.Results[0], tool))
                {
                    var single = WithOutput(tool, results[0], tool.MessageProviderOptions);
                    single.Summary = tool.Summary;
                    return single;
                }

                return new ToolModelMessage(results)
                {
                    ProviderOptions = tool.ProviderOptions,
                    OutputProviderOptions = tool.OutputProviderOptions,
                    MessageProviderOptions = tool.MessageProviderOptions,
                    ApprovalResponses = tool.ApprovalResponses,
                    Summary = tool.Summary,
                };
            }

            default:
                return message;
        }
    }

    // The part keeps its own id, name, metadata, and provider options. Only the output changes.
    private static ToolModelMessage WithOutput(
        ToolModelMessage original,
        ToolModelMessage next,
        IReadOnlyDictionary<string, System.Text.Json.JsonElement>? messageProviderOptions = null
    )
    {
        return next.OutputContent is { } content
            ? new ToolModelMessage(
                original.ToolCallId,
                original.ToolName,
                content,
                original.ProviderMetadata
            )
            {
                ProviderOptions = original.ProviderOptions,
                OutputProviderOptions = next.OutputProviderOptions,
                MessageProviderOptions = messageProviderOptions,
            }
            : new ToolModelMessage(
                original.ToolCallId,
                original.ToolName,
                next.OutputType == "execution-denied"
                    ? next.ExecutionDeniedReason
                    : next.OutputJson,
                next.IsError,
                next.OutputType,
                original.ProviderMetadata
            )
            {
                ProviderOptions = original.ProviderOptions,
                OutputProviderOptions = next.OutputProviderOptions,
                MessageProviderOptions = messageProviderOptions,
            };
    }
}
