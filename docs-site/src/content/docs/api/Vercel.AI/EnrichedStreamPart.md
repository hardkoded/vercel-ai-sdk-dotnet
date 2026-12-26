---
title: "EnrichedStreamPart"
description: "A stream part with the partial output that it produces, as the element transform reads it. Maps to EnrichedStreamPart."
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


A stream part with the partial output that it produces, as the element transform reads it. Maps to `EnrichedStreamPart`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3787)

## Constructors

<a id="Vercel_AI_EnrichedStreamPart__ctor_"></a>
<a id="Vercel_AI_EnrichedStreamPart__ctor_Vercel_AI_TextStreamPart_System_Nullable_System_Text_Json_JsonElement__"></a>

### EnrichedStreamPart(TextStreamPart, JsonElement?)


```csharp
public EnrichedStreamPart(TextStreamPart part, JsonElement? partialOutput = null)
```


Creates a chunk of `part` and the partial output that it produces.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [TextStreamPart](/api/Vercel.AI/TextStreamPart/) |  |
| `partialOutput` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3792)

## Properties

<a id="Vercel_AI_EnrichedStreamPart_Part_"></a>
<a id="Vercel_AI_EnrichedStreamPart_Part"></a>

### Part


```csharp
public TextStreamPart Part { get; }
```


The stream part of the chunk. Maps to `part`.

**Value:** [TextStreamPart](/api/Vercel.AI/TextStreamPart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3799)

<a id="Vercel_AI_EnrichedStreamPart_PartialOutput_"></a>
<a id="Vercel_AI_EnrichedStreamPart_PartialOutput"></a>

### PartialOutput


```csharp
public JsonElement? PartialOutput { get; }
```


The partial output of the chunk, if any. Maps to `partialOutput`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3804)
