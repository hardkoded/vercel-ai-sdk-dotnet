---
title: "ToolModelMessage"
description: "A tool result fed back to the model. Subclass it to carry caller fields; they survive MarkSummaryMessage, which copies the message."
editUrl: false
prev: false
next: false
sidebar:
  label: "ToolModelMessage"
  hidden: true
---

<a id="Vercel_AI_Provider_ToolModelMessage"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public class ToolModelMessage : ModelMessage
```


A tool result fed back to the model. Subclass it to carry caller fields; they survive `MarkSummaryMessage`, which copies the message.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ModelMessage](/api/Vercel.AI.Provider/ModelMessage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2257)

## Constructors

<a id="Vercel_AI_Provider_ToolModelMessage__ctor_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage__ctor_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ToolApprovalResponseModelMessage__"></a>

### `ToolModelMessage(IReadOnlyList<ToolApprovalResponseModelMessage>)`


```csharp
public ToolModelMessage(IReadOnlyList<ToolApprovalResponseModelMessage> approvalResponses)
```


Creates a tool message that carries approval responses and no tool results, as upstream does for an approved provider-executed call.
Its single-result members are empty.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `approvalResponses` | [IReadOnlyList&lt;ToolApprovalResponseModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2455)

<a id="Vercel_AI_Provider_ToolModelMessage__ctor_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ToolModelMessage__"></a>

### `ToolModelMessage(IReadOnlyList<ToolModelMessage>)`


```csharp
public ToolModelMessage(IReadOnlyList<ToolModelMessage> results)
```


Creates one tool message that carries several tool results, as upstream does for the calls of one step.
Its single-result members describe the first result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `results` | [IReadOnlyList&lt;ToolModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2420)

<a id="Vercel_AI_Provider_ToolModelMessage__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_UserContentPart__System_Nullable_System_Text_Json_JsonElement__"></a>

### `ToolModelMessage(string, string, IReadOnlyList<UserContentPart>, JsonElement?)`


```csharp
public ToolModelMessage(string toolCallId, string toolName, IReadOnlyList<UserContentPart> content, JsonElement? providerMetadata = null)
```


Creates a tool result whose output is a list of text, file, and custom parts, as upstream `output: { type: 'content' }`.
[OutputType](#Vercel_AI_Provider_ToolModelMessage_OutputType) is `json` and [OutputJson](#Vercel_AI_Provider_ToolModelMessage_OutputJson) is the JSON text of the parts, so a provider that
does not read [OutputContent](#Vercel_AI_Provider_ToolModelMessage_OutputContent) sends the stringified parts, as upstream does by default.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolCallId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `toolName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `content` | [IReadOnlyList&lt;UserContentPart&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2396)

<a id="Vercel_AI_Provider_ToolModelMessage__ctor_System_String_System_String_System_String_System_Boolean_System_Nullable_System_Text_Json_JsonElement__"></a>

### ToolModelMessage(string, string, string, bool, JsonElement?)


```csharp
public ToolModelMessage(string toolCallId, string toolName, string outputJson, bool isError, JsonElement? providerMetadata = null)
```


Creates a tool result message. The output type comes from `isError` and from whether `outputJson` is valid JSON.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolCallId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `toolName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `outputJson` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `isError` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2269)

<a id="Vercel_AI_Provider_ToolModelMessage__ctor_System_String_System_String_System_String_System_Boolean_System_String_System_Nullable_System_Text_Json_JsonElement__"></a>

### ToolModelMessage(string, string, string?, bool, string?, JsonElement?)


```csharp
public ToolModelMessage(string toolCallId, string toolName, string? outputJson, bool isError, string? outputType, JsonElement? providerMetadata = null)
```


Creates a tool result message. `outputType` is `text`, `json`, `error-text`, `error-json`,
or `execution-denied`. When it is null, the type comes from `isError` and from whether
`outputJson` is valid JSON. When it is set, it decides [IsError](#Vercel_AI_Provider_ToolModelMessage_IsError) and `isError` is ignored.
For `execution-denied`, `outputJson` is the reason, or null for none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolCallId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `toolName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `outputJson` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `isError` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `outputType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2284)

## Properties

<a id="Vercel_AI_Provider_ToolModelMessage_ApprovalResponses_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_ApprovalResponses"></a>

### ApprovalResponses


```csharp
public IReadOnlyList<ToolApprovalResponseModelMessage> ApprovalResponses { get; init; }
```


The `tool-approval-response` parts of this tool message. They come before its results, except in a prompt where consecutive tool messages were combined, which keeps the order of the parts. Maps to the `tool-approval-response` parts of upstream's tool content.

**Value:** [IReadOnlyList&lt;ToolApprovalResponseModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2486)

<a id="Vercel_AI_Provider_ToolModelMessage_ExecutionDeniedReason_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_ExecutionDeniedReason"></a>

### ExecutionDeniedReason


```csharp
public string? ExecutionDeniedReason { get; }
```


The `reason` of an `execution-denied` output. Null when the output has no reason, which differs from an empty reason.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2704)

<a id="Vercel_AI_Provider_ToolModelMessage_IsError_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_IsError"></a>

### IsError


```csharp
public bool IsError { get; }
```


Whether the tool failed.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2710)

<a id="Vercel_AI_Provider_ToolModelMessage_MessageProviderOptions_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_MessageProviderOptions"></a>

### MessageProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? MessageProviderOptions { get; init; }
```


