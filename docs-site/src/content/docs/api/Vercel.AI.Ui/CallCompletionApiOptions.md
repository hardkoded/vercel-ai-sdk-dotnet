---
title: "CallCompletionApiOptions"
description: "Options of CallAsync(CallCompletionApiOptions). Maps to the options of callCompletionApi."
editUrl: false
prev: false
next: false
sidebar:
  label: "CallCompletionApiOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_CallCompletionApiOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class CallCompletionApiOptions
```


Options of [CallAsync(CallCompletionApiOptions)](/api/Vercel.AI.Ui/CallCompletionApi/#Vercel_AI_Ui_CallCompletionApi_CallAsync_Vercel_AI_Ui_CallCompletionApiOptions_). Maps to the options of `callCompletionApi`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L48)

## Properties

<a id="Vercel_AI_Ui_CallCompletionApiOptions_Api_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_Api"></a>

### Api


```csharp
public string Api { get; init; }
```


Completion endpoint.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L51)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_Body_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_Body"></a>

### Body


```csharp
public JsonObject Body { get; init; }
```


Extra JSON body properties.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L63)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_Credentials_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_Credentials"></a>

### Credentials


```csharp
public string? Credentials { get; init; }
```


The `credentials` mode, or null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L57)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_Fetch_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_Fetch"></a>

### Fetch


```csharp
public CompletionFetch? Fetch { get; init; }
```


Sends the request. Defaults to a shared [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient).

**Value:** [CompletionFetch](/api/Vercel.AI.Ui/CompletionFetch/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L90)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_GetAbortController_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_GetAbortController"></a>

### GetAbortController


```csharp
public Func<AbortController?>? GetAbortController { get; init; }
```


Returns the controller of the current request.

**Value:** [Func&lt;AbortController&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L81)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_Headers_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; init; }
```


Extra request headers.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L60)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_OnError_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_OnError"></a>

### OnError


```csharp
public Action<Exception>? OnError { get; init; }
```


Called with the error when the request fails.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L87)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_OnFinish_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_OnFinish"></a>

### OnFinish


```csharp
public Action<string, string>? OnFinish { get; init; }
```


Called with the prompt and the completion when the request ends.

**Value:** [Action&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.action-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L84)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_Prompt_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_Prompt"></a>

### Prompt


```csharp
public string Prompt { get; init; }
```


The prompt to send.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L54)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_SetAbortController_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_SetAbortController"></a>

### SetAbortController


```csharp
public Action<AbortController?> SetAbortController { get; init; }
```


Receives the controller of the current request, or null when it ends.

**Value:** [Action&lt;AbortController&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L78)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_SetCompletion_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_SetCompletion"></a>

### SetCompletion


```csharp
public Action<string> SetCompletion { get; init; }
```


Receives the completion so far.

**Value:** [Action&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L69)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_SetError_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_SetError"></a>

### SetError


```csharp
public Action<Exception?> SetError { get; init; }
```


Receives the error, or null when it clears.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L75)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_SetLoading_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_SetLoading"></a>

### SetLoading


```csharp
public Action<bool> SetLoading { get; init; }
```


Receives the loading state.

**Value:** [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L72)

<a id="Vercel_AI_Ui_CallCompletionApiOptions_StreamProtocol_"></a>
<a id="Vercel_AI_Ui_CallCompletionApiOptions_StreamProtocol"></a>

### StreamProtocol


```csharp
public string? StreamProtocol { get; init; }
```


`data` (default) or `text`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L66)
