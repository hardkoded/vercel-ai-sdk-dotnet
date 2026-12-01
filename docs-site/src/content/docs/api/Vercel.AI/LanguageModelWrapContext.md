---
title: "LanguageModelWrapContext"
description: "What wrapGenerate and wrapStream receive: the call options, the model, and both ways to continue."
editUrl: false
prev: false
next: false
sidebar:
  label: "LanguageModelWrapContext"
  hidden: true
---

<a id="Vercel_AI_LanguageModelWrapContext"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class LanguageModelWrapContext
```


What `wrapGenerate` and `wrapStream` receive: the call options, the model, and both ways to continue.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L25)

## Constructors

<a id="Vercel_AI_LanguageModelWrapContext__ctor_"></a>
<a id="Vercel_AI_LanguageModelWrapContext__ctor_Vercel_AI_Provider_LanguageModelCallOptions_Vercel_AI_Provider_ILanguageModel_System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_Vercel_AI_Provider_LanguageModelGenerateResult___System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_Vercel_AI_Provider_LanguageModelStreamResult___"></a>

### `LanguageModelWrapContext(LanguageModelCallOptions, ILanguageModel, Func<CancellationToken, Task<LanguageModelGenerateResult>>, Func<CancellationToken, Task<LanguageModelStreamResult>>)`


```csharp
public LanguageModelWrapContext(LanguageModelCallOptions options, ILanguageModel model, Func<CancellationToken, Task<LanguageModelGenerateResult>> doGenerate, Func<CancellationToken, Task<LanguageModelStreamResult>> doStream)
```


Creates a context.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [LanguageModelCallOptions](/api/Vercel.AI.Provider/LanguageModelCallOptions/) |  |
| `model` | [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/) |  |
| `doGenerate` | [Func&lt;CancellationToken, Task&lt;LanguageModelGenerateResult&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `doStream` | [Func&lt;CancellationToken, Task&lt;LanguageModelStreamResult&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L31)

## Properties

<a id="Vercel_AI_LanguageModelWrapContext_Model_"></a>
<a id="Vercel_AI_LanguageModelWrapContext_Model"></a>

### Model


```csharp
public ILanguageModel Model { get; }
```


The wrapped model.

**Value:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L48)

<a id="Vercel_AI_LanguageModelWrapContext_Options_"></a>
<a id="Vercel_AI_LanguageModelWrapContext_Options"></a>

### Options


```csharp
public LanguageModelCallOptions Options { get; }
```


The call options after `transformParams`. Maps to `params`.

**Value:** [LanguageModelCallOptions](/api/Vercel.AI.Provider/LanguageModelCallOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L45)

## Methods

<a id="Vercel_AI_LanguageModelWrapContext_DoGenerateAsync_"></a>
<a id="Vercel_AI_LanguageModelWrapContext_DoGenerateAsync_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(CancellationToken)


```csharp
public Task<LanguageModelGenerateResult> DoGenerateAsync(CancellationToken cancellationToken)
```


Calls `doGenerate` of the wrapped model with [Options](#Vercel_AI_LanguageModelWrapContext_Options).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;LanguageModelGenerateResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L51)

<a id="Vercel_AI_LanguageModelWrapContext_DoStreamAsync_"></a>
<a id="Vercel_AI_LanguageModelWrapContext_DoStreamAsync_System_Threading_CancellationToken_"></a>

### DoStreamAsync(CancellationToken)


```csharp
public Task<LanguageModelStreamResult> DoStreamAsync(CancellationToken cancellationToken)
```


Calls `doStream` of the wrapped model with [Options](#Vercel_AI_LanguageModelWrapContext_Options).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;LanguageModelStreamResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L55)
