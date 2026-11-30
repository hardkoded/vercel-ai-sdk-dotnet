---
title: "CreateUIMessageStreamOptions"
description: "Options for CreateUIMessageStream(CreateUIMessageStreamOptions). Maps to the options of createUIMessageStream."
editUrl: false
prev: false
next: false
sidebar:
  label: "CreateUIMessageStreamOptions"
  hidden: true
---

<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions"></a>

Namespace: [Vercel.AI.AspNetCore](/api/Vercel.AI.AspNetCore/)


```csharp
public sealed class CreateUIMessageStreamOptions
```


Options for [CreateUIMessageStream(CreateUIMessageStreamOptions)](/api/Vercel.AI.AspNetCore/UIMessageStreams/#Vercel_AI_AspNetCore_UIMessageStreams_CreateUIMessageStream_Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_). Maps to the options of `createUIMessageStream`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateUIMessageStream.cs#L13)

## Properties

<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_Execute_"></a>
<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_Execute"></a>

### Execute


```csharp
public required Func<IUIMessageStreamWriterWithOutcome, Task?> Execute { get; init; }
```


Called with a writer to write UI message chunks to the stream. Maps to `execute`.

**Value:** [Func&lt;IUIMessageStreamWriterWithOutcome, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateUIMessageStream.cs#L16)

<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_GenerateId_"></a>
<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_GenerateId"></a>

### GenerateId


```csharp
public Func<string>? GenerateId { get; init; }
```


A function that generates a unique id. Defaults to the built-in id generator. Maps to `generateId`.

**Value:** [Func&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateUIMessageStream.cs#L45)

<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OnEnd_"></a>
<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OnEnd"></a>

### OnEnd


```csharp
public Func<UIMessageStreamOnEndEvent, Task>? OnEnd { get; init; }
```


Called when the stream ends. Maps to `onEnd`.

**Value:** [Func&lt;UIMessageStreamOnEndEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateUIMessageStream.cs#L38)

<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OnError_"></a>
<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OnError"></a>

### OnError


```csharp
public Func<Exception, string>? OnError { get; init; }
```


Extracts an error message from an error. Defaults to `An error occurred.`, so server-side error details are not leaked to the client.
Maps to `onError`.

**Value:** [Func&lt;Exception, string&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateUIMessageStream.cs#L22)

<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OnFinish_"></a>
<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OnFinish"></a>

### OnFinish


```csharp
[Obsolete("Use OnEnd instead.")]
public Func<UIMessageStreamOnEndEvent, Task>? OnFinish { get; init; }
```


Called when the stream ends. Maps to the deprecated `onFinish`. Use [OnEnd](#Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OnEnd) instead.

**Value:** [Func&lt;UIMessageStreamOnEndEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateUIMessageStream.cs#L41)

<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OnStepEnd_"></a>
<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OnStepEnd"></a>

### OnStepEnd


```csharp
public Func<UIMessageStreamOnStepEndEvent, Task>? OnStepEnd { get; init; }
```


Called when each step ends during multi-step agent runs. Maps to `onStepEnd`.

**Value:** [Func&lt;UIMessageStreamOnStepEndEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateUIMessageStream.cs#L31)

<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OnStepFinish_"></a>
<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OnStepFinish"></a>

### OnStepFinish


```csharp
[Obsolete("Use OnStepEnd instead.")]
public Func<UIMessageStreamOnStepEndEvent, Task>? OnStepFinish { get; init; }
```


Called when each step ends during multi-step agent runs. Maps to the deprecated `onStepFinish`. Use [OnStepEnd](#Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OnStepEnd) instead.

**Value:** [Func&lt;UIMessageStreamOnStepEndEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateUIMessageStream.cs#L34)

<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OriginalMessages_"></a>
<a id="Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_OriginalMessages"></a>

### OriginalMessages


```csharp
public IReadOnlyList<UIMessage>? OriginalMessages { get; init; }
```


The original messages. When they are provided, persistence mode is assumed and a message id is provided for the response message.
Maps to `originalMessages`.

**Value:** [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateUIMessageStream.cs#L28)
