---
title: "ToolCallerConfiguration"
description: "Routes tools through tool callers. Maps to tool-caller-configuration.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "ToolCallerConfiguration"
  hidden: true
---

<a id="Vercel_AI_GenerateText_ToolCallerConfiguration"></a>

Namespace: [Vercel.AI.GenerateText](/api/Vercel.AI.GenerateText/)


```csharp
public static class ToolCallerConfiguration
```


Routes tools through tool callers. Maps to `tool-caller-configuration.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ToolCallerConfiguration.cs#L37)

## Fields

<a id="Vercel_AI_GenerateText_ToolCallerConfiguration_DirectToolCall"></a>

### DirectToolCall


```csharp
public const string DirectToolCall = "AI_SDK_DIRECT_TOOL_CALL"
```


Lets the model call the tool directly. Maps to `DIRECT_TOOL_CALL`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ToolCallerConfiguration.cs#L40)

## Methods

<a id="Vercel_AI_GenerateText_ToolCallerConfiguration_AppendToolCallerMessages_"></a>
<a id="Vercel_AI_GenerateText_ToolCallerConfiguration_AppendToolCallerMessages_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ModelMessage__System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_UserModelMessage__"></a>

### `AppendToolCallerMessages(IReadOnlyList<ModelMessage>, IReadOnlyList<UserModelMessage>)`


```csharp
public static IReadOnlyList<ModelMessage> AppendToolCallerMessages(IReadOnlyList<ModelMessage> messages, IReadOnlyList<UserModelMessage> toolCallerMessages)
```


Adds the caller messages that the conversation has not announced yet. Maps to `appendToolCallerMessages`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `messages` | [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `toolCallerMessages` | [IReadOnlyList&lt;UserModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ToolCallerConfiguration.cs#L212)

<a id="Vercel_AI_GenerateText_ToolCallerConfiguration_PrepareToolsForToolCallers_"></a>
<a id="Vercel_AI_GenerateText_ToolCallerConfiguration_PrepareToolsForToolCallers_System_Collections_Generic_IReadOnlyList_Vercel_AI_Tool__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Collections_Generic_IReadOnlyList_System_String___"></a>

### `PrepareToolsForToolCallers(IReadOnlyList<Tool>?, IReadOnlyDictionary<string, IReadOnlyList<string>>?)`


```csharp
public static PreparedToolCallerTools PrepareToolsForToolCallers(IReadOnlyList<Tool>? tools, IReadOnlyDictionary<string, IReadOnlyList<string>>? toolCallers)
```


Splits the tools of a step into the ones the runtime can execute and the ones the model sees, and binds local callers.
Maps to `prepareToolsForToolCallers`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tools` | [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `toolCallers` | [IReadOnlyDictionary&lt;string, IReadOnlyList&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

**Returns:** [PreparedToolCallerTools](/api/Vercel.AI.GenerateText/PreparedToolCallerTools/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ToolCallerConfiguration.cs#L84)

<a id="Vercel_AI_GenerateText_ToolCallerConfiguration_ResolveToolCallerConfiguration_"></a>
<a id="Vercel_AI_GenerateText_ToolCallerConfiguration_ResolveToolCallerConfiguration_System_Collections_Generic_IReadOnlyList_Vercel_AI_Tool__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Collections_Generic_IReadOnlyList_System_String___"></a>

### `ResolveToolCallerConfiguration(IReadOnlyList<Tool>?, IReadOnlyDictionary<string, IReadOnlyList<string>>?)`


```csharp
public static IReadOnlyDictionary<string, IReadOnlyList<string>>? ResolveToolCallerConfiguration(IReadOnlyList<Tool>? tools, IReadOnlyDictionary<string, IReadOnlyList<string>>? toolCallers)
```


Checks that every routed tool exists. Returns null when there are no tools or no routing.
Maps to `resolveToolCallerConfiguration`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tools` | [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `toolCallers` | [IReadOnlyDictionary&lt;string, IReadOnlyList&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

**Returns:** [IReadOnlyDictionary&lt;string, IReadOnlyList&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ToolCallerConfiguration.cs#L46)
