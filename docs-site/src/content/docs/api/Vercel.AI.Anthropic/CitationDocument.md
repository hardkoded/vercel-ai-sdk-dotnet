---
title: "CitationDocument"
description: "A document of the prompt that citations point to. Maps to CitationDocument."
editUrl: false
prev: false
next: false
sidebar:
  label: "CitationDocument"
  hidden: true
---

<a id="Vercel_AI_Anthropic_CitationDocument"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed record CitationDocument : IEquatable<CitationDocument>
```


A document of the prompt that citations point to. Maps to `CitationDocument`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEquatable&lt;CitationDocument&gt;](https://learn.microsoft.com/dotnet/api/system.iequatable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicCitations.cs#L13)

## Constructors

<a id="Vercel_AI_Anthropic_CitationDocument__ctor_"></a>
<a id="Vercel_AI_Anthropic_CitationDocument__ctor_System_String_System_String_System_String_"></a>

### CitationDocument(string, string?, string)


```csharp
public CitationDocument(string Title, string? Filename, string MediaType)
```


A document of the prompt that citations point to. Maps to `CitationDocument`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `Title` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `Filename` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `MediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicCitations.cs#L13)

## Properties

<a id="Vercel_AI_Anthropic_CitationDocument_Filename_"></a>
<a id="Vercel_AI_Anthropic_CitationDocument_Filename"></a>

### Filename


```csharp
public string? Filename { get; init; }
```


**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicCitations.cs#L13)

<a id="Vercel_AI_Anthropic_CitationDocument_MediaType_"></a>
<a id="Vercel_AI_Anthropic_CitationDocument_MediaType"></a>

### MediaType


```csharp
public string MediaType { get; init; }
```


**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicCitations.cs#L13)

<a id="Vercel_AI_Anthropic_CitationDocument_Title_"></a>
<a id="Vercel_AI_Anthropic_CitationDocument_Title"></a>

### Title


```csharp
public string Title { get; init; }
```


**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicCitations.cs#L13)
