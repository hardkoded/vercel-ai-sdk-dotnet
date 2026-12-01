---
title: "GoogleToolResultAssistantPart"
description: "A tool result inside an assistant turn. Maps to the assistant tool-result part."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleToolResultAssistantPart"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleToolResultAssistantPart"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleToolResultAssistantPart : GoogleAssistantPart
```


A tool result inside an assistant turn. Maps to the assistant `tool-result` part.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GoogleAssistantPart](/api/Vercel.AI.Google/GoogleAssistantPart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L236)

## Constructors

<a id="Vercel_AI_Google_GoogleToolResultAssistantPart__ctor_"></a>
<a id="Vercel_AI_Google_GoogleToolResultAssistantPart__ctor_System_String_System_String_System_String_"></a>

### GoogleToolResultAssistantPart(string, string, string?)


```csharp
public GoogleToolResultAssistantPart(string toolName, string outputKind, string? output)
```


Creates a tool result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `outputKind` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `output` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L239)

## Properties

<a id="Vercel_AI_Google_GoogleToolResultAssistantPart_Output_"></a>
<a id="Vercel_AI_Google_GoogleToolResultAssistantPart_Output"></a>

### Output


```csharp
public string? Output { get; }
```


Output as JSON text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L253)

<a id="Vercel_AI_Google_GoogleToolResultAssistantPart_OutputKind_"></a>
<a id="Vercel_AI_Google_GoogleToolResultAssistantPart_OutputKind"></a>

### OutputKind


```csharp
public string OutputKind { get; }
```


Output type, such as `json`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L250)

<a id="Vercel_AI_Google_GoogleToolResultAssistantPart_ToolName_"></a>
<a id="Vercel_AI_Google_GoogleToolResultAssistantPart_ToolName"></a>

### ToolName


```csharp
public string ToolName { get; }
```


Tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L247)
