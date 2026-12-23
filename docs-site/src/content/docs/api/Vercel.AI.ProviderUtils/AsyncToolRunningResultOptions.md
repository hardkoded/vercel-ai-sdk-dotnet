---
title: "AsyncToolRunningResultOptions"
description: "The call that GetRunningResult(AsyncToolRunningResultOptions) decides about."
editUrl: false
prev: false
next: false
sidebar:
  label: "AsyncToolRunningResultOptions"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResultOptions"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class AsyncToolRunningResultOptions
```


The call that [GetRunningResult(AsyncToolRunningResultOptions)](/api/Vercel.AI.ProviderUtils/IAsyncToolExecutionProtocol/#Vercel_AI_ProviderUtils_IAsyncToolExecutionProtocol_GetRunningResult_Vercel_AI_ProviderUtils_AsyncToolRunningResultOptions_) decides about.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L38)

## Properties

<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResultOptions_ProviderMetadata_"></a>
<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResultOptions_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderMetadata { get; init; }
```


Provider metadata of the tool call.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L50)

<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResultOptions_ProviderOptions_"></a>
<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResultOptions_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; init; }
```


The [ProviderOptions](/api/Vercel.AI/Tool/#Vercel_AI_Tool_ProviderOptions) of the called tool.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L47)

<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResultOptions_ToolCallId_"></a>
<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResultOptions_ToolCallId"></a>

### ToolCallId


```csharp
public string ToolCallId { get; init; }
```


Id of the tool call.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L41)

<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResultOptions_ToolName_"></a>
<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResultOptions_ToolName"></a>

### ToolName


```csharp
public string ToolName { get; init; }
```


Name of the called tool.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L44)
