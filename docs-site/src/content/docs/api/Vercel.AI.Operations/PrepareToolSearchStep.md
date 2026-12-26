---
title: "PrepareToolSearchStep"
description: "Prepares the tools of a step. Maps to the function that createToolSearchState returns."
editUrl: false
prev: false
next: false
sidebar:
  label: "PrepareToolSearchStep"
  hidden: true
---

<a id="Vercel_AI_Operations_PrepareToolSearchStep"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public delegate IReadOnlyList<Tool>? PrepareToolSearchStep(IReadOnlyList<Tool>? activeTools, IReadOnlyDictionary<string, JsonElement>? toolsContext = null, ISandboxSession? experimentalSandbox = null, IReadOnlyList<ModelMessage>? messages = null)
```


Prepares the tools of a step. Maps to the function that `createToolSearchState` returns.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `activeTools` | [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `toolsContext` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `experimentalSandbox` | [ISandboxSession](/api/Vercel.AI.ProviderUtils/ISandboxSession/) |  |
| `messages` | [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/PrepareToolSearch.cs#L14)
