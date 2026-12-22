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

For Claude Platform on AWS, use `AnthropicAwsModelCapabilitiesLookup.Get(modelId)`. It looks up the same Anthropic catalog and returns the same endpoints with the provider `anthropic-aws`.

```csharp
var model = AnthropicAwsModelCapabilitiesLookup.Get("claude-opus-4-8");
Console.WriteLine(model?.Provider);
```

## Wait tool and tool result status

Claude can keep working while a client tool is still running. Declare the wait tool with `AnthropicTools.Wait20261101(maxWaitSeconds)`, and answer an unfinished call with a result whose status is `Running`. Send the final output later as another result with the same tool call id. `maxWaitSeconds` is optional, from 1 to 86400.

```cs
var runTests = new Tool(
    "run_tests",
    "Run the tests of a package",
    JsonDocument.Parse("""{"type":"object","properties":{"package":{"type":"string"}}}""").RootElement,
    execute: null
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
                    new GeneratedToolCall("toolu_01", "run_tests", """{"package":"api"}""")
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
```

`AnthropicToolResultStatus` has `Running`, `Completed` and `Failed`. A result with an error output and any status is sent as `failed`.

- A request with a `Running` result and no wait tool throws `InvalidArgumentException`, unless it continues a message thread.
- A model without async tools, such as Claude Opus 4.7, throws `UnsupportedFunctionalityException` before the request is sent. `Tools.Async` of the model capabilities tells you which models support them.
- The wait tool cannot be added by value in a mid-conversation tool change. The change is ignored with a warning.

This is the protocol layer for a loop you write yourself. `GenerateTextAsync` and `StreamText` do not yet run client tools in the background.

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
