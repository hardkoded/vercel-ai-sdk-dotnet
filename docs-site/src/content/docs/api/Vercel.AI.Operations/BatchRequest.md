---
title: "BatchRequest"
description: "One request in a batch, discriminated by Type. Maps to BatchRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "BatchRequest"
  hidden: true
---

<a id="Vercel_AI_Operations_BatchRequest"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public class BatchRequest
```


One request in a batch, discriminated by [Type](#Vercel_AI_Operations_BatchRequest_Type). Maps to `BatchRequest`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [ImageBatchRequest](/api/Vercel.AI.Operations/ImageBatchRequest/), [TextBatchRequest](/api/Vercel.AI.Operations/TextBatchRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L16)

## Constructors

<a id="Vercel_AI_Operations_BatchRequest__ctor_"></a>
<a id="Vercel_AI_Operations_BatchRequest__ctor_System_String_System_String_System_String_"></a>

### BatchRequest(string, string, string)


```csharp
public BatchRequest(string id, string type, string model)
```


Creates a request.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `id` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L19)

## Properties

<a id="Vercel_AI_Operations_BatchRequest_AspectRatio_"></a>
<a id="Vercel_AI_Operations_BatchRequest_AspectRatio"></a>

### AspectRatio


```csharp
public string? AspectRatio { get; set; }
```


Image aspect ratio.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L57)

<a id="Vercel_AI_Operations_BatchRequest_FrequencyPenalty_"></a>
<a id="Vercel_AI_Operations_BatchRequest_FrequencyPenalty"></a>

### FrequencyPenalty


```csharp
public double? FrequencyPenalty { get; set; }
```


Frequency penalty.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L81)

<a id="Vercel_AI_Operations_BatchRequest_Id_"></a>
<a id="Vercel_AI_Operations_BatchRequest_Id"></a>

### Id


```csharp
public string Id { get; }
```


Caller request id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L27)

<a id="Vercel_AI_Operations_BatchRequest_ImagePrompt_"></a>
<a id="Vercel_AI_Operations_BatchRequest_ImagePrompt"></a>

### ImagePrompt


```csharp
public ImagePrompt? ImagePrompt { get; set; }
```


Image prompt.

**Value:** [ImagePrompt](/api/Vercel.AI.Operations/ImagePrompt/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L48)

<a id="Vercel_AI_Operations_BatchRequest_Instructions_"></a>
<a id="Vercel_AI_Operations_BatchRequest_Instructions"></a>

### Instructions


```csharp
public Instructions? Instructions { get; set; }
```


Instructions of a text request. They win over [System](#Vercel_AI_Operations_BatchRequest_System).

**Value:** [Instructions](/api/Vercel.AI.Prompt/Instructions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L42)

<a id="Vercel_AI_Operations_BatchRequest_MaxOutputTokens_"></a>
<a id="Vercel_AI_Operations_BatchRequest_MaxOutputTokens"></a>

### MaxOutputTokens


```csharp
public int? MaxOutputTokens { get; set; }
```


Maximum output tokens.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L66)

<a id="Vercel_AI_Operations_BatchRequest_Messages_"></a>
<a id="Vercel_AI_Operations_BatchRequest_Messages"></a>

### Messages


```csharp
public IReadOnlyList<ModelMessage>? Messages { get; set; }
```


Prompt messages. File parts with URLs the batch API supports stay URLs, the rest are downloaded.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L39)

<a id="Vercel_AI_Operations_BatchRequest_Model_"></a>
<a id="Vercel_AI_Operations_BatchRequest_Model"></a>

### Model


```csharp
public string Model { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L33)

<a id="Vercel_AI_Operations_BatchRequest_N_"></a>
<a id="Vercel_AI_Operations_BatchRequest_N"></a>

### N


```csharp
public int? N { get; set; }
```


Image count.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L51)

<a id="Vercel_AI_Operations_BatchRequest_PresencePenalty_"></a>
<a id="Vercel_AI_Operations_BatchRequest_PresencePenalty"></a>

