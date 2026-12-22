---
title: "GoogleInteractionsAllowlistEntry"
description: "A domain an agent sandbox may reach. Maps to an entry of environment.network.allowlist."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsAllowlistEntry"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsAllowlistEntry"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsAllowlistEntry
```


A domain an agent sandbox may reach. Maps to an entry of `environment.network.allowlist`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L341)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsAllowlistEntry_Domain_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsAllowlistEntry_Domain"></a>

### Domain


```csharp
public string Domain { get; set; }
```


The domain.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L344)

<a id="Vercel_AI_Google_GoogleInteractionsAllowlistEntry_Transform_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsAllowlistEntry_Transform"></a>

### Transform


```csharp
public IReadOnlyList<IReadOnlyDictionary<string, string>>? Transform { get; set; }
```


Transforms applied to the traffic to the domain.

**Value:** [IReadOnlyList&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L347)
