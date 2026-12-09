// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Compaction;
using Vercel.AI.Gateway;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;

namespace ArticleDocs;

internal static class CompactionDocs
{
    public static void Example1(IReadOnlyList<Tool> tools)
    {
        #region articles-compaction-1
        var usage = Ai.TokenUsage();

        var agent = new Agent(
            new AgentOptions
            {
                ModelId = "anthropic/claude-sonnet-4.5",
                Tools = tools,
                OnStepEnd = usage.OnStepEnd,
                PrepareStep = context =>
                {
                    if ((usage.Last?.InputTokens ?? 0) < 100_000)
                    {
                        return null;
                    }

                    // Compact context.Messages once actual provider input tokens cross your threshold...
                    return null;
                },
            },
            new AiClient(GatewayProvider.Create())
        );
        #endregion
    }

    public static async Task Example2(AiClient client, IReadOnlyList<ModelMessage> history)
    {
        #region articles-compaction-2
        var previous = Ai.ExtractSummary(history);

        var result = await client.GenerateTextAsync(
            new GenerateTextOptions
            {
                ModelId = "anthropic/claude-sonnet-4.5",
                Instructions = "Update the conversation summary concisely.",
                Messages =
                [
                    .. previous.Summary is null ? [] : new[] { previous.Summary },
                    .. previous.Messages,
                    new UserModelMessage("Produce the updated summary."),
                ],
            }
        );

        var nextSummary = Ai.CreateSummaryMessage(result.Text);
        #endregion
    }

    public static void Example3(IReadOnlyList<ModelMessage> messages)
    {
        #region articles-compaction-3
        var split = Ai.SplitMessages(
            new SplitMessagesOptions
            {
                Messages = messages,
                KeepRecentExchanges = 4,
                KeepCurrentTurn = true,
            }
        );

        // split.System, split.Custom, split.Older, split.Recent
        #endregion
    }

    public static void Example4(IReadOnlyList<ModelMessage> messages)
    {
        #region articles-compaction-4
        var trimmed = Ai.MapToolResults(messages, context =>
            context.ExchangesFromEnd > 2
            && context.Output.OutputType == "text"
            && context.Output.OutputJson.Length > 2_000
                ? new ToolModelMessage(
                    context.ToolCallId,
                    context.ToolName,
                    context.Output.OutputJson[..2_000] + "\n...[truncated]",
                    false,
                    "text"
                )
                : null
        );
        #endregion
    }

    public static void Example5(
        IReadOnlyList<ModelMessage> compacted,
        IReadOnlyList<ModelMessage> messages
    )
    {
        #region articles-compaction-5
        var checkedHistory = Ai.ValidateModelMessages(
            new ValidateModelMessagesOptions { Messages = compacted, PreviousMessages = messages }
        );

        if (!checkedHistory.Valid)
        {
            throw new InvalidOperationException(
                string.Join(
                    "\n",
                    checkedHistory.Issues.Select(issue => $"[{issue.Code}] {issue.Message}")
                )
            );
        }
        #endregion
    }

    public static void Example6(IReadOnlyList<Tool> tools)
    {
        #region articles-compaction-6
        var usage = Ai.TokenUsage();
        var client = new AiClient(GatewayProvider.Create());

        var agent = new Agent(
            new AgentOptions
            {
                ModelId = "anthropic/claude-sonnet-4.5",
                Tools = tools,
                OnStepEnd = usage.OnStepEnd,
                PrepareStep = context =>
                {
                    var trimmed = Ai.MapToolResults(context.Messages, ctx =>
                        ctx.ExchangesFromEnd > 2
                        && ctx.Output.OutputType == "text"
                        && ctx.Output.OutputJson.Length > 2_000
                            ? new ToolModelMessage(
                                ctx.ToolCallId,
                                ctx.ToolName,
                                ctx.Output.OutputJson[..2_000] + "\n...[truncated]",
                                false,
                                "text"
                            )
                            : null
                    );

                    if ((usage.Last?.InputTokens ?? 0) < 100_000)
                    {
                        return new PrepareStepUpdate { Messages = trimmed };
                    }

                    var split = Ai.SplitMessages(
                        new SplitMessagesOptions
                        {
                            Messages = trimmed,
                            KeepRecentExchanges = 4,
                            KeepCurrentTurn = true,
                        }
                    );
                    if (split.Older.Count == 0)
                    {
                        return new PrepareStepUpdate { Messages = trimmed };
                    }

                    var previous = Ai.ExtractSummary(split.Older);
                    var summaryResult = client
                        .GenerateTextAsync(
                            new GenerateTextOptions
                            {
                                ModelId = "anthropic/claude-haiku-4.5",
                                Instructions = "Summarize the conversation concisely.",
                                Messages =
                                [
                                    .. previous.Summary is null ? [] : new[] { previous.Summary },
                                    .. previous.Messages,
                                    new UserModelMessage("Update the conversation summary."),
                                ],
                            }
                        )
                        .GetAwaiter()
                        .GetResult();
                    usage.Record(
                        summaryResult.Usage,
                        new TokenUsageRecordMeta { Label = "compaction" }
                    );

                    var next = split
                        .System.Concat(split.Custom)
                        .Append(Ai.CreateSummaryMessage(summaryResult.Text))
                        .Concat(split.Recent)
                        .ToList();
                    var checkedHistory = Ai.ValidateModelMessages(
                        new ValidateModelMessagesOptions
                        {
                            Messages = next,
                            PreviousMessages = context.Messages,
                        }
                    );
                    if (!checkedHistory.Valid)
                    {
                        throw new InvalidOperationException(
                            string.Join("; ", checkedHistory.Issues.Select(i => i.Message))
                        );
                    }

                    return new PrepareStepUpdate { Messages = checkedHistory.Messages };
                },
            },
            client
        );
        #endregion
    }
}
