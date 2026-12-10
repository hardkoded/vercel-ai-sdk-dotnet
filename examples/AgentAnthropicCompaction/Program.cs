// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Anthropic;
using Vercel.AI.Compaction;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
{
    Console.WriteLine("Set ANTHROPIC_API_KEY to run this example.");
    return;
}

// agent/anthropic/compaction.ts
const int CompactAfterInputTokens = 2_000;
const int MaxOldToolResultChars = 250;

var anthropic = AnthropicProvider.Create();
var usage = Ai.TokenUsage();

var agent = new Agent(
    new AgentOptions
    {
        Model = anthropic.LanguageModel("claude-sonnet-5-5"),
        Instructions =
            "You are an incident analyst. Read reports 1, 2, and 3 one by one, then give a concise final summary.",
        StopWhen = StopWhen.IsStepCount(8),
        Tools =
        [
            Tool.Function(
                "readReport",
                "Read a verbose service incident report by number (1, 2, 3).",
                """{ "type": "object", "properties": { "reportId": { "type": "integer", "minimum": 1, "maximum": 3 } }, "required": ["reportId"] }""",
                (arguments, cancellationToken) =>
                {
                    var reportId = arguments.GetProperty("reportId").GetInt32();
                    var padding = string.Concat(
                        Enumerable.Repeat(
                            $"log_entry_{reportId}: latency_ms=420 status=503 region=iad1\n",
                            80
                        )
                    );
                    return Task.FromResult(
                        $"Report #{reportId} — root cause: connection pool exhaustion in service-{reportId}.\n{padding}"
                    );
                }
            ),
        ],

        OnStepEnd = usage.OnStepEnd,
        PrepareStep = context =>
        {
            // PrepareStep is synchronous, so wait for the summary call here.
            var nextMessages = CompactHistory(
                    context.Messages,
                    anthropic.LanguageModel("claude-haiku-4-5"),
                    usage
                )
                .GetAwaiter()
                .GetResult();

            Print(
                $"Step {context.StepNumber} context:",
                new
                {
                    BeforeMessages = context.Messages.Count,
                    AfterMessages = nextMessages.Count,
                    LastInputTokens = usage.Last?.InputTokens ?? 0,
                }
            );

            return new PrepareStepUpdate { Messages = nextMessages };
        },
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["anthropic"] = JsonSerializer.SerializeToElement(
                new { disableParallelToolUse = true }
            ),
        },
    }
);

var result = await agent.GenerateAsync(
    "Read incident reports 1, 2, and 3 one at a time, then summarize the root causes."
);

Print("Final answer:", result.Text);
Print("Per-request token usage:", usage.Records);
Print("Total token usage:", usage.Totals);

// Standalone compaction function over a list of ModelMessage.
//
// Completely decoupled from Agent: call it inside PrepareStep,
// before a multi-turn chat request, or inside a custom harness loop.
static async Task<IReadOnlyList<ModelMessage>> CompactHistory(
    IReadOnlyList<ModelMessage> messages,
    ILanguageModel summaryModel,
    TokenUsage usage
)
{
    // 1. Shorten oversized tool outputs in older exchanges without deleting the
    //    tool-call/tool-result pair.
    var trimmed = Ai.MapToolResults(messages, context =>
        context.ExchangesFromEnd > 0
        && context.Output.OutputType == "text"
        && context.Output.OutputJson.Length > MaxOldToolResultChars
            ? new ToolModelMessage(
                context.ToolCallId,
                context.ToolName,
                context.Output.OutputJson[..MaxOldToolResultChars] + "\n...[truncated]",
                false,
                "text"
            )
            : null
    );

    // 2. Check actual provider-reported input tokens from the previous step.
    if ((usage.Last?.InputTokens ?? 0) < CompactAfterInputTokens)
    {
        return trimmed;
    }

    // 3. Split history into Older vs Recent along atomic exchange boundaries
    //    so we never tear apart a tool call from its tool result.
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
        return trimmed;
    }

    // 4. Fold any previous summary in place instead of stacking summaries, and
    //    record the summary model call's actual token usage too.
    var extracted = Ai.ExtractSummary(split.Older);

    var summaryResult = await Ai.GenerateTextAsync(
        new GenerateTextOptions
        {
            Model = summaryModel,
            Instructions =
                "Summarize the conversation so far concisely. Preserve all report IDs, key metrics, and open tasks.",
            Messages =
            [
                .. extracted.Summary is null ? [] : new ModelMessage[] { extracted.Summary },
                .. extracted.Messages,
                new UserModelMessage("Update the conversation summary."),
            ],
        }
    );
    usage.Record(summaryResult.Usage, new TokenUsageRecordMeta { Label = "compaction" });

    var nextSummary = Ai.CreateSummaryMessage(summaryResult.Text);
    var compacted = split
        .System.Concat(split.Custom)
        .Append(nextSummary)
        .Concat(split.Recent)
        .ToList();

    // 5. Validate tool-call/result pairing and pending calls before sending
    //    the rewritten history back to the model.
    var checkedHistory = Ai.ValidateModelMessages(
        new ValidateModelMessagesOptions { Messages = compacted, PreviousMessages = messages }
    );

    if (!checkedHistory.Valid)
    {
        throw new InvalidOperationException(
            "Compacted history is invalid:\n"
                + string.Join(
                    "\n",
                    checkedHistory.Issues.Select(issue => $"- [{issue.Code}] {issue.Message}")
                )
        );
    }

    return checkedHistory.Messages;
}

static void Print(string label, object? value) =>
    Console.WriteLine(
        label
            + " "
            + JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true })
    );
