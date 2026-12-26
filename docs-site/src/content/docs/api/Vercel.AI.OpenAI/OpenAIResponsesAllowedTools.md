---
title: "OpenAIResponsesAllowedTools"
description: "The tools a request may call, sent as tool_choice: { type: \"allowed_tools\" }. Maps to the allowedTools option of the OpenAI Responses provider options."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIResponsesAllowedTools"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIResponsesAllowedTools"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIResponsesAllowedTools
```


The tools a request may call, sent as `tool_choice: { type: "allowed_tools" }`. Maps to the
`allowedTools` option of the OpenAI Responses provider options.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesPrepareTools.cs#L27)

## Constructors

<a id="Vercel_AI_OpenAI_OpenAIResponsesAllowedTools__ctor_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesAllowedTools__ctor_System_Collections_Generic_IReadOnlyList_System_String__System_Nullable_Vercel_AI_OpenAI_OpenAIResponsesAllowedToolsMode__"></a>

### `OpenAIResponsesAllowedTools(IReadOnlyList<string>, OpenAIResponsesAllowedToolsMode?)`


```csharp
public OpenAIResponsesAllowedTools(IReadOnlyList<string> toolNames, OpenAIResponsesAllowedToolsMode? mode = null)
```


Creates the allow-list.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolNames` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) | Names of the tools the model may call. Not empty. |
| `mode` | `OpenAIResponsesAllowedToolsMode?` | How the model uses the tools. Null means [Auto](/api/Vercel.AI.OpenAI/OpenAIResponsesAllowedToolsMode/#Vercel_AI_OpenAI_OpenAIResponsesAllowedToolsMode_Auto). |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesPrepareTools.cs#L32)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesAllowedTools_Mode_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesAllowedTools_Mode"></a>

### Mode


```csharp
public OpenAIResponsesAllowedToolsMode? Mode { get; }
```


How the model uses the tools. Null means [Auto](/api/Vercel.AI.OpenAI/OpenAIResponsesAllowedToolsMode/#Vercel_AI_OpenAI_OpenAIResponsesAllowedToolsMode_Auto).

**Value:** `OpenAIResponsesAllowedToolsMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesPrepareTools.cs#L45)

<a id="Vercel_AI_OpenAI_OpenAIResponsesAllowedTools_ToolNames_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesAllowedTools_ToolNames"></a>

### ToolNames


```csharp
public IReadOnlyList<string> ToolNames { get; }
```


Names of the tools the model may call.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesPrepareTools.cs#L42)
