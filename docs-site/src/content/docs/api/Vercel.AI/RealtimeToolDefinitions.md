---
title: "RealtimeToolDefinitions"
description: "Converts a tool set into realtime session tool definitions. Maps to experimental_getRealtimeToolDefinitions."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeToolDefinitions"
  hidden: true
---

<a id="Vercel_AI_RealtimeToolDefinitions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public static class RealtimeToolDefinitions
```


Converts a tool set into realtime session tool definitions.
Maps to `experimental_getRealtimeToolDefinitions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/GetRealtimeToolDefinitions.cs#L15)

## Methods

<a id="Vercel_AI_RealtimeToolDefinitions_GetRealtimeToolDefinitions_"></a>
<a id="Vercel_AI_RealtimeToolDefinitions_GetRealtimeToolDefinitions_System_Collections_Generic_IReadOnlyDictionary_System_String_Vercel_AI_Tool__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Object__"></a>

### `GetRealtimeToolDefinitions(IReadOnlyDictionary<string, Tool>, IReadOnlyDictionary<string, object?>?)`


```csharp
public static IReadOnlyList<RealtimeModelV4ToolDefinition> GetRealtimeToolDefinitions(IReadOnlyDictionary<string, Tool> tools, IReadOnlyDictionary<string, object?>? toolsContext = null)
```


The function tool definitions of `tools`, in entry order.
Provider-defined tools are skipped. A tool's description comes from its
[DescriptionFactory](/api/Vercel.AI/Tool/#Vercel_AI_Tool_DescriptionFactory) when set, resolved with its entry in
`toolsContext`, else from [Description](/api/Vercel.AI/Tool/#Vercel_AI_Tool_Description).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tools` | [IReadOnlyDictionary&lt;string, Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `toolsContext` | [IReadOnlyDictionary&lt;string, object&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

**Returns:** [IReadOnlyList&lt;RealtimeModelV4ToolDefinition&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/GetRealtimeToolDefinitions.cs#L25)
