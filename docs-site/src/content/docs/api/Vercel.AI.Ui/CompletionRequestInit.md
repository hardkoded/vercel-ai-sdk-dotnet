---
title: "CompletionRequestInit"
description: "The request CallCompletionApi passes to its fetch function. Maps to the RequestInit it builds."
editUrl: false
prev: false
next: false
sidebar:
  label: "CompletionRequestInit"
  hidden: true
---

<a id="Vercel_AI_Ui_CompletionRequestInit"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class CompletionRequestInit
```


The request [CallCompletionApi](/api/Vercel.AI.Ui/CallCompletionApi/) passes to its fetch function. Maps to the `RequestInit` it builds.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L15)

## Properties

<a id="Vercel_AI_Ui_CompletionRequestInit_Body_"></a>
<a id="Vercel_AI_Ui_CompletionRequestInit_Body"></a>

### Body


```csharp
public string Body { get; init; }
```


JSON request body.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L21)

<a id="Vercel_AI_Ui_CompletionRequestInit_Credentials_"></a>
<a id="Vercel_AI_Ui_CompletionRequestInit_Credentials"></a>

### Credentials


```csharp
public string? Credentials { get; init; }
```


The `credentials` mode given by the caller, or null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L24)

<a id="Vercel_AI_Ui_CompletionRequestInit_Headers_"></a>
<a id="Vercel_AI_Ui_CompletionRequestInit_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string> Headers { get; init; }
```


Request headers, including `user-agent`.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L27)

<a id="Vercel_AI_Ui_CompletionRequestInit_Method_"></a>
<a id="Vercel_AI_Ui_CompletionRequestInit_Method"></a>

### Method


```csharp
public string Method { get; init; }
```


HTTP method. Always `POST`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L18)

<a id="Vercel_AI_Ui_CompletionRequestInit_Signal_"></a>
<a id="Vercel_AI_Ui_CompletionRequestInit_Signal"></a>

### Signal


```csharp
public AbortSignal Signal { get; init; }
```


Aborts when the request is cancelled.

**Value:** [AbortSignal](/api/Vercel.AI.Util/AbortSignal/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L31)
