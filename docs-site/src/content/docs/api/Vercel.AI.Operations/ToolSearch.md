---
title: "ToolSearch"
description: "Creates the search tool. Maps to toolSearch in tool-search.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "ToolSearch"
  hidden: true
---

<a id="Vercel_AI_Operations_ToolSearch"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public static class ToolSearch
```


Creates the search tool. Maps to `toolSearch` in `tool-search.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/ToolSearch.cs#L50)

## Methods

<a id="Vercel_AI_Operations_ToolSearch_Create_"></a>
<a id="Vercel_AI_Operations_ToolSearch_Create_System_String_Vercel_AI_Operations_ToolSearchFunction_System_Int32_"></a>

### Create(string, ToolSearchFunction?, int)


```csharp
public static Tool Create(string name = "toolSearch", ToolSearchFunction? search = null, int maxResults = 5)
```


Searches deferred tools by name and description. The surrounding generation binds the search registry and makes matches
available on the next step. Use it directly or through code mode with `toolDiscovery: 'conversation'`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The name of the tool. In upstream it is the key in the tool set. |
| `search` | [ToolSearchFunction](/api/Vercel.AI.Operations/ToolSearchFunction/) | Searches eligible deferred tools and returns their names in ranked order. Unknown names and duplicates are ignored before the result limit applies. |
| `maxResults` | [int](https://learn.microsoft.com/dotnet/api/system.int32) | Maximum number of matching tools returned per search. Defaults to 5. |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/ToolSearch.cs#L67)
