---
title: "DecisionTextPart"
description: "A text part of decision state."
editUrl: false
prev: false
next: false
sidebar:
  label: "DecisionTextPart"
  hidden: true
---

<a id="Vercel_AI_Operations_DecisionTextPart"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class DecisionTextPart : DecisionStatePart
```


A text part of decision state.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [DecisionStatePart](/api/Vercel.AI.Operations/DecisionStatePart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/DecisionState.cs#L26)

## Constructors

<a id="Vercel_AI_Operations_DecisionTextPart__ctor_"></a>
<a id="Vercel_AI_Operations_DecisionTextPart__ctor_System_String_"></a>

### DecisionTextPart(string)


```csharp
public DecisionTextPart(string text)
```


Creates a text part.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/DecisionState.cs#L29)

## Properties

<a id="Vercel_AI_Operations_DecisionTextPart_ProviderOptions_"></a>
<a id="Vercel_AI_Operations_DecisionTextPart_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; init; }
```


Provider-specific options for this part.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/DecisionState.cs#L39)

<a id="Vercel_AI_Operations_DecisionTextPart_Text_"></a>
<a id="Vercel_AI_Operations_DecisionTextPart_Text"></a>

### Text


```csharp
public string Text { get; }
```


Text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/DecisionState.cs#L36)
