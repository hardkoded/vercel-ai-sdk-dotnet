// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Compaction;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.MessageSupport.MessagesTestSupport;
using Usage = Vercel.AI.Compaction.TokenUsage;

namespace Vercel.AI.Tests.Upstream.TokenUsage;

/// <summary>Port of <c>token-usage.test.ts</c> &gt; <c>tokenUsage</c>.</summary>
public sealed class TokenUsageTests
{
    private const string Commit = "bbcb309d4f6ea18e1b213389d5162514607e07c2";

    [Fact]
    [UpstreamTest(
        Prefix
            + "token-usage.test.ts::tokenUsage::records actual per-request provider usage, latest entry, and cumulative totals",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void RecordsActualPerRequestProviderUsageLatestEntryAndCumulativeTotals()
    {
        var usage = Ai.TokenUsage();

        Assert.Null(usage.Last);
        Assert.Empty(usage.Records);

        usage.Record(
            new LanguageModelUsage(
                1_200,
                80,
                1_280,
                cacheReadTokens: 0,
                cacheWriteTokens: 200,
                reasoningTokens: 20,
                noCacheInputTokens: 1_000,
                textTokens: 60
            ),
            new TokenUsageRecordMeta { StepNumber = 0 }
        );

        usage.Record(
            new LanguageModelUsage(
                1_500,
                200,
                1_700,
                cacheReadTokens: 1_200,
                cacheWriteTokens: 0,
                reasoningTokens: 50,
                noCacheInputTokens: 300,
                textTokens: 150
            ),
            new TokenUsageRecordMeta { StepNumber = 1, Label = "compaction" }
        );

        Assert.Equal(
            [
                new TokenUsageRecord
                {
                    InputTokens = 1_200,
                    OutputTokens = 80,
                    TotalTokens = 1_280,
                    CachedInputTokens = 0,
                    CacheWriteTokens = 200,
                    ReasoningTokens = 20,
                    StepNumber = 0,
                },
                new TokenUsageRecord
                {
                    InputTokens = 1_500,
                    OutputTokens = 200,
                    TotalTokens = 1_700,
                    CachedInputTokens = 1_200,
                    CacheWriteTokens = 0,
                    ReasoningTokens = 50,
                    StepNumber = 1,
                    Label = "compaction",
                },
            ],
            usage.Records
        );

        Assert.Equal(usage.Records[1], usage.Last);
        Assert.Equal(
            new TokenUsageTotals
            {
                InputTokens = 2_700,
                OutputTokens = 280,
                TotalTokens = 2_980,
                CachedInputTokens = 1_200,
                CacheWriteTokens = 200,
                ReasoningTokens = 70,
            },
            usage.Totals
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "token-usage.test.ts::tokenUsage::works with onStepEnd, serializes via toJSON(), and supports reset()",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task WorksWithOnStepEndSerializesViaToJsonAndSupportsReset()
    {
        var usage = Ai.TokenUsage();

        await usage.OnStepEnd(
            new StepResult(
                "",
                null,
                [],
                [],
                FinishReason.Stop,
                new LanguageModelUsage(
                    500,
                    25,
                    525,
                    cacheReadTokens: 0,
                    cacheWriteTokens: 0,
                    reasoningTokens: 0,
                    noCacheInputTokens: 500,
                    textTokens: 25
                ),
                []
            ),
            CancellationToken.None
        );

        var restored = Ai.TokenUsage(new TokenUsageOptions { Snapshot = usage.ToJson() });

        Assert.Equal(usage.Records, restored.Records);
        Assert.Equal(usage.Totals, restored.Totals);
        Assert.Equal(usage.Last, restored.Last);

        usage.Reset();
        Assert.Empty(usage.Records);
        Assert.Null(usage.Last);
        Assert.Single(restored.Records);
    }
}
