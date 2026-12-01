---
title: "GenerateObjectResult<T>"
description: "Result of a generateObject call."
editUrl: false
prev: false
next: false
sidebar:
  label: "GenerateObjectResult<T>"
  hidden: true
---

<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1"></a>

Namespace: [Vercel.AI.GenerateObject](/api/Vercel.AI.GenerateObject/)


```csharp
public sealed class GenerateObjectResult<T>
```


Result of a `generateObject` call.

**Type parameters**

| Name | Description |
| --- | --- |
| `T` |  |

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L718)

## Properties

<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_FinishReason_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_FinishReason"></a>

### FinishReason


```csharp
public FinishReason FinishReason { get; }
```


Finish reason.

**Value:** [FinishReason](/api/Vercel.AI.Provider/FinishReason/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L742)

<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_Object_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_Object"></a>

### Object


```csharp
public T Object { get; }
```


The generated object.

**Value:** `T`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L736)

<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_ProviderMetadata_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider-specific response metadata.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L757)

<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_Reasoning_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_Reasoning"></a>

### Reasoning


```csharp
public string? Reasoning { get; }
```


Reasoning returned by the model.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L739)

<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_Request_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_Request"></a>

### Request


```csharp
public LanguageModelRequestMetadata Request { get; }
```


Request metadata.

**Value:** [LanguageModelRequestMetadata](/api/Vercel.AI/LanguageModelRequestMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L751)

<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_Response_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_Response"></a>

### Response


```csharp
public StepResponse Response { get; }
```


Response metadata, including the raw response body.

**Value:** [StepResponse](/api/Vercel.AI/StepResponse/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L754)

<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_Usage_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_Usage"></a>

### Usage


```csharp
public LanguageModelUsage Usage { get; }
```


Token usage.

**Value:** [LanguageModelUsage](/api/Vercel.AI.Provider/LanguageModelUsage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L745)

<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_Warnings_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_Warnings"></a>

### Warnings


```csharp
public IReadOnlyList<CallWarning> Warnings { get; }
```


Provider warnings.

**Value:** [IReadOnlyList&lt;CallWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L748)

## Methods

<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_ToJsonResponse_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectResult_1_ToJsonResponse_System_Nullable_System_Int32__System_String_Vercel_AI_Util_HeaderCollection_"></a>

### ToJsonResponse(int?, string?, HeaderCollection?)


```csharp
public TextStreamResponse ToJsonResponse(int? status = null, string? statusText = null, HeaderCollection? headers = null)
```


Creates a response that contains the generated object as JSON. The `content-type` header defaults to
`application/json; charset=utf-8`. Maps to `toJsonResponse`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `status` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `statusText` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `headers` | [HeaderCollection](/api/Vercel.AI.Util/HeaderCollection/) |  |

**Returns:** [TextStreamResponse](/api/Vercel.AI.Util/TextStreamResponse/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L763)
