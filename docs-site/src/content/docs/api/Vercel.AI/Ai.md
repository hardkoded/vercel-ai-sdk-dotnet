---
title: "Ai"
description: "Static entry points. String model ids use the AI Gateway and AI_GATEWAY_API_KEY."
editUrl: false
prev: false
next: false
sidebar:
  label: "Ai"
  hidden: true
---

<a id="Vercel_AI_Ai"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public static class Ai
```


Static entry points. String model ids use the AI Gateway and `AI_GATEWAY_API_KEY`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1062)

## Methods

<a id="Vercel_AI_Ai_ConvertToModelMessages_"></a>
<a id="Vercel_AI_Ai_ConvertToModelMessages_System_Collections_Generic_IReadOnlyList_Vercel_AI_Ui_UIMessage__Vercel_AI_Ui_ConvertToModelMessagesOptions_"></a>

### `ConvertToModelMessages(IReadOnlyList<UIMessage>, ConvertToModelMessagesOptions?)`


```csharp
public static IReadOnlyList<ModelMessage> ConvertToModelMessages(IReadOnlyList<UIMessage> messages, ConvertToModelMessagesOptions? options = null)
```


Converts UI messages from a chat UI into model messages. Maps to `convertToModelMessages`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `messages` | [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `options` | [ConvertToModelMessagesOptions](/api/Vercel.AI.Ui/ConvertToModelMessagesOptions/) |  |

**Returns:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1205)

<a id="Vercel_AI_Ai_CosineSimilarity_"></a>
<a id="Vercel_AI_Ai_CosineSimilarity_System_Collections_Generic_IReadOnlyList_System_Single__System_Collections_Generic_IReadOnlyList_System_Single__"></a>

### `CosineSimilarity(IReadOnlyList<float>, IReadOnlyList<float>)`


```csharp
public static double CosineSimilarity(IReadOnlyList<float> left, IReadOnlyList<float> right)
```


Cosine similarity of two vectors.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `left` | [IReadOnlyList&lt;float&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `right` | [IReadOnlyList&lt;float&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1241)

<a id="Vercel_AI_Ai_CreateSummaryMessage_"></a>
<a id="Vercel_AI_Ai_CreateSummaryMessage_System_String_"></a>

### CreateSummaryMessage(string)


```csharp
public static UserModelMessage CreateSummaryMessage(string content)
```


Creates a `user` message marked as a compaction summary. Maps to `createSummaryMessage`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `content` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [UserModelMessage](/api/Vercel.AI.Provider/UserModelMessage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1178)

<a id="Vercel_AI_Ai_EmbedAsync_"></a>
<a id="Vercel_AI_Ai_EmbedAsync_Vercel_AI_EmbedOptions_System_Threading_CancellationToken_"></a>

### EmbedAsync(EmbedOptions, CancellationToken)


```csharp
public static Task<float[]> EmbedAsync(EmbedOptions options, CancellationToken cancellationToken = default)
```


Embeds one value.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [EmbedOptions](/api/Vercel.AI/EmbedOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;float\[\]&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1116)

<a id="Vercel_AI_Ai_EmbedManyAsync_"></a>
<a id="Vercel_AI_Ai_EmbedManyAsync_Vercel_AI_EmbedOptions_System_Threading_CancellationToken_"></a>

### EmbedManyAsync(EmbedOptions, CancellationToken)


```csharp
public static Task<EmbeddingResult> EmbedManyAsync(EmbedOptions options, CancellationToken cancellationToken = default)
```


Embeds many values.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [EmbedOptions](/api/Vercel.AI/EmbedOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;EmbeddingResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1125)

<a id="Vercel_AI_Ai_ExtractSummary_"></a>
<a id="Vercel_AI_Ai_ExtractSummary__1_System_Collections_Generic_IReadOnlyList___0__"></a>

### `ExtractSummary<TMessage>(IReadOnlyList<TMessage>)`


```csharp
public static ExtractSummaryResult<TMessage> ExtractSummary<TMessage>(IReadOnlyList<TMessage> messages) where TMessage : ModelMessage
```


Extracts the latest marked summary message from a message list. Maps to `extractSummary`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TMessage` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `messages` | [IReadOnlyList&lt;TMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** `ExtractSummaryResult&lt;TMessage&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1190)

<a id="Vercel_AI_Ai_GenerateTextAsync_"></a>
<a id="Vercel_AI_Ai_GenerateTextAsync_Vercel_AI_GenerateTextOptions_System_Threading_CancellationToken_"></a>

### GenerateTextAsync(GenerateTextOptions, CancellationToken)


```csharp
public static Task<GenerateTextResult<string>> GenerateTextAsync(GenerateTextOptions options, CancellationToken cancellationToken = default)
```


Generates text.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GenerateTextOptions](/api/Vercel.AI/GenerateTextOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;GenerateTextResult&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1069)

<a id="Vercel_AI_Ai_GenerateTextAsync__1_Vercel_AI_GenerateTextOptions_Vercel_AI_OutputSpec___0__System_Threading_CancellationToken_"></a>

### `GenerateTextAsync<TOutput>(GenerateTextOptions, OutputSpec<TOutput>, CancellationToken)`


```csharp
public static Task<GenerateTextResult<TOutput>> GenerateTextAsync<TOutput>(GenerateTextOptions options, OutputSpec<TOutput> output, CancellationToken cancellationToken = default)
```


Generates text whose output is typed by `output`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TOutput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GenerateTextOptions](/api/Vercel.AI/GenerateTextOptions/) |  |
| `output` | `OutputSpec&lt;TOutput&gt;` |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;GenerateTextResult&lt;TOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1078)

<a id="Vercel_AI_Ai_GroupMessageExchanges_"></a>
<a id="Vercel_AI_Ai_GroupMessageExchanges_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ModelMessage__"></a>

### `GroupMessageExchanges(IReadOnlyList<ModelMessage>)`


```csharp
public static IReadOnlyList<MessageExchange> GroupMessageExchanges(IReadOnlyList<ModelMessage> messages)
```


Groups messages into atomic exchanges that must not be split apart. Maps to `groupMessageExchanges`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `messages` | [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [IReadOnlyList&lt;MessageExchange&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1157)

<a id="Vercel_AI_Ai_IsSummaryMessage_"></a>
<a id="Vercel_AI_Ai_IsSummaryMessage_Vercel_AI_Provider_ModelMessage_"></a>

### IsSummaryMessage(ModelMessage)


```csharp
public static bool IsSummaryMessage(ModelMessage message)
```


Returns true when a message is marked as a compaction summary. Maps to `isSummaryMessage`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [ModelMessage](/api/Vercel.AI.Provider/ModelMessage/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1184)

<a id="Vercel_AI_Ai_MapToolResults_"></a>
<a id="Vercel_AI_Ai_MapToolResults_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ModelMessage__System_Func_Vercel_AI_Compaction_MapToolResultContext_Vercel_AI_Provider_ToolModelMessage__"></a>

### `MapToolResults(IReadOnlyList<ModelMessage>, Func<MapToolResultContext, ToolModelMessage?>)`


```csharp
public static IReadOnlyList<ModelMessage> MapToolResults(IReadOnlyList<ModelMessage> messages, Func<MapToolResultContext, ToolModelMessage?> transform)
```


Transforms `tool-result` outputs in messages without deleting tool exchanges. Maps to `mapToolResults`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `messages` | [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `transform` | [Func&lt;MapToolResultContext, ToolModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

**Returns:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1148)

<a id="Vercel_AI_Ai_MarkSummaryMessage_"></a>
<a id="Vercel_AI_Ai_MarkSummaryMessage__1___0_"></a>

### `MarkSummaryMessage<TMessage>(TMessage)`


```csharp
public static TMessage MarkSummaryMessage<TMessage>(TMessage message) where TMessage : ModelMessage
```


Marks a message as a compaction summary. Maps to `markSummaryMessage`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TMessage` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | `TMessage` |  |

**Returns:** `TMessage`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1171)

