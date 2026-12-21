---
title: "GoogleInteractionsEnvironmentNetwork"
description: "The outbound network policy of an agent sandbox. Maps to environment.network."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsEnvironmentNetwork"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentNetwork"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsEnvironmentNetwork
```


The outbound network policy of an agent sandbox. Maps to `environment.network`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L343)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentNetwork_Allowlist_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentNetwork_Allowlist"></a>

### Allowlist


```csharp
public IReadOnlyList<GoogleInteractionsAllowlistEntry>? Allowlist { get; set; }
```


The domains the sandbox may reach.

**Value:** [IReadOnlyList&lt;GoogleInteractionsAllowlistEntry&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L349)

<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentNetwork_Disabled_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsEnvironmentNetwork_Disabled"></a>

### Disabled


```csharp
public bool Disabled { get; set; }
```


Blocks all outbound traffic. Set either this or [Allowlist](#Vercel_AI_Google_GoogleInteractionsEnvironmentNetwork_Allowlist).

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L346)
