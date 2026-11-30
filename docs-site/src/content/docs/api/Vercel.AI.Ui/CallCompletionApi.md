---
title: "CallCompletionApi"
description: "Calls a completion endpoint. Maps to callCompletionApi."
editUrl: false
prev: false
next: false
sidebar:
  label: "CallCompletionApi"
  hidden: true
---

<a id="Vercel_AI_Ui_CallCompletionApi"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public static class CallCompletionApi
```


Calls a completion endpoint. Maps to `callCompletionApi`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L94)

## Methods

<a id="Vercel_AI_Ui_CallCompletionApi_CallAsync_"></a>
<a id="Vercel_AI_Ui_CallCompletionApi_CallAsync_Vercel_AI_Ui_CallCompletionApiOptions_"></a>

### CallAsync(CallCompletionApiOptions)


```csharp
public static Task<string?> CallAsync(CallCompletionApiOptions options)
```


Sends the prompt and streams the completion into the callbacks.
Returns the completion, or null when the request was aborted or failed.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [CallCompletionApiOptions](/api/Vercel.AI.Ui/CallCompletionApiOptions/) |  |

**Returns:** [Task&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L102)
