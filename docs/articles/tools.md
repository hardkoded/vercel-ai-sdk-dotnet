# Tools

A tool has a name, a JSON Schema, and an `Execute` delegate. `Tool.Function` builds the schema from your input type, see [Typed tools](#typed-tools). The model receives the schema. The SDK runs `Execute` when the model calls the tool, then feeds the JSON result back as a tool message.

<!-- snippet: tools -->
<a id='snippet-tools'></a>
```cs
var client = new AiClient(GatewayProvider.Create());

var weather = Tool.Function(
    "weather",
    "Returns a short forecast.",
    (CityInput input, CancellationToken cancellationToken) =>
        Task.FromResult(new { city = input.City, forecast = "sunny" })
);

var result = await client.GenerateTextAsync(
    new GenerateTextOptions
    {
        ModelId = "openai/gpt-6-astra",
        Prompt = "Weather in Lisbon?",
        Tools = new[] { weather },
        StopWhen = StopWhen.IsStepCount(4),
    }
);
```
<sup><a href='/examples/Tools/Program.cs#L14-L33' title='Snippet source file'>snippet source</a> | <a href='#snippet-tools' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The tool examples on this page use this input type:

<!-- snippet: tools-input -->
<a id='snippet-tools-input'></a>
```cs
sealed record CityInput(string City);
```
<sup><a href='/examples/Tools/Program.cs#L37-L39' title='Snippet source file'>snippet source</a> | <a href='#snippet-tools-input' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Typed tools

`Tool.Function` takes a delegate with a typed input, so you do not write JSON. It is specific to .NET: upstream uses Zod for this.

- The input schema comes from the input type, with `JsonSchemas.FromType<T>()` (`Vercel.AI.ProviderUtils`). A `[Description]` attribute on a property or record parameter becomes its `description`, enums are listed by name, parameters with a default value are optional, and objects disallow additional properties.
- The input of a call is deserialized before the delegate runs. An input that does not fit the type makes the call invalid.
- The result is serialized to JSON. A string result reaches the model as text.
- The delegate takes `(input, CancellationToken)` or `(input, ToolExecutionOptions)`. A method that returns `IAsyncEnumerable<T>` streams preliminary results.
- `strict`, `needsApproval` (which gets the typed input) and `serializerOptions` are optional arguments.
- `Tool.Function<TInput>(name, description)` declares a tool without an executor. `Tool.Function<TInput, TOutput>(name, description)` also sets `OutputSchema`. For a tool with an executor, set `OutputSchema = JsonSchemas.FromType<T>()` yourself.
- The overloads that take the schema as a JSON string remain for schemas known only at run time, such as those of MCP tools.

This works on `net10.0` and `netstandard2.0`, because the package references `System.Text.Json` 10.

<!-- snippet: articles-tools-29 -->
<a id='snippet-articles-tools-29'></a>
```cs
private sealed record WeatherInput(
    [Description("City name.")] string City,
    TemperatureUnit Unit = TemperatureUnit.Celsius
);

private enum TemperatureUnit
{
    Celsius,
    Fahrenheit,
}

private sealed record Weather(string City, int Temperature, TemperatureUnit Unit);

private static Tool WeatherTool() =>
    Tool.Function(
        "weather",
        "Returns a short forecast.",
        (WeatherInput input, CancellationToken cancellationToken) =>
            Task.FromResult(new Weather(input.City, 21, input.Unit)),
        needsApproval: (input, options) => Task.FromResult(input.City == "Atlantis")
    );
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L540-L562' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-29' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The default stop condition is one step. That step’s tool calls still run, and the loop stops before a second model call. Raise `IsStepCount`, or use `HasToolCall` / `IsLoopFinished`, when the model should see the tool result.

`Agent` stops after 20 steps when `AgentOptions.StopWhen` is null. When that default limit is what stopped the loop, the agent logs one warning through `LogWarnings` (type `other`, with the provider and model of the last step). Set `StopWhen` explicitly, with `IsStepCount` or a custom condition, to raise the limit and silence it. `GenerateTextAsync` and `StreamTextAsync` do not log. `LogWarnings.Logger = false` suppresses the warning. `StepResult.Provider` and `StepResult.ModelId` name the model that produced each step.

`GenerateTextOptions.Instructions`, `StreamTextOptions.Instructions`, and `AgentOptions.Instructions` take an `Instructions` value (`Vercel.AI.Prompt`): a string, one `SystemModelMessage`, or an array of `SystemModelMessage`. Each converts implicitly, so `Instructions = "Be brief."` still works. Use a system message to attach provider options to the instructions. An array becomes several leading system messages, in order. `Instructions` wins over `System`. Code that reads the property now gets an `Instructions`: use `Text` for a string and `Messages` for system messages. `ToolCallRepairContext.Instructions` and `System` are `Instructions` too, so a repair function reads `.Text` or `.Messages` there as well. The string conversion rejects null: assigning a null `string?` variable to `Instructions` throws `ArgumentNullException`. Leave `Instructions` unset when there are none.

System messages in `Messages` are rejected with an `InvalidPromptException` ("System messages are not allowed in the prompt or messages fields. Use the instructions option instead."). Set `AllowSystemInMessages = true` on `GenerateTextOptions` or `StreamTextOptions` to allow them, for example to replay a history that holds a system message with provider options such as `openai.textFormatUpdate`. Maps to `allowSystemInMessages`. `AgentOptions.AllowSystemInMessages` does the same for `Agent.GenerateAsync(messages)` and `Agent.Stream(messages)`, which take a `IReadOnlyList<ModelMessage>` instead of a string prompt. `PrepareCall` can replace it by setting `AllowSystemInMessages` on the options it returns. Maps to `allowSystemInMessages` of `ToolLoopAgentSettings`.

`StreamTextResult` exposes `Output` (the parsed structured output) and `ProviderMetadata` (of the last step) as tasks that complete when the stream finishes, and `ConsumeStreamAsync()` to read the stream without processing the parts. They map to `output`, `providerMetadata` and `consumeStream`.

Set `AgentOptions.PrepareCall` to change the options of each `Agent.GenerateAsync` and `Agent.Stream` call. It receives the options the agent would use, including the default `StopWhen`, and returns replacement options (or null to keep them). Returning them unchanged keeps the default warning; setting `StopWhen` replaces the default limit and silences it.

`AgentOptions` also takes the call settings of `GenerateTextOptions`: `TopP`, `TopK`, `PresencePenalty`, `FrequencyPenalty`, `StopSequences`, `Seed`, `Reasoning` (maps to `reasoning`) and `ProviderOptions`, plus `ExperimentalDownload` (maps to `experimental_download`) and `Include` (maps to `include`). `Include` is an `AgentInclude`, which adds `RawChunks` to `GenerateTextInclude`: `Agent.GenerateAsync` uses the request and response settings, and `Agent.Stream` also forwards `RawChunks` to the model as `IncludeRawChunks`. `PrepareCall` can replace them.

`Agent<TCallOptions>` takes per-call options, like `ToolLoopAgent<CALL_OPTIONS>`. Build it with `AgentOptions<TCallOptions>`, which adds `CallOptionsSchema` (a JSON schema, maps to `callOptionsSchema`) and a `PrepareCall` of type `Func<GenerateTextOptions, TCallOptions, GenerateTextOptions?>` that receives the validated options. `GenerateAsync` and `Stream` take the options as a required second argument, so a call without options does not compile. The options are validated against `CallOptionsSchema` before `PrepareCall` and before the model runs. A mismatch throws a `TypeValidationException` ("Type validation failed for options"). `Agent<TCallOptions>` is not an `IAgent`, so `CreateAgentUIStreamAsync` does not accept it. Use the non-generic `Agent` when you need no call options.

A call to a tool that has no `Execute` ends the loop at that step. The stop condition is not evaluated. A call that waits for approval (see below) also ends the loop, and no warning is logged.

## Tool approval

Breaking change: `GenerateTextOptions.ApproveTool` and the `ToolApprovalRequest` class are removed. Use `ToolApproval`, which maps to upstream `toolApproval`. `AgentOptions` takes the same `ToolApproval`, `ToolsContext`, `RuntimeContext`, `ExperimentalToolApprovalSecret`, and `ExperimentalToolApprovalSecretBytes`, so `Agent.GenerateAsync` and `Agent.Stream` stop at a `user-approval` tool call like `GenerateTextAsync`. `PrepareCall` can replace them.

A tool needs approval when its `NeedsApproval` is true or its `NeedsApprovalFunction` returns true. The function receives the parsed input and a `ToolNeedsApprovalOptions` (`ToolCallId`, `Messages`, `Context`). `GenerateTextOptions.ToolApproval` overrides the tool's own setting. It is a `ToolApprovalConfiguration`, which takes either a generic `GenericToolApprovalFunction` or a per-tool map:

<!-- snippet: articles-tools-2 -->
<a id='snippet-articles-tools-2'></a>
```cs
ToolApproval = new ToolApprovalConfiguration
{
    { "deleteFile", "user-approval" },
    { "readFile", "approved" },
    {
        "runQuery",
        (input, options) =>
            Task.FromResult<ToolApprovalStatus?>(
                input.GetProperty("write").GetBoolean() ? "user-approval" : "approved"
            )
    },
},
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L109-L122' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

A `ToolApprovalStatus` is `not-applicable`, `approved`, `denied` or `user-approval`, each with an optional `Reason`. A null result means `not-applicable`, so the tool's own setting decides. Precedence: the generic function, then the per-tool entry, then `NeedsApprovalFunction`, then `NeedsApproval`.

`GenerateTextOptions.ToolsContext` holds one JSON context per tool name and `RuntimeContext` holds your own context. A per-tool approval function receives them as `ToolContext` and `RuntimeContext` on its `SingleToolApprovalOptions`. A generic function receives `ToolsContext` and `RuntimeContext` on its `GenericToolApprovalOptions`. A tool's `ContextSchema` validates and normalizes its context before a per-tool or tool-defined function sees it. It returns the validated context, with defaults applied, and throws when the context is invalid. A rejected context throws `TypeValidationException` (`Context.Field` is `tool context`) before the approval function runs. The same validated context reaches the tool as `ToolExecutionOptions.Context` when it runs, and the tool execution callbacks carry it as `ToolContext`.

### Tool input lifecycle hooks

A tool can observe its input as the model generates it:

- `OnInputStart` runs when the model starts generating the input of the call.
- `OnInputDelta` runs for each fragment of the input text, as `InputTextDelta`.
- `OnInputAvailable` runs when the complete input is available, as `Input`, even when the tool has no executor. A call that failed validation (`Invalid`) does not reach it. It runs for the tool that the completed call names, which can differ from the tool that started the input when `RepairToolCall` renamed the call.

Each hook receives the `ToolCallId`, the `Messages` of the step, the `AbortSignal` and the `Context` of the tool, validated with `ContextSchema`. The context is validated once per tool call and shared by its hooks. `StreamTextAsync` calls all three. After a stream retry starts a new attempt, the tool calls of the failed attempt are forgotten. `GenerateTextAsync` calls `OnInputStart` and then `OnInputAvailable` for every valid call to a known tool of a step, with the validated tool context and before the approval is resolved. It does not call `OnInputDelta`, because a non-streaming response has no input deltas. A call that violates `ToolChoice` throws before any hook runs.

<!-- snippet: articles-tools-3 -->
<a id='snippet-articles-tools-3'></a>
```cs
var tool = Tool.Function(
    "getWeather",
    "Get the weather",
    (CityInput input, CancellationToken cancellationToken) => Task.FromResult("sunny")
);
tool.OnInputStart = options =>
{
    Console.WriteLine("Tool call starting");
    return Task.CompletedTask;
};
tool.OnInputDelta = options =>
{
    Console.WriteLine(options.InputTextDelta);
    return Task.CompletedTask;
};
tool.OnInputAvailable = options =>
{
    Console.WriteLine(options.Input);
    return Task.CompletedTask;
};
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L128-L149' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-3' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`Tool.DescriptionFactory` resolves the description per call, instead of the fixed `Description`. It receives a `ToolDescriptionContext` with the tool's entry of `ToolsContext` as `Context` and the `Description` of `ExperimentalSandbox` as `SandboxDescription`. This maps to a function-valued `description` upstream.

A tool's `InputTransform` is the transform of an input schema, such as a Zod `.transform`. It runs after the input matches `InputSchema` and returns the schema output, which the tool, the callbacks, and the approval check see. It throws when the input is invalid, which becomes an `InvalidToolInputError`. When an approved call is re-validated, the transform runs on the schema input, and the result must equal the approved input. `ValidateUIMessagesAsync` applies the transform to the validated input of a tool part, so a persisted UI message that keeps the schema input round-trips.

With `user-approval`, the step content holds a `GeneratedToolApprovalRequest` and the tool call does not run. The loop stops. To continue, send the result messages back with a `ToolApprovalResponseModelMessage` (`approvalId`, `approved`, optional `Reason`). `GenerateTextAsync` collects the responses, re-validates each approved call (signature, input schema, and the approval policy again), runs the approved calls, and gives denied calls an execution-denied result. An approved call with an invalid input becomes an error result instead. With `approved` or `denied`, the step content holds the request (`IsAutomatic = true`) and a `GeneratedToolApprovalResponse`, and the loop goes on when every client call is settled.

`StreamTextAsync` settles the approval responses at the end of the history the same way, before its first step, right after the `start` part. It emits a `ToolOutputDeniedPart` for each denied call (also a provider-executed one, and one that already has an execution-denied result), a `ToolErrorPart` for an approved call whose input is no longer valid, and the `ToolResultPart` parts of the approved calls, preliminary results first. `StreamTextResult.ResponseMessages` starts with the tool message of these results. Its `ToolExecutionOptions.AbortSignal` is the cancellation token of the stream.

Set `ExperimentalToolApprovalSecret` (or `ExperimentalToolApprovalSecretBytes`) to sign approval requests with an HMAC, except the requests of tool calls that the approval policy denied automatically. A response whose signature is missing or wrong throws `InvalidToolApprovalSignatureError`. Because an automatic denial is not signed, a client cannot send a denied tool call back as approved: that response throws `InvalidToolApprovalSignatureError` before any tool runs. Conversations that contain an automatic denial continue as before. Without a secret, signatures are ignored.

A signature, and a tool fingerprint, hashes the JSON text as `JSON.stringify` writes it. An earlier version of this library escaped characters such as `é`, `'`, `<` and emoji, and kept the source text of a number such as `5.0`. A signature or a fingerprint baseline that it made for such a value no longer matches: request the approval again, and take a new baseline from tool definitions that you have reviewed.

### Persistence and crash recovery in continuations

When you resume after a user approves a tool call, the SDK runs the approved tool before the first model step. `StepResult.Response.Messages` holds only the messages that step's model call produced. The results of the pre-step tools are part of the input of the continuation step. You find them in `ResponseMessages` of the result, in `OnStepStart` (`Messages`), and in the `OnToolExecutionEnd` events.

An approved tool can finish just as the call is cancelled. The SDK then stops before `PrepareStep` or `OnStepStart` runs. If the `CancellationToken` of `GenerateTextAsync` or `StreamTextAsync` is cancelled before or while the pre-step tools run, the call throws `OperationCanceledException` (the stream ends with an `AbortPart` and its `Text` task is cancelled) and no model call is made. A cancel during revalidation skips the refine function, the approval policy, and the tool that have not run yet.

To record each completed result, use `OnToolExecutionEnd`, keyed by the conversation and the `ToolCallId`. Save the whole message history in `OnStepStart`, and the messages of each step in `OnStepEnd`. Saving only `StepResult.Response.Messages` in `OnStepEnd` can lose the pre-step result when a later tool crashes the process. Errors that `OnStepStart` and `OnStepEnd` throw are ignored. If the run must not continue without a checkpoint, save the messages in `PrepareStep`, which is awaited before each model call. Make that save idempotent.

An in-process callback cannot prevent a duplicate external write when the process dies after the service handled a request and before the result was saved. Pass an idempotency key to the external service. The `ToolCallId` deduplicates a replay of the same call, and a key derived from the business operation (for example `refund:<ticketId>`) also covers new calls that the model issues after a timeout. If the saved history ends with an approved response and no tool result for that `ToolCallId`, treat the outcome as unknown and check the external system before you run the call again.

A prompt where a local tool call has no tool result before the next user or system message (or at the end) is rejected with `MissingToolResultsError`, whose `ToolCallIds` lists the calls. Provider-executed calls are exempt. When you continue a chat after an approval, make sure the approval response reaches the model call or drop the unresolved call from the history. On continuation, the approval policy sees the current tool's `Title`, `Metadata` and dynamic flag, not the values stored in the history.

## Tool choice none

When `ToolChoice` is `ToolChoice.None`, the SDK prevents local tool execution even if the model returns a tool call. Such a response throws `ToolChoiceViolationException` from `GenerateTextAsync`. With `StreamTextAsync`, the exception is an `ErrorPart` in the stream, reported to `OnError`, and `FinishReason` resolves to `FinishReason.Error` with the usage of the call. The tool definitions are still sent to the model. `ToolChoiceViolationException.Content` is the content as the model sent it, so a tool call there is not parsed, repaired or refined. With `StreamTextAsync`, tool parts are withheld from the stream, so client-side tools are not invoked either. Tool call repair (`RepairToolCall`) and input refinement (`RefineToolInput`) are skipped for rejected tool calls. A `PrepareStep` that returns another `ToolChoice` replaces `None` for that step. The Hugging Face Responses provider sends `tool_choice: "none"`.

## Tool call execution concurrency

By default, when a model generates several tool calls in one step, `GenerateTextAsync`, `StreamTextAsync`, and `Agent` start all of them at once. Set `ToolCallConcurrency` to a positive integer to limit how many tool calls run at the same time. The property is on `GenerateTextOptions`, `StreamTextOptions` (which inherits it), and `AgentOptions`. `Agent` copies it onto the options it builds, so `PrepareCall` can replace it.

Use `ToolCallConcurrency = 1` when later calls need to see the side effects of earlier calls. The SDK then runs the calls one at a time, in the order the model generated them. Results always stay in model order, whatever the limit.

<!-- snippet: articles-tools-4 -->
<a id='snippet-articles-tools-4'></a>
```cs
var result = await client.GenerateTextAsync(
    new GenerateTextOptions
    {
        ModelId = "openai/gpt-6-astra",
        Prompt = "Update the file, then read it.",
        Tools = tools,
        ToolCallConcurrency = 1,
    }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L154-L164' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-4' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

A value below 1 throws `InvalidArgumentError` (`Parameter` is `toolCallConcurrency`) before the model is called. `StreamTextAsync` throws before it returns.

The option controls the tool calls that the SDK runs itself. It does not limit how many tool calls the model generates, and it does not schedule provider-executed tools. Provider options such as `parallelToolCalls` control model generation instead. When the call is canceled, tool calls that are still queued do not start.

## Provider tool results

A result of a provider-executed tool answers a tool call of the same model response. `GenerateTextAsync` throws `AiSdkException` (`Tool call <id> not found.`) for a result without such a call, unless the tool named by the result is a provider tool in `Tools` with `SupportsDeferredResults`, which may return its result in a later step. `StreamTextAsync` does not check this.

## Provider-executed tool approval

A provider-executed tool, such as an MCP tool, can ask for approval before the provider runs it. The model returns a `GeneratedToolApprovalRequest` (`tool-approval-request`) next to the tool call. The step keeps it in `Content` with its `ToolCall` filled in, and `StreamText` emits a `ToolApprovalRequestPart`. The step ends there, because there is no client tool call to run, and the finish reason stays `tool-calls`.

`GenerateTextResult.ResponseMessages` holds the messages the call added. `StreamTextResult.ResponseMessages` is the same list as a task that completes when the stream finishes. The assistant message keeps an `AssistantToolApprovalRequestPart` after the tool call. To continue, send the history back with a `ToolApprovalResponseModelMessage` that has `ProviderExecuted = true`:

<!-- snippet: articles-tools-5 -->
<a id='snippet-articles-tools-5'></a>
```cs
new ToolApprovalResponseModelMessage(
    "mcp-approval-1",
    approved: false,
    reason: "User denied the request",
    providerExecuted: true
)
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L170-L177' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-5' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The model never sees approval requests. A response without `ProviderExecuted` is dropped from the prompt. A denied response reaches the model in a tool message with an `execution-denied` tool result, whose output provider options are `{ "openai": { "approvalId": ... } }`. Consecutive tool messages, approval responses included, are combined into one `ToolModelMessage`: the responses are in `ApprovalResponses` and the results in `Results`. A response that stands alone and was approved stays a `ToolApprovalResponseModelMessage`. `ToolModelMessage.Flatten` splits both into one message per part, in order. An approval response part has its own `ProviderOptions`. The Gateway sends them, and so does a provider model that you call directly. When messages are combined and a response is the last part, the options of the earlier message move onto it. `GenerateTextAsync` and `StreamTextAsync` drop the options that you set on an input response.

## Pruning messages

`Ai.PruneMessages` removes reasoning, tool calls, tool results, and approvals from a message list, for example to shorten a long history before the next call. It returns a new list and leaves the input unchanged.

<!-- snippet: articles-tools-6 -->
<a id='snippet-articles-tools-6'></a>
```cs
var pruned = Ai.PruneMessages(
    new PruneMessagesOptions
    {
        Messages = messages,
        Reasoning = PruneReasoning.All,
        ToolCalls = new[] { PruneToolCallsRule.BeforeLastMessages(2, new[] { "weather" }) },
    }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L183-L192' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-6' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

- `Reasoning`: `PruneReasoning.None` (default), `All`, or `BeforeLastMessage`, which keeps the reasoning of the last message. Reasoning means `AssistantReasoningPart` and `AssistantReasoningFilePart`. Regular `AssistantFilePart` parts stay.
- `ToolCalls`: a list of rules. `PruneToolCallsRule.All()`, `BeforeLastMessage()`, and `BeforeLastMessages(n)` take an optional list of tool names. Without names a rule prunes every tool. Calls, results, and approvals in the kept trailing messages stay, and so does the originating tool call of a kept approval response. An approval response whose request is unknown is pruned when the rule names tools.
  Reasoning (`AssistantReasoningPart` and `AssistantReasoningFilePart`) that only precedes pruned content is pruned too. A run of consecutive reasoning parts is one group: it goes when everything after it, up to the next reasoning part, was pruned, and stays when any of that content stays or when nothing follows it.
- `EmptyMessages`: `PruneEmptyMessages.Remove` (default) drops messages that are empty after pruning, `Keep` keeps them.

Consecutive tool messages (results and approval responses) count as one message, as upstream's tool message holds several parts.

## Converting UI messages

`Ai.ConvertToModelMessages` converts the `UIMessage` list of a chat UI into model messages for `Ai.GenerateText` and friends. A `UIMessage` holds parts: `TextUIPart`, `ReasoningUIPart`, `FileUIPart`, `ToolUIPart`, `DataUIPart`, `StepStartUIPart`, and others. A `ToolUIPart` covers both `tool-{name}` and `dynamic-tool` parts.

<!-- snippet: articles-tools-7 -->
<a id='snippet-articles-tools-7'></a>
```cs
var messages = Ai.ConvertToModelMessages(
    uiMessages,
    new ConvertToModelMessagesOptions { IgnoreIncompleteToolCalls = true }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L197-L202' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-7' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

- `Tools`: the tools by name. A `dynamic-tool` part with `Dynamic = false` whose tool is missing gets the output `Tool output omitted because the tool is no longer available.`
- `IgnoreIncompleteToolCalls`: drops tool parts that have no final result.
- `ConvertDataPart`: turns a `DataUIPart` into a text or file part. Return `null` to ignore the part.

A step-start part ends a block. Each block becomes an assistant message, followed by the approval responses and tool results of its tools, each as its own tool message.

- Assistant `FileUIPart` parts become `AssistantFilePart` (a `ProviderReference`, when set, replaces the URL, as for user files) and `ReasoningFileUIPart` parts become `AssistantReasoningFilePart`.
- The approval request keeps its id, tool call id, and `IsAutomatic`. It also gets `Reason` from `ToolUIApproval.RequestReason`, `Signature` from `ToolUIApproval.Signature`, and `InputSchemaInput` from `ToolUIApproval.InputSchemaInput` when they are set. `ToolUIApproval.Descriptor` is kept on the UI part and is not copied.
- When a tool in `Tools` sets `Tool.ToModelOutput`, it converts the output of a finished call (it receives the output as JSON text). Failed calls and calls whose tool is missing do not use it.
- A failed call (`output-error`) with no `Input` falls back to `RawInput`. A string `RawInput` is the tool-call input as it is, not JSON-quoted text. This fallback is deprecated: the conversion logs a `DeprecatedWarning` (`AISDK_DEP_UI_MESSAGE_RAW_INPUT`) when it sees a `RawInput` on such a part.

## Tool errors

A tool result carries an output type: `text`, `json`, `error-text`, `error-json`, or `execution-denied`. `ToolModelMessage.OutputType` holds it. When you do not set it, the type comes from `isError` and from whether the output is valid JSON.

For `execution-denied`, `ToolModelMessage.ExecutionDeniedReason` holds the reason. It is `null` when the output has no reason, which differs from an empty reason. A tool result built from a list of parts accepts text parts, file parts (including `FileContentPart.FromText`), and `CustomContentPart` for provider-specific content. The deprecated `FileUrlContentPart` (`file-url`) and `ImageUrlContentPart` (`image-url`) parts still work: they are downloaded and inlined like a `FileContentPart` with a URL, and a deprecation warning is logged. `FileUrlContentPart` infers the media type from the URL extension when you do not set one, and `ImageUrlContentPart` uses the `image` media type. The other deprecated parts convert to a `FileContentPart` too, each with a deprecation warning: `FileDataContentPart` (`file-data`) and `ImageDataContentPart` (`image-data`) carry base64 data, and `FileIdContentPart` (`file-id`), `FileReferenceContentPart` (`file-reference`), `ImageFileIdContentPart` (`image-file-id`) and `ImageFileReferenceContentPart` (`image-file-reference`) become a provider reference. The `file-*` parts use the `application` media type and the `image-*` reference parts use `image`. A `FileIdContentPart` or `ImageFileIdContentPart` built from a single string id is keyed by the provider of the model, so it only works in a model call. Pass a map from provider name to file id to avoid that. Use `FileContentPart` instead. A provider skips the parts it does not support and adds a warning.

Providers keep the error status:

- OpenAI Chat Completions and Responses send `error-text` and `error-json` as `{"error": <value>}`. `execution-denied` stays the reason, or `Tool call execution denied.` when there is none.
- OpenAI Responses honors `promptCacheBreakpoint` on a scalar tool result (`text`, `json`, `error-text`, `error-json`, `execution-denied`). Set it in the provider options of the `ToolModelMessage` (`ProviderMetadata`) or of its output (`OutputProviderOptions`); the output's wins. The result is then sent as an `input_text` array with `prompt_cache_breakpoint`.
- A tool with `outputSchema` in its `openai` (or `azure`) provider options, such as from `OpenAIToolOptions.OutputSchema`, is sent to OpenAI Responses as `output_schema`. The `text` and `execution-denied` results of such a tool are sent as JSON string literals, because OpenAI parses the result as JSON. `Tool.OutputSchema` is not sent.
- Google sends `error-text`, `error-json`, and `execution-denied` on `functionResponse.response.error`. Successful results stay on `response.content`.

## Tool order

`ToolOrder` on `GenerateTextOptions`, `StreamTextOptions` and `AgentOptions` controls the order in which tools are sent to the provider. The list can be partial. Tools not listed are sent after the listed tools, sorted alphabetically. Without it, tools keep the order you passed them in. A stable order can improve provider-side caching. `PrepareStepUpdate.ToolOrder` overrides it for one step.

<!-- snippet: articles-tools-8 -->
<a id='snippet-articles-tools-8'></a>
```cs
await client.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Tools = [zebra, alpha, middle],
        Prompt = "...",
        ToolOrder = ["middle"], // sent as middle, alpha, zebra
    }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L213-L223' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-8' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Tool callers

`ExperimentalToolCallers` on `GenerateTextOptions`, `StreamTextOptions` and `AgentOptions` routes tools through tool callers. It maps a tool name to the callers that may call it: the name of a tool that is marked as a caller, or `ToolCallerConfiguration.DirectToolCall` for the model itself. A tool that the model cannot call directly is not sent to the model. An unknown tool name throws `InvalidArgumentException`. `PrepareCall` can replace it for an agent.

Mark a tool as a caller with `ToolCallerUtils.ToolCaller`. A local caller (`ToolCallerDefinition.CreateLocal`) gets the tools routed through it in `bind` on every step and returns the tool to execute. Its optional `prepareModelMessage` returns a user message that describes those tools. The unbound caller stays visible to the model and the message is added to the conversation once. A provider caller (`ToolCallerDefinition.CreateProvider`) adds itself to the provider options of each tool routed through it.

<!-- snippet: articles-tools-code-input -->
<a id='snippet-articles-tools-code-input'></a>
```cs
private sealed record CodeInput(string Code);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L226-L228' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-code-input' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

<!-- snippet: articles-tools-9 -->
<a id='snippet-articles-tools-9'></a>
```cs
var codeMode = ToolCallerUtils.ToolCaller(
    Tool.Function(
        "code_mode",
        null,
        (CodeInput input, CancellationToken cancellationToken) =>
            Task.FromResult(input.Code)
    ),
    ToolCallerDefinition.CreateLocal(tools => BuildCodeModeTool(tools))
);

await client.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Tools = [codeMode, getInventory],
        Prompt = "...",
        ExperimentalToolCallers = new Dictionary<string, IReadOnlyList<string>>
        {
            ["getInventory"] = ["code_mode"], // the model sees only code_mode
        },
    }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L232-L255' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-9' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Tool search

`ToolSearch.Create` lets a model find the tools it needs without loading every tool definition into its first request. Set `DeferLoading` on the tools to hide, and pass the search tool next to them. The model first sees only the search tool. A search matches the names and descriptions of the deferred tools and makes the matches available on the **next model step**. A call to a deferred tool before that fails as an unknown tool.

```cs
var weather = Tool.Function(
    "weather",
    "Get the weather forecast for a city.",
    "{\"type\":\"object\",\"properties\":{\"city\":{\"type\":\"string\"}},\"required\":[\"city\"]}",
    (input, _) => Task.FromResult("{\"forecast\":\"Rain tomorrow.\"}")
);
weather.DeferLoading = true;

await client.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Tools = [ToolSearch.Create("search"), weather],
        StopWhen = StopWhen.IsStepCount(5),
        Prompt = "Will it rain in Bangalore tomorrow?",
    }
);
```

`GenerateTextAsync`, `StreamTextAsync` and the agent share the discovery state of one call. Search loads up to five matches, respects `ActiveTools` and the caller routing of `ExperimentalToolCallers`, and keeps discovered tools available for the rest of the call. A search tool, or a deferred tool, that is routed through a caller needs a local caller with `prepareModelMessage`. Other callers, and a search tool with `DeferLoading`, throw `InvalidArgumentException`.

When you pass previous messages to `GenerateTextAsync` or `StreamTextAsync`, the next turn restores deferred tools that direct search results list, or that a successful direct call with a matching result used. Searches and calls nested inside a `code` tool call are not restored from its result. The history records only the `code` call and its result, so the model has to search again on the next turn. The step function that `PrepareToolSearch.CreateToolSearchState` returns takes those messages as its `messages` argument. A method or lambda that you assign to `PrepareToolSearchStep` must now declare this fourth parameter.

`maxResults` sets how many matches one search loads. It must be positive. Pass a `search` function to rank the eligible deferred tools yourself. It receives the query and the candidates with their resolved descriptions, and returns the names in ranked order. The SDK ignores unknown and repeated names before it applies `maxResults`. An empty result stays empty, and an exception from the function reaches the caller of the search without discovering any tool.

```cs
var search = ToolSearch.Create(
    "search",
    search: (options, _) =>
        Task.FromResult<IReadOnlyList<string>>(
            options.Tools.Where(tool => tool.Name.StartsWith("gmail_")).Select(tool => tool.Name).ToList()
        ),
    maxResults: 10
);
```

## Tool input validation

Before the loop runs a tool, `ToolCallParser.ParseToolCallAsync` parses the call's input and validates it against the tool's `InputSchema`. Empty input counts as `{}`. A call that fails is not executed. It comes back with `Invalid` and `Dynamic` set and the failure in `Error`: a `NoSuchToolError` when the tool is unknown (`AvailableTools` is null when no tools were set), or an `InvalidToolInputError` when the input is not valid JSON or does not match the schema. Input with a `__proto__` key, or a `constructor` object with a `prototype` key, counts as not valid JSON. `GenerateTextAsync`, `StreamTextAsync`, and `Agent` run this parse on every tool call of a model response, with the tools the model was offered (`ActiveTools` narrows them). The validator covers `type`, `enum`, `const`, `properties`, `required`, `additionalProperties`, `items`, `minItems`, `maxItems`, `minLength`, `maxLength`, `minimum`, `maximum`, `anyOf`, `oneOf` and `allOf`.

`ParseToolCallOptions` also takes:

- `RepairToolCall`: called once for a `NoSuchToolError` or `InvalidToolInputError`. It gets a `ToolCallRepairContext` (the call, the tools, `InputSchema(toolName)`, the error, `Messages`, `Instructions` and a `CancellationToken`) and returns a repaired `GeneratedToolCall`, or null to keep the error. If it throws, the result carries a `ToolCallRepairError`. Cancelling the token stops the wait and cancels `ParseToolCallAsync`.
- `RefineToolInput`: a map from tool name to a function that returns a refined input for a valid call.

`RepairToolCall` on `GenerateTextOptions`, `StreamTextOptions` and `AgentOptions` maps to `repairToolCall` upstream.

A `Tool` can carry a `Title` and `Metadata`. A parsed call copies both as `Title` and `ToolMetadata`; `ToolMetadata` stays apart from the model's `ProviderMetadata`. `Tool.DynamicTool(...)` declares a dynamic tool, and its parsed calls have `Dynamic` set. A provider-executed `GeneratedToolCall` with `Dynamic` set parses even when no tool matches.

The generation loop passes both options on from `GenerateTextOptions` and `StreamTextOptions` (`RepairToolCall` and `RefineToolInput`), and from `AgentOptions`. The repair function gets the messages of the step and the instructions. A repaired or refined call replaces the model's call everywhere: in `StepResult.ToolCalls` and `Content`, in the `OnLanguageModelCallEnd` event, in the stream parts, in the executed tool's `InputJson`, and in the assistant message of `ResponseMessages`.

A call that stays invalid is kept in the step as a `GeneratedToolCall` with `Invalid` set. It is never executed and never asks for approval. The loop answers it with an error tool result (`ExecutedTool.IsError`, also a `GeneratedToolResult` in `Content`, and a `ToolErrorPart` in the stream). The model reads the error as `error-text` in the form `Name: message`, for example `AI_NoSuchToolError: Model tried to call unavailable tool 'x'. No tools are available.`, without a stack trace. A failing repair function gives a `ToolCallRepairError` whose message names the failure the same way. The loop then goes on to the next step, because every call has an answer.

In the UI message stream an invalid call is a `tool-input-error` chunk, followed by a `tool-output-error` chunk. Other tool calls carry `title`, `toolMetadata`, and `dynamic` when they have them, and so do `tool-input-start` (`title`, `toolMetadata`, `dynamic`) and the tool output chunks (`toolMetadata`, `dynamic`). An invalid call is marked `dynamic` only when its tool is unknown, because the UI writer has no tool list.

## Custom wait tools (experimental)

A wait tool lets the model keep working while client tools run, and collect their results in a later step. `AnthropicTools.Wait20261101` is one, see [Anthropic](models/anthropic.md). To write your own for another provider, implement `IAsyncToolExecutionProtocol` (`Vercel.AI.ProviderUtils`) and attach it to a provider-defined tool that the provider does not execute. The protocol of any other tool, including one with `IsProviderExecuted` set, is ignored. Your provider must know the tool id.

<!-- snippet: articles-tools-wait-protocol -->
<a id='snippet-articles-tools-wait-protocol'></a>
```cs
private sealed class MyWaitProtocol : IAsyncToolExecutionProtocol
{
    // Return null to run the call inline.
    public AsyncToolRunningResult? GetRunningResult(AsyncToolRunningResultOptions options) =>
        options.ToolName == "run_tests"
            ? new AsyncToolRunningResult(
                "Still running.",
                new Dictionary<string, JsonElement>()
            )
            : null;

