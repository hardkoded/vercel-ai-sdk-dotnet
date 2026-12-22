---
title: "AnthropicContainerOptions"
description: "The code execution container of a request. Maps to the container option of AnthropicLanguageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicContainerOptions"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicContainerOptions"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicContainerOptions
```


The code execution container of a request. Maps to the `container` option of `AnthropicLanguageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L379)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicContainerOptions_Id_"></a>
<a id="Vercel_AI_Anthropic_AnthropicContainerOptions_Id"></a>

### Id


```csharp
public string? Id { get; set; }
```


The id of an existing container to reuse.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L382)

<a id="Vercel_AI_Anthropic_AnthropicContainerOptions_Skills_"></a>
<a id="Vercel_AI_Anthropic_AnthropicContainerOptions_Skills"></a>

### Skills


```csharp
public IReadOnlyList<AnthropicContainerSkill>? Skills { get; set; }
```


The Agent Skills to load. They require the code execution tool.

**Value:** [IReadOnlyList&lt;AnthropicContainerSkill&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L385)
