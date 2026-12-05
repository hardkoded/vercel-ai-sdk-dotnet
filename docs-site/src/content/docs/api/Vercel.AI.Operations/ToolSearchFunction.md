---
title: "ToolSearchFunction"
description: "Searches the eligible deferred tools and returns their names in ranked order. Maps to ToolSearchFunction."
editUrl: false
prev: false
next: false
sidebar:
  label: "ToolSearchFunction"
  hidden: true
---

<a id="Vercel_AI_Operations_ToolSearchFunction"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public delegate Task<IReadOnlyList<string>> ToolSearchFunction(ToolSearchOptions options, CancellationToken cancellationToken)
```


Searches the eligible deferred tools and returns their names in ranked order. Maps to `ToolSearchFunction`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ToolSearchOptions](/api/Vercel.AI.Operations/ToolSearchOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IReadOnlyList&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/ToolSearch.cs#L44)
