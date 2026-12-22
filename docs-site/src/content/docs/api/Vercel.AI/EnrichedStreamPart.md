---
title: "EnrichedStreamPart"
description: "A text delta with the partial output that it produces, as the element transform reads it. Maps to EnrichedStreamPart."
editUrl: false
prev: false
next: false
sidebar:
  label: "EnrichedStreamPart"
  hidden: true
---

<a id="Vercel_AI_EnrichedStreamPart"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public readonly struct EnrichedStreamPart
```


A text delta with the partial output that it produces, as the element transform reads it. Maps to `EnrichedStreamPart`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3634)

## Constructors

<a id="Vercel_AI_EnrichedStreamPart__ctor_"></a>
<a id="Vercel_AI_EnrichedStreamPart__ctor_System_Text_Json_JsonElement_"></a>

### EnrichedStreamPart(JsonElement)


```csharp
public EnrichedStreamPart(JsonElement partialOutput)
```


Creates a chunk that carries `partialOutput`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `partialOutput` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3646)

## Properties

<a id="Vercel_AI_EnrichedStreamPart_PartialOutput_"></a>
<a id="Vercel_AI_EnrichedStreamPart_PartialOutput"></a>

### PartialOutput


```csharp
public JsonElement? PartialOutput { get; }
```


The partial output of the chunk, if any. Maps to `partialOutput`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3655)
