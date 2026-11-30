---
title: "ToolCallerUtils"
description: "Marks a tool as a tool caller. Maps to toolCaller and getToolCaller of tool-caller.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "ToolCallerUtils"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_ToolCallerUtils"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public static class ToolCallerUtils
```


Marks a tool as a tool caller. Maps to `toolCaller` and `getToolCaller` of `tool-caller.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L63)

## Methods

<a id="Vercel_AI_ProviderUtils_ToolCallerUtils_GetToolCaller_"></a>
<a id="Vercel_AI_ProviderUtils_ToolCallerUtils_GetToolCaller_Vercel_AI_Tool_"></a>

### GetToolCaller(Tool?)


```csharp
public static ToolCallerDefinition? GetToolCaller(Tool? tool)
```


Returns the caller definition of a tool, or null. Maps to `getToolCaller` (`experimental_getToolCaller`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tool` | [Tool](/api/Vercel.AI/Tool/) |  |

**Returns:** [ToolCallerDefinition](/api/Vercel.AI.ProviderUtils/ToolCallerDefinition/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L75)

<a id="Vercel_AI_ProviderUtils_ToolCallerUtils_ToolCaller_"></a>
<a id="Vercel_AI_ProviderUtils_ToolCallerUtils_ToolCaller_Vercel_AI_Tool_Vercel_AI_ProviderUtils_ToolCallerDefinition_"></a>

### ToolCaller(Tool, ToolCallerDefinition)


```csharp
public static Tool ToolCaller(Tool tool, ToolCallerDefinition definition)
```


Returns a copy of the tool that carries the caller definition. Maps to `toolCaller` (`experimental_toolCaller`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tool` | [Tool](/api/Vercel.AI/Tool/) |  |
| `definition` | [ToolCallerDefinition](/api/Vercel.AI.ProviderUtils/ToolCallerDefinition/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L66)
