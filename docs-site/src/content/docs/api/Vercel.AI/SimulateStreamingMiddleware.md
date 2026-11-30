---
title: "SimulateStreamingMiddleware"
description: "Turns a non-streaming model into a stream of one call. Maps to simulateStreamingMiddleware."
editUrl: false
prev: false
next: false
sidebar:
  label: "SimulateStreamingMiddleware"
  hidden: true
---

<a id="Vercel_AI_SimulateStreamingMiddleware"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class SimulateStreamingMiddleware : LanguageModelMiddleware, ILanguageModelMiddleware
```


Turns a non-streaming model into a stream of one call. Maps to `simulateStreamingMiddleware`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageModelMiddleware](/api/Vercel.AI/LanguageModelMiddleware/)

**Implements:** [ILanguageModelMiddleware](/api/Vercel.AI/ILanguageModelMiddleware/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L803)

## Methods

<a id="Vercel_AI_SimulateStreamingMiddleware_WrapStreamAsync_"></a>
<a id="Vercel_AI_SimulateStreamingMiddleware_WrapStreamAsync_Vercel_AI_LanguageModelWrapContext_System_Threading_CancellationToken_"></a>

### WrapStreamAsync(LanguageModelWrapContext, CancellationToken)


```csharp
public override Task<LanguageModelStreamResult> WrapStreamAsync(LanguageModelWrapContext context, CancellationToken cancellationToken)
```


Wraps a stream call. Maps to `wrapStream`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `context` | [LanguageModelWrapContext](/api/Vercel.AI/LanguageModelWrapContext/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;LanguageModelStreamResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L806)