    // How long one wait may be held, in milliseconds. Null means no limit.
    public double? GetWaitTimeoutMs(JsonElement input) => 30_000;

    public string GetWaitResult(AsyncToolWaitResultOptions options) =>
        options.HasResults ? "A result arrived." : "No news.";

    public bool CanSendResults(string? rawFinishReason) => true;
}

private static Tool WaitTool() =>
    Tool.ProviderDefined("my-provider.wait", "wait", JsonSerializer.SerializeToElement(new { }))
        .WithExperimentalAsyncToolExecution(new MyWaitProtocol());
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L564-L588' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-wait-protocol' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`WithExperimentalAsyncToolExecution` returns a copy of the tool. The API can change in any release.

## Provider-defined tools

A provider-defined tool has an id and input that the provider defines. Declare it with `Tool.ProviderDefined(id, name, args)`. The `id` is `<provider>.<tool>` and `args` is a JSON object. The tool has no `Execute`. Set `IsProviderExecuted` when the provider runs it, such as a web search. The provider tool factories of the SDK set it.

Namespaces: `var args = JsonDocument.Parse("{}")`.

<!-- snippet: articles-tools-10 -->
<a id='snippet-articles-tools-10'></a>
```cs
var webSearch = Tool.ProviderDefined("xai.web_search", "web_search", args.RootElement);
webSearch.IsProviderExecuted = true;

var result = await client.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "What happened today?",
        Tools = new[] { webSearch },
    }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L260-L272' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-10' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The model returns the call with `GeneratedToolCall.ProviderExecuted` set, followed by a `GeneratedToolResult` that has `IsError` when the tool failed. Both stay in the step `Content`, in order. Successful results also appear in the step `ToolResults`. Calls the provider ran do not start another step. When a step also has a client tool call, the next step replays the provider's call and result in the assistant message (`AssistantToolCallPart` and `AssistantToolResultPart`, with their provider metadata).

The Anthropic provider returns every provider-executed result (web search, web fetch, code execution, tool search, advisor and MCP) as a `GeneratedToolResult`, like upstream's `tool-result` part. The Anthropic-only `AnthropicToolResultContent` class is removed: match on `GeneratedToolResult` instead. An MCP result has `Dynamic` set and carries the `anthropic` provider metadata (`type: "mcp-tool-use"` and `serverName`) of its call.

The Google and Hugging Face Responses providers do the same. The `GoogleToolResult` and `HuggingFaceToolResult` classes are removed: match on `GeneratedToolResult` and read `ResultJson`. A Google code execution result is `{ "outcome": ..., "output": ... }`. As upstream, a failed run does not set `IsError` and is listed in `ToolResults`, so check `outcome` for `OUTCOME_FAILED`. A Google server tool result (`server:<toolType>`) is the server's response. A Hugging Face result is the output text as a JSON string, or `{ "tools": [...] }` for `list_tools`.

Advisor tokens are separate from the executor's token totals. Read the rows with `type` `advisor_message` in `ProviderMetadata.anthropic.iterations` of a completed generation or stream step. Each row has the advisor `model` and its token counts. When Anthropic reports a nonzero split of cache writes by TTL, the row's `cacheCreation` holds `ephemeral5mInputTokens` and `ephemeral1hInputTokens`. The wire `cache_creation` object stays in `Usage.Raw.iterations`.

Set `Tool.SupportsDeferredResults` on a provider tool whose result may arrive in a later step, such as code execution in programmatic tool calling. The Anthropic web search, web fetch, tool search and advisor tools and `code_execution_20250825` and later already set it, as upstream does. While a provider-executed call of such a tool has no result yet, the loop keeps going (subject to the stop condition) instead of ending, and it drops the call once its result or error arrives.

A provider tool declared with an input schema (the four-argument `Tool.ProviderDefined`) validates the input of its provider-executed calls, after it drops the properties the schema does not declare (it keeps them when `additionalProperties` is `true` or a schema). A call that does not match comes back in `Content` with `Invalid`, `Dynamic` and `Error` (an `InvalidToolInputError`) set. The provider already ran it, so the loop adds no client tool error and keeps the provider's own result.

In the UI message stream, provider-executed chunks are marked `providerExecuted`, and an error chunk keeps the provider's error text or JSON instead of the `onError` text. A provider-executed tool approval request (MCP) is not supported ([#542](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/542)).

## Gateway Tako search tool

`GatewayTakoSearch.Create(config)` declares the AI Gateway's Tako Search tool, a provider-defined tool (`gateway.tako_search`) that searches the web and Tako's curated data. `GatewayTakoSearchConfig` sets the search options up front. `VariableCost`, `MaxVariableCostUsd` and `ExtraBody` are developer-only: the model can't see or set them, and they are not in the tool input schema.

<!-- snippet: articles-tools-11 -->
<a id='snippet-articles-tools-11'></a>
```cs
var tool = GatewayTakoSearch.Create(
    new GatewayTakoSearchConfig { MaxVariableCostUsd = 0.1 }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L277-L281' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-11' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

- **Effort** _string?_ - `deep`, `fast` or `instant`. `fast` is the default balanced option.
- **Sources** _TakoSearchSourcesConfig?_ - Sources to search. Omit to search both curated data and the web. `Data` (`TakoDataSourceConfig`) has `Count` (1-20), `IncludeContents`, `Mode` (`inline` or `url`), `ContentFormat` (`card_json`, `csv`, `json_compact`, `json_records`), `MaxRows`, `NodeIds` and `Strict`. `Web` (`TakoWebSourceConfig`) has `Count` (1-20), `IncludeContents`, `Category` (`finance`, `news`, `sports`), `IncludeDomains`, `ExcludeDomains`, `SnippetMaxChars`, `Highlights`, `ArticleContentMaxChars`, `PublishedAfter` and `PublishedBefore`. With `IncludeContents` on a data source, each result adds a data surcharge: limit `Count` and `MaxRows` to control cost.
- **Location** _TakoLocation?_ - End-user `Latitude` and `Longitude` for localized results.
- **CountryCode**, **Locale**, **Timezone** _string?_ - ISO 3166-1 alpha-2 country code, BCP-47 locale and IANA timezone.
- **OutputSettings** _TakoOutputSettings?_ - `ImageDarkMode`, and `ForceRefresh` (instant effort only). They control card rendering.
- **IncludeRelated** _int?_ - Maximum related search suggestions to include (1-20).
- **VariableCost** _bool?_ - Serve data from sources priced per unit, such as web traffic and SEO. Each such card adds a charge, and the total per call is capped by `MaxVariableCostUsd`. The Gateway defaults it to `true`. Set it to `false` to opt out; those cards then come back as placeholders. Only searches that include the data index return these cards.
- **MaxVariableCostUsd** _double?_ - The most one search call can be charged in variable cost, in USD. The Gateway defaults it to `0.25`. Set `RemoveMaxVariableCostCap` to `true` to remove the cap (`maxVariableCostUsd: null`). Tako checks each card's maximum charge (`content.export_pricing.variable_cost_max_usd`) in rank order. A card that doesn't fit comes back as a placeholder with `reason: "over_cap"`, even if its actual charge would have fit. `0` returns only the cards whose charge the base price already covers. It can't be combined with `VariableCost = false`.
- **ExtraBody** _IDictionary&lt;string, JsonNode?&gt;_ - Extra Tako request fields, in snake_case, deep-merged into the request body last. Use it for Tako parameters this tool doesn't model yet. It can't set a field the tool already models (the gateway answers `invalid_input`), Tako rejects unknown keys (`api_error`), and it is limited to 16,384 serialized characters.

When Tako withholds a card's data, it returns a placeholder card instead. A placeholder keeps its title and description but carries no data. `placeholder.withheld_source` names the source, and `placeholder.reason` is `not_served` (variable cost is off, or the account isn't served that source) or `over_cap`. `usage.variable_cost.cost_usd` reports the variable-cost charge for the call.

