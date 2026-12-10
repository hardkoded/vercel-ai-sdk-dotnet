---
title: "GoogleInputCapabilities"
description: "Maps to the inputs section of GoogleLanguageCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInputCapabilities"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInputCapabilities"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInputCapabilities : LanguageInputCapabilities
```


Maps to the `inputs` section of `GoogleLanguageCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageInputCapabilities](/api/Vercel.AI/LanguageInputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L310)

## Properties

<a id="Vercel_AI_Google_GoogleInputCapabilities_ExternalFileUrls_"></a>
<a id="Vercel_AI_Google_GoogleInputCapabilities_ExternalFileUrls"></a>

### ExternalFileUrls


```csharp
public bool ExternalFileUrls { get; init; }
```


Upstream `externalFileUrls`: accepts public HTTPS URLs for file inputs.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L313)
