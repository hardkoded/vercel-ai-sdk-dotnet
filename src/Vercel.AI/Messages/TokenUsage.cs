// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Compaction;

/// <summary>Actual provider-reported token consumption for a single model request. Maps to <c>TokenUsageRecord</c>.</summary>
public sealed record TokenUsageRecord
{
    /// <summary>Provider-reported input tokens for this request.</summary>
    public double InputTokens { get; init; }

    /// <summary>Provider-reported output tokens for this request.</summary>
    public double OutputTokens { get; init; }

    /// <summary>Provider-reported total tokens (<c>InputTokens + OutputTokens</c>).</summary>
    public double TotalTokens { get; init; }

    /// <summary>Cached input tokens read, when reported by the provider.</summary>
    public double? CachedInputTokens { get; init; }

    /// <summary>Cache write input tokens, when reported by the provider.</summary>
    public double? CacheWriteTokens { get; init; }

    /// <summary>Reasoning output tokens, when reported by the provider.</summary>
    public double? ReasoningTokens { get; init; }

    /// <summary>Step number when recorded from <c>OnStepEnd</c>, or caller-supplied step index.</summary>
    public int? StepNumber { get; init; }

    /// <summary>Optional caller-supplied label (for example <c>compaction</c> or <c>step</c>).</summary>
    public string? Label { get; init; }
}

/// <summary>Cumulative provider-reported token consumption across all recorded requests. Maps to <c>TokenUsageTotals</c>.</summary>
public sealed record TokenUsageTotals
{
    /// <summary>Total input tokens.</summary>
    public double InputTokens { get; init; }

    /// <summary>Total output tokens.</summary>
    public double OutputTokens { get; init; }

    /// <summary>Total tokens.</summary>
    public double TotalTokens { get; init; }

    /// <summary>Total cached input tokens read.</summary>
    public double CachedInputTokens { get; init; }

    /// <summary>Total cache write input tokens.</summary>
    public double CacheWriteTokens { get; init; }

    /// <summary>Total reasoning output tokens.</summary>
    public double ReasoningTokens { get; init; }
}

/// <summary>Snapshot of recorded token usage for persisting across turns or durable workflows. Maps to <c>TokenUsageSnapshot</c>.</summary>
public sealed class TokenUsageSnapshot
{
    /// <summary>The recorded usage entries.</summary>
    public IReadOnlyList<TokenUsageRecord> Records { get; init; } = [];
}

/// <summary>Options for <see cref="TokenUsage"/>. Maps to <c>TokenUsageOptions</c>.</summary>
public sealed class TokenUsageOptions
{
    /// <summary>Snapshot previously produced by <see cref="TokenUsage.ToJson"/> to resume aggregating usage across requests or durable sessions.</summary>
    public TokenUsageSnapshot? Snapshot { get; init; }
}

/// <summary>Optional metadata attached to a recorded usage entry. Maps to <c>TokenUsageRecordMeta</c>.</summary>
public sealed class TokenUsageRecordMeta
{
    /// <summary>Step number of the entry.</summary>
    public int? StepNumber { get; init; }

    /// <summary>Label of the entry.</summary>
    public string? Label { get; init; }
}

/// <summary>
/// Composable aggregator for actual provider-reported token usage across model requests and agent steps. It stores the input and output token consumption of
/// each request and exposes per-request <see cref="Records"/>, the latest request (<see cref="Last"/>), and cumulative <see cref="Totals"/>.
/// Maps to the object returned by <c>tokenUsage</c>. Safe to use from concurrent calls.
/// </summary>
public sealed class TokenUsage
{
    private readonly object _gate = new();
    private readonly List<TokenUsageRecord> _records;

    /// <summary>Creates an aggregator. Maps to <c>tokenUsage</c>.</summary>
    public TokenUsage(TokenUsageOptions? options = null)
    {
        _records = options?.Snapshot is { } snapshot ? [.. snapshot.Records] : [];
    }

    /// <summary>Records actual provider-reported usage from a completed model response. Maps to <c>record</c>.</summary>
    public TokenUsageRecord Record(LanguageModelUsage usage, TokenUsageRecordMeta? meta = null)
    {
        if (usage is null)
        {
            throw new ArgumentNullException(nameof(usage));
        }

        var inputTokens = usage.InputTokens ?? 0;
        var outputTokens = usage.OutputTokens ?? 0;
        var entry = new TokenUsageRecord
        {
            InputTokens = inputTokens,
            OutputTokens = outputTokens,
            TotalTokens = usage.TotalTokens ?? inputTokens + outputTokens,
            CachedInputTokens = usage.CacheReadTokens,
            CacheWriteTokens = usage.CacheWriteTokens,
            ReasoningTokens = usage.ReasoningTokens,
            StepNumber = meta?.StepNumber,
            Label = meta?.Label,
        };

        lock (_gate)
        {
            _records.Add(entry);
        }

        return entry;
    }

    /// <summary>
    /// Bound callback assignable directly to <c>OnStepEnd</c> of a generate call, a stream call, or an agent. Records the usage of the step.
    /// Maps to <c>onStepEnd</c>.
    /// </summary>
    public Task OnStepEnd(StepResult step, CancellationToken cancellationToken = default)
    {
        if (step is null)
        {
            throw new ArgumentNullException(nameof(step));
        }

        Record(step.Usage, new TokenUsageRecordMeta { StepNumber = step.StepNumber });
        return Task.CompletedTask;
    }

    /// <summary>The most recently recorded request's usage, or null before the first response. Useful for checking the latest context size (<c>Last?.InputTokens</c>).</summary>
    public TokenUsageRecord? Last
    {
        get
        {
            lock (_gate)
            {
                return _records.Count == 0 ? null : _records[_records.Count - 1];
            }
        }
    }

    /// <summary>All recorded per-request usage entries, in chronological order.</summary>
    public IReadOnlyList<TokenUsageRecord> Records
    {
        get
        {
            lock (_gate)
            {
                return _records.ToArray();
            }
        }
    }

    /// <summary>Cumulative tokens consumed across all recorded requests.</summary>
    public TokenUsageTotals Totals
    {
        get
        {
            var inputTokens = 0d;
            var outputTokens = 0d;
            var totalTokens = 0d;
            var cachedInputTokens = 0d;
            var cacheWriteTokens = 0d;
            var reasoningTokens = 0d;

            foreach (var record in Records)
            {
                inputTokens += record.InputTokens;
                outputTokens += record.OutputTokens;
                totalTokens += record.TotalTokens;
                cachedInputTokens += record.CachedInputTokens ?? 0;
                cacheWriteTokens += record.CacheWriteTokens ?? 0;
                reasoningTokens += record.ReasoningTokens ?? 0;
            }

            return new TokenUsageTotals
            {
                InputTokens = inputTokens,
                OutputTokens = outputTokens,
                TotalTokens = totalTokens,
                CachedInputTokens = cachedInputTokens,
                CacheWriteTokens = cacheWriteTokens,
                ReasoningTokens = reasoningTokens,
            };
        }
    }

    /// <summary>Clears all recorded usage entries. Maps to <c>reset</c>.</summary>
    public void Reset()
    {
        lock (_gate)
        {
            _records.Clear();
        }
    }

    /// <summary>Returns a snapshot of all recorded usage entries. Maps to <c>toJSON</c>.</summary>
    public TokenUsageSnapshot ToJson()
    {
        return new TokenUsageSnapshot { Records = Records };
    }
}
