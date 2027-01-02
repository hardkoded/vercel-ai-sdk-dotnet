---
title: "GenerateImageResult"
description: "Result of GenerateImageAsync(GenerateImageRequest, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "GenerateImageResult"
  hidden: true
---

<a id="Vercel_AI_Operations_GenerateImageResult"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class GenerateImageResult
```


Result of [GenerateImageAsync(GenerateImageRequest, CancellationToken)](/api/Vercel.AI.Operations/GenerateImage/#Vercel_AI_Operations_GenerateImage_GenerateImageAsync_Vercel_AI_Operations_GenerateImageRequest_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/GenerateImage.cs#L269)

## Constructors

<a id="Vercel_AI_Operations_GenerateImageResult__ctor_"></a>
<a id="Vercel_AI_Operations_GenerateImageResult__ctor_System_Collections_Generic_IReadOnlyList_Vercel_AI_Operations_GeneratedImage__System_Collections_Generic_IReadOnlyList_Vercel_AI_Operations_ImageCallResult__System_Collections_Generic_IReadOnlyList_Vercel_AI_Operations_OperationWarning__System_Collections_Generic_IReadOnlyList_Vercel_AI_Operations_ProviderResponse__System_Text_Json_JsonElement_Vercel_AI_Provider_ImageModelUsage_"></a>

### `GenerateImageResult(IReadOnlyList<GeneratedImage>, IReadOnlyList<ImageCallResult>, IReadOnlyList<OperationWarning>, IReadOnlyList<ProviderResponse>, JsonElement, ImageModelUsage)`


```csharp
public GenerateImageResult(IReadOnlyList<GeneratedImage> images, IReadOnlyList<ImageCallResult> calls, IReadOnlyList<OperationWarning> warnings, IReadOnlyList<ProviderResponse> responses, JsonElement providerMetadata, ImageModelUsage usage)
```


Creates a result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `images` | [IReadOnlyList&lt;GeneratedImage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `calls` | [IReadOnlyList&lt;ImageCallResult&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `warnings` | [IReadOnlyList&lt;OperationWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `responses` | [IReadOnlyList&lt;ProviderResponse&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `providerMetadata` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `usage` | [ImageModelUsage](/api/Vercel.AI.Provider/ImageModelUsage/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/GenerateImage.cs#L272)

## Properties

<a id="Vercel_AI_Operations_GenerateImageResult_Calls_"></a>
<a id="Vercel_AI_Operations_GenerateImageResult_Calls"></a>

### Calls


```csharp
public IReadOnlyList<ImageCallResult> Calls { get; }
```


Underlying calls, including empty retries that were later replaced.

**Value:** [IReadOnlyList&lt;ImageCallResult&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/GenerateImage.cs#L299)

<a id="Vercel_AI_Operations_GenerateImageResult_Image_"></a>
<a id="Vercel_AI_Operations_GenerateImageResult_Image"></a>

### Image


```csharp
public GeneratedImage Image { get; }
```


First image.

**Value:** [GeneratedImage](/api/Vercel.AI.Operations/GeneratedImage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/GenerateImage.cs#L290)

<a id="Vercel_AI_Operations_GenerateImageResult_Images_"></a>
<a id="Vercel_AI_Operations_GenerateImageResult_Images"></a>

### Images


```csharp
public IReadOnlyList<GeneratedImage> Images { get; }
```


All images.

**Value:** [IReadOnlyList&lt;GeneratedImage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/GenerateImage.cs#L296)

<a id="Vercel_AI_Operations_GenerateImageResult_ProviderMetadata_"></a>
<a id="Vercel_AI_Operations_GenerateImageResult_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement ProviderMetadata { get; }
```


Merged provider metadata. Deprecated upstream: use the provider metadata of [Calls](#Vercel_AI_Operations_GenerateImageResult_Calls) or of each of [Images](#Vercel_AI_Operations_GenerateImageResult_Images).

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/GenerateImage.cs#L308)

<a id="Vercel_AI_Operations_GenerateImageResult_Responses_"></a>
<a id="Vercel_AI_Operations_GenerateImageResult_Responses"></a>

### Responses


```csharp
public IReadOnlyList<ProviderResponse> Responses { get; }
```


One response per collected call. Deprecated upstream: use [Calls](#Vercel_AI_Operations_GenerateImageResult_Calls), which keeps each response with its images, metadata, warnings, and usage.

**Value:** [IReadOnlyList&lt;ProviderResponse&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/GenerateImage.cs#L305)

<a id="Vercel_AI_Operations_GenerateImageResult_Usage_"></a>
<a id="Vercel_AI_Operations_GenerateImageResult_Usage"></a>

### Usage


```csharp
public ImageModelUsage Usage { get; }
```


Summed usage. Counts stay null until a provider reports them.

**Value:** [ImageModelUsage](/api/Vercel.AI.Provider/ImageModelUsage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/GenerateImage.cs#L311)

<a id="Vercel_AI_Operations_GenerateImageResult_Warnings_"></a>
<a id="Vercel_AI_Operations_GenerateImageResult_Warnings"></a>

### Warnings


```csharp
public IReadOnlyList<OperationWarning> Warnings { get; }
```


Aggregated warnings.

**Value:** [IReadOnlyList&lt;OperationWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/GenerateImage.cs#L302)
