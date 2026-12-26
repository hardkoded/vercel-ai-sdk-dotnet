---
title: "OpenAIToolSearchOutput"
description: "The output of the tool search tool, what the application sends back."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIToolSearchOutput"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIToolSearchOutput"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIToolSearchOutput
```


The output of the tool search tool, what the application sends back.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L243)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIToolSearchOutput_Tools_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchOutput_Tools"></a>

### Tools


```csharp
public IReadOnlyList<JsonObject> Tools { get; set; }
```


The tools to load, each a JSON object whose members depend on its `type`.

**Value:** [IReadOnlyList&lt;JsonObject&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L246)
