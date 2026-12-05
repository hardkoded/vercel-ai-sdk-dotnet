---
title: "ChatAddToolOutputOptions"
description: "The kinds of tool output AddToolOutputAsync(ChatAddToolOutputOptions) records."
editUrl: false
prev: false
next: false
sidebar:
  label: "ChatAddToolOutputOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_ChatAddToolOutputOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class ChatAddToolOutputOptions
```


The kinds of tool output [AddToolOutputAsync(ChatAddToolOutputOptions)](/api/Vercel.AI.Ui/AbstractChat/#Vercel_AI_Ui_AbstractChat_AddToolOutputAsync_Vercel_AI_Ui_ChatAddToolOutputOptions_) records.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L189)

## Properties

<a id="Vercel_AI_Ui_ChatAddToolOutputOptions_ErrorText_"></a>
<a id="Vercel_AI_Ui_ChatAddToolOutputOptions_ErrorText"></a>

### ErrorText


```csharp
public string? ErrorText { get; init; }
```


The error text, when the state is `output-error`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L204)

<a id="Vercel_AI_Ui_ChatAddToolOutputOptions_Options_"></a>
<a id="Vercel_AI_Ui_ChatAddToolOutputOptions_Options"></a>

### Options


```csharp
public ChatRequestOptions? Options { get; init; }
```


Request options to be used if [SendAutomaticallyWhen](/api/Vercel.AI.Ui/ChatInit/#Vercel_AI_Ui_ChatInit_SendAutomaticallyWhen) returns true.

**Value:** [ChatRequestOptions](/api/Vercel.AI.Ui/ChatRequestOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L207)

<a id="Vercel_AI_Ui_ChatAddToolOutputOptions_Output_"></a>
<a id="Vercel_AI_Ui_ChatAddToolOutputOptions_Output"></a>

### Output


```csharp
public JsonElement? Output { get; init; }
```


The output, when the state is `output-available`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L201)

<a id="Vercel_AI_Ui_ChatAddToolOutputOptions_State_"></a>
<a id="Vercel_AI_Ui_ChatAddToolOutputOptions_State"></a>

### State


```csharp
public ToolUIPartState State { get; init; }
```


Whether to record `output-available` or `output-error`. The default is `output-available`.

**Value:** [ToolUIPartState](/api/Vercel.AI.Ui/ToolUIPartState/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L198)

<a id="Vercel_AI_Ui_ChatAddToolOutputOptions_Tool_"></a>
<a id="Vercel_AI_Ui_ChatAddToolOutputOptions_Tool"></a>

### Tool


```csharp
public string? Tool { get; init; }
```


Name of the tool that was called.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L192)

<a id="Vercel_AI_Ui_ChatAddToolOutputOptions_ToolCallId_"></a>
<a id="Vercel_AI_Ui_ChatAddToolOutputOptions_ToolCallId"></a>

### ToolCallId


```csharp
public string ToolCallId { get; init; }
```


Identifier of the tool call to add output for.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L195)
