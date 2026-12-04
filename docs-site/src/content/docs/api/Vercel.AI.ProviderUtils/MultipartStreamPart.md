---
title: "MultipartStreamPart"
description: "A part of a streaming multipart/form-data request body. Maps to MultipartStreamPart. Parts are emitted in array order, which providers may depend on (xAI req..."
editUrl: false
prev: false
next: false
sidebar:
  label: "MultipartStreamPart"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_MultipartStreamPart"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public abstract class MultipartStreamPart
```


A part of a streaming multipart/form-data request body. Maps to `MultipartStreamPart`. Parts are emitted in array order,
which providers may depend on (xAI requires expiry fields to precede the file part).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [MultipartStreamFieldPart](/api/Vercel.AI.ProviderUtils/MultipartStreamFieldPart/), [MultipartStreamFilePart](/api/Vercel.AI.ProviderUtils/MultipartStreamFilePart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L16)

## Constructors

<a id="Vercel_AI_ProviderUtils_MultipartStreamPart__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_MultipartStreamPart__ctor_System_String_"></a>

### MultipartStreamPart(string)


```csharp
protected MultipartStreamPart(string name)
```


Creates a part.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L19)

## Properties

<a id="Vercel_AI_ProviderUtils_MultipartStreamPart_Name_"></a>
<a id="Vercel_AI_ProviderUtils_MultipartStreamPart_Name"></a>

### Name


```csharp
public string Name { get; }
```


The form field name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L25)
