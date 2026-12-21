---
title: "GoogleModelCapabilities"
description: "Tool capabilities of a model id, as declared in the model catalog."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleModelCapabilities"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleModelCapabilities"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleModelCapabilities
```


Tool capabilities of a model id, as declared in the model catalog.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCapabilities.cs#L8)

## Constructors

<a id="Vercel_AI_Google_GoogleModelCapabilities__ctor_"></a>
<a id="Vercel_AI_Google_GoogleModelCapabilities__ctor_System_Boolean_System_Boolean_System_Boolean_"></a>

### GoogleModelCapabilities(bool, bool, bool)


```csharp
public GoogleModelCapabilities(bool supportsProviderTools, bool supportsFileSearch, bool supportsMixedTools)
```


Creates a capability set.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `supportsProviderTools` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `supportsFileSearch` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `supportsMixedTools` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCapabilities.cs#L11)

## Properties

<a id="Vercel_AI_Google_GoogleModelCapabilities_SupportsFileSearch_"></a>
<a id="Vercel_AI_Google_GoogleModelCapabilities_SupportsFileSearch"></a>

### SupportsFileSearch


```csharp
public bool SupportsFileSearch { get; }
```


File Search tool.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCapabilities.cs#L26)

<a id="Vercel_AI_Google_GoogleModelCapabilities_SupportsMixedTools_"></a>
<a id="Vercel_AI_Google_GoogleModelCapabilities_SupportsMixedTools"></a>

### SupportsMixedTools


```csharp
public bool SupportsMixedTools { get; }
```


Function tools and provider tools in one request.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCapabilities.cs#L29)

<a id="Vercel_AI_Google_GoogleModelCapabilities_SupportsProviderTools_"></a>
<a id="Vercel_AI_Google_GoogleModelCapabilities_SupportsProviderTools"></a>

### SupportsProviderTools


```csharp
public bool SupportsProviderTools { get; }
```


Google Search, URL context, code execution, and similar tools.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCapabilities.cs#L23)
