# Anthropic

`AnthropicProvider` in the `Vercel.AI.Anthropic` namespace creates the Anthropic models that this port implements. The API reference lists every option: [AnthropicProvider](/api/Vercel.AI.Anthropic/AnthropicProvider/).

Browse the upstream catalog of Anthropic models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `claude-3-haiku-20240307`, [`claude-sonnet-4-6`](https://vercel.com/ai-gateway/models/claude-sonnet-4.6), [`claude-haiku-4-5`](https://vercel.com/ai-gateway/models/claude-haiku-4.5), [`claude-opus-4-8`](https://vercel.com/ai-gateway/models/claude-opus-4.8), [`claude-opus-5`](https://vercel.com/ai-gateway/models/claude-opus-5), [`claude-opus-5-6`](https://vercel.com/ai-gateway/models/claude-opus-5.6), [`claude-sonnet-5-6`](https://vercel.com/ai-gateway/models/claude-sonnet-5.6) |
| Decision | `DecisionModel` | `claude-haiku-4-5-20251001`, [`claude-sonnet-4-6`](https://vercel.com/ai-gateway/models/claude-sonnet-4.6) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-anthropic-1 -->
<a id='snippet-models-anthropic-1'></a>
```cs
var model = AnthropicProvider.Create().LanguageModel("claude-3-haiku-20240307");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/AnthropicDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-anthropic-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `AnthropicModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Anthropic` to look up a model's declared capabilities and provider options under the `messages` endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list, including the hidden Opus 4.0/4.1 and Sonnet 4.0 rows, which stay available for requests.

The result carries inputs, object generation, tool usage and streaming, reasoning support and native efforts, sampling, and the support of each `providerOptions.anthropic` option (including `inferenceGeo`, `speed` (fast mode), `taskBudget`, `contextManagement`, and `midConversationSystemMessages`). An option with `ModelCapability.Unknown` is not declared, which is different from unsupported.

```csharp
using Vercel.AI.Anthropic;

var model = AnthropicModelCapabilitiesLookup.Get("claude-opus-4-8");
if (model is null)
{
    return;
}

foreach (var (endpoint, metadata) in model.Endpoints)
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

The shared `LanguageCapabilities` section does not carry everything Anthropic declares. The language section of a Anthropic result is a `AnthropicLanguageCapabilities`, which derives from it and adds `Tools.ForcedChoice`, `Tools.ComputerUse`, `Tools.WebSearch`, `Tools.Async`, `Tools.ToolSearch`, `Reasoning.Adaptive`, `Reasoning.Budget`, `Sampling.TopK`, `NativeStructuredOutput` and `Compaction`. Cast it to read them:

```csharp
var language = model?.Endpoints["messages"].Capabilities.Language as AnthropicLanguageCapabilities;
```

<!-- model-capabilities:anthropic-language:start -->

| Model               | Image Input | Object Generation | Tool Usage | Computer Use                                                          | Web Search | Tool Search | Compaction |
| ------------------- | ----------- | ----------------- | ---------- | --------------------------------------------------------------------- | ---------- | ----------- | ---------- |
| `claude-opus-5-6`   | ✅           | ✅                 | ✅          | Conditional: Requires computer_toolset_20260801.                      | ✅          | ✅           | ✅          |
| `claude-opus-5-5`   | ✅           | ✅                 | ✅          | Conditional: Requires computer_toolset_20260801.                      | ✅          | ✅           | ✅          |
| `claude-opus-5`     | ✅           | ✅                 | ✅          | Conditional: Requires computer_20251124 or computer_toolset_20260801. | ✅          | ✅           | ✅          |
| `claude-sonnet-5-6` | ✅           | ✅                 | ✅          | Conditional: Requires computer_toolset_20260801.                      | ✅          | ✅           | ✅          |
| `claude-sonnet-5-5` | ✅           | ✅                 | ✅          | Conditional: Requires computer_toolset_20260801.                      | ✅          | ✅           | ✅          |
| `claude-sonnet-5`   | ✅           | ✅                 | ✅          | Conditional: Requires computer_20251124 or computer_toolset_20260801. | ✅          | ✅           | ✅          |
| `claude-haiku-5-5`  | ✅           | ✅                 | ✅          | Conditional: Requires computer_toolset_20260801.                      | ✅          | ✅           | ✅          |
| `claude-fable-5-2`  | ✅           | ✅                 | ✅          | Conditional: Requires computer_toolset_20260801.                      | ✅          | ✅           | ✅          |
| `claude-fable-5-1`  | ✅           | ✅                 | ✅          | Conditional: Requires computer_20251124 or computer_toolset_20260801. | ✅          | ✅           | ✅          |
| `claude-fable-5`    | ✅           | ✅                 | ✅          | Conditional: Requires computer_20251124 or computer_toolset_20260801. | ✅          | ✅           | ✅          |
| `claude-opus-4-8`   | ✅           | ✅                 | ✅          | Conditional: Requires computer_20251124 or computer_toolset_20260801. | ✅          | ✅           | ✅          |
| `claude-opus-4-7`   | ✅           | ✅                 | ✅          | Conditional: Requires computer_20251124.                              | ✅          | ✅           | ✅          |
| `claude-opus-4-6`   | ✅           | ✅                 | ✅          | Conditional: Requires computer_20251124.                              | ✅          | ✅           | ✅          |
| `claude-sonnet-4-6` | ✅           | ✅                 | ✅          | Conditional: Requires computer_20251124.                              | ✅          | ✅           | ✅          |
| `claude-opus-4-5`   | ✅           | ✅                 | ✅          | Conditional: Requires computer_20250124 or computer_20251124.         | ✅          | ✅           | ❌          |
| `claude-haiku-4-5`  | ✅           | ✅                 | ✅          | Conditional: Requires computer_20250124.                              | ✅          | ✅           | ❌          |
| `claude-sonnet-4-5` | ✅           | ✅                 | ✅          | Conditional: Requires computer_20250124.                              | ✅          | ✅           | ❌          |

<!-- model-capabilities:anthropic-language:end -->

The table above lists popular models. See the [Anthropic docs](https://docs.anthropic.com/en/docs/about-claude/models) for a full list of available models. You can also pass any available provider model ID as a string.

For Claude Platform on AWS, use `AnthropicAwsModelCapabilitiesLookup.Get(modelId)`. It looks up the same Anthropic catalog and returns the same endpoints with the provider `anthropic-aws`.

```csharp
var model = AnthropicAwsModelCapabilitiesLookup.Get("claude-opus-4-8");
Console.WriteLine(model?.Provider);
```

## Wait tool and tool result status

Claude can keep working while a client tool is still running. Declare the wait tool with `AnthropicTools.Wait20261101(maxWaitSeconds)`, and answer an unfinished call with a result whose status is `Running`. Send the final output later as another result with the same tool call id. `maxWaitSeconds` is optional, from 1 to 86400.

```cs
var runTests = Tool.Function<RunTestsInput>(
    "run_tests",
    "Run the tests of a package"
);

var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-opus-4-8"),
        Tools = [runTests, AnthropicTools.Wait20261101(maxWaitSeconds: 30)],
        Messages =
        [
            new UserModelMessage("Run the api tests. Reply with the failed test name."),
            new AssistantModelMessage([
                new AssistantToolCallPart(
                    GeneratedToolCall.Create("toolu_01", "run_tests", new RunTestsInput("api"))
                ),
            ]),
            new ToolModelMessage("toolu_01", "run_tests", "Tests running.", false, "text")
            {
                ProviderOptions = new AnthropicToolResultProviderOptions
                {
                    Status = AnthropicToolResultStatus.Running,
                },
            },
        ],
    }
);

record RunTestsInput(string Package);
```

`AnthropicToolResultStatus` has `Running`, `Completed` and `Failed`. A result with an error output and any status is sent as `failed`.

- A request with a `Running` result and no wait tool throws `InvalidArgumentException`, unless it continues a message thread.
- A model without async tools, such as Claude Opus 4.7, throws `UnsupportedFunctionalityException` before the request is sent. `Tools.Async` of the model capabilities tells you which models support them.
- The wait tool cannot be added by value in a mid-conversation tool change. The change is ignored with a warning.

The example above is for a loop you write yourself.

### Background tools

`GenerateTextAsync`, `StreamTextAsync`, `Agent.GenerateAsync` and `Agent.Stream` run a client tool in the background when the tool sets `Async` in its Anthropic provider options and the wait tool is in `Tools`. Claude can take more steps while the tool runs.

```cs
var runTests = Tool.Function(
    "run_tests",
    "Run the tests of a package",
    async (RunTestsInput input, CancellationToken cancellationToken) =>
    {
        await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
        return "227 passed, 1 failed (test_login)";
    }
);
runTests.ProviderOptions = new AnthropicToolOptions { Async = true };

var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-opus-5-5"),
        Tools = [runTests, AnthropicTools.Wait20261101(maxWaitSeconds: 30)],
        Prompt = "Run the api tests and report the failures.",
        StopWhen = StopWhen.IsStepCount(8),
    }
);

record RunTestsInput(string Package);
```

- While a call runs, the model receives a result with the status `Running`. The final result arrives in a later step under the same tool call id, when the model calls `wait` or ends its turn.
- In a stream, `StepFinishPart.RunningToolResults` holds those `Running` results, and the final `ToolResultPart` or `ToolErrorPart` is streamed once, when it arrives.
- A wait is held until a result arrives, the timeout of the model or `maxWaitSeconds` passes, or a steering message is sent with `SteerAsync`.
- The loop does not leave a call behind. At the last step of `StopWhen.IsStepCount`, before a tool approval, and before a tool without `Execute`, it waits for the running calls first. `HasToolCall` and a custom `StopCondition` cannot announce their last step, so with them calls run inline, not in the background.
- Running calls keep their `ToolCallConcurrency` slot. They are cancelled when the call is cancelled or ends.
- The wait tool stays active when `ActiveTools` of a later step leaves it out, so results can still be collected. An empty list sends the tool choice `none`.
- A request with an async tool and no wait tool throws `InvalidArgumentException`.
- Async execution applies to directly called custom tools. Keep approval checks in your application: Claude can call other tools before a pending check finishes. Treat tool output as untrusted, including late results.

The examples `GenerateTextAnthropicAsyncToolCalling`, `StreamTextAnthropicAsyncToolCalling`, `AgentAnthropicAsyncToolCalling` and `UIMessageStreamAnthropicAsyncToolCalling` run a slow test suite this way. The last one also has a Blazor chat page that shows the step each tool call ran in and the step its late result arrived in: set `ANTHROPIC_API_KEY`, run `dotnet run -f net10.0 --project examples/UIMessageStreamAnthropicAsyncToolCalling` and open `http://127.0.0.1:43124/chat/anthropic-async-tool-calling`.

### Background tools in UI messages

A UI message keeps the history that the model saw, while its tool part shows the latest output:

- The `finish-step` chunk carries `runningToolResults` (the `Running` results) and `lateToolCallIds` (calls of earlier steps whose results arrived in this step).
- The message keeps them on `StepStartUIPart.RunningToolResults` and `StepStartUIPart.LateToolCallIds`. A late `tool-output-available` or `tool-output-error` chunk updates the original tool part.
- `Ai.ConvertToModelMessages` sends the `Running` result at the original step and the final result at the step where it arrived. If the stream was cut before that step finished, the final result is sent at the end. Keep both tools in `Tools` when you replay the conversation.
- `StepFinishPart.LateToolCallIds` carries the same ids in `StreamTextAsync`.

`AnthropicToolOptions` also types `DeferLoading`, `AllowedCallers` and `EagerInputStreaming`.

## MCP connector

Set `AnthropicLanguageModelOptions.McpServers` to let Claude call the tools of remote MCP servers. MCP tools have dynamic input and output schemas. The provider defaults to `mcp-client-2025-04-04` for compatibility. To receive base64 image blocks alongside text from MCP tools on supported models and platforms, add `mcp-client-2026-11-21` to `AnthropicBeta`, or pass the same value in the `anthropic-beta` header.

Select one MCP connector version per request. For `mcp-client-2025-11-20` and later, the provider sends a separate `mcp_toolset` for each server. An explicit `AllowedTools` list enables only the named tools. An empty list or `Enabled = false` disables all tools for that server. `ToolChoice.None` disables all MCP toolsets.

Thread continuations omit tool definitions. If a newer connector needs a restricted toolset, the provider rejects the continuation before sending it. Start a new thread with the full history to apply the restrictions. For Message Batches, select the beta in the Anthropic `anthropicBeta` provider option of `StartBatchAsync`.

### MCP tool listings

With `mcp-client-2026-09-15` or `mcp-client-2026-11-21`, Anthropic can return an [MCP tool listing](https://platform.claude.com/docs/en/agents-and-tools/mcp-connector#pin-mcp-tool-list) for each server it queries. Each listing is a `GeneratedCustom` content part of kind `anthropic.mcp_tool_listing`. It contains the server's full tool list, even when `AllowedTools` limits which tools Claude can call. `ProviderMetadata.anthropic` holds `mcp_server_name` and `tools`.

To let Anthropic reuse the recorded tools on the next turn, keep the same connector beta and append `result.Response.Messages` to your conversation history. For `StreamTextAsync`, append the messages of its response. The example `GenerateTextAnthropicMcpToolListing` does this.

## Unknown response fields

The provider keeps only the fields of a response, stream event or batch result that it knows, so a field Anthropic adds later is not in the content or the provider metadata. `usage`, tool inputs and the tools of an MCP listing keep every key. To read a whole payload, use the response body of a generate call, or include the raw chunks of a stream.

## Request headers

`AnthropicOptions.Headers` are added to every request of the provider.

- They replace the `anthropic-version`, `x-api-key` and `Authorization` headers that the provider sets. Use this to send a proxy its own credentials. An API key or auth token is still required.
- A header with a `null` value removes the header that the provider sets.
- A configured `user-agent` keeps its value, and `ai-sdk-anthropic/<version>` is appended to it.
- The headers of one call replace the configured headers. The `anthropic-beta` values are merged.

```cs
var options = new AnthropicOptions { ApiKey = "unused" };
options.Headers["x-api-key"] = "proxy-key";
options.Headers["user-agent"] = "my-app/1.0";
var model = AnthropicProvider.Create(options).LanguageModel("claude-sonnet-5-6");
```

[Claude Platform on AWS](anthropic-aws.md) differs.

## Typed provider options

`AnthropicLanguageModelOptions` sets the Anthropic options as typed members. Assign it to the `ProviderOptions` of a call, a message or a message part as it is, and it throws `InvalidArgumentException` for a value Anthropic does not accept. It covers `Thread` (`AnthropicThread`: create, or continue from a `PreviousMessageId`), `SendReasoning`, `StructuredOutputMode`, `IncludePings`, `MidConversationSystemMessages`, `Thinking` (`AnthropicAdaptiveThinking`, `AnthropicEnabledThinking`, `AnthropicDisabledThinking`, `AnthropicBetweenToolsThinking` or `AnthropicBlockBindingThinking`), `DisableParallelToolUse`, `CacheControl`, `MetadataUserId`, `McpServers`, `Container`, `ToolStreaming`, `Effort`, `TaskBudget`, `Speed`, `ServiceTier`, `InferenceGeo`, `Fallbacks`, `AnthropicBeta`, `Safeguards`, `Compaction` and `ContextManagement` (`AnthropicClearToolUsesEdit`, `AnthropicClearThinkingEdit` and `AnthropicCompactEdit`).

```cs
var agent = new Agent(
    new AgentOptions
    {
        Model = anthropic.LanguageModel("claude-sonnet-5-5"),
        ProviderOptions = new AnthropicLanguageModelOptions { DisableParallelToolUse = true },
    }
);

var instructions = new SystemModelMessage(
    "Long, stable instructions.",
    new AnthropicLanguageModelOptions { CacheControl = new AnthropicCacheControl() }
);
```
