---
title: "BatchUsage"
description: "Usage returned to batch callers."
editUrl: false
prev: false
next: false
sidebar:
  label: "BatchUsage"
  hidden: true
---

<a id="Vercel_AI_Operations_BatchUsage"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class BatchUsage
```


Usage returned to batch callers.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L285)

## Constructors

<a id="Vercel_AI_Operations_BatchUsage__ctor_"></a>
<a id="Vercel_AI_Operations_BatchUsage__ctor_System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Text_Json_JsonElement__"></a>

### BatchUsage(double?, double?, double?, double?, double?, double?, double?, double?, JsonElement?)


```csharp
public BatchUsage(double? inputTokens, double? noCacheTokens, double? cacheReadTokens, double? cacheWriteTokens, double? outputTokens, double? textTokens, double? reasoningTokens, double? totalTokens, JsonElement? raw)
```


Creates caller usage.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `inputTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `noCacheTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `cacheReadTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `cacheWriteTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `outputTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `textTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `reasoningTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `totalTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `raw` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L288)

## Properties

<a id="Vercel_AI_Operations_BatchUsage_CacheReadTokens_"></a>
<a id="Vercel_AI_Operations_BatchUsage_CacheReadTokens"></a>

### CacheReadTokens


```csharp
public double? CacheReadTokens { get; }
```


Cache-read tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L318)

<a id="Vercel_AI_Operations_BatchUsage_CacheWriteTokens_"></a>
<a id="Vercel_AI_Operations_BatchUsage_CacheWriteTokens"></a>

### CacheWriteTokens


```csharp
public double? CacheWriteTokens { get; }
```


Cache-write tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L321)

<a id="Vercel_AI_Operations_BatchUsage_InputTokens_"></a>
<a id="Vercel_AI_Operations_BatchUsage_InputTokens"></a>

### InputTokens


```csharp
public double? InputTokens { get; }
```


Input tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L312)

<a id="Vercel_AI_Operations_BatchUsage_NoCacheTokens_"></a>
<a id="Vercel_AI_Operations_BatchUsage_NoCacheTokens"></a>

### NoCacheTokens


```csharp
public double? NoCacheTokens { get; }
```


Uncached input tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L315)

<a id="Vercel_AI_Operations_BatchUsage_OutputTokens_"></a>
<a id="Vercel_AI_Operations_BatchUsage_OutputTokens"></a>

### OutputTokens


```csharp
public double? OutputTokens { get; }
```


Output tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L324)

<a id="Vercel_AI_Operations_BatchUsage_Raw_"></a>
<a id="Vercel_AI_Operations_BatchUsage_Raw"></a>

### Raw


```csharp
public JsonElement? Raw { get; }
```


Raw usage.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L336)

<a id="Vercel_AI_Operations_BatchUsage_ReasoningTokens_"></a>
<a id="Vercel_AI_Operations_BatchUsage_ReasoningTokens"></a>

### ReasoningTokens


```csharp
public double? ReasoningTokens { get; }
```


Reasoning tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L330)

<a id="Vercel_AI_Operations_BatchUsage_TextTokens_"></a>
<a id="Vercel_AI_Operations_BatchUsage_TextTokens"></a>

### TextTokens


```csharp
public double? TextTokens { get; }
```


Text tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L327)

<a id="Vercel_AI_Operations_BatchUsage_TotalTokens_"></a>
<a id="Vercel_AI_Operations_BatchUsage_TotalTokens"></a>

### TotalTokens


```csharp
public double? TotalTokens { get; }
```


Input plus output when both totals are known.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L333)

## Methods

<a id="Vercel_AI_Operations_BatchUsage_FromModel_"></a>
<a id="Vercel_AI_Operations_BatchUsage_FromModel_Vercel_AI_Operations_BatchModelUsage_"></a>

### FromModel(BatchModelUsage)


```csharp
public static BatchUsage FromModel(BatchModelUsage usage)
```


Maps provider usage the way `asLanguageModelUsage` does.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `usage` | [BatchModelUsage](/api/Vercel.AI.Operations/BatchModelUsage/) |  |

**Returns:** [BatchUsage](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L339)
