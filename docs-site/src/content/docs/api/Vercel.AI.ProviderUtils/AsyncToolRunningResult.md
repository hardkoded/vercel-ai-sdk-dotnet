---
title: "AsyncToolRunningResult"
description: "The result that stands for a call while it runs. Maps to the return value of getRunningResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "AsyncToolRunningResult"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResult"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed record AsyncToolRunningResult : IEquatable<AsyncToolRunningResult>
```


The result that stands for a call while it runs.
Maps to the return value of `getRunningResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEquatable&lt;AsyncToolRunningResult&gt;](https://learn.microsoft.com/dotnet/api/system.iequatable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L59)

## Constructors

<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResult__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResult__ctor_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__"></a>

### `AsyncToolRunningResult(string, IReadOnlyDictionary<string, JsonElement>)`


```csharp
public AsyncToolRunningResult(string Text, IReadOnlyDictionary<string, JsonElement> ProviderOptions)
```


The result that stands for a call while it runs.
Maps to the return value of `getRunningResult`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `Text` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Text of the tool result. |
| `ProviderOptions` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) | Provider options of the tool result. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L59)

## Properties

<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResult_ProviderOptions_"></a>
<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResult_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement> ProviderOptions { get; init; }
```


Provider options of the tool result.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L61)

<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResult_Text_"></a>
<a id="Vercel_AI_ProviderUtils_AsyncToolRunningResult_Text"></a>

### Text


```csharp
public string Text { get; init; }
```


Text of the tool result.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L60)
