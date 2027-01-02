---
title: "BatchModelUsage"
description: "Provider token usage before it is reshaped."
editUrl: false
prev: false
next: false
sidebar:
  label: "BatchModelUsage"
  hidden: true
---

<a id="Vercel_AI_Operations_BatchModelUsage"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class BatchModelUsage
```


Provider token usage before it is reshaped.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L235)

## Constructors

<a id="Vercel_AI_Operations_BatchModelUsage__ctor_"></a>
<a id="Vercel_AI_Operations_BatchModelUsage__ctor_System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Text_Json_JsonElement__"></a>

### BatchModelUsage(double?, double?, double?, double?, double?, double?, double?, JsonElement?)


```csharp
public BatchModelUsage(double? inputTotal = null, double? noCache = null, double? cacheRead = null, double? cacheWrite = null, double? outputTotal = null, double? text = null, double? reasoning = null, JsonElement? raw = null)
```


Creates provider usage.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `inputTotal` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `noCache` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `cacheRead` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `cacheWrite` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `outputTotal` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `text` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `reasoning` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `raw` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L238)

## Properties

<a id="Vercel_AI_Operations_BatchModelUsage_CacheRead_"></a>
<a id="Vercel_AI_Operations_BatchModelUsage_CacheRead"></a>

### CacheRead


```csharp
public double? CacheRead { get; }
```


Cache-read tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L266)

<a id="Vercel_AI_Operations_BatchModelUsage_CacheWrite_"></a>
<a id="Vercel_AI_Operations_BatchModelUsage_CacheWrite"></a>

### CacheWrite


```csharp
public double? CacheWrite { get; }
```


Cache-write tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L269)

<a id="Vercel_AI_Operations_BatchModelUsage_InputTotal_"></a>
<a id="Vercel_AI_Operations_BatchModelUsage_InputTotal"></a>

### InputTotal


```csharp
public double? InputTotal { get; }
```


Input total.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L260)

<a id="Vercel_AI_Operations_BatchModelUsage_NoCache_"></a>
<a id="Vercel_AI_Operations_BatchModelUsage_NoCache"></a>

### NoCache


```csharp
public double? NoCache { get; }
```


Uncached input tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L263)

<a id="Vercel_AI_Operations_BatchModelUsage_OutputTotal_"></a>
<a id="Vercel_AI_Operations_BatchModelUsage_OutputTotal"></a>

### OutputTotal


```csharp
public double? OutputTotal { get; }
```


Output total.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L272)

<a id="Vercel_AI_Operations_BatchModelUsage_Raw_"></a>
<a id="Vercel_AI_Operations_BatchModelUsage_Raw"></a>

### Raw


```csharp
public JsonElement? Raw { get; }
```


Raw usage.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L281)

<a id="Vercel_AI_Operations_BatchModelUsage_Reasoning_"></a>
<a id="Vercel_AI_Operations_BatchModelUsage_Reasoning"></a>

### Reasoning


```csharp
public double? Reasoning { get; }
```


Reasoning tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L278)

<a id="Vercel_AI_Operations_BatchModelUsage_Text_"></a>
<a id="Vercel_AI_Operations_BatchModelUsage_Text"></a>

### Text


```csharp
public double? Text { get; }
```


Text tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L275)