The model fills the input schema (`GatewayTakoSearch.InputSchema`): `query`, plus `effort`, `sources`, `location`, `country_code`, `locale`, `timezone`, `output_settings` and `include_related` in snake_case.

Deserialize the tool output (`ExecutedTool.OutputJson`) into `TakoSearchOutput` to read it typed: `Response` is the `TakoSearchResponse`, and `Error` is a `GatewayToolError` (`Error` code, `Message`, `StatusCode`, `RetryAfter`, `StatusText`) when the tool failed. It holds `TakoCard`, `TakoWebResult` and `TakoResultContent`. Fields the schema doesn't declare are kept in `AdditionalProperties`.

<!-- snippet: articles-tools-12 -->
<a id='snippet-articles-tools-12'></a>
```cs
var output = JsonSerializer.Deserialize<TakoSearchOutput>(toolResult.Result.OutputJson);
Console.WriteLine(output?.Response?.Usage?.VariableCost?.CostUsd);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L286-L289' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-12' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`GatewayTakoSearch.OutputSchema` describes these fields, including `relevance_score`, `content.export_pricing.variable_cost_max_usd` and `usage.variable_cost`. `export_pricing.free_rows` is deprecated and optional: Tako always sends 0 and will stop sending it. `GatewayTakoSearch.ResultContentSchema` is the schema of a card or web result `content`, for reuse by other Tako tools.

## Gateway Tako Contents tool

`GatewayTakoContents.Create(config)` declares the AI Gateway's Tako Contents tool, a provider-defined tool (`gateway.tako_contents`) that fetches the data behind one Tako result using [Tako's Contents API](https://docs.tako.com/documentation/integrating-tako/contents/overview). Give it a card's `webpage_url` to get the card's rows, or a web result's `url` to get the page's extracted text. It pairs with the [Tako search tool](#gateway-tako-search-tool): the model searches, then fetches the result it needs. The Gateway executes it.

Content is returned inline by default, and the Gateway caps a model-requested inline export at 2,000 rows. A long card export can fill the model's context. Set `Mode = "url"` to keep the data out of context. Each content item then carries a signed download link in `Url`, and your application saves the file:

<!-- snippet: articles-tools-27 -->
<a id='snippet-articles-tools-27'></a>
```cs
var tools = new[]
{
    GatewayTakoSearch.Create(),
    GatewayTakoContents.Create(
        new GatewayTakoContentsConfig
        {
            Mode = "url",
            ContentFormat = "csv",
            MaxRows = 10_000,
            MaxCostUsd = 0.5,
        }
    ),
};
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L512-L526' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-27' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The download link comes from a tool result, so a server that fetches it should treat it as untrusted input. `GuardedFetch` blocks private network addresses and checks the connection; see the `GenerateTextGatewayToolTakoContentsParams` example.

