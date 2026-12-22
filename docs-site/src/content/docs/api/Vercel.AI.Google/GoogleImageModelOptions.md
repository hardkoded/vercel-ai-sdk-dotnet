---
title: "GoogleImageModelOptions"
description: "Google image options of Gemini image models: the language model options and GoogleSearch. ResponseModalities is ignored. Assign it to ProviderOptions as it i..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleImageModelOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleImageModelOptions : GoogleLanguageModelOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Google image options of Gemini image models: the language model options and [GoogleSearch](#Vercel_AI_Google_GoogleImageModelOptions_GoogleSearch).
[ResponseModalities](/api/Vercel.AI.Google/GoogleLanguageModelOptions/#Vercel_AI_Google_GoogleLanguageModelOptions_ResponseModalities) is ignored. Assign it to `ProviderOptions` as it
is. Maps to `GoogleImageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/) → [GoogleLanguageModelOptions](/api/Vercel.AI.Google/GoogleLanguageModelOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleImageModelOptions.cs#L16)

## Properties

<a id="Vercel_AI_Google_GoogleImageModelOptions_GoogleSearch_"></a>
<a id="Vercel_AI_Google_GoogleImageModelOptions_GoogleSearch"></a>

### GoogleSearch


```csharp
public GoogleSearchOptions? GoogleSearch { get; set; }
```


Grounds image generation with Google Search. Empty arguments use the defaults.

**Value:** [GoogleSearchOptions](/api/Vercel.AI.Google/GoogleSearchOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleImageModelOptions.cs#L19)