Provider options of the whole tool message, such as an Amazon Bedrock `cachePoint` added after all its results.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2740)

<a id="Vercel_AI_Provider_ToolModelMessage_OutputContent_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_OutputContent"></a>

### OutputContent


```csharp
public IReadOnlyList<UserContentPart>? OutputContent { get; }
```


Text, file, and custom parts of a multi-part output, or null for a single value. [OutputJson](#Vercel_AI_Provider_ToolModelMessage_OutputJson) holds the same parts as JSON text.

**Value:** [IReadOnlyList&lt;UserContentPart&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2707)

<a id="Vercel_AI_Provider_ToolModelMessage_OutputJson_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_OutputJson"></a>

### OutputJson


```csharp
public string OutputJson { get; }
```


JSON result. For `text` and `error-text` it is the text itself. For `execution-denied` it is the reason, or empty for none.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2701)

<a id="Vercel_AI_Provider_ToolModelMessage_OutputProviderOptions_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_OutputProviderOptions"></a>

### OutputProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? OutputProviderOptions { get; init; }
```


Provider options set on the tool output itself rather than on the tool result, such as an OpenAI `promptCacheBreakpoint`.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2728)

<a id="Vercel_AI_Provider_ToolModelMessage_OutputType_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_OutputType"></a>

### OutputType


```csharp
public string OutputType { get; }
```


Output type: `text`, `json`, `error-text`, `error-json`, or `execution-denied`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2713)

<a id="Vercel_AI_Provider_ToolModelMessage_ProviderMetadata_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider metadata carried on this tool result, such as a thought signature.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2716)

<a id="Vercel_AI_Provider_ToolModelMessage_ProviderOptions_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; init; }
```


Provider options set on this tool result, such as an Amazon Bedrock `cachePoint`.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2719)

<a id="Vercel_AI_Provider_ToolModelMessage_Results_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_Results"></a>

### Results


```csharp
public IReadOnlyList<ToolModelMessage> Results { get; }
```


The tool results this message carries, one per executed call. A single-result message lists itself.

**Value:** [IReadOnlyList&lt;ToolModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2657)

<a id="Vercel_AI_Provider_ToolModelMessage_ToolCallId_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_ToolCallId"></a>

### ToolCallId


```csharp
public string ToolCallId { get; }
```


Matching tool call id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2695)

<a id="Vercel_AI_Provider_ToolModelMessage_ToolName_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_ToolName"></a>

### ToolName


```csharp
public string ToolName { get; }
```


Tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2698)

## Methods

<a id="Vercel_AI_Provider_ToolModelMessage_Create_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_Create__1_System_String_System_String___0_System_Boolean_System_Nullable_System_Text_Json_JsonElement__System_Text_Json_JsonSerializerOptions_"></a>

### `Create<TResult>(string, string, TResult, bool, JsonElement?, JsonSerializerOptions?)`


```csharp
public static ToolModelMessage Create<TResult>(string toolCallId, string toolName, TResult result, bool isError = false, JsonElement? providerMetadata = null, JsonSerializerOptions? serializerOptions = null)
```


Creates a tool result message from a typed result. A string result is sent as `text` (`error-text` for an error)
and any other result as `json` (`error-json`), as upstream's `createToolModelOutput` does.

**Type parameters**

| Name | Description |
| --- | --- |
| `TResult` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolCallId` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Matching tool call id. |
| `toolName` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool name. |
| `result` | `TResult` | The result of the tool. |
| `isError` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) | Whether the tool failed. |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) | Provider-specific metadata of the result. |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that serialize the result. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |

**Returns:** [ToolModelMessage](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2334)

<a id="Vercel_AI_Provider_ToolModelMessage_Flatten_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_Flatten_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ModelMessage__"></a>

### `Flatten(IReadOnlyList<ModelMessage>)`


```csharp
public static IReadOnlyList<ModelMessage> Flatten(IReadOnlyList<ModelMessage> messages)
```


Splits grouped tool messages into one message per result, in order, with the approval responses they carry in their places. Other messages pass through.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `messages` | [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2660)

<a id="Vercel_AI_Provider_ToolModelMessage_GetOutput_"></a>
<a id="Vercel_AI_Provider_ToolModelMessage_GetOutput__1_System_Text_Json_JsonSerializerOptions_"></a>

### `GetOutput<TResult>(JsonSerializerOptions?)`


```csharp
public TResult? GetOutput<TResult>(JsonSerializerOptions? serializerOptions = null)
```


Deserializes the output of the first result in this message. A `text` output is read as a string value,
such as a [string](https://learn.microsoft.com/dotnet/api/system.string), an enum or a [Guid](https://learn.microsoft.com/dotnet/api/system.guid).

**Type parameters**

| Name | Description |
| --- | --- |
| `TResult` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that deserialize the output. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |

**Returns:** `TResult`

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception) | The call was denied, or the message carries no result. |
| [JsonException](https://learn.microsoft.com/dotnet/api/system.text.json.jsonexception) | The output does not match `TResult`. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L2367)
