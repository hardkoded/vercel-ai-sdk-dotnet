---
title: "AsyncToolExecutionUtils"
description: "Experimental. Opt-in capability for wait tools, kept off the public members of Tool. Maps to EXPERIMENTALASYNCTOOLEXECUTION, the symbol property of a wait tool."
editUrl: false
prev: false
next: false
sidebar:
  label: "AsyncToolExecutionUtils"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_AsyncToolExecutionUtils"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public static class AsyncToolExecutionUtils
```


Experimental. Opt-in capability for wait tools, kept off the public members of [Tool](/api/Vercel.AI/Tool/).
Maps to `EXPERIMENTAL_ASYNC_TOOL_EXECUTION`, the symbol property of a wait tool.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L81)

## Methods

<a id="Vercel_AI_ProviderUtils_AsyncToolExecutionUtils_GetExperimentalAsyncToolExecution_"></a>
<a id="Vercel_AI_ProviderUtils_AsyncToolExecutionUtils_GetExperimentalAsyncToolExecution_Vercel_AI_Tool_"></a>

### GetExperimentalAsyncToolExecution(Tool)


```csharp
public static IAsyncToolExecutionProtocol? GetExperimentalAsyncToolExecution(this Tool tool)
```


The protocol of `tool`, or null when it has none. Maps to
`tool[EXPERIMENTAL_ASYNC_TOOL_EXECUTION]`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tool` | [Tool](/api/Vercel.AI/Tool/) |  |

**Returns:** [IAsyncToolExecutionProtocol](/api/Vercel.AI.ProviderUtils/IAsyncToolExecutionProtocol/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L108)

<a id="Vercel_AI_ProviderUtils_AsyncToolExecutionUtils_WithExperimentalAsyncToolExecution_"></a>
<a id="Vercel_AI_ProviderUtils_AsyncToolExecutionUtils_WithExperimentalAsyncToolExecution_Vercel_AI_Tool_Vercel_AI_ProviderUtils_IAsyncToolExecutionProtocol_"></a>

### WithExperimentalAsyncToolExecution(Tool, IAsyncToolExecutionProtocol)


```csharp
public static Tool WithExperimentalAsyncToolExecution(this Tool tool, IAsyncToolExecutionProtocol protocol)
```


A copy of `tool` that runs client tools across steps with `protocol`.
Only a provider-defined tool that the provider does not execute ([IsProviderExecuted](/api/Vercel.AI/Tool/#Vercel_AI_Tool_IsProviderExecuted)) can be a
wait tool. The protocol of any other tool is ignored.
Maps to `{ ...tool, [EXPERIMENTAL_ASYNC_TOOL_EXECUTION]: protocol }`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tool` | [Tool](/api/Vercel.AI/Tool/) |  |
| `protocol` | [IAsyncToolExecutionProtocol](/api/Vercel.AI.ProviderUtils/IAsyncToolExecutionProtocol/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L89)
