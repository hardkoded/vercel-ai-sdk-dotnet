---
title: "GenerateVideoOptions"
description: "Video options."
editUrl: false
prev: false
next: false
sidebar:
  label: "GenerateVideoOptions"
  hidden: true
---

<a id="Vercel_AI_GenerateVideoOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class GenerateVideoOptions
```


Video options.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1006)

## Properties

<a id="Vercel_AI_GenerateVideoOptions_DurationSeconds_"></a>
<a id="Vercel_AI_GenerateVideoOptions_DurationSeconds"></a>

### DurationSeconds


```csharp
public int? DurationSeconds { get; set; }
```


Duration hint.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1018)

<a id="Vercel_AI_GenerateVideoOptions_Model_"></a>
<a id="Vercel_AI_GenerateVideoOptions_Model"></a>

### Model


```csharp
public IVideoModel? Model { get; set; }
```


Video model.

**Value:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1009)

<a id="Vercel_AI_GenerateVideoOptions_ModelId_"></a>
<a id="Vercel_AI_GenerateVideoOptions_ModelId"></a>

### ModelId


```csharp
public string? ModelId { get; set; }
```


Gateway video model id. Used when [Model](#Vercel_AI_GenerateVideoOptions_Model) is not set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1012)

<a id="Vercel_AI_GenerateVideoOptions_Prompt_"></a>
<a id="Vercel_AI_GenerateVideoOptions_Prompt"></a>

### Prompt


```csharp
public string Prompt { get; set; }
```


Prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1015)
