---
title: "AsyncToolWaitResultOptions"
description: "The state that GetWaitResult(AsyncToolWaitResultOptions) answers for."
editUrl: false
prev: false
next: false
sidebar:
  label: "AsyncToolWaitResultOptions"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_AsyncToolWaitResultOptions"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class AsyncToolWaitResultOptions
```


The state that [GetWaitResult(AsyncToolWaitResultOptions)](/api/Vercel.AI.ProviderUtils/IAsyncToolExecutionProtocol/#Vercel_AI_ProviderUtils_IAsyncToolExecutionProtocol_GetWaitResult_Vercel_AI_ProviderUtils_AsyncToolWaitResultOptions_) answers for.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L65)

## Properties

<a id="Vercel_AI_ProviderUtils_AsyncToolWaitResultOptions_ElapsedMs_"></a>
<a id="Vercel_AI_ProviderUtils_AsyncToolWaitResultOptions_ElapsedMs"></a>

### ElapsedMs


```csharp
public double ElapsedMs { get; init; }
```


Time in milliseconds since the wait started.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L74)

<a id="Vercel_AI_ProviderUtils_AsyncToolWaitResultOptions_HasResults_"></a>
<a id="Vercel_AI_ProviderUtils_AsyncToolWaitResultOptions_HasResults"></a>

### HasResults


```csharp
public bool HasResults { get; init; }
```


Whether results are delivered with this answer.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L68)

<a id="Vercel_AI_ProviderUtils_AsyncToolWaitResultOptions_HasRunningCalls_"></a>
<a id="Vercel_AI_ProviderUtils_AsyncToolWaitResultOptions_HasRunningCalls"></a>

### HasRunningCalls


```csharp
public bool HasRunningCalls { get; init; }
```


Whether calls are still running.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L71)
