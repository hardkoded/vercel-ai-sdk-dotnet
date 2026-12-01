---
title: "PreparedToolCallerTools"
description: "The tools of one step, split by who sees them. Maps to the result of prepareToolsForToolCallers."
editUrl: false
prev: false
next: false
sidebar:
  label: "PreparedToolCallerTools"
  hidden: true
---

<a id="Vercel_AI_GenerateText_PreparedToolCallerTools"></a>

Namespace: [Vercel.AI.GenerateText](/api/Vercel.AI.GenerateText/)


```csharp
public sealed class PreparedToolCallerTools
```


The tools of one step, split by who sees them. Maps to the result of `prepareToolsForToolCallers`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ToolCallerConfiguration.cs#L12)

## Constructors

<a id="Vercel_AI_GenerateText_PreparedToolCallerTools__ctor_"></a>
<a id="Vercel_AI_GenerateText_PreparedToolCallerTools__ctor_System_Collections_Generic_IReadOnlyList_Vercel_AI_Tool__System_Collections_Generic_IReadOnlyList_Vercel_AI_Tool__System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_UserModelMessage__"></a>

### `PreparedToolCallerTools(IReadOnlyList<Tool>?, IReadOnlyList<Tool>?, IReadOnlyList<UserModelMessage>)`


```csharp
public PreparedToolCallerTools(IReadOnlyList<Tool>? executionTools, IReadOnlyList<Tool>? modelTools, IReadOnlyList<UserModelMessage> toolCallerMessages)
```


Creates the result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `executionTools` | [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `modelTools` | [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `toolCallerMessages` | [IReadOnlyList&lt;UserModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ToolCallerConfiguration.cs#L15)

## Properties

<a id="Vercel_AI_GenerateText_PreparedToolCallerTools_ExecutionTools_"></a>
<a id="Vercel_AI_GenerateText_PreparedToolCallerTools_ExecutionTools"></a>

### ExecutionTools


```csharp
public IReadOnlyList<Tool>? ExecutionTools { get; }
```


Tools available to the runtime for execution. Maps to `executionTools`.

**Value:** [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ToolCallerConfiguration.cs#L27)

<a id="Vercel_AI_GenerateText_PreparedToolCallerTools_ModelTools_"></a>
<a id="Vercel_AI_GenerateText_PreparedToolCallerTools_ModelTools"></a>

### ModelTools


```csharp
public IReadOnlyList<Tool>? ModelTools { get; }
```


Tools exposed directly to the model. Maps to `modelTools`.

**Value:** [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ToolCallerConfiguration.cs#L30)

<a id="Vercel_AI_GenerateText_PreparedToolCallerTools_ToolCallerMessages_"></a>
<a id="Vercel_AI_GenerateText_PreparedToolCallerTools_ToolCallerMessages"></a>

### ToolCallerMessages


```csharp
public IReadOnlyList<UserModelMessage> ToolCallerMessages { get; }
```


User messages that describe the tools a caller can reach. Maps to `toolCallerMessages`.

**Value:** [IReadOnlyList&lt;UserModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ToolCallerConfiguration.cs#L33)
