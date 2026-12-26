---
title: "GoogleInteractionsEnvironmentSource"
description: "A source preloaded into an agent sandbox. Maps to an entry of environment.sources."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsEnvironmentSource"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentSource"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsEnvironmentSource
```


A source preloaded into an agent sandbox. Maps to an entry of `environment.sources`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L307)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentSource_Content_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentSource_Content"></a>

### Content


```csharp
public string? Content { get; set; }
```


The inline content. Required for `Inline`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L316)

<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentSource_Source_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentSource_Source"></a>

### Source


```csharp
public string? Source { get; set; }
```


The Cloud Storage path or repository. Required for `Gcs` and `Repository`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L313)

<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentSource_Target_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentSource_Target"></a>

### Target


```csharp
public string? Target { get; set; }
```


Where the source is placed in the sandbox. Required for `Inline`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L319)

<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentSource_Type_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentSource_Type"></a>

### Type


```csharp
public GoogleInteractionsEnvironmentSourceType Type { get; set; }
```


The kind of source.

**Value:** [GoogleInteractionsEnvironmentSourceType](/api/Vercel.AI.Google/GoogleInteractionsEnvironmentSourceType/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L310)
