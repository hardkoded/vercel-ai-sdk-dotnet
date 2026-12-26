---
title: "DecisionModelTextPart"
description: "A text part the model receives."
editUrl: false
prev: false
next: false
sidebar:
  label: "DecisionModelTextPart"
  hidden: true
---

<a id="Vercel_AI_Operations_DecisionModelTextPart"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class DecisionModelTextPart : DecisionModelStatePart
```


A text part the model receives.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [DecisionModelStatePart](/api/Vercel.AI.Operations/DecisionModelStatePart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/DecisionState.cs#L114)

## Constructors

<a id="Vercel_AI_Operations_DecisionModelTextPart__ctor_"></a>
<a id="Vercel_AI_Operations_DecisionModelTextPart__ctor_System_String_"></a>

### DecisionModelTextPart(string)


```csharp
public DecisionModelTextPart(string text)
```


Creates a text part.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/DecisionState.cs#L117)

## Properties

<a id="Vercel_AI_Operations_DecisionModelTextPart_ProviderOptions_"></a>
<a id="Vercel_AI_Operations_DecisionModelTextPart_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; init; }
```


Provider-specific options for this part.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/DecisionState.cs#L127)

<a id="Vercel_AI_Operations_DecisionModelTextPart_Text_"></a>
<a id="Vercel_AI_Operations_DecisionModelTextPart_Text"></a>

### Text


```csharp
public string Text { get; }
```


Text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/DecisionState.cs#L124)