### PresencePenalty


```csharp
public double? PresencePenalty { get; set; }
```


Presence penalty.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L78)

<a id="Vercel_AI_Operations_BatchRequest_Prompt_"></a>
<a id="Vercel_AI_Operations_BatchRequest_Prompt"></a>

### Prompt


```csharp
public string? Prompt { get; set; }
```


Text prompt. Cannot be combined with [Messages](#Vercel_AI_Operations_BatchRequest_Messages) on a text request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L36)

<a id="Vercel_AI_Operations_BatchRequest_ProviderOptions_"></a>
<a id="Vercel_AI_Operations_BatchRequest_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }
```


Per-request provider options.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L63)

<a id="Vercel_AI_Operations_BatchRequest_Reasoning_"></a>
<a id="Vercel_AI_Operations_BatchRequest_Reasoning"></a>

### Reasoning


```csharp
public string? Reasoning { get; set; }
```


Reasoning effort.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L87)

<a id="Vercel_AI_Operations_BatchRequest_Seed_"></a>
<a id="Vercel_AI_Operations_BatchRequest_Seed"></a>

### Seed


```csharp
public int? Seed { get; set; }
```


Seed.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L60)

<a id="Vercel_AI_Operations_BatchRequest_Size_"></a>
<a id="Vercel_AI_Operations_BatchRequest_Size"></a>

### Size


```csharp
public string? Size { get; set; }
```


Image size.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L54)

<a id="Vercel_AI_Operations_BatchRequest_StopSequences_"></a>
<a id="Vercel_AI_Operations_BatchRequest_StopSequences"></a>

### StopSequences


```csharp
public IReadOnlyList<string>? StopSequences { get; set; }
```


Stop sequences.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L84)

<a id="Vercel_AI_Operations_BatchRequest_System_"></a>
<a id="Vercel_AI_Operations_BatchRequest_System"></a>

### System


```csharp
public string? System { get; set; }
```


Legacy system string of a text request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L45)

<a id="Vercel_AI_Operations_BatchRequest_Temperature_"></a>
<a id="Vercel_AI_Operations_BatchRequest_Temperature"></a>

### Temperature


```csharp
public double? Temperature { get; set; }
```


Temperature.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L69)

<a id="Vercel_AI_Operations_BatchRequest_ToolChoice_"></a>
<a id="Vercel_AI_Operations_BatchRequest_ToolChoice"></a>

### ToolChoice


```csharp
public string? ToolChoice { get; set; }
```


Tool choice such as `required`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L96)

<a id="Vercel_AI_Operations_BatchRequest_ToolOrder_"></a>
<a id="Vercel_AI_Operations_BatchRequest_ToolOrder"></a>

### ToolOrder


```csharp
public IReadOnlyList<string>? ToolOrder { get; set; }
```


Controls the order in which tools are sent to the provider. See [ToolOrder](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolOrder). Maps to `toolOrder`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L93)

<a id="Vercel_AI_Operations_BatchRequest_Tools_"></a>
<a id="Vercel_AI_Operations_BatchRequest_Tools"></a>

### Tools


```csharp
public IReadOnlyList<Tool>? Tools { get; set; }
```


Tools. Their definitions are forwarded and they are not executed. Maps to `tools`.

**Value:** [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L90)

<a id="Vercel_AI_Operations_BatchRequest_TopK_"></a>
<a id="Vercel_AI_Operations_BatchRequest_TopK"></a>

### TopK


```csharp
public double? TopK { get; set; }
```


Top-k.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L75)

<a id="Vercel_AI_Operations_BatchRequest_TopP_"></a>
<a id="Vercel_AI_Operations_BatchRequest_TopP"></a>

### TopP


```csharp
public double? TopP { get; set; }
```


Top-p.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L72)

<a id="Vercel_AI_Operations_BatchRequest_Type_"></a>
<a id="Vercel_AI_Operations_BatchRequest_Type"></a>

### Type


```csharp
public string Type { get; }
```


`text`, `image`, or an unsupported type.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L30)
