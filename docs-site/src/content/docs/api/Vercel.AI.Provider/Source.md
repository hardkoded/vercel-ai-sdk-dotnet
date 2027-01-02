---
title: "Source"
description: "A source the model used to generate text, upstream's Source: a GeneratedSource (URL) or a GeneratedDocumentSource."
editUrl: false
prev: false
next: false
sidebar:
  label: "Source"
  hidden: true
---

<a id="Vercel_AI_Provider_Source"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public abstract class Source : GeneratedContent
```


A source the model used to generate text, upstream's `Source`: a [GeneratedSource](/api/Vercel.AI.Provider/GeneratedSource/) (URL) or a
[GeneratedDocumentSource](/api/Vercel.AI.Provider/GeneratedDocumentSource/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GeneratedContent](/api/Vercel.AI.Provider/GeneratedContent/)

**Derived:** [GeneratedDocumentSource](/api/Vercel.AI.Provider/GeneratedDocumentSource/), [GeneratedSource](/api/Vercel.AI.Provider/GeneratedSource/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L426)

## Properties

<a id="Vercel_AI_Provider_Source_Id_"></a>
<a id="Vercel_AI_Provider_Source_Id"></a>

### Id


```csharp
public string Id { get; }
```


Source id. Search results keep the provider result id so citations can be correlated.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L437)

<a id="Vercel_AI_Provider_Source_ProviderMetadata_"></a>
<a id="Vercel_AI_Provider_Source_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider-specific source metadata, such as a snippet, a file id or a page range.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L443)

<a id="Vercel_AI_Provider_Source_Title_"></a>
<a id="Vercel_AI_Provider_Source_Title"></a>

### Title


```csharp
public string? Title { get; }
```


Source title. A URL source may have none.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L440)
