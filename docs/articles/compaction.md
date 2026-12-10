# Compaction

Long-running conversations and multi-step tool loops grow past model context limits. Rather than locking you into one compaction algorithm, the SDK provides small, composable helpers over a list of `ModelMessage`. They work inside `PrepareStep` (for `GenerateTextOptions`, `StreamTextOptions`, and `Agent`) or inside a custom agent loop outside the tool loop. All of them live in `Vercel.AI.Compaction` and are also available as static methods of `Ai`.

## Tracking request token usage

`Ai.TokenUsage()` aggregates the input and output token consumption that the provider reports across requests and steps. It never estimates.

- `usage.OnStepEnd` plugs directly into `OnStepEnd` of a generate call, a stream call, or an `Agent`.
- `usage.Record(result.Usage, meta)` records the usage of any model call, including a standalone summarization call or a custom loop outside `Agent`.
- `usage.Last` is the most recent request's usage. Use `usage.Last?.InputTokens` to decide when to compact.
- `usage.Records` and `usage.Totals` expose per-request and cumulative consumption, including cache read and write tokens and reasoning tokens.
- `usage.ToJson()` and `Ai.TokenUsage(new TokenUsageOptions { Snapshot = snapshot })` persist the recorded usage across turns or durable sessions.

<!-- snippet: articles-compaction-1 -->
<a id='snippet-articles-compaction-1'></a>
```cs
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
```
<sup><a href='/examples/ArticleDocs/CompactionDocs.cs#L17-L39' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-compaction-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Summary messages

Repeated compaction passes need to recognize an existing summary message in the history and fold it in place, instead of stacking several summaries or tracking index-based checkpoints.

- `Ai.CreateSummaryMessage(content)` creates a `UserModelMessage` whose `Summary` is `true`.
- `Ai.MarkSummaryMessage(message)` returns a copy of any `ModelMessage` with `Summary` set to `true`. It keeps the message type and its provider options, such as prompt cache controls. `Summary` is never sent to model providers.
- `Ai.IsSummaryMessage(message)` checks whether a message has `Summary` set to `true`.
- `Ai.ExtractSummary(messages)` returns the most recent marked summary (`Summary`), its index (`SummaryIndex`, or -1), and the remaining messages without any marked summary (`Messages`).

Upstream's helpers are generic over the stored message type, so custom fields survive. In C#, subclass `UserModelMessage`, `AssistantModelMessage`, `ToolModelMessage` or `SystemModelMessage` and add your fields. `MarkSummaryMessage` copies the message with its runtime type, so the fields stay, and `ExtractSummary` returns your type. `SplitMessages` and `GroupMessageExchanges` return the same instances you passed in, so cast them back. `MarkSummaryMessage` copies shallowly, so reference fields of your subclass are shared between the original and the copy. `Ai.PruneMessages` and the message cloning of the generate calls copy a message they change with its runtime type, so subclass fields stay there too. A copied message shares the reference fields of your subclass with the original.

`Ai.PruneMessages` and the message cloning that the generate calls do keep `Summary`.

<!-- snippet: articles-compaction-2 -->
<a id='snippet-articles-compaction-2'></a>
```cs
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
```
<sup><a href='/examples/ArticleDocs/CompactionDocs.cs#L44-L62' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-compaction-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Splitting history along exchange boundaries

Slicing the last `n` messages can cut between an assistant tool call and its tool result (or between a `tool-approval-request` and its response). Providers reject such a prompt.

- `Ai.GroupMessageExchanges(messages)` groups messages losslessly into atomic exchanges of kind `System`, `Custom`, `User`, `Assistant`, or `ToolExchange`.
- `Ai.SplitMessages(options)` partitions the messages into `System`, `Custom`, `Older`, and `Recent` along those boundaries. Keep the trailing exchanges either by count (`KeepRecentExchanges`) or by a token budget (`MaxRecentTokens` with a `CountTokens` function).
  - Leading system messages and leading assistant messages that only have `custom` parts (for example OpenAI or Anthropic native compaction items) go to their own prefixes, so a text summary is never placed ahead of them.
  - `KeepCurrentTurn` (default `true`) keeps the active user turn intact in `Recent`.

