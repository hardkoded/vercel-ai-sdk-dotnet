---
title: "OpenAIWebSearchImageSettings"
description: "Image settings of OpenAIWebSearchToolOptions. Maps to the upstream imageSettings arg."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIWebSearchImageSettings"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIWebSearchImageSettings"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIWebSearchImageSettings
```


Image settings of [OpenAIWebSearchToolOptions](/api/Vercel.AI.OpenAI/OpenAIWebSearchToolOptions/). Maps to the upstream `imageSettings` arg.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L82)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIWebSearchImageSettings_Caption_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchImageSettings_Caption"></a>

### Caption


```csharp
public bool? Caption { get; set; }
```


Whether to include short captions or descriptions for image results when available.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L85)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchImageSettings_MaxResults_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchImageSettings_MaxResults"></a>

### MaxResults


```csharp
public int? MaxResults { get; set; }
```


Maximum number of image results to return (must be at least 1).

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L88)
