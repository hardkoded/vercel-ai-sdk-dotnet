---
title: "MultipartStreamFieldPart"
description: "A text field. Maps to { type: 'field' }."
editUrl: false
prev: false
next: false
sidebar:
  label: "MultipartStreamFieldPart"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_MultipartStreamFieldPart"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class MultipartStreamFieldPart : MultipartStreamPart
```


A text field. Maps to `{ type: 'field' }`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [MultipartStreamPart](/api/Vercel.AI.ProviderUtils/MultipartStreamPart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L29)

## Constructors

<a id="Vercel_AI_ProviderUtils_MultipartStreamFieldPart__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_MultipartStreamFieldPart__ctor_System_String_System_String_"></a>

### MultipartStreamFieldPart(string, string)


```csharp
public MultipartStreamFieldPart(string name, string value)
```


Creates a field.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L32)

## Properties

<a id="Vercel_AI_ProviderUtils_MultipartStreamFieldPart_Value_"></a>
<a id="Vercel_AI_ProviderUtils_MultipartStreamFieldPart_Value"></a>

### Value


```csharp
public string Value { get; }
```


The field value.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L39)
