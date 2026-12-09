---
title: "ToolResultMapping"
description: "Transforms tool results in a message list. Maps to map-tool-results.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "ToolResultMapping"
  hidden: true
---

<a id="Vercel_AI_Compaction_ToolResultMapping"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public static class ToolResultMapping
```


Transforms tool results in a message list. Maps to `map-tool-results.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/MapToolResults.cs#L57)

## Methods

<a id="Vercel_AI_Compaction_ToolResultMapping_MapToolResults_"></a>
<a id="Vercel_AI_Compaction_ToolResultMapping_MapToolResults_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ModelMessage__System_Func_Vercel_AI_Compaction_MapToolResultContext_Vercel_AI_Provider_ToolModelMessage__"></a>

### `MapToolResults(IReadOnlyList<ModelMessage>, Func<MapToolResultContext, ToolModelMessage?>)`


```csharp
public static IReadOnlyList<ModelMessage> MapToolResults(IReadOnlyList<ModelMessage> messages, Func<MapToolResultContext, ToolModelMessage?> transform)
```


Transforms `tool-result` outputs in `messages` without deleting tool exchanges. Useful for truncating oversized outputs or
swapping them for external storage references. Returning null from `transform` leaves that part untouched. A replacement is a
[ToolModelMessage](/api/Vercel.AI.Provider/ToolModelMessage/) that carries the new output, for example `new ToolModelMessage(id, name, "text", false, "text")`.
Messages with no modified parts are returned by their original reference. Maps to `mapToolResults`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `messages` | [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `transform` | [Func&lt;MapToolResultContext, ToolModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

**Returns:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/MapToolResults.cs#L65)
