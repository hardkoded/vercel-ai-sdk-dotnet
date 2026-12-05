---
title: "ChatStatus"
description: "The status of a chat. Maps to ChatStatus."
editUrl: false
prev: false
next: false
sidebar:
  label: "ChatStatus"
  hidden: true
---

<a id="Vercel_AI_Ui_ChatStatus"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public enum ChatStatus
```


The status of a chat. Maps to `ChatStatus`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L28)

## Fields

<a id="Vercel_AI_Ui_ChatStatus_Error"></a>

### Error


```csharp
Error = 3
```


An error occurred during the API request. Maps to `'error'`.

**Value:** [ChatStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L40)

<a id="Vercel_AI_Ui_ChatStatus_Ready"></a>

### Ready


```csharp
Ready = 2
```


The full response has been received and processed. Maps to `'ready'`.

**Value:** [ChatStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L37)

<a id="Vercel_AI_Ui_ChatStatus_Streaming"></a>

### Streaming


```csharp
Streaming = 1
```


The response is streaming in from the API. Maps to `'streaming'`.

**Value:** [ChatStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L34)

<a id="Vercel_AI_Ui_ChatStatus_Submitted"></a>

### Submitted


```csharp
Submitted = 0
```


The message has been sent to the API and the chat awaits the start of the response stream. Maps to `'submitted'`.

**Value:** [ChatStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L31)
