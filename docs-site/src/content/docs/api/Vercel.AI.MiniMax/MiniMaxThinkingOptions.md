---
title: "MiniMaxThinkingOptions"
description: "Thinking mode of Thinking. Maps to the thinking object of MiniMaxLanguageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "MiniMaxThinkingOptions"
  hidden: true
---

<a id="Vercel_AI_MiniMax_MiniMaxThinkingOptions"></a>

Namespace: [Vercel.AI.MiniMax](/api/Vercel.AI.MiniMax/)


```csharp
public sealed class MiniMaxThinkingOptions
```


Thinking mode of [Thinking](/api/Vercel.AI.MiniMax/MiniMaxLanguageModelOptions/#Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_Thinking). Maps to the `thinking` object of `MiniMaxLanguageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L12)

## Properties

<a id="Vercel_AI_MiniMax_MiniMaxThinkingOptions_MiniMaxThinkingTypes_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxThinkingOptions_MiniMaxThinkingTypes"></a>

### MiniMaxThinkingTypes


```csharp
public static IReadOnlyList<string> MiniMaxThinkingTypes { get; }
```


Thinking types accepted by [Type](#Vercel_AI_MiniMax_MiniMaxThinkingOptions_Type).

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L15)

<a id="Vercel_AI_MiniMax_MiniMaxThinkingOptions_Type_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxThinkingOptions_Type"></a>

### Type


```csharp
public string? Type { get; set; }
```


`adaptive` or `disabled`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L19)
