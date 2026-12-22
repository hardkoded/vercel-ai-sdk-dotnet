---
title: "AnthropicLanguageModelOptions"
description: "Provider options of Anthropic messages. Assign it to ProviderOptions of a call, a message or a message part as it is. Maps to AnthropicLanguageModelOptions o..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicLanguageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicLanguageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of Anthropic messages. Assign it to `ProviderOptions` of a call, a message or a message part
as it is. Maps to `AnthropicLanguageModelOptions` of `anthropic-language-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L684)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_AnthropicBeta_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_AnthropicBeta"></a>

### AnthropicBeta


```csharp
public IReadOnlyList<string>? AnthropicBeta { get; set; }
```


The beta features to enable.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L750)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_CacheControl_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_CacheControl"></a>

### CacheControl


```csharp
public AnthropicCacheControl? CacheControl { get; set; }
```


The cache breakpoint of this message.

**Value:** [AnthropicCacheControl](/api/Vercel.AI.Anthropic/AnthropicCacheControl/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L711)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Compaction_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Compaction"></a>

### Compaction


```csharp
public AnthropicCompaction? Compaction { get; set; }
```


Requests an on-demand summary of the conversation. It cannot be combined with [ContextManagement](#Vercel_AI_Anthropic_AnthropicLanguageModelOptions_ContextManagement).

**Value:** [AnthropicCompaction](/api/Vercel.AI.Anthropic/AnthropicCompaction/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L756)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Container_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Container"></a>

### Container


```csharp
public AnthropicContainerOptions? Container { get; set; }
```


The code execution container, including its Agent Skills.

**Value:** [AnthropicContainerOptions](/api/Vercel.AI.Anthropic/AnthropicContainerOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L720)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_ContextManagement_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_ContextManagement"></a>

### ContextManagement


```csharp
public IReadOnlyList<AnthropicContextEdit>? ContextManagement { get; set; }
```


The edits of the context of the request.

**Value:** [IReadOnlyList&lt;AnthropicContextEdit&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L759)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_DisableParallelToolUse_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_DisableParallelToolUse"></a>

### DisableParallelToolUse


```csharp
public bool? DisableParallelToolUse { get; set; }
```


Whether to disable parallel function calling during tool use. When true, Claude uses at most one tool per response.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L708)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Effort_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Effort"></a>

### Effort


```csharp
public AnthropicEffort? Effort { get; set; }
```


How much effort the model spends on thinking, text responses and tool calls. The API default is `high`
for most models and `medium` for `claude-opus-5-5` and `claude-sonnet-5-6`.

**Value:** `AnthropicEffort?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L729)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Entries_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L687)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Fallbacks_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Fallbacks"></a>

### Fallbacks


```csharp
public AnthropicFallbacks? Fallbacks { get; set; }
```


Server-side fallback configuration.

**Value:** [AnthropicFallbacks](/api/Vercel.AI.Anthropic/AnthropicFallbacks/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L747)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_IncludePings_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_IncludePings"></a>

### IncludePings


```csharp
public bool? IncludePings { get; set; }
```


Emits typed streaming heartbeat parts. Disabled by default.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L699)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_InferenceGeo_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_InferenceGeo"></a>

### InferenceGeo


```csharp
public AnthropicInferenceGeo? InferenceGeo { get; set; }
```


Where model inference runs.

**Value:** `AnthropicInferenceGeo?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L744)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_McpServers_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_McpServers"></a>

### McpServers


```csharp
public IReadOnlyList<AnthropicMcpServer>? McpServers { get; set; }
```


The MCP servers to use in this request.

**Value:** [IReadOnlyList&lt;AnthropicMcpServer&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L717)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_MetadataUserId_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_MetadataUserId"></a>

### MetadataUserId


```csharp
public string? MetadataUserId { get; set; }
```


The `user_id` of the request metadata: an opaque identifier of the user, such as a UUID or a hash, without PII.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L714)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_MidConversationSystemMessages_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_MidConversationSystemMessages"></a>

### MidConversationSystemMessages


```csharp
public bool? MidConversationSystemMessages { get; set; }
```


Keeps a system message that follows user or assistant messages in the `messages` array.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L702)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Safeguards_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Safeguards"></a>

### Safeguards


```csharp
public IReadOnlyList<AnthropicDangerousToolUseSafeguard>? Safeguards { get; set; }
```


The server-side safeguards to run as part of the request.

**Value:** [IReadOnlyList&lt;AnthropicDangerousToolUseSafeguard&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L753)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_SendReasoning_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_SendReasoning"></a>

### SendReasoning


```csharp
public bool? SendReasoning { get; set; }
```


Whether to send reasoning to the model. Set it to false for models that do not support reasoning inputs.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L693)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_ServiceTier_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_ServiceTier"></a>

### ServiceTier


```csharp
public AnthropicServiceTier? ServiceTier { get; set; }
```


The request admission tier.

**Value:** `AnthropicServiceTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L741)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Speed_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Speed"></a>

### Speed


```csharp
public AnthropicSpeed? Speed { get; set; }
```


Enables fast mode for faster inference. Supported with `claude-opus-4-6`, `claude-opus-4-8`,
`claude-opus-5`, `claude-opus-5-5`, `claude-opus-5-6`, and `claude-fable-5-2`.

**Value:** `AnthropicSpeed?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L738)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_StructuredOutputMode_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_StructuredOutputMode"></a>

### StructuredOutputMode


```csharp
public AnthropicStructuredOutputMode? StructuredOutputMode { get; set; }
```


How structured outputs are generated.

**Value:** `AnthropicStructuredOutputMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L696)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_TaskBudget_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_TaskBudget"></a>

### TaskBudget


```csharp
public AnthropicTaskBudget? TaskBudget { get; set; }
```


The token budget for agentic turns.

**Value:** [AnthropicTaskBudget](/api/Vercel.AI.Anthropic/AnthropicTaskBudget/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L732)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Thinking_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Thinking"></a>

### Thinking


```csharp
public AnthropicThinkingOption? Thinking { get; set; }
```


Configures Claude's extended thinking.

**Value:** [AnthropicThinkingOption](/api/Vercel.AI.Anthropic/AnthropicThinkingOption/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L705)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Thread_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_Thread"></a>

### Thread


```csharp
public AnthropicThread? Thread { get; set; }
```


Creates or continues a short-lived server-side message thread.

**Value:** [AnthropicThread](/api/Vercel.AI.Anthropic/AnthropicThread/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L690)

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_ToolStreaming_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_ToolStreaming"></a>

### ToolStreaming


```csharp
public bool? ToolStreaming { get; set; }
```


Whether to stream the inputs of function tool calls eagerly. The default is true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L723)

## Methods

<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageModelOptions_ToProviderOptions_System_String_"></a>

### ToProviderOptions(string)


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(string providerOptionsName = "anthropic")
```


Validates the options and builds the provider options entry under `providerOptionsName`
(`anthropic` by default). Options that are not set are omitted.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptionsName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value Anthropic does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L766)
