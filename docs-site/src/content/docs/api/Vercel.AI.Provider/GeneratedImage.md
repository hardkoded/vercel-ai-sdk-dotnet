---
title: "GeneratedImage"
description: "One generated image."
editUrl: false
prev: false
next: false
sidebar:
  label: "GeneratedImage"
  hidden: true
---

<a id="Vercel_AI_Provider_GeneratedImage"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public sealed class GeneratedImage
```


One generated image.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L113)

## Constructors

<a id="Vercel_AI_Provider_GeneratedImage__ctor_"></a>
<a id="Vercel_AI_Provider_GeneratedImage__ctor_System_String_System_Byte___System_String_"></a>

### GeneratedImage(string?, byte[]?, string?)


```csharp
public GeneratedImage(string? mediaType, byte[]? data, string? url)
```


Creates an image.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `data` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L116)

## Properties

<a id="Vercel_AI_Provider_GeneratedImage_Data_"></a>
<a id="Vercel_AI_Provider_GeneratedImage_Data"></a>

### Data


```csharp
public byte[]? Data { get; }
```


Inline image bytes.

**Value:** [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L127)

<a id="Vercel_AI_Provider_GeneratedImage_MediaType_"></a>
<a id="Vercel_AI_Provider_GeneratedImage_MediaType"></a>

### MediaType


```csharp
public string? MediaType { get; }
```


IANA media type. Null when the provider did not report one, like an absent `mediaTypes` entry.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L124)

<a id="Vercel_AI_Provider_GeneratedImage_ProviderMetadata_"></a>
<a id="Vercel_AI_Provider_GeneratedImage_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider metadata of this image, keyed by provider name. Set on the images [GenerateImageAsync(GenerateImageOptions, CancellationToken)](/api/Vercel.AI/AiClient/#Vercel_AI_AiClient_GenerateImageAsync_Vercel_AI_GenerateImageOptions_System_Threading_CancellationToken_)
returns; null on the images a model returns. Maps to `providerMetadata` of `GeneratedFile`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L136)

<a id="Vercel_AI_Provider_GeneratedImage_Url_"></a>
<a id="Vercel_AI_Provider_GeneratedImage_Url"></a>

### Url


```csharp
public string? Url { get; }
```


Remote URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L130)
