---
title: "GoogleToolCapabilities"
description: "Maps to the tools section of GoogleLanguageCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleToolCapabilities"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleToolCapabilities"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleToolCapabilities : LanguageToolCapabilities
```


Maps to the `tools` section of `GoogleLanguageCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageToolCapabilities](/api/Vercel.AI/LanguageToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L317)

## Properties

<a id="Vercel_AI_Google_GoogleToolCapabilities_CodeExecution_"></a>
<a id="Vercel_AI_Google_GoogleToolCapabilities_CodeExecution"></a>

### CodeExecution


```csharp
public ModelCapability CodeExecution { get; init; }
```


Upstream `codeExecution`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L323)

<a id="Vercel_AI_Google_GoogleToolCapabilities_FileSearch_"></a>
<a id="Vercel_AI_Google_GoogleToolCapabilities_FileSearch"></a>

### FileSearch


```csharp
public bool FileSearch { get; init; }
```


Upstream `fileSearch`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L332)

<a id="Vercel_AI_Google_GoogleToolCapabilities_FunctionResponseParts_"></a>
<a id="Vercel_AI_Google_GoogleToolCapabilities_FunctionResponseParts"></a>

### FunctionResponseParts


```csharp
public bool FunctionResponseParts { get; init; }
```


Upstream `functionResponseParts`: accepts images and files in function responses.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L338)

<a id="Vercel_AI_Google_GoogleToolCapabilities_GoogleSearch_"></a>
<a id="Vercel_AI_Google_GoogleToolCapabilities_GoogleSearch"></a>

### GoogleSearch


```csharp
public ModelCapability GoogleSearch { get; init; }
```


Upstream `googleSearch`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L326)

<a id="Vercel_AI_Google_GoogleToolCapabilities_Mixed_"></a>
<a id="Vercel_AI_Google_GoogleToolCapabilities_Mixed"></a>

### Mixed


```csharp
public bool Mixed { get; init; }
```


Upstream `mixed`: accepts function tools and provider-defined tools in one request.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L335)

<a id="Vercel_AI_Google_GoogleToolCapabilities_ProviderTools_"></a>
<a id="Vercel_AI_Google_GoogleToolCapabilities_ProviderTools"></a>

### ProviderTools


```csharp
public bool ProviderTools { get; init; }
```


Upstream `providerTools`: accepts provider-defined tools.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L320)

<a id="Vercel_AI_Google_GoogleToolCapabilities_ThoughtSignatures_"></a>
<a id="Vercel_AI_Google_GoogleToolCapabilities_ThoughtSignatures"></a>

### ThoughtSignatures


```csharp
public bool ThoughtSignatures { get; init; }
```


Upstream `thoughtSignatures`: requires a thought signature on replayed function calls.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L341)

<a id="Vercel_AI_Google_GoogleToolCapabilities_UrlContext_"></a>
<a id="Vercel_AI_Google_GoogleToolCapabilities_UrlContext"></a>

### UrlContext


```csharp
public ModelCapability UrlContext { get; init; }
```


Upstream `urlContext`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L329)
