---
title: "GoogleInteractionsEnvironment"
description: "The sandbox environment of an agent call. Either reuse an existing sandbox with EnvironmentId (use \"remote\" to provision a fresh one), or provision a fresh s..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsEnvironment"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsEnvironment"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsEnvironment
```


The sandbox environment of an agent call. Either reuse an existing sandbox with [EnvironmentId](#Vercel_AI_Google_GoogleInteractionsEnvironment_EnvironmentId) (use
`"remote"` to provision a fresh one), or provision a fresh sandbox with [Sources](#Vercel_AI_Google_GoogleInteractionsEnvironment_Sources) and
[Network](#Vercel_AI_Google_GoogleInteractionsEnvironment_Network). Maps to the `environment` union of `GoogleLanguageModelInteractionsOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L387)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsEnvironment_EnvironmentId_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsEnvironment_EnvironmentId"></a>

### EnvironmentId


```csharp
public string? EnvironmentId { get; set; }
```


An existing `environment_id` to reuse, or `remote` to provision a fresh sandbox.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L390)

<a id="Vercel_AI_Google_GoogleInteractionsEnvironment_Network_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsEnvironment_Network"></a>

### Network


```csharp
public GoogleInteractionsEnvironmentNetwork? Network { get; set; }
```


The outbound network policy of a fresh sandbox.

**Value:** [GoogleInteractionsEnvironmentNetwork](/api/Vercel.AI.Google/GoogleInteractionsEnvironmentNetwork/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L396)

<a id="Vercel_AI_Google_GoogleInteractionsEnvironment_Sources_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsEnvironment_Sources"></a>

### Sources


```csharp
public IReadOnlyList<GoogleInteractionsEnvironmentSource>? Sources { get; set; }
```


Sources to preload into a fresh sandbox.

**Value:** [IReadOnlyList&lt;GoogleInteractionsEnvironmentSource&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L393)