<!-- snippet: articles-compaction-3 -->
<a id='snippet-articles-compaction-3'></a>
```cs
var split = Ai.SplitMessages(
    new SplitMessagesOptions
    {
        Messages = messages,
        KeepRecentExchanges = 4,
        KeepCurrentTurn = true,
    }
);

// split.System, split.Custom, split.Older, split.Recent
```
<sup><a href='/examples/ArticleDocs/CompactionDocs.cs#L67-L78' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-compaction-3' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Transforming tool results

`Ai.PruneMessages` deletes whole tool calls and results. `Ai.MapToolResults` shortens, redacts, or swaps oversized tool results for references to external storage while the tool exchange stays intact.

- The callback gets a `MapToolResultContext`. Its `Output` is a `ToolModelMessage` that carries the output (`OutputType`, `OutputJson`, `OutputContent`). Return a `ToolModelMessage` with the same call id and tool name to replace it.
- Returning `null` leaves a part untouched. A message with no modified part keeps its original reference.
- `ExchangesFromEnd` is 0 for the most recent exchange that has a tool result, 1 for the one before, and so on.
- `Role` is `"tool"` for client tool results and `"assistant"` for provider-executed tool results.

<!-- snippet: articles-compaction-4 -->
<a id='snippet-articles-compaction-4'></a>
```cs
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
```
<sup><a href='/examples/ArticleDocs/CompactionDocs.cs#L83-L97' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-compaction-4' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Validating rewritten history

Whenever your code or a compaction strategy rewrites the messages, subtle bugs (orphaned tool results, dropped pending tool calls, empty messages) can surface only as an opaque HTTP 400 at request time. `Ai.ValidateModelMessages` checks synchronously and returns a result with structured issues instead of throwing:

- empty messages and empty rewrites,
- tool call and tool result pairing, tool name consistency, and duplicates,
- approval request and approval response pairing,
- preservation of the pending client tool calls across a rewrite (`PreviousMessages`).

`AllowSystemMessages` (default `true`) and `AllowTrailingPendingToolCalls` (default `true`) tighten the check. `Valid` is `true` when there is no issue. Each `MessageValidationIssue` has a `Code` (`MessageValidationIssueCode`), a `Message`, and the `MessageIndex`, `PartIndex`, `ToolCallId`, or `ApprovalId` it concerns.

<!-- snippet: articles-compaction-5 -->
<a id='snippet-articles-compaction-5'></a>
```cs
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
```
<sup><a href='/examples/ArticleDocs/CompactionDocs.cs#L105-L119' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-compaction-5' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Putting it together

All five primitives compose inside `PrepareStep`, or in any custom agent loop outside `Agent`:

<!-- snippet: articles-compaction-6 -->
<a id='snippet-articles-compaction-6'></a>
```cs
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
```
<sup><a href='/examples/ArticleDocs/CompactionDocs.cs#L124-L214' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-compaction-6' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Prompt caching and OpenAI `store: true`

- **Prompt caching:** tools and instructions stay cache-warm across compaction (keep `ToolOrder` stable). Replacing `Older` with a summary invalidates the message prefix once and makes `[summary, ..Recent]` the new cache prefix for later steps. To avoid breaking the cache on every step, trim large tool results as they arrive (`ExchangesFromEnd == 0`) or only when you cross your compaction threshold.
- **OpenAI Responses (`store: true`):** client-executed tool calls and results are sent inline, not as `item_reference`, so `MapToolResults` works with `store: true`. Kept `Recent` assistant messages keep their `itemId` references, and `SplitMessages` keeps leading `custom` OpenAI compaction items ahead of any text summary. If you chain requests with `previousResponseId` or `conversation`, drop `previousResponseId` when you switch to client-compacted history, or use OpenAI's server-side compaction.
