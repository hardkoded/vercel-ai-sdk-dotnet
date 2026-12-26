---
title: "MapToolResultContext"
description: "Context passed to the MapToolResults(IReadOnlyList<ModelMessage>, Func<MapToolResultContext, ToolModelMessage>) transform callback for each tool-result part...."
editUrl: false
prev: false
next: false
sidebar:
  label: "MapToolResultContext"
  hidden: true
---

<a id="Vercel_AI_Compaction_MapToolResultContext"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed class MapToolResultContext
```


Context passed to the [MapToolResults(IReadOnlyList&lt;ModelMessage&gt;, Func&lt;MapToolResultContext, ToolModelMessage&gt;)](/api/Vercel.AI.Compaction/ToolResultMapping/#Vercel_AI_Compaction_ToolResultMapping_MapToolResults_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ModelMessage__System_Func_Vercel_AI_Compaction_MapToolResultContext_Vercel_AI_Provider_ToolModelMessage__) transform callback for each `tool-result` part. Maps to `MapToolResultContext`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/MapToolResults.cs#L10)

## Properties

<a id="Vercel_AI_Compaction_MapToolResultContext_ExchangesFromEnd_"></a>
<a id="Vercel_AI_Compaction_MapToolResultContext_ExchangesFromEnd"></a>

### ExchangesFromEnd


```csharp
public int ExchangesFromEnd { get; }
```


Distance from the most recent exchange that contains a `tool-result`:
0 for the latest tool-result exchange, 1 for the one before it, and so on.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/MapToolResults.cs#L53)

<a id="Vercel_AI_Compaction_MapToolResultContext_MessageIndex_"></a>
<a id="Vercel_AI_Compaction_MapToolResultContext_MessageIndex"></a>

### MessageIndex


```csharp
public int MessageIndex { get; }
```


Index of the message in the input `messages` list.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/MapToolResults.cs#L44)

<a id="Vercel_AI_Compaction_MapToolResultContext_Output_"></a>
<a id="Vercel_AI_Compaction_MapToolResultContext_Output"></a>

### Output


```csharp
public ToolModelMessage Output { get; }
```


The current tool result output. Read [OutputType](/api/Vercel.AI.Provider/ToolModelMessage/#Vercel_AI_Provider_ToolModelMessage_OutputType), [OutputJson](/api/Vercel.AI.Provider/ToolModelMessage/#Vercel_AI_Provider_ToolModelMessage_OutputJson), and [OutputContent](/api/Vercel.AI.Provider/ToolModelMessage/#Vercel_AI_Provider_ToolModelMessage_OutputContent).

**Value:** [ToolModelMessage](/api/Vercel.AI.Provider/ToolModelMessage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/MapToolResults.cs#L38)

<a id="Vercel_AI_Compaction_MapToolResultContext_PartIndex_"></a>
<a id="Vercel_AI_Compaction_MapToolResultContext_PartIndex"></a>

### PartIndex


```csharp
public int PartIndex { get; }
```


Index of the part inside the message content.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/MapToolResults.cs#L47)

<a id="Vercel_AI_Compaction_MapToolResultContext_Role_"></a>
<a id="Vercel_AI_Compaction_MapToolResultContext_Role"></a>

### Role


```csharp
public string Role { get; }
```


Whether the `tool-result` lives in a client `tool` message or a provider-executed `assistant` message.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/MapToolResults.cs#L41)

<a id="Vercel_AI_Compaction_MapToolResultContext_ToolCallId_"></a>
<a id="Vercel_AI_Compaction_MapToolResultContext_ToolCallId"></a>

### ToolCallId


```csharp
public string ToolCallId { get; }
```


The tool call ID from the `tool-result` part.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/MapToolResults.cs#L35)

<a id="Vercel_AI_Compaction_MapToolResultContext_ToolName_"></a>
<a id="Vercel_AI_Compaction_MapToolResultContext_ToolName"></a>

### ToolName


```csharp
public string ToolName { get; }
```


The tool name from the `tool-result` part.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/MapToolResults.cs#L32)
