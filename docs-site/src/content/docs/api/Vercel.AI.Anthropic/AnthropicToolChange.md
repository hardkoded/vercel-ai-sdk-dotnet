---
title: "AnthropicToolChange"
description: "A change of the conversation's tool set: Add(string), Add(Tool) or Remove(string). Maps to an entry of toolChanges."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicToolChange"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicToolChange"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicToolChange
```


A change of the conversation's tool set: [Add(string)](#Vercel_AI_Anthropic_AnthropicToolChange_Add_System_String_), [Add(Tool)](#Vercel_AI_Anthropic_AnthropicToolChange_Add_Vercel_AI_Tool_) or [Remove(string)](#Vercel_AI_Anthropic_AnthropicToolChange_Remove_System_String_).
Maps to an entry of `toolChanges`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L762)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicToolChange_Tool_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolChange_Tool"></a>

### Tool


```csharp
public Tool? Tool { get; }
```


The tool, for an addition by value.

**Value:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L778)

<a id="Vercel_AI_Anthropic_AnthropicToolChange_ToolName_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolChange_ToolName"></a>

### ToolName


```csharp
public string? ToolName { get; }
```


Name of the tool, for a change by reference.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L775)

<a id="Vercel_AI_Anthropic_AnthropicToolChange_Type_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolChange_Type"></a>

### Type


```csharp
public string Type { get; }
```


`tool_addition` or `tool_removal`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L772)

## Methods

<a id="Vercel_AI_Anthropic_AnthropicToolChange_Add_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolChange_Add_System_String_"></a>

### Add(string)


```csharp
public static AnthropicToolChange Add(string toolName)
```


Adds a tool that is declared in the tools of the call.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [AnthropicToolChange](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L781)

<a id="Vercel_AI_Anthropic_AnthropicToolChange_Add_Vercel_AI_Tool_"></a>

### Add(Tool)


```csharp
public static AnthropicToolChange Add(Tool tool)
```


Adds a tool by value. It does not need to be declared in the tools of the call.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tool` | [Tool](/api/Vercel.AI/Tool/) |  |

**Returns:** [AnthropicToolChange](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L785)

<a id="Vercel_AI_Anthropic_AnthropicToolChange_Remove_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolChange_Remove_System_String_"></a>

### Remove(string)


```csharp
public static AnthropicToolChange Remove(string toolName)
```


Removes a tool.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [AnthropicToolChange](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L789)