A card export is billed at the card's `content.export_pricing`: a baseline plus a rate per 1,000 exported rows. Revealing premium cells costs more, and a card whose `export_pricing.variable_cost_max_usd` is set can add a variable-cost charge of up to that amount. Set `quote_only` to get an export's price for free before requesting it. See [Tako's Contents pricing](https://docs.tako.com/documentation/integrating-tako/contents/pricing) for the rates.

`GatewayTakoContentsConfig` sets these options up front. They override values the model includes in a tool call. `Premium`, `MaxCostUsd` and `ExtraBody` are developer-only: they are not in the input schema, so the model can't see or set them. The SDK sets no defaults; the Gateway applies them.

- **Mode** _string?_ - Delivery mode. `inline`, the default, returns the content in the tool result. `url` returns a signed download link that expires after a few minutes. A `url` export without `MaxRows` exports and bills the whole card, up to 100,000 rows.
- **ContentFormat** _string?_ - Serialization for card data: `csv`, `json_compact`, `json_records` or `card_json`. `card_json` returns the card's own structure, and not every card type supports it. Web pages always return text.
- **MaxRows** _int?_ - Row cap per card export. A card with a date column keeps its newest rows. A data surcharge applies per 1,000 exported rows, so lower values cost less. The 2,000-row inline cap applies only to a value the model sets, not to this one. Web pages ignore it.
- **MaxChars** _int?_ - Character cap on a web page's full extracted text. Omit it to return the whole page. It doesn't apply to highlights, which use `highlights.max_characters`. Tako cards ignore it.
- **Premium** _bool?_ - Reveal a card's premium cells and bill them. It defaults to `false`: premium cells are then withheld, so a withheld cell reads `[premium: withheld]` in CSV and is `null` in `json_records` and `json_compact`. The item's `redacted_cells` maps each column name to the zero-based positions, among the delivered rows, whose value was withheld. With `premium` on, each premium class in `premium_rows` is charged on top of the row rate (`premium_rows[class] * export_pricing.premium_row_cpm_usd[class] / 1000`). `card_json` rejects `Premium = true`, and web pages ignore it.
- **MaxCostUsd** _double?_ - A limit on each export's quoted price, in USD, from 0 to 1,000,000. The Gateway defaults it to `1`. Tako quotes the export before running it, the way `quote_only` does. When the quote is above the limit, the call fails with an `invalid_input` error and nothing is charged. The error may include the quoted price. A `quote_only` call ignores the limit. The quote is an upper bound, so a call whose charge would have fit can be refused. Premium exports and large `url` exports usually need a higher limit.
- **ExtraBody** _IDictionary&lt;string, JsonNode?&gt;_ - Extra Tako request fields, in snake_case, deep-merged into the request body last. It can't set a field the tool already models (the Gateway answers `invalid_input`), and Tako rejects unknown keys, so a typo comes back as an `invalid_input` error. It is limited to 16,384 serialized characters.

The model can also set these per call (`GatewayTakoContents.InputSchema`): `url`, `mode`, `content_format`, `max_rows`, `max_chars`, plus:

- **offset** - Card rows to skip before the export starts. Use it with `max_rows` to page through a long list. Cards with a date column, sports cards, and `card_json` exports reject an offset above 0.
- **highlights** - Return only the passages of a web page that answer `highlights.query`, instead of its full text. `highlights.max_characters` caps the passages, defaulting to 4,000 characters; `MaxChars` doesn't apply to them.
- **quote_only** - Return only the price of the export, without fetching content or charging for it. The item's `delivery` is `quote`, its `cost` is a price rather than a charge, and its payload and `url` fields are `null`.

Deserialize the tool output (`ToolResultPart.Result.OutputJson`) into `TakoContentsOutput` to read it typed: `Response` is the `TakoContentsResponse`, and `Error` is a `GatewayToolError` when the tool failed. A response has a `RequestId`, an optional `Contents` list that normally holds one `TakoContentItem`, and, when Tako reports it, a `Usage` whose `TotalCostUsd` is the call's charge. Each item carries the requested `SourceUrl`, a `Delivery` (currently `inline`, `url` or `quote`; new values may be added), and the content fields Tako Search uses for a card's `content`. Card data can also include `array` columns, whose cells are arrays of objects (`TakoContentsCell.Array`), and manifest entries mark premium columns with `PremiumClass`. Fields the schema doesn't declare are kept in `AdditionalProperties`.

<!-- snippet: articles-tools-28 -->
<a id='snippet-articles-tools-28'></a>
```cs
var output = JsonSerializer.Deserialize<TakoContentsOutput>(toolResult.Result.OutputJson);
foreach (var item in output?.Response?.Contents ?? [])
{
    Console.WriteLine($"{item.SourceUrl}: {item.Delivery}, {item.TotalRows ?? 0} rows");
}
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L531-L537' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-28' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Tool failures, including a call refused by `MaxCostUsd`, arrive as tool errors: a `ToolErrorPart` in the stream, and a tool result with `IsError` set from `GenerateTextAsync`. `GatewayTakoContents.OutputSchema` describes the output.

## Preliminary tool results

A tool can stream its output. Set `Tool.ExecuteStream`, a delegate that takes the input and the `ToolExecutionOptions` of the call and returns an `IAsyncEnumerable<string>` of JSON outputs. It maps to an async-iterable `execute`. The loop calls it instead of `Execute` and `ExecuteWithOptions`.

The options of the OpenAI `LocalShell`, `Computer`, `CustomTool`, `ToolSearch`, `Shell`, `ApplyPatch` and `VideoRead` tools, and of the Open Responses `CustomTool`, have a typed `ExecuteStream` too. It returns an `IAsyncEnumerable` of the tool's output type, and it is used instead of `Execute`.

<!-- snippet: articles-tools-13 -->
<a id='snippet-articles-tools-13'></a>
```cs
private sealed record AttractionsStatus(string Status, string Text);

public static void Example13()
{
    var cityAttractions = Tool.Function<CityInput, AttractionsStatus>(
        "cityAttractions",
        null,
        Attractions
    );

    static async IAsyncEnumerable<AttractionsStatus> Attractions(
        CityInput input,
        ToolExecutionOptions options
    )
    {
        yield return new("loading", $"Getting attractions for {input.City}");
        yield return new("success", $"Attractions in {input.City}");
    }
}
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L292-L312' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-13' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`StreamTextAsync` emits each streamed output as a `ToolResultPart` whose `ExecutedTool.Preliminary` is true, then one final `ToolResultPart` with the last output. In the UI message stream, a preliminary result is a `tool-output-available` chunk with `preliminary: true`. Only the final result reaches `StepResult.ToolResults`, the step content, and the model. `GenerateTextAsync` runs the tool the same way and keeps only the final result. A tool that yields nothing has the output `null`.

A provider-executed tool can stream preliminary results too, such as the partial images of OpenAI image generation. `ToolResultStreamPart.Preliminary` marks them, `StreamTextAsync` forwards the flag on the `ToolResultPart`, and only the final result reaches the step content. A `GeneratedToolResult` that a provider returns in the content of a model call can set `Preliminary` too, and the OpenTelemetry integration records only the final provider-executed result on the `execute_tool` span.

The approval flow of `streamText` is not ported yet ([#847](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/847)), so an approved call does not stream its preliminary results.

## Video understanding with `video_read`

`gpt-6.3-astra` reads videos in the OpenAI Responses API through `OpenAITools.VideoRead` and `video/*` file parts in user messages. Video understanding is gated to the exact id `gpt-6.3-astra`: a dated snapshot, another model, or Chat Completions rejects the tool and a video file part with `UnsupportedFunctionalityException`. At most one `video_read` tool can be in a request.

With `Execution = "server"` (the default), OpenAI reads a video that you uploaded with the Files API (`purpose: user_data`). Pass the upload as a provider reference file part, next to the tool. The calls and results come back as provider-executed tool calls and results of the tool you named.

```csharp
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = OpenAIProvider.Create().ResponsesModel("gpt-6.3-astra"),
        Tools = [OpenAITools.VideoRead(new OpenAIVideoReadToolOptions { Execution = "server" })],
        Messages =
        [
            new UserModelMessage(
                [
                    FileContentPart.FromProviderReference(
                        "video/mp4",
                        new Dictionary<string, string> { ["openai"] = uploadedFileId }
                    ),
                    new TextContentPart("What happens in this video? Include approximate timestamps."),
                ]
            ),
        ],
    }
);
```

A `video/*` file part becomes an `input_video_reference` item: `file_id` for server execution, `video_id` for client execution. A file id string with the `file-` prefix (`FileContentPart.FromBase64("video/mp4", "file-...")`) is accepted for server execution. Inline bytes and URLs are rejected with `UnsupportedFunctionalityException`, and so is a `promptCacheBreakpoint` on a video part: it is dropped with an `unsupported` warning. The part option `openai.execution` (`server` or `client`, typed as `OpenAIResponsesFilePartOptions`, `ToProviderOptions()`) must match the tool's `Execution`, and it defaults to the tool's mode, or `server`. Parts keep their order in a mixed message.

With `Execution = "client"`, you keep the video in your own storage. Pass a client video id as the provider reference and answer the `metadata` and `read` calls of the model in `Execute`:

```csharp
var videoRead = OpenAITools.VideoRead(
    new OpenAIVideoReadToolOptions
    {
        Execution = "client",
        Execute = (input, options) =>
            Task.FromResult(
                input.Type == "metadata"
                    ? new OpenAIVideoReadOutput
                    {
                        Type = "metadata",
                        Output = new OpenAIVideoReadOutputValue
                        {
                            Metadata = new OpenAIVideoMetadata
                            {
                                DurationSeconds = 12,
                                Width = 1920,
                                Height = 1080,
                                SourceFps = 30,
                                HasAudio = true,
                            },
                        },
                    }
                    : new OpenAIVideoReadOutput
                    {
                        Type = "read",
                        Output = new OpenAIVideoReadOutputValue
                        {
                            Frames =
                            [
                                new OpenAIVideoFrame
                                {
                                    TimestampSeconds = input.StartSeconds ?? 0,
                                    ImageUrl = "data:image/jpeg;base64,...",
                                },
                            ],
                        },
                    }
            ),
    }
);
```

Client video reads default to `store: false` when no `conversation` is set, and the SDK replays the calls and results in its stateless tool loop. `previousResponseId` is rejected with them, before a request is sent. A client result has to match its call: a `metadata` call needs a `metadata` result with the full metadata (duration, size, source frame rate, audio flag), otherwise the request is not sent. A text result is sent as text, and an error result is replaced with `The requested video segment is unavailable.` so no internal detail reaches the model.

The `GenerateTextOpenAIVideoUnderstanding` example uploads a video, asks about it with the server tool, then asks a follow-up with `previousResponseId`. The `GenerateTextOpenAIVideoUnderstandingClient` example answers the client calls with a two-image slideshow that it reads with SkiaSharp.

Earlier video references stay in the prompt on later turns. With `store` (the default) a hosted call and its result are sent as `item_reference` items. Without it they are replayed as `video_metadata_call`, `video_metadata_call_output`, `video_read_call`, and `video_read_call_output` items, with the frame and audio URLs and the `compression` of the call. A response that has an unfinished `video_read_call` or `video_read_call_output` fails with `InvalidResponseDataException`.

## Custom tools

A custom tool is a non-function tool that takes free-form text. OpenAI Responses supports it. Declare it with `OpenAITools.CustomTool(new OpenAICustomToolOptions { Name = ... })`. Set `Format` to `OpenAIResponsesCustomToolFormat.Grammar("regex" or "lark", definition)` to constrain the input, or to `OpenAIResponsesCustomToolFormat.Text()` for unconstrained text, which is also what you get without it. Set `Execute` to run its calls in the loop. It takes the raw input string, and the string it returns reaches the model as text. `NeedsApproval` and `NeedsApprovalFunction` ask for approval first. Set `Async` to let the model continue without waiting for the result. Without `Execute`, send the result back yourself in a `ToolModelMessage`.

<!-- snippet: articles-tools-14 -->
<a id='snippet-articles-tools-14'></a>
```cs
var writeSql = OpenAITools.CustomTool(
    new OpenAICustomToolOptions
    {
        Name = "write_sql",
        Description = "Write a SQL SELECT query to answer the user question.",
        Format = OpenAIResponsesCustomToolFormat.Grammar("regex", "SELECT .+"),
        Execute = (sql, options) => Task.FromResult($"Ran: {sql}"),
    }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L316-L326' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-14' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

When you send a custom tool call back in the next request, OpenAI Responses sends it as a `custom_tool_call` item. A string input is sent as is, and any other input as JSON. A call with an `itemId` in its OpenAI provider options is sent as an `item_reference` when the response is stored. An `async` option is kept. The result of the call is sent as `custom_tool_call_output`.

## Web fetch tool

`WebFetchTools.Create` (`Vercel.AI.WebFetch`) lets agents read web pages and documents by URL. It maps to `experimental_createWebFetchTool` of `@ai-sdk/tool-web-fetch` and is part of `Vercel.AI`.

Namespaces: `Vercel.AI.WebFetch`.

<!-- snippet: articles-tools-15 -->
<a id='snippet-articles-tools-15'></a>
```cs
var result = await client.GenerateTextAsync(
    new GenerateTextOptions
    {
        ModelId = "openai/gpt-6-astra",
        Tools = new[] { WebFetchTools.Create() },
        StopWhen = StopWhen.IsStepCount(5),
        Prompt = "Summarize https://ai-sdk.dev/docs/introduction.",
    }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L331-L341' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-15' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`WebFetchTools.Create` takes an optional `WebFetchToolOptions` and returns the tool, named `webFetch`, ready for `Tools`.

| Option | Description |
| --- | --- |
| `AllowedDomains` | Only fetch from these domains and their subdomains, e.g. `new[] { "example.com" }`. List a subdomain such as `docs.example.com` to allow only that subdomain. Also applies to redirects. Cannot be combined with `BlockedDomains`. |
| `BlockedDomains` | Never fetch from these domains or their subdomains. Also applies to redirects. |
| `RequireUrlInUserMessage` | Only fetch URLs that appear in user messages. URLs in instructions, system messages, assistant messages, and tool results are not included. Defaults to `false`. |
| `MaxLength` | Maximum characters returned per call. Longer content can be read with `offset`. Defaults to `50000`. |
| `MaxBytes` | Maximum response size in bytes. Defaults to 10 MiB. |
| `Timeout` | Timeout for fetching each URL, including redirects. Defaults to 30 seconds. |
| `Fetch` | Custom `DownloadFetch`, for example to route requests through a proxy. It must validate resolved addresses itself. |
| `DefuddleOptions` | Options for the HTML content extractor, such as `ContentSelector`. |

An invalid option, or `AllowedDomains` together with `BlockedDomains`, throws an `InvalidArgumentError`.

The model calls the tool with `{ url: string, offset?: number }` and receives one of the following results:

- `{ type: 'document', url, finalUrl, contentType, title?, content, offset, totalLength, nextOffset? }` for HTML and text.
- `{ type: 'error', url, errorCode, message, statusCode? }` when fetching fails.

Errors are returned so the model can recover, for example by trying another URL. The model receives documents as text with the URL, title, and content type, followed by the content (`Tool.ToModelOutput`). Cancelling the `CancellationToken` aborts the request.

The tool runs with `Tool.ExecuteWithOptions`, which receives the `ToolExecutionOptions` of the call: its `ToolCallId`, the `Messages` of the step (the instructions are not part of them), and the `AbortSignal`. `Tool.ToModelOutput` converts the JSON output of a tool into the result sent to the model.

### Content handling

Requests prefer markdown using the `Accept: text/markdown` header, which many documentation sites support. Otherwise, HTML pages are converted to markdown, which removes navigation, footers, and other boilerplate. Text formats such as plain text, JSON, XML, and CSV are returned as is. PDFs, images, audio, video, and other binary formats are not supported.

JavaScript is not executed. Pages that render their content in the browser may return little or no content, in which case the model is told that the page may require JavaScript.

HTML is converted with the [Defuddle](https://github.com/hardkoded/defuddle-dotnet) package, a .NET port of [defuddle](https://github.com/kepano/defuddle), which upstream's tool also uses. The extractor sometimes selects the wrong part of a page. If you fetch pages with a known structure, set `DefuddleOptions.ContentSelector` to choose the main content element. `WebFetchDefuddleOptions` also has `Standardize`, `RemoveImages`, `RemoveHiddenElements`, `RemoveExactSelectors`, `RemovePartialSelectors`, `RemoveLowScoring`, `RemoveSmallImages` and `RemoveContentPatterns`; all except `RemoveImages` default to `true`. When a page yields very little content, the extractor tries again with some of these removals turned off, so the result can include text that is hidden on the page. Site-specific extractors (for example for Reddit, GitHub, Wikipedia, YouTube and shared AI chat pages) run on the fetched HTML. `Language` and `IncludeReplies` only affect the extractors that use them. Math is converted like upstream's `math.full`: MathML, KaTeX and MathJax become LaTeX in the markdown, and LaTeX-only math is rendered to MathML with the Temml package. The async extractors, which call third-party APIs, are disabled, as upstream. The markdown can keep some HTML, such as embedded frames and SVG. Scripts, event handler attributes and script URLs are removed from it.

HTML longer than 2,000,000 characters is truncated before conversion, and the content says so. Documents nested deeper than 512 elements are returned as plain text.

<!-- snippet: articles-tools-16 -->
<a id='snippet-articles-tools-16'></a>
```cs
var webFetch = WebFetchTools.Create(
    new WebFetchToolOptions
    {
        DefuddleOptions = new WebFetchDefuddleOptions { ContentSelector = "article" },
    }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L346-L353' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-16' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`MaxLength` counts UTF-16 code units. It defaults to 50,000. A limit of one still returns a whole two-unit character when it comes first.

Content longer than `MaxLength` is truncated. The model is told to call the tool again with `offset` to continue reading. Offsets count UTF-16 code units. If an offset falls inside a surrogate pair, the tool starts at the beginning of that character and reports the adjusted `offset` in the result.

Converted documents are cached for a few minutes per tool instance, so reading at an offset does not fetch the page again.

### Security

The tool makes GET requests without cookies or credentials, and rejects URLs that contain credentials. Each request and redirect is validated against private and reserved addresses such as `localhost` and cloud metadata endpoints. The default transport does not validate resolved DNS addresses or pin connections, so pass a DNS-validating `Fetch` such as `GuardedFetch`, or restrict network egress at the platform level. A custom `Fetch` must provide equivalent validation.

`Download.FetchUntrustedUrlAsync` (`fetchUntrustedUrl` upstream) fetches a URL with the same validated redirects and first-hop credential isolation. Without a `credentialedOrigin` (or a `trustedOrigin`, when `credentialedOrigin` is omitted) that matches the URL, only allowlisted metadata headers (`accept`, `accept-language`, `range`, `user-agent`, conditional and tracing headers, and similar) go out on the first hop. Add non-credential names with `untrustedFirstHopHeaders`. Proxy, metadata, cookie, and hop-by-hop headers are removed even for a matching origin. Both origins must come from developer configuration, never from response data. A `credentialedOrigin` does not exempt the URL from validation, but a `trustedOrigin` does.

<!-- snippet: articles-tools-17 -->
<a id='snippet-articles-tools-17'></a>
```cs
var response = await Download.FetchUntrustedUrlAsync(
    fileUrl,
    headers,
    credentialedOrigin: "https://api.example.com",
    fetch: guardedFetch
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L362-L369' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-17' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Fetched content is untrusted and can contain prompt injections. When an agent has access to private data, a model could also be instructed to send that data to another site, for example in a URL query string. Restrict fetching with `AllowedDomains`, enable `RequireUrlInUserMessage` so only URLs from user messages can be fetched, or require tool approval (`NeedsApproval`).

`RequireUrlInUserMessage` ignores URLs in tool results because the model can place arbitrary text there, for example through tool inputs that are reflected in outputs. As a result, the model cannot follow links from search results or fetched pages in this mode.

## MCP tool schemas and typed output

`McpClient.ConnectAsync` discovers every tool by default, and a tool returns the call-tool result as JSON text. The client follows `nextCursor` until the server has listed every tool. After initialization, listing tools throws an `MCPClientError` when the server does not advertise the `tools` capability. Pass `McpClientOptions.Schemas` (or `McpClient.ListToolsAsync(transport, schemas)`) to list only the named tools with your own schemas, like `client.tools({ schemas })` upstream. An entry is an `McpToolSchema` with the `InputSchema` JSON Schema and an optional `OutputSchema`.

<!-- snippet: articles-tools-18 -->
<a id='snippet-articles-tools-18'></a>
```cs
var tools = await McpClient.ConnectAsync(
    transport,
    new McpClientOptions
    {
        Schemas = new Dictionary<string, McpToolSchema>
        {
            ["get-weather"] = new McpToolSchema(inputSchemaJson)
            {
                OutputSchema = outputSchemaJson,
            },
        },
    }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L378-L392' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-18' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

With an `OutputSchema`, the tool returns the `structuredContent` of the result, validated against the schema. Without `structuredContent`, it parses the first text content as JSON and validates that. A mismatch, invalid JSON, or a result with neither throws an `MCPClientError`. A result with `isError` set is returned as is, with no validation. The schema is also set as `Tool.OutputSchema`.

On the modern protocol over streamable HTTP, a tool schema may annotate a boolean, integer, or string property with `x-mcp-header` (an HTTP token name). Listing collects those bindings (`McpToolHeaders.GetBindings`): a tool whose annotations are invalid — unreachable property, duplicate header name, or a different property type — is dropped and reported through `McpClientOptions.OnUncaughtError`. Calling the tool then mirrors each bound argument into a `Mcp-Param-<header>` request header (values are plain ASCII or the `=?base64?...?=` sentinel, like other MCP header values); an argument that does not match its bound type fails the call with `Failed to create MCP headers for tool "<name>"`. Only `HttpMcpTransport` sends these headers; a custom transport opts in by implementing `IMcpToolParameterHeadersTransport`, and SSE and legacy transports never send them.

## WebMCP transport

`WebMcpTransport` (`Experimental_WebMCPTransport` upstream) adapts tools registered with the browser's [`document.modelContext`](https://webmachinelearning.github.io/webmcp/) to `McpClient`, without a network MCP server. .NET has no `document`, so the transport takes an `IWebMcpModelContext` (`WebMCPModelContext` upstream), which provides WebMCP's `GetToolsAsync` and `ExecuteToolAsync`. Implement it over your browser bridge, for example a Blazor WebAssembly JS interop call or a backend that relays to a connected page.

```csharp
var transport = new WebMcpTransport(modelContext);
var client = await McpClient.CreateAsync(transport);
var tools = await client.ListToolsAsync();
```

The optional `fromOrigins` constructor argument discovers tools exposed by additional frame origins, subject to browser permissions. When it is not empty, every tool name carries a stable `webmcp_<origin digest>_` namespace, so a secondary origin cannot claim a trusted tool's name. Use the names that `ListToolDefinitionsAsync` or `ListToolsAsync` return: duplicate names across frames get stable aliases such as `getCart_2`, and an origin may register at most 1024 tools.

Results include text `content` and the parsed `structuredContent`. A `WebMcpException` named `OperationError` from `ExecuteToolAsync` becomes a tool result with `isError: true`. Any other failure rejects the request with an `MCPClientError` (`-32603`). A result that is not valid JSON, or that has a `__proto__` key, fails with `Invalid JSON returned by WebMCP tool` and never echoes the result. A lone UTF-16 surrogate in a string value, such as half of an emoji, is kept as upstream keeps it: the result carries it as a `\udXXX` escape. A property name that holds one is still rejected.

Tool lists are snapshots. List the tools again after a WebMCP `toolchange` event, and close the client when you no longer need it. Cancelling a call, or closing the client, cancels the `CancellationToken` passed to `ExecuteToolAsync`. Closing does not unregister the page's tools.

`McpTool.OutputSchema` (`outputSchema`) now carries the output schema a server or WebMCP tool declares.

## MCP notifications, progress and request cancellation

`McpClient.OnNotification(handler)` (`onNotification` upstream) registers a handler for the JSON-RPC notifications the server sends in-band. The handler receives a `JsonRpcNotification` (`Method` and `Params`). It returns an `IDisposable`: dispose it to unsubscribe. A notification with no handler is ignored. An exception from a handler, thrown or faulted, goes to `McpClientOptions.OnUncaughtError` and does not stop the other handlers, even when that callback throws. Registering the same handler twice keeps one registration, like upstream's `Set`. This needs a transport that delivers server messages (`IMcpServerRequestTransport`, which the built-in transports implement).

```csharp
using var subscription = client.OnNotification(notification =>
{
    Console.WriteLine($"{notification.Method} {notification.Params}");
    return Task.CompletedTask;
});
```

A request is cancelled with `McpRequestOptions.CancellationToken` or ends at `McpRequestOptions.Timeout` / `MaxTotalTimeout`:

- On Streamable HTTP, cancelling closes the HTTP request and any open SSE response stream, and a response that resolves afterward is dropped (`HttpMcpTransport.DropsAbortedResponses` is true on the modern protocol). Dropping is best effort: a response that completes in the instant before the cancellation registers can still reach the caller.
- On stdio and legacy SSE, the client sends a best-effort `notifications/cancelled` with the request id. On a timeout it carries the reason `Request timed out after Nms`. A `CancellationToken` has no reason, so a caller cancel sends none.
- A custom transport opts in to `notifications/cancelled` by implementing `IMcpCancellationTransport` and returning `true` from `SendsCancellationNotification`. It reports the id of each request through `onRequestId`. `DropsAbortedResponses` tells the client whether the transport guarantees no late response; the client does not enforce it.

Unlike upstream, the client keeps no table of cancelled request ids: each transport owns request ids and matches responses itself, so how a late response for a cancelled request is handled depends on the transport. The built-in transports ignore it and never raise a protocol error.

### Change subscriptions (`subscriptions/listen`)

`McpClient.SubscribeAsync(filter, onNotification, options, cancellationToken)` (`subscribe` upstream) opens a `subscriptions/listen` stream on a modern (`2026-07-28`) server. It sends the `McpSubscriptionFilter` (`ToolsListChanged`, `PromptsListChanged`, `ResourcesListChanged`, `ResourceSubscriptions`) and completes once the server sends `notifications/subscriptions/acknowledged`. On a legacy server it throws `MCPClientError` with `subscriptions/listen requires MCP protocol version 2026-07-28`.

```csharp
var subscription = await client.SubscribeAsync(
    new McpSubscriptionFilter
    {
        ToolsListChanged = true,
        ResourceSubscriptions = ["file:///status.json"],
    },
    notification =>
    {
        Console.WriteLine($"{notification.Method} {notification.Params}");
        return Task.CompletedTask;
    }
);

Console.WriteLine($"honored filter: {subscription.Notifications.ToolsListChanged}");
var outcome = await subscription.Closed; // Graceful, or not with Reason / Error
```

- The `McpSubscription` has `Id` (the request id, which is the `subscriptionId` of its notifications), `Notifications` (the subset the server agreed to honor), `Closed` and `CloseAsync()` (`close`).
- Change notifications (`notifications/tools/list_changed`, `prompts/list_changed`, `resources/list_changed` and `resources/updated`) are routed to the subscription by `_meta["io.modelcontextprotocol/subscriptionId"]`, so several subscriptions can share one connection. One that arrives before the acknowledgment is dropped and reported through `McpClientOptions.OnUncaughtError`. Handlers of `OnNotification` still see every notification. An exception from `onNotification` goes to `OnUncaughtError` too.
- `Closed` never faults. It completes with `Graceful = true` when the server ends the stream with its terminal result. It completes with `Graceful = false` and a `Reason` when the server sends `notifications/cancelled` or the client closes the subscription, and with an `Error` when the connection drops.
- `CloseAsync()` is idempotent. It closes the HTTP stream, or sends `notifications/cancelled` on a transport with `SendsCancellationNotification`. Cancelling `McpRequestOptions.CancellationToken` or the `cancellationToken` does the same once the subscription is acknowledged, and aborts the request before that.
- `McpRequestOptions.Timeout` and `MaxTotalTimeout` bound the wait for the acknowledgment only.
- The transport must report request ids (`IMcpCancellationTransport`), as `HttpMcpTransport` and `StdioMcpTransport` do. Upstream's client assigns ids itself.

### Progress and timeout reset

Set `McpRequestOptions.OnProgress` to follow a long request. The client attaches a unique `_meta.progressToken` to the request and routes each matching `notifications/progress` notification to the callback as a `ProgressNotificationParams` (`ProgressToken`, `Progress`, `Total`, `Message`) until the request settles. Notifications with an unknown or finished token are ignored. A callback that throws goes to `McpClientOptions.OnUncaughtError`. Every progress notification also still reaches the `OnNotification` handlers.

`McpRequestOptions.ResetTimeoutOnProgress` restarts the `Timeout` timer on each matching progress update, while `MaxTotalTimeout` stays a hard bound on the whole request. The error names the bound that fired: `Request timed out after Nms`.

```csharp
var result = await client.CallToolAsync(
    "process-batch",
    options: new McpRequestOptions
    {
        Timeout = 120,
        MaxTotalTimeout = 2000,
        ResetTimeoutOnProgress = true,
        OnProgress = progress => Console.WriteLine($"{progress.Progress}/{progress.Total} {progress.Message}"),
    }
);
```

Like upstream, the progress token is the JSON-RPC request id. `HttpMcpTransport`, `SseMcpTransport` and `StdioMcpTransport` take the id from the client. A custom transport opts in by implementing `IMcpRequestIdTransport`: the client calls `ReserveRequestId()` and sends the request under that id. A transport that does not implement it keeps its own ids, and the progress token is a counter of the client.

## MCP Apps

MCP Apps extend MCP tools with interactive `ui://` resources that a host renders. `McpApps` (`mcp-apps.ts` upstream) holds the helpers.

- `McpClientOptions.Capabilities` (`capabilities` upstream) advertises client capabilities. Pass `McpApps.ClientCapabilities` (`mcpAppClientCapabilities`) only if your host can render `text/html;profile=mcp-app` resources safely. `McpClientOptions.ClientName` (`clientName`) names the client in `clientInfo` and in the tool metadata. `McpClientOptions.Version` (`version`) sets the client version in `clientInfo`; it defaults to `1.0.0`.
- `McpApps.GetMcpAppToolMeta`, `GetMcpAppResourceUri`, `IsMcpAppTool`, `SplitMcpAppTools` and `GetMcpAppResourceUris` read `_meta.ui` of an `McpTool` (the legacy `ui/resourceUri` key works too). A `resourceUri` that does not start with `ui://` throws an `MCPClientError`. Like upstream, listing tools fails as a whole when one tool has such a URI. Tools without visibility stay model-visible.
- `McpApps.ReadMcpAppResourceAsync(client, uri)` reads a `ui://` resource through `McpClient.ReadResourceAsync` and returns an `McpAppResource` with the HTML (from `text` or a base64 `blob`) and the `_meta.ui` rendering metadata. A malformed field of that metadata is dropped, and unknown keys pass through.
- `McpClient.CallToolAsync(name, arguments)` calls any tool, including tools only the app can see.
- Every MCP tool carries `Tool.Metadata` with `clientName`, `toolName`, the optional `title` and `annotations`, and, for an app tool, `app` (the normalized `_meta.ui` plus `mimeType`).
- `McpClient.ListToolDefinitionsAsync(cursor)` (`listTools`) returns one page of tool definitions as an `McpListToolsResult`, without creating tools. Split it with `SplitMcpAppTools`, cache it with `McpListToolsResult.ToJson()`, and restore it with `McpListToolsResult.FromJson`. `McpClient.ToolsFromDefinitions(definitions, schemas)` (`toolsFromDefinitions`) creates the tools from definitions without asking the server again. `ListToolsAsync` follows tool-list pagination automatically for up to 100 pages and throws `MCPClientError` on a repeated cursor. For larger catalogs, paginate manually with `ListToolDefinitionsAsync(cursor)` and pass the collected definitions to `ToolsFromDefinitions`. A tool created from automatic schemas is dynamic, and carries the `_meta` of its definition in `Tool.Meta`.
- `McpTools.CreateMcpTools(definitions)` (`createMCPTools`) validates the `tools` array of a `tools/list` result and creates dynamic tools without an executor, for hosts that run the tool call elsewhere, such as in a browser. It throws an `MCPClientError` for invalid definitions or a duplicate tool name.
- `McpAppFingerprint.FingerprintMcpAppResource(resource)` (`fingerprintMCPAppResource`) returns a stable digest of the HTML, CSP and permissions of an `McpAppResource`. Compare two digests with `DetectMcpAppResourceDrift(current, baseline)` (`detectMCPAppResourceDrift`) to find a resource that changed since you captured the baseline.
- A tool result with `isError: true` reaches the model as an `error-text` output when it holds only text parts, and as `error-json` otherwise, so providers mark the tool result as failed.

<!-- snippet: articles-tools-19 -->
<a id='snippet-articles-tools-19'></a>
```cs
var client = await McpClient.CreateAsync(
    transport,
    new McpClientOptions { Capabilities = McpApps.ClientCapabilities }
);
var resource = await McpApps.ReadMcpAppResourceAsync(client, "ui://my-server/dashboard");
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L397-L403' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-19' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## MCP resources, prompts and completions

`McpClient` exposes the other MCP server features beyond tools. Each call throws an `MCPClientError` ("Server does not support resources", "prompts" or "completions") when the server did not advertise that capability.

- `ListResourcesAsync(cursor)` (`listResources`), `ReadResourceAsync(uri)` (`readResource`) and `ListResourceTemplatesAsync(cursor)` (`listResourceTemplates`).
- `ListPromptsAsync(cursor)` (`listPrompts`) and `GetPromptAsync(name, arguments)` (`getPrompt`). The deprecated `experimental_listPrompts` and `experimental_getPrompt` aliases are not ported.
- `CompleteAsync(McpCompleteParams)` (`complete`). Build the reference with `McpCompletionReference.Prompt(name)` or `McpCompletionReference.Resource(uriTemplate)`, and pass already resolved arguments in `ContextArguments`.

<!-- snippet: articles-tools-20 -->
<a id='snippet-articles-tools-20'></a>
```cs
var client = await McpClient.CreateAsync(transport);
var resources = await client.ListResourcesAsync();
var prompt = await client.GetPromptAsync(
    "code_review",
    new Dictionary<string, JsonElement> { ["code"] = code }
);
var completion = await client.CompleteAsync(
    new McpCompleteParams(McpCompletionReference.Prompt("code_review"), "language", "py")
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L408-L418' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-20' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## MCP tool call retries

`McpClientOptions.MaxRetries` (`maxRetries` upstream) retries transient `tools/call` failures with exponential backoff (2000 ms first delay, doubled each time). It defaults to `0`, which disables retries, and a negative value throws an `MCPClientError`. Retries apply to `tools/call` requests only. The client retries an `MCPClientError` with `StatusCode` 408, 409, 429 or 5xx, and connection failures (`SocketException`, `IOException`), but only if the call is safe to send again. A failed request may already have run on the server (a gateway timeout can arrive after a tool issued a refund), so these transient failures are retried only for tools whose `McpToolAnnotations` set `ReadOnlyHint` or `IdempotentHint` to `true`. Other tools are retried only when the error shows the request never reached the server: a `SocketException` with `SocketError.ConnectionRefused` on the error itself. A cause nested in an inner exception alone never triggers a retry. Annotations are read from the definitions of `ListToolsAsync` and `ToolsFromDefinitions`. A direct `CallToolAsync` call has no definition, so it is retried only when the connection was refused. Annotations are hints from the server, so rely on them only for servers you trust. It does not retry other HTTP statuses, JSON-RPC errors (an `MCPClientError` with `Code`), or a result with `isError`, which is a successful call. When retries run out, the client throws an `MCPClientError` whose cause is the last error.

<!-- snippet: articles-tools-21 -->
<a id='snippet-articles-tools-21'></a>
```cs
var tools = await McpClient.ConnectAsync(
    transport,
    new McpClientOptions { MaxRetries = 2 }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L423-L428' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-21' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## MCP transports

`McpClient.ConnectAsync(transport)` lists the tools of an MCP server over an `IMcpTransport`. The port ships `StdioMcpTransport`, `HttpMcpTransport` (Streamable HTTP), and `SseMcpTransport` (the legacy HTTP+SSE transport, `SseMCPTransport` upstream).

Namespaces: `var transport = new SseMcpTransport(httpClient, new Uri("https://example.com/sse"), headers)`.

<!-- snippet: articles-tools-22 -->
<a id='snippet-articles-tools-22'></a>
```cs
var tools = await McpClient.ConnectAsync(transport);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L433-L435' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-22' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`SseMcpTransport` mirrors upstream's `start`, `send`, `close`, `onmessage`, `onerror`, `onclose`, and `protocolVersion` as `StartAsync`, `SendAsync`, `CloseAsync`, `OnMessage`, `OnError`, `OnClose`, and `ProtocolVersion`. `CallAsync` starts the transport when needed. The `fetch` option is the `HttpClient` you pass in. The `redirect` option is the `McpRedirectMode` parameter (`Error` by default, `Follow` to accept redirects). In `Error` mode the transport throws an `MCPClientError` when a response is a redirect or comes from a different URL than the one it requested, because it cannot turn off redirects on your `HttpClient`. For a strict guarantee, build the client with `AllowAutoRedirect = false`.

A non-2xx response to the event stream throws an `MCPClientError` with `StatusCode`, `Url`, and `ResponseBody`. Its message is `MCP SSE Transport Error: {status} {reason}: {body}`, plus a hint to use the `http` transport on a 405. A non-2xx response to a `SendAsync` post throws the same error, with the message `MCP SSE Transport Error: POSTing to endpoint (HTTP {status}): {body}`. The `endpoint` event must stay on the origin of the event stream.

`HttpMcpTransport` throws an `MCPClientError` when the server answers a request with a JSON-RPC `error` body, even on a non-2xx response. The error carries `Code`, `Data`, `StatusCode`, `Url` and `ResponseBody`, and its message is the JSON-RPC `error.message`. Upstream also sets `cause` to the error object. The port's `Exception` cause cannot hold it.

To keep MCP calls on validated connections, pass the pinned client of a `GuardedFetch` as the `HttpClient`: `new HttpMcpTransport(guardedFetch.Client, endpoint)`. List the MCP server origin in `new GuardedFetch(trustedOrigins)` when it is a developer-configured private endpoint. This is the `fetch` option of the `http` transport upstream.

`HttpMcpTransport` mirrors upstream's `HttpMCPTransport` the same way: `StartAsync`, `SendAsync`, `CloseAsync`, `OnMessage`, `OnError`, `OnClose` and `ProtocolVersion`. `CallAsync` posts the request and waits for the response with its id. The constructor takes `headers` (sent on every request, including the inbound `GET` and the session `DELETE`), `redirect` (`McpRedirectMode`, `Error` by default, with the same rule as `SseMcpTransport`), `initialSessionId`, `initialProtocolVersion`, `onSessionIdChange`, `onSessionExpired` and `terminateSessionOnClose` (`true` by default). `fetch` is the `HttpClient` you pass in.

Unless the protocol is the stateless one, the transport keeps the `mcp-session-id` of the server, sends it on every request except `initialize`, and reports a change through `onSessionIdChange`. A plain `404` that answers a request or the inbound `GET` clears the session and calls `onSessionExpired`. A `404` that answers a POST request and whose body is a JSON-RPC error is thrown as that error and does not clear the session, like upstream. The inbound `GET` and notifications have no such exception. `StartAsync` opens an inbound `GET` event stream for server messages (a `405` means the server has none), and a `202` response opens it again after a `405`, a failed `GET` or a stream that ended with an error. A stream the server closed cleanly is not reopened. A `202` that answers a request fails the call unless the transport is started and legacy, because no reply can arrive. `McpClient.CreateAsync` starts a transport that implements `IMcpLifecycleTransport` (`HttpMcpTransport`, `SseMcpTransport` and `StdioMcpTransport`), so do not call `StartAsync` yourself on a transport you pass to it: a second start throws, as upstream's does. It resumes with `last-event-id` and retries twice with growing delays. `CloseAsync` ends the session with a `DELETE` request when the transport was started and `terminateSessionOnClose` is true. For the stateless protocol, requests carry `Mcp-Method` and, for a named method, `Mcp-Name`.

A POST that answers with an SSE stream ends with a JSON-RPC error with code `-32000` (`SSE stream ended before the response for request {id}`) when the stream closes first. Call `McpClient.CloseAsync` to close the transport, which ends the session with the `DELETE`.

### MCP OAuth

`HttpMcpTransport` and `SseMcpTransport` take an `IOAuthClientProvider` (`OAuthClientProvider` upstream) as `authProvider`. With it, every request carries `Authorization: Bearer {access token}`. A `401` response starts the OAuth flow once, reads the `resource_metadata` URL and `scope` of its `WWW-Authenticate: Bearer` challenge (`OAuth.ExtractWWWAuthenticateParams`), and retries the request when the flow ends `AuthResult.Authorized`. Concurrent `401` responses share one flow. A flow that ends in `AuthResult.Redirect` throws `UnauthorizedError`.

<!-- snippet: articles-tools-23 -->
<a id='snippet-articles-tools-23'></a>
```cs
var transport = new HttpMcpTransport(
    httpClient,
    new Uri("https://mcp.example.com/mcp"),
    myProvider
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L440-L446' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-23' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`IOAuthClientProvider` mirrors upstream's interface. The members upstream marks optional (`addClientAuthentication`, `invalidateCredentials`, `isClientInformationDynamicallyRegistered`, `saveClientInformation`, `authorizationServerInformation`, `saveAuthorizationServerInformation`, `validateAuthorizationServerURL`, `state`, `saveState`, `storedState`, `validateResourceURL`) are properties that hold a delegate. Return `null` to leave one out. Upstream's `tokens`, `saveTokens`, `redirectToAuthorization`, `saveCodeVerifier`, `codeVerifier` and `clientInformation` are `TokensAsync`, `SaveTokensAsync`, `RedirectToAuthorizationAsync`, `SaveCodeVerifierAsync`, `CodeVerifierAsync` and `ClientInformationAsync`. `redirectUrl` and `clientMetadata` are `RedirectUrl` and `ClientMetadata`. `URLSearchParams` is `UrlSearchParams`, and `Headers` is `HeaderCollection`.

`OAuth` holds the functions of upstream's `oauth.ts` with an `Async` suffix: `AuthAsync` (`auth`), `DiscoverOAuthProtectedResourceMetadataAsync`, `BuildDiscoveryUrls`, `DiscoverAuthorizationServerMetadataAsync`, `StartAuthorizationAsync`, `ExchangeAuthorizationAsync`, `RefreshAuthorizationAsync`, `RegisterClientAsync`, `SelectResourceURLAsync`, `ParseErrorResponse`, `ExtractWWWAuthenticateParams` and `ExtractResourceMetadataUrl`. The types of `oauth-types.ts` are `OAuthTokens`, `OAuthProtectedResourceMetadata`, `OAuthMetadata`, `OpenIdProviderDiscoveryMetadata`, `OAuthClientInformation`, `OAuthClientMetadata` and `OAuthClientInformationFull`. A response that does not match a type throws a `JsonException`, like a failed `zod` parse. The errors of `oauth-error.ts` are `MCPClientOAuthError`, `ServerError`, `InvalidClientError`, `InvalidGrantError`, `UnauthorizedClientError` and `AuthorizationServerMismatchError`.

The OAuth requests of the transport use its `HttpClient`, like upstream's `fetch` option. On server runtimes, OAuth discovery blocks untrusted authorization-server URLs, redirects, token endpoints and registration endpoints unless you pass a fetch with connect-time address validation and DNS pinning. Without one, the request fails with a `DownloadError`. Pass `GuardedFetch.Client` as the transport's `HttpClient`, and pass the `GuardedFetch` as `fetchFn` when you call `OAuth.AuthAsync` yourself. The configured MCP server origin stays supported, including local endpoints. A transport always has an `HttpClient`. The port maps upstream's custom `fetch` to the pinned client of a `GuardedFetch` (`GuardedFetch.IsValidatingClient(client)`), and maps the native default `fetch` to any other `HttpClient`. With a plain `HttpClient`, OAuth blocks an untrusted authorization server before it sends a request, and the transport fails with the `DownloadError` "requires a custom fetch with connect-time DNS validation". Pass `GuardedFetch.Client` to allow discovered authorization servers.

The `resource` parameter is sent in authorization, code exchange and refresh requests. It is the validated resource of the protected resource metadata, or the MCP server URL without its fragment. `ValidateResourceURL` overrides it: return a `Uri`, or throw to reject. Returning `null` uses the canonical MCP server URL. A pre-registered confidential client must be bound to its authorization server: set `Issuer` on the `OAuthClientInformation` that `ClientInformationAsync` returns, or store authorization server information. `ValidateAuthorizationServerURL` can restrict the authorization servers an MCP server advertises. It runs before metadata is fetched. When several clients share OAuth credentials, `InvalidateCredentials` receives an `OAuthInvalidationContext` with the tokens that a failed refresh used. Delete the stored tokens only if they still match, as one atomic step. Pass the `iss` parameter of an authorization callback as `callbackIssuer` to `OAuth.AuthAsync`.

`McpClientOptions.InitializationOptions` (`initializationOptions`) is an `McpRequestOptions` (`RequestOptions`) with `CancellationToken` (`signal`), `Timeout` and `MaxTotalTimeout`. The smaller of the two timeouts bounds transport startup and the `initialize` request. When it passes, `McpClient.CreateAsync` throws an `MCPClientError` (`MCP client initialization timed out after {n}ms`), aborts the unterminated response, and closes the transport. The cleanup, such as the session `DELETE`, is bounded by the same limit. A cancelled token throws an `MCPClientError` (`MCP client initialization was aborted`) whose `InnerException` is the cancellation.

`McpClientOptions.InitialInitializeResult` (`initialInitializeResult`) is a stored `McpInitializeResult`. The client starts the transport and resumes from it, without sending `initialize` or `server/discover`. `ServerInfo`, `InitializeResult` and `Instructions` then come from it. `CloseAsync` (`close()`) closes the transport the client started.

The request methods (`ListToolsAsync(schemas, ...)`, `CallToolAsync`, `ReadResourceAsync`, `ListResourcesAsync`, `ListResourceTemplatesAsync`, `ListPromptsAsync`, `GetPromptAsync` and `CompleteAsync`) take a trailing `McpRequestOptions? options`. A request that outlasts its limit throws an `MCPClientError` (`Request timed out after {n}ms`) and aborts the response. A token in `McpRequestOptions.CancellationToken` that is cancelled mid-request throws an `MCPClientError` (`Request was aborted`) with the cancellation as `InnerException`. `MaxTotalTimeout` bounds the whole request, including its `input_required` rounds, and `Timeout` bounds each round.

### Input-required results

A modern server can answer a request with `resultType: "input_required"`. The client asks the handler registered with `OnElicitationRequest` for each form elicitation in `inputRequests`, then sends the request again with `inputResponses` and the server's `requestState`. Each round is built from the original request, so answers and state never leak from an earlier round. A result with only `requestState` is retried after 250ms. The client stops after 10 rounds with `Request still requires input after 10 rounds`. It throws an `MCPClientError` when no handler is registered, when an input request is not a form elicitation, or when the result has neither `inputRequests` nor `requestState`. Cancelling the request, closing the client or reaching the timeout stops the wait for the handler. Every request method runs these rounds.

## MCP elicitation and ping

Elicitation lets a server ask the client for input while a tool runs, such as a registration form or a confirmation. Advertise it with `McpClientOptions.Capabilities` (`capabilities`) and register a handler with `McpClient.OnElicitationRequest` (`onElicitationRequest`). The handler gets an `McpElicitationRequest` (`ElicitationRequest`) with `Message` and `RequestedSchema`, and returns an `McpElicitResult` (`ElicitResult`) whose `Action` is `accept`, `decline` or `cancel` and whose `Content` holds the submitted values.

```csharp
var client = await McpClient.CreateAsync(
    transport,
    new McpClientOptions
    {
        Capabilities = new McpClientCapabilities { Elicitation = new McpElicitationCapability() },
    }
);

client.OnElicitationRequest(request =>
    Task.FromResult(
        new McpElicitResult("accept")
        {
            Content = new Dictionary<string, JsonElement> { ["name"] = JsonDocument.Parse("\"octocat\"").RootElement },
        }
    )
);
```

Without a handler the client answers `-32601`, for a malformed request `-32602`, and when the handler throws `-32603`. A handler failure also reaches `McpClientOptions.OnUncaughtError` (`onUncaughtError`). The client answers `ping` with an empty result. Both need a transport that implements `IMcpServerRequestTransport` (`onmessage`, `onerror` and `send` of `MCPTransport`). `StdioMcpTransport`, `SseMcpTransport` and `HttpMcpTransport` do. `OnElicitationRequest` takes no schema argument, where upstream takes `ElicitationRequestSchema`.

## MCP events

MCP events let a server notify your application when something changes, such as a new document comment. The client manages the subscription; your webhook endpoint receives the events. The APIs are experimental (`experimental_events` upstream) and implement the webhook part of the MCP Events draft. Polling and push-stream delivery are not supported.

Set `McpClientOptions.Events` (`experimental_events`) to an `McpEventsConfig`. Choose one of two modes:

- `Store`: your application registers webhooks directly, keeps their secrets and schedules renewal. Implement `IMcpEventStore` (`MCPEventStore`) over durable, private storage scoped to one MCP server and principal. `UpdateAsync` must merge only the fields set on the `McpEventSubscriptionPatch`. `ValidateArguments` is optional.
- `Adapter`: a backend manages subscriptions, delivery and renewal. Implement `IMcpEventAdapter`. Its `CreateAdapter(context)` runs once, before the transport is used, and returns bound `IMcpEventOperations`. The context carries the transport type (`http`, `sse` or `custom`) and the configured URL (`HttpMcpTransport` and `SseMcpTransport` only). Use `McpClient.ManagedEvents` for the operations. Setting `Store` or `ValidateArguments` with `Adapter` throws an `MCPClientError`.

Event discovery (`McpClient.Events.ListAsync()`) works in both modes and without either. It sends `events/list` and throws an `MCPClientError` when the server advertises neither `events` nor the `io.modelcontextprotocol/events` extension.

`McpClient.Events` has `ListAsync`, `SubscribeAsync`, `RefreshAsync` and `UnsubscribeAsync`. `SubscribeAsync(new SubscribeEventOptions { ... })` finds the event in the catalog, checks that it supports webhook delivery, runs `ValidateArguments`, generates the signing secret when `Delivery.Secret` is null (`whsec_` and 32 random bytes in base64), stores it as a pending subscription, appends the `mcp_event_subscription` query parameter to the callback URL, and sends `events/subscribe`. The callback must be HTTPS without credentials or a fragment. `Delivery.AllowInsecureLocalhost` allows HTTP to `127.0.0.1` and `[::1]` for development. `TtlMs` is a `McpOptional<long?>`: leave it unset to omit it, or set `null` for a subscription that does not expire. `RefreshAsync` and `UnsubscribeAsync` take an `McpEventSubscriptionOptions` with the server `Id` or the routing `Key`.

`McpEventWebhook.Create(new McpEventWebhookOptions { Store, OnEvent, ... })` (`createMCPEventWebhook`) returns a `Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>`. Mount it at the callback URL before you subscribe. It checks the method (405), content type (415) and size (413, 256 KiB), finds the subscription from the `mcp_event_subscription` query parameter and the `X-MCP-Subscription-Id` header (401), verifies the Standard Webhooks signature (401), answers a signed verification challenge, and calls `OnEvent` with the `McpEventSubscriptionInfo` (no secret) and the `McpEvent`. It returns 204 after `OnEvent` succeeds, 503 when a callback or the store throws or the subscription is not active yet, 400 for a bad payload (including a `ValidatePayload` failure) and 410 for an expired subscription. `OnGap` and `OnTerminated` handle the signed `gap` and `terminated` control messages; the helper then saves the new cursor, or removes the subscription. Deliveries can repeat or arrive out of order: deduplicate by subscription ID and event ID (or `webhook-id` for control messages).

<!-- snippet: articles-tools-24 -->
<a id='snippet-articles-tools-24'></a>
```cs
var webhook = McpEventWebhook.Create(
    new McpEventWebhookOptions
    {
        Store = store,
        OnEvent = (delivered, token) =>
        {
            Console.WriteLine($"{delivered.Subscription.Id} {delivered.Event.Name}");
            return Task.CompletedTask;
        },
    }
);

var client = await McpClient.CreateAsync(
    transport,
    new McpClientOptions { Events = new McpEventsConfig { Store = store } }
);
var subscription = await client.Events.SubscribeAsync(
    new SubscribeEventOptions
    {
        Name = "comment.created",
        Arguments = new JsonObject { ["document_id"] = "doc_123" },
        Delivery = new SubscribeEventDelivery
        {
            Url = "https://my-app.example/api/mcp-events",
        },
        TtlMs = 60 * 60 * 1000,
    }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L451-L480' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-24' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`McpEventSignature.CreateMcpEventSecret`, `DecodeMcpEventSecret` and `VerifyMcpEventSignature` are public for custom handlers. On the modern protocol, `HttpMcpTransport` sends `Mcp-Method` on every request and `Mcp-Name` on `tools/call`, `prompts/get`, `resources/read` (the `uri`) and the `events/*` methods that carry a name.

Differences from upstream: the webhook helper takes and returns `HttpRequestMessage` and `HttpResponseMessage` instead of the Web `Request` and `Response`. Upstream's checks that `createAdapter` returns a synchronous object with all four operations are not needed: the interface enforces them, and a null result throws an `MCPClientError`. Event definitions keep unknown members in `AdditionalProperties`.

## Tool result title, metadata and dynamic flag

`ExecutedTool` carries `Title`, `ToolMetadata` and `Dynamic` from the tool call it answers, and `ToolInputStartPart` carries the tool's `Title`. `Dynamic` is true for a dynamic tool and for an invalid call. The `GeneratedToolResult` of a client tool in `Content` carries `Dynamic` and `ToolMetadata` too, and `ToolInputStartPart` also carries the tool's `ToolMetadata`. A provider's own result, or error, takes `ToolMetadata` from the call it answers, not from the provider. `GenerateTextAsync` gives a deferred result, whose call was in an earlier step, the `Metadata` of its tool; a streamed step leaves it null. That client tool result also sets `ProviderExecuted` to false (a provider's own result keeps it true) and carries the `InputJson` of the call it answers. It also has `Preliminary`, true for a result that a tool streamed before its final result. The response messages of a step (the assistant message and one tool message that carries the approval responses in `ToolModelMessage.ApprovalResponses` and the results in tool call order for `GenerateTextAsync` and in completion order for a streamed step; a denied call, provider-executed or not, gets an `execution-denied` result) are built from `Content` in one place, as upstream's `toResponseMessages` does. The assistant message now includes the step's files and skips empty text that has no provider metadata.

### Protocol version discovery

`HttpMcpTransport` implements `IMcpProtocolVersionDiscoveryTransport` (upstream's `supportsProtocolVersionDiscovery` and `waitsForProtocolVersionDiscovery`). `McpClient.ConnectAsync(transport, options)` first sends `server/discover` and falls back to `initialize` when the server does not know it. Set `McpClientOptions.ProtocolVersionDiscovery` to `false` (`protocolVersionDiscovery` upstream) for a legacy server that needs `initialize` first. The default is `true`.

A server that answers with `-32022` and lists only legacy versions in `data.supported` makes `ConnectAsync` throw an `MCPClientError` that explains the mismatch. It does not fall back to `initialize`. The error keeps `Code`, `Data`, `StatusCode` and `Url`, and its `InnerException` is the original error. A network error during discovery is rethrown too, with no fallback.

`IMcpProtocolVersionDiscoveryTransport.ProtocolVersion` (upstream's `protocolVersion`) is get-only, and the client writes the negotiated version through `SetProtocolVersion` (upstream's `setProtocolVersion`), so a transport can keep it in its own state. `HttpMcpTransport.ProtocolVersion` is sent as the `mcp-protocol-version` header. It starts as `McpClient.LatestLegacyProtocolVersion`. The client sets it to `McpClient.LatestProtocolVersion` before `server/discover` and back to the legacy version before `initialize`. A transport whose `WaitsForProtocolVersionDiscovery` is `false` gets a 1000ms limit for discovery. When it expires, `ConnectAsync` falls back to `initialize`. A slow response from a transport that waits is awaited with no limit.

## MCP client instance

`McpClient.CreateAsync(transport, options)` maps `createMCPClient`. It initializes the connection and returns a client that keeps what the server announced: `ServerInfo` (`serverInfo`), `InitializeResult` (`initializeResult`) and `Instructions` (`instructions`). `ListToolsAsync()` on the instance lists the tools, and `McpClient.ConnectAsync(transport)` stays as a shortcut for `CreateAsync` followed by `ListToolsAsync`.

After `server/discover` the client treats the server as modern. It adds `io.modelcontextprotocol/protocolVersion`, `io.modelcontextprotocol/clientCapabilities` and `io.modelcontextprotocol/clientInfo` to the `_meta` of every request, and throws an `MCPClientError` (`Modern MCP result is missing resultType`) when a result has no `resultType`. After `initialize` the client sets the negotiated protocol version on the transport and sends `notifications/initialized` through `IMcpNotificationTransport.NotifyAsync`. `StdioMcpTransport`, `HttpMcpTransport` and `SseMcpTransport` implement it. A transport that does not implement it gets no notification. `initialize` sends the client info `ai-sdk-mcp-client` `1.0.0`, like upstream's defaults.

`new StdioMcpTransport(options)` mirrors upstream's `StdioMCPTransport`. `StartAsync()` spawns the child and throws an `MCPClientError` when the transport already started. A spawn failure goes to `OnError` (`onerror`) and is thrown. `OnClose` (`onclose`) runs once when `CloseAsync()` kills the child or the child exits. `StdioMcpTransport.Start(options)` still spawns in one call. After `CloseAsync()` or a child exit, `StartAsync()` can spawn a new child, like upstream. `CloseAsync()` on a transport that never started does not raise `OnClose`, like upstream. Writes before start throw `StdioClientTransport not connected`. `OnMessage` (`onmessage`) receives every JSON-RPC message the child writes to stdout, as a `JsonElement`. A read loop starts with `StartAsync()` (or on the first `CallAsync` for a transport made from streams), pushes each parsed line to `OnMessage`, and settles the pending `CallAsync` whose id matches a response, like `HttpMcpTransport`. An unparsable line or a throwing `OnMessage` callback goes to `OnError`. When the child closes its stdout, pending calls fail with an `MCPClientError`.

`StdioMcpOptions.Environment` values are added to a small set of inherited variables (`PATH`, `HOME` and similar). A value you set replaces the inherited one with the same name. On Windows the names are compared without regard to case, so `Path` replaces `PATH`.

On Windows, `StdioMcpTransport` resolves the command through `PATH` and `PATHEXT`, like upstream's `cross-spawn`. `npx` starts its `npx.cmd` shim, and the arguments of a `.cmd` or `.bat` file are escaped for `cmd.exe`, so an argument such as `safe & echo unsafe` stays one argument.

An `initialize` result must carry `protocolVersion`, `capabilities` and `serverInfo`, and the version must be one the client supports. Otherwise `CreateAsync` throws an `MCPClientError`.

## MCP tool output

Tools from `McpClient` set `ToModelOutput`, which maps upstream's `mcpToModelOutput`. The output of an MCP tool is the JSON text of the call-tool result, and `ToModelOutput` converts it for the model:

- A JSON string becomes a `TextToolModelOutput`. An output that is not JSON at all (for example a plain string from a wrapper) is also text.
- A number, boolean, `null`, an empty or missing output, or an object without a `content` array becomes a `JsonToolModelOutput`. A missing output becomes JSON `null`.
- An object with a `content` array becomes a `ContentToolModelOutput`. A `text` part keeps its text. An MCP `image` part becomes a `FileToolModelContentPart` with the same media type and tagged inline base64 data (`FilePartInput.TaggedData(...)`). Any other part is sent as text holding its JSON.
- `FilePartInput.TaggedUrl(url, originalUrl)` is a tagged URL that keeps the string the `Uri` was parsed from in `OriginalUrl`, so a URL that the parser rewrites (an opaque URI such as `s3://bucket/key`) is sent as written. It maps to the `originalUrl` of upstream's `{ type: 'url', url, originalUrl }` file data.

Behavior change: `Tool.Execute` of an MCP tool used to return the joined text of the content parts (or the raw result when there was no text). Without an `OutputSchema` it now returns the normalized call-tool result as JSON, for example `{"content":[{"type":"text","text":"sunny"}],"isError":false}`, as upstream's `execute` returns the `CallToolResult`. Code that read the plain text from `Execute` must read `content[].text` instead. A result with `isError` is returned as that JSON in every schema mode, automatic or `schemas`, and does not throw, as upstream's `execute` returns the result.

## Sandbox

`ISandboxSession` (maps to `Experimental_SandboxSession`) is a session that runs commands (`RunAsync`, `SpawnAsync`) and reads and writes files (`ReadFileAsync`, `ReadBinaryFileAsync`, `ReadTextFileAsync`, `WriteFileAsync`, `WriteBinaryFileAsync`, `WriteTextFileAsync`, `StatAsync`, `ListDirectoryAsync`, `DeleteFileAsync`). Its `Description` can go into the instructions of an agent. You implement it for your sandbox provider.

Set `ExperimentalSandbox` on `GenerateTextOptions` or `StreamTextOptions` to pass a session to tool execution. A tool reads it as `ToolExecutionOptions.ExperimentalSandbox`. `Agent.GenerateAsync` and `Agent.Stream` take it as the `experimentalSandbox` parameter and pass it to `AgentOptions.PrepareCall` as `ExperimentalSandbox` on the options. `PrepareStepContext.ExperimentalSandbox` is the sandbox the step operates in. Return a `PrepareStepUpdate` with `ExperimentalSandbox` to change it for tool execution in that step only. Maps to `experimental_sandbox`.

A tool `DescriptionFactory` on `PromptTool` receives a `ToolDescriptionContext`. Its `Context` is the tool's context value and its `ExperimentalSandbox` is the active `ISandboxSession`, so a description can read the sandbox. `PromptTools.PrepareTools` takes the session as the `experimentalSandbox` parameter. Maps to the `experimental_sandbox` argument of `prepareTools`.

<!-- snippet: articles-tools-25 -->
<a id='snippet-articles-tools-25'></a>
```cs
var tool = new PromptTool("function")
{
    DescriptionFactory = context =>
        "Env: " + (context.ExperimentalSandbox?.Description ?? "none"),
};
var prepared = PromptTools.PrepareTools(tools, experimentalSandbox: session);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L488-L495' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-25' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

**Breaking change:** `ToolDescriptionContext.SandboxDescription` and the `sandboxDescription` parameter of `PromptTools.PrepareTools` are removed. Pass the session as `experimentalSandbox` and read `context.ExperimentalSandbox?.Description`.

## Gateway DeepSeek search and fetch tools

`GatewayDeepSeekSearch.Create(config)` and `GatewayDeepSeekFetch.Create(config)` declare the AI Gateway's DeepSeek Search and Fetch tools. They are provider-defined tools (`gateway.deepseek_search` and `gateway.deepseek_fetch`) that the Gateway executes for any model, separate from native model web search. Search runs a web search through DeepSeek's standalone Search API. Fetch returns a page as Markdown.

<!-- snippet: articles-tools-26 -->
<a id='snippet-articles-tools-26'></a>
```cs
var search = GatewayDeepSeekSearch.Create(
    new GatewayDeepSeekSearchConfig { Count = 5, NeedContent = true }
);
var fetch = GatewayDeepSeekFetch.Create(
    new GatewayDeepSeekFetchConfig { Url = "https://example.com" }
);
```
<sup><a href='/examples/ArticleDocs/ToolsDocs.cs#L500-L507' title='Snippet source file'>snippet source</a> | <a href='#snippet-articles-tools-26' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`GatewayDeepSeekSearchConfig` is developer-only: the model can't see or set it, except where it pins an input.

- **Query** _string?_ - Pin the query instead of letting the model choose it.
- **Count** _int?_ - Maximum number of results, 1-50 (default 10).
- **NeedContent** _bool?_ - Include available page content (default `false`).
- **OriQuestion** _string?_ - Original question, 1-128 Unicode characters. Set `OriQuestionNull` to send `null` (no question).
- **Localization** _string?_ - IP address used to localize results. It is developer-only and not in the tool input schema.

`GatewayDeepSeekFetchConfig.Url` pins the target URL instead of letting the model choose it.

The model fills the input schema. Search takes `query`, `count`, `need_content` and `ori_question` in snake_case. Fetch takes `url` (at most 8192 characters, HTTP(S) only, no username or password). The Gateway validates the values, so the schemas do not limit them.

Deserialize a tool output into `DeepSeekSearchOutput` or `DeepSeekFetchOutput`. Each holds a `Response` (`DeepSeekSearchResponse` with `Results`, or `DeepSeekFetchResponse` with `Title` and Markdown `Content`) or an `Error` (`GatewayToolError`). Fields the schema does not declare stay in `AdditionalProperties`.

Search queries support the operators `site:`, `-site:`, `lang:`, `after:`, `before:` and quoted phrases, and must be 1-128 Unicode characters and not all whitespace. An empty `Results` list is a successful search with no matches. Result metadata (`Date`, `SiteName`, `SiteIcon` and so on) can be `null`. A tool failure comes back as a `tool-error` part in the step content, not in the tool results.

## Gateway Browserbase Fetch tool

`GatewayBrowserbaseFetch.Create(config)` declares the AI Gateway's Browserbase Fetch tool. It is a provider-defined tool (`gateway.browserbase_fetch`) that the Gateway executes for any model. It fetches a page and returns the raw body, Markdown, or JSON extracted with a schema. Maps to `gatewayTools.browserbaseFetch`.

```csharp
var fetch = GatewayBrowserbaseFetch.Create(new GatewayBrowserbaseFetchConfig { Format = "markdown" });
```

`GatewayBrowserbaseFetchConfig` holds the developer settings:

- **AllowRedirects** _bool?_ - Follow HTTP redirects (Gateway default `false`).
- **AllowInsecureSsl** _bool?_ - Bypass TLS certificate verification (Gateway default `false`).
- **Proxies** _bool?_ - Route the request through Browserbase proxies (Gateway default `false`).
- **Format** _string?_ - `raw` (default), `markdown`, or `json`.
- **Schema** _JsonElement?_ - JSON Schema for the extracted content. Only used when `Format` is `json`.

The model fills the input schema: `url` (required), `allow_redirects`, `allow_insecure_ssl`, `proxies`, `format` and `schema`. A result holds `id`, `content` (a string, or an object for `json`), `contentType`, `encoding`, `headers` and `statusCode`. A failure holds `error`, `message` and an optional `statusCode`.

The Gateway model sends provider-defined tools as `{ "type": "provider", "id", "name", "args" }`. It reads `providerExecuted` on a tool call and the `tool-result` parts of the response, so the loop does not try to run the call itself.

## Gateway Browserbase Search tool

`GatewayBrowserbaseSearch.Create(config)` declares the AI Gateway's Browserbase Search tool, a provider-defined tool (`gateway.browserbase_search`) that the Gateway executes for any model. Maps to `gatewayTools.browserbaseSearch`.

```csharp
var search = GatewayBrowserbaseSearch.Create(new GatewayBrowserbaseSearchConfig { NumResults = 5 });
```

- **NumResults** _int?_ - Default maximum number of results (1-25, default `10`).

The model fills `query` (required, 1-200 characters) and `num_results` (1-25). A result holds `query`, `requestId` and `results`, each with `id`, `title`, `url` and optional `author`, `favicon`, `image` and `publishedDate`. A failure holds `error`, `message` and an optional `statusCode`.

## Gateway Exa Search tool

`GatewayExaSearch.Create(config)` declares the AI Gateway's Exa Search tool (`gateway.exa_search`). Maps to `gatewayTools.exaSearch`.

```csharp
var search = GatewayExaSearch.Create(
    new GatewayExaSearchConfig
    {
        Type = "auto",
        NumResults = 5,
        Category = "news",
        Contents = new GatewayExaSearchContentsConfig { Text = true },
    }
);
```

`GatewayExaSearchConfig` sets defaults that override what the model sends: `Type` (`auto`, `fast`, `instant`), `NumResults` (1-100), `Category`, `UserLocation`, `IncludeDomains`, `ExcludeDomains`, `StartPublishedDate`, `EndPublishedDate` and `Contents`.

`GatewayExaSearchContentsConfig` controls page content. Upstream types `text`, `highlights` and `subpageTarget` as a boolean or string, or an options object or array. In C#, set either the plain value (`Text`, `Highlights`, `SubpageTarget`) or its options (`TextOptions`, `HighlightsOptions`, `SubpageTargets`), not both. It also has `MaxAgeHours`, `LivecrawlTimeout`, `Subpages` and `Extras`.

A result holds `requestId`, `results` (with `title`, `url`, `id` and optional `text`, `highlights`, `summary`, `subpages`, `extras`), and `costDollars`. A failure holds `error`, `message` and an optional `statusCode`.

## Gateway Parallel Search tool

`GatewayParallelSearch.Create(config)` declares the AI Gateway's Parallel Search tool (`gateway.parallel_search`). Maps to `gatewayTools.parallelSearch`.

```csharp
var search = GatewayParallelSearch.Create(
    new GatewayParallelSearchConfig
    {
        Mode = "fast",
        Location = "us",
        MaxCharsTotal = 8000,
        FetchPolicy = new GatewayParallelSearchFetchPolicy { TimeoutSeconds = 10 },
    }
);
```

- **Mode** _string?_ - `turbo`, `fast`, `basic` (default), `advanced`, or the deprecated `one-shot` (runs as `basic`) and `agentic` (runs as `advanced`). `turbo` supports English and Japanese only.
- **MaxResults** _int?_ - Default maximum number of results (1-20, default `10`).
- **SourcePolicy** - `IncludeDomains` (domains or domain/path prefixes; when set, `ExcludeDomains` is ignored), `ExcludeDomains` and `AfterDate` (`YYYY-MM-DD`).
- **Excerpts** - `MaxCharsPerResult`.
- **MaxCharsTotal** _int?_ - Maximum total characters across all excerpts.
- **FetchPolicy** - `MaxAgeSeconds` (minimum 600), `TimeoutSeconds` and `DisableCacheFallback`.
- **Location** _string?_ - ISO 3166-1 alpha-2 country code. Invalid codes are ignored with a warning.

The model fills `objective` (required) and the same options in snake_case, plus `search_queries`. A result holds `search_id`, `results` (`url`, nullable `title` and `publish_date`, `excerpts`), and optional `warnings`, `usage` and `session_id`. A failure is a `GatewayToolError`.

## Gateway Perplexity Search tool

`GatewayPerplexitySearch.Create(config)` declares the AI Gateway's Perplexity Search tool (`gateway.perplexity_search`). Maps to `gatewayTools.perplexitySearch`.

```csharp
var search = GatewayPerplexitySearch.Create(
    new GatewayPerplexitySearchConfig { MaxResults = 5, Country = "US", SearchRecencyFilter = "week" }
);
```

`GatewayPerplexitySearchConfig` sets defaults: `MaxResults` (1-20), `MaxTokensPerPage` (256-2048), `MaxTokens` (up to 1,000,000), `Country`, `SearchDomainFilter` (prefix a domain with `-` to exclude it), `SearchLanguageFilter` and `SearchRecencyFilter` (`day`, `week`, `month`, `year`). The recency filter can't be combined with the model's `search_after_date` or `search_before_date`.

The model fills `query` (a string, or up to 5 strings) and the same options in snake_case, plus the date filters. A result holds `id` and `results` (`title`, `url`, `snippet`, optional `date` and `lastUpdated`). A failure holds `error`, `message` and an optional `statusCode`.

A custom tool can return file data to the model from `ToModelOutput` as a `ContentToolModelOutput` holding a `FileToolModelContentPart`. Build the part from a base64 string or from a `byte[]` (upstream's `Uint8Array`): `new FileToolModelContentPart("image/png", bytes)`. OpenTelemetry records the bytes as base64 in `gen_ai.input.messages`.