<a id="Vercel_AI_Ai_PruneMessages_"></a>
<a id="Vercel_AI_Ai_PruneMessages_Vercel_AI_GenerateText_PruneMessagesOptions_"></a>

### PruneMessages(PruneMessagesOptions)


```csharp
public static IReadOnlyList<ModelMessage> PruneMessages(PruneMessagesOptions options)
```


Prunes reasoning, tool calls, results, errors, and approvals from messages. Maps to `pruneMessages`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [PruneMessagesOptions](/api/Vercel.AI.GenerateText/PruneMessagesOptions/) |  |

**Returns:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1134)

<a id="Vercel_AI_Ai_SafeValidateUIMessagesAsync_"></a>
<a id="Vercel_AI_Ai_SafeValidateUIMessagesAsync_Vercel_AI_Ui_ValidateUIMessagesOptions_"></a>

### SafeValidateUIMessagesAsync(ValidateUIMessagesOptions)


```csharp
public static Task<SafeValidateUIMessagesResult> SafeValidateUIMessagesAsync(ValidateUIMessagesOptions options)
```


Validates UI messages like [ValidateUIMessagesAsync(ValidateUIMessagesOptions)](#Vercel_AI_Ai_ValidateUIMessagesAsync_Vercel_AI_Ui_ValidateUIMessagesOptions_), but returns the error instead of throwing. Maps to `safeValidateUIMessages`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ValidateUIMessagesOptions](/api/Vercel.AI.Ui/ValidateUIMessagesOptions/) |  |

**Returns:** [Task&lt;SafeValidateUIMessagesResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1225)

<a id="Vercel_AI_Ai_SafeValidateWebSocketChatTransportRequestAsync_"></a>
<a id="Vercel_AI_Ai_SafeValidateWebSocketChatTransportRequestAsync_System_Text_Json_JsonElement_"></a>

### SafeValidateWebSocketChatTransportRequestAsync(JsonElement)


```csharp
public static Task<SafeValidateWebSocketChatTransportRequestResult> SafeValidateWebSocketChatTransportRequestAsync(JsonElement value)
```


Validates an untrusted client-to-server WebSocket chat frame. Maps to `safeValidateWebSocketChatTransportRequest`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [Task&lt;SafeValidateWebSocketChatTransportRequestResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1233)

<a id="Vercel_AI_Ai_SplitMessages_"></a>
<a id="Vercel_AI_Ai_SplitMessages_Vercel_AI_Compaction_SplitMessagesOptions_"></a>

### SplitMessages(SplitMessagesOptions)


```csharp
public static SplitMessagesResult SplitMessages(SplitMessagesOptions options)
```


Splits messages into system, custom, older, and recent messages along atomic exchange boundaries. Maps to `splitMessages`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [SplitMessagesOptions](/api/Vercel.AI.Compaction/SplitMessagesOptions/) |  |

**Returns:** [SplitMessagesResult](/api/Vercel.AI.Compaction/SplitMessagesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1165)

<a id="Vercel_AI_Ai_StreamTextAsync_"></a>
<a id="Vercel_AI_Ai_StreamTextAsync_Vercel_AI_StreamTextOptions_System_Threading_CancellationToken_"></a>

### StreamTextAsync(StreamTextOptions, CancellationToken)


```csharp
public static StreamTextResult StreamTextAsync(StreamTextOptions options, CancellationToken cancellationToken = default)
```


Streams text.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StreamTextOptions](/api/Vercel.AI/StreamTextOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [StreamTextResult](/api/Vercel.AI/StreamTextResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1098)

<a id="Vercel_AI_Ai_StreamTextAsync__1_Vercel_AI_StreamTextOptions_Vercel_AI_OutputSpec___0__System_Threading_CancellationToken_"></a>

### `StreamTextAsync<TOutput>(StreamTextOptions, OutputSpec<TOutput>, CancellationToken)`


```csharp
public static StreamTextResult<TOutput> StreamTextAsync<TOutput>(StreamTextOptions options, OutputSpec<TOutput> output, CancellationToken cancellationToken = default)
```


Streams text whose output is typed by `output`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TOutput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StreamTextOptions](/api/Vercel.AI/StreamTextOptions/) |  |
| `output` | `OutputSpec&lt;TOutput&gt;` |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** `StreamTextResult&lt;TOutput&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1088)

<a id="Vercel_AI_Ai_StreamTextLowMemoryAsync_"></a>
<a id="Vercel_AI_Ai_StreamTextLowMemoryAsync_Vercel_AI_StreamTextOptions_System_Threading_CancellationToken_"></a>

### StreamTextLowMemoryAsync(StreamTextOptions, CancellationToken)


```csharp
public static StreamTextSingleConsumerResult StreamTextLowMemoryAsync(StreamTextOptions options, CancellationToken cancellationToken = default)
```


Streams text with a single consumer, without replay. Maps to `streamTextLowMemory`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StreamTextOptions](/api/Vercel.AI/StreamTextOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [StreamTextSingleConsumerResult](/api/Vercel.AI/StreamTextSingleConsumerResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1107)

<a id="Vercel_AI_Ai_TokenUsage_"></a>
<a id="Vercel_AI_Ai_TokenUsage_Vercel_AI_Compaction_TokenUsageOptions_"></a>

### TokenUsage(TokenUsageOptions?)


```csharp
public static TokenUsage TokenUsage(TokenUsageOptions? options = null)
```


Creates an aggregator for provider-reported token usage across requests and steps. Maps to `tokenUsage`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [TokenUsageOptions](/api/Vercel.AI.Compaction/TokenUsageOptions/) |  |

**Returns:** [TokenUsage](/api/Vercel.AI.Compaction/TokenUsage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1199)

<a id="Vercel_AI_Ai_ValidateModelMessages_"></a>
<a id="Vercel_AI_Ai_ValidateModelMessages_Vercel_AI_Compaction_ValidateModelMessagesOptions_"></a>

### ValidateModelMessages(ValidateModelMessagesOptions)


```csharp
public static ValidateModelMessagesResult ValidateModelMessages(ValidateModelMessagesOptions options)
```


Validates that a message history is structurally sound and obeys tool-call, result, and approval pairing. Maps to `validateModelMessages`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ValidateModelMessagesOptions](/api/Vercel.AI.Compaction/ValidateModelMessagesOptions/) |  |

**Returns:** [ValidateModelMessagesResult](/api/Vercel.AI.Compaction/ValidateModelMessagesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1140)

<a id="Vercel_AI_Ai_ValidateUIMessagesAsync_"></a>
<a id="Vercel_AI_Ai_ValidateUIMessagesAsync_Vercel_AI_Ui_ValidateUIMessagesOptions_"></a>

### ValidateUIMessagesAsync(ValidateUIMessagesOptions)


```csharp
public static Task<IReadOnlyList<UIMessage>> ValidateUIMessagesAsync(ValidateUIMessagesOptions options)
```


Validates a list of UI messages. Metadata, data parts, and tool parts are only validated if the corresponding schemas are
provided. Maps to `validateUIMessages`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ValidateUIMessagesOptions](/api/Vercel.AI.Ui/ValidateUIMessagesOptions/) |  |

**Returns:** [Task&lt;IReadOnlyList&lt;UIMessage&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1217)
