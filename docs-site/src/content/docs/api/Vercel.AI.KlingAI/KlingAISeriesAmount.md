---
title: "KlingAISeriesAmount"
description: "The size of an image series. Maps to seriesAmount: an integer from 2 to 10, or auto."
editUrl: false
prev: false
next: false
sidebar:
  label: "KlingAISeriesAmount"
  hidden: true
---

<a id="Vercel_AI_KlingAI_KlingAISeriesAmount"></a>

Namespace: [Vercel.AI.KlingAI](/api/Vercel.AI.KlingAI/)


```csharp
public sealed class KlingAISeriesAmount
```


The size of an image series. Maps to `seriesAmount`: an integer from 2 to 10, or `auto`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L68)

## Properties

<a id="Vercel_AI_KlingAI_KlingAISeriesAmount_Auto_"></a>
<a id="Vercel_AI_KlingAI_KlingAISeriesAmount_Auto"></a>

### Auto


```csharp
public static KlingAISeriesAmount Auto { get; }
```


Lets the model choose the number of images.

**Value:** [KlingAISeriesAmount](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L76)

<a id="Vercel_AI_KlingAI_KlingAISeriesAmount_Count_"></a>
<a id="Vercel_AI_KlingAI_KlingAISeriesAmount_Count"></a>

### Count


```csharp
public int? Count { get; }
```


The number of images, from 2 to 10. Null for [Auto](#Vercel_AI_KlingAI_KlingAISeriesAmount_Auto).

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L79)

## Methods

<a id="Vercel_AI_KlingAI_KlingAISeriesAmount_Of_"></a>
<a id="Vercel_AI_KlingAI_KlingAISeriesAmount_Of_System_Int32_"></a>

### Of(int)


```csharp
public static KlingAISeriesAmount Of(int count)
```


A series of `count` images, from 2 to 10.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `count` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |

**Returns:** [KlingAISeriesAmount](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L82)

## Operators

<a id="Vercel_AI_KlingAI_KlingAISeriesAmount_op_Implicit_"></a>
<a id="Vercel_AI_KlingAI_KlingAISeriesAmount_op_Implicit_System_Int32__Vercel_AI_KlingAI_KlingAISeriesAmount"></a>

### implicit operator KlingAISeriesAmount(int)


```csharp
public static implicit operator KlingAISeriesAmount(int count)
```


A series of `count` images.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `count` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |

**Returns:** [KlingAISeriesAmount](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L85)
