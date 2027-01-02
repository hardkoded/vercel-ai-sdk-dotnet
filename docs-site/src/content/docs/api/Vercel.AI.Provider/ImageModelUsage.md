---
title: "ImageModelUsage"
description: "Token counts for an image model call. Maps to ImageModelUsage (ImageModelV4Usage)."
editUrl: false
prev: false
next: false
sidebar:
  label: "ImageModelUsage"
  hidden: true
---

<a id="Vercel_AI_Provider_ImageModelUsage"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public sealed class ImageModelUsage
```


Token counts for an image model call. Maps to `ImageModelUsage` (`ImageModelV4Usage`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L159)

## Constructors

<a id="Vercel_AI_Provider_ImageModelUsage__ctor_"></a>
<a id="Vercel_AI_Provider_ImageModelUsage__ctor_System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__"></a>

### ImageModelUsage(double?, double?, double?)


```csharp
public ImageModelUsage(double? inputTokens = null, double? outputTokens = null, double? totalTokens = null)
```


Creates usage. Unset counts stay null.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `inputTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `outputTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `totalTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L162)

## Properties

<a id="Vercel_AI_Provider_ImageModelUsage_InputTokens_"></a>
<a id="Vercel_AI_Provider_ImageModelUsage_InputTokens"></a>

### InputTokens


```csharp
public double? InputTokens { get; }
```


Input (prompt) tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L174)

<a id="Vercel_AI_Provider_ImageModelUsage_OutputTokens_"></a>
<a id="Vercel_AI_Provider_ImageModelUsage_OutputTokens"></a>

### OutputTokens


```csharp
public double? OutputTokens { get; }
```


Output tokens, when the provider reports them.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L177)

<a id="Vercel_AI_Provider_ImageModelUsage_TotalTokens_"></a>
<a id="Vercel_AI_Provider_ImageModelUsage_TotalTokens"></a>

### TotalTokens


```csharp
public double? TotalTokens { get; }
```


Total tokens as the provider reports them.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L180)

## Methods

<a id="Vercel_AI_Provider_ImageModelUsage_Add_"></a>
<a id="Vercel_AI_Provider_ImageModelUsage_Add_Vercel_AI_Provider_ImageModelUsage_Vercel_AI_Provider_ImageModelUsage_"></a>

### Add(ImageModelUsage, ImageModelUsage)


```csharp
public static ImageModelUsage Add(ImageModelUsage left, ImageModelUsage right)
```


Adds two usage values. A missing count stays missing until one side reports it. Maps to `addImageModelUsage`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `left` | [ImageModelUsage](./) |  |
| `right` | [ImageModelUsage](./) |  |

**Returns:** [ImageModelUsage](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L183)
