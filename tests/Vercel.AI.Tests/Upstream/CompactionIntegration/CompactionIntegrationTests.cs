// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Compaction;
using Vercel.AI.Provider;
using Vercel.AI.Testing;
using Vercel.AI.Tests.Upstream.ToolLoopAgent;
using static Vercel.AI.Tests.Upstream.MessageSupport.MessagesTestSupport;

namespace Vercel.AI.Tests.Upstream.CompactionIntegration;

/// <summary>Port of <c>compaction-integration.test.ts</c> &gt; <c>compaction helpers with ToolLoopAgent + prepareStep</c>.</summary>
public sealed class CompactionIntegrationTests
{
    [Fact]
    [UpstreamTest(
        Prefix
            + "compaction-integration.test.ts::compaction helpers with ToolLoopAgent + prepareStep::aggregates real provider usage, trims tool results, splits safely, folds summaries, and validates before each step",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c7e6ee808b2ae40d7932961afd767bf2515c3346"
    )]
    public async Task AggregatesRealProviderUsageTrimsToolResultsSplitsSafelyFoldsSummariesAndValidatesBeforeEachStep()
    {
        var callCount = 0;
        var promptsSeen = new List<IReadOnlyList<ModelMessage>>();

        var model = new TestLanguageModel
        {
            OnGenerate = options =>
            {
                promptsSeen.Add(options.Prompt);
                callCount++;

                if (callCount == 1)
                {
                    return new LanguageModelGenerateResult(
                        new GeneratedContent[]
                        {
                            new GeneratedToolCall("call-1", "readFile", "{\"path\":\"a.ts\"}"),
                        },
                        FinishReason.ToolCalls,
                        new LanguageModelUsage(
                            1000,
                            50,
                            null,
                            cacheReadTokens: 0,
                            cacheWriteTokens: 0,
                            reasoningTokens: 0,
                            noCacheInputTokens: 1000,
                            textTokens: 50
                        ),
                        "tool_use"
                    );
                }

                if (callCount == 2)
                {
                    return new LanguageModelGenerateResult(
                        new GeneratedContent[]
                        {
                            new GeneratedToolCall("call-2", "readFile", "{\"path\":\"b.ts\"}"),
                        },
                        FinishReason.ToolCalls,
                        new LanguageModelUsage(
                            120_000,
                            50,
                            null,
                            cacheReadTokens: 0,
                            cacheWriteTokens: 0,
                            reasoningTokens: 0,
                            noCacheInputTokens: 120_000,
                            textTokens: 50
                        ),
                        "tool_use"
                    );
                }

                return new LanguageModelGenerateResult(
                    new GeneratedContent[] { new GeneratedText("Audit complete.") },
                    FinishReason.Stop,
                    new LanguageModelUsage(
                        4000,
                        20,
                        null,
                        cacheReadTokens: 0,
                        cacheWriteTokens: 0,
                        reasoningTokens: 0,
                        noCacheInputTokens: 4000,
                        textTokens: 20
                    ),
                    "end_turn"
                );
            },
        };

        var usage = Ai.TokenUsage();

        var readFile = Tool.Function(
            "readFile",
            null,
            "{\"type\":\"object\",\"properties\":{\"path\":{\"type\":\"string\"}},\"required\":[\"path\"],\"additionalProperties\":false}",
            (input, _) =>
                Task.FromResult(
                    JsonSerializer.Serialize(
                        input.GetProperty("path").GetString() + ":" + new string('x', 200)
                    )
                )
        );

        var agent = new Agent(
            new AgentOptions
            {
                Model = model,
                Tools = [readFile],
                OnStepEnd = usage.OnStepEnd,
                PrepareStep = context =>
                {
                    var messages = context.Messages;
                    var trimmed = Ai.MapToolResults(messages, ctx =>
                        ctx.ExchangesFromEnd > 0
                        && ctx.Output.OutputType is "text" or "json"
                        && ctx.Output.OutputJson.Length > 40
                            ? new ToolModelMessage(
                                ctx.ToolCallId,
                                ctx.ToolName,
                                ctx.Output.OutputJson[..20] + "...[truncated]",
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
                            KeepRecentExchanges = 1,
                            KeepCurrentTurn = false,
                        }
                    );
                    if (split.Older.Count == 0)
                    {
                        return new PrepareStepUpdate { Messages = trimmed };
                    }

                    var extracted = Ai.ExtractSummary(split.Older);
                    var toSummarize = extracted.Messages;

                    var nextSummary = Ai.CreateSummaryMessage(
                        $"Summary of {toSummarize.Count} messages{(extracted.Summary is not null ? " (updated)" : "")}"
                    );

                    var next = split
                        .System.Concat(split.Custom)
                        .Append(nextSummary)
                        .Concat(split.Recent)
                        .ToList();
                    var checkedResult = Ai.ValidateModelMessages(
                        new ValidateModelMessagesOptions
                        {
                            Messages = next,
                            PreviousMessages = messages,
                        }
                    );
                    Assert.True(checkedResult.Valid);
                    if (!checkedResult.Valid)
                    {
                        throw new InvalidOperationException(
                            string.Join("; ", checkedResult.Issues.Select(i => i.Message))
                        );
                    }

                    return new PrepareStepUpdate { Messages = checkedResult.Messages };
                },
            },
            ToolLoopAgentInstructions.Client()
        );

        var result = await agent.GenerateAsync("Audit a.ts and b.ts");

        Assert.Equal("Audit complete.", result.Text);
        Assert.Equal(3, callCount);
        Assert.Equal(3, usage.Records.Count);
        Assert.Equal(
            new TokenUsageTotals
            {
                InputTokens = 125_000,
                OutputTokens = 120,
                TotalTokens = 125_120,
                CachedInputTokens = 0,
                CacheWriteTokens = 0,
                ReasoningTokens = 0,
            },
            usage.Totals
        );

        var step3Prompt = promptsSeen[2];
        Assert.Equal(["user", "assistant", "tool"], step3Prompt.Select(m => m.Role));
        var summary = Assert.IsType<UserModelMessage>(step3Prompt[0]);
        Assert.Equal(
            "Summary of 3 messages",
            Assert.IsType<TextContentPart>(Assert.Single(summary.Content)).Text
        );
    }
}
