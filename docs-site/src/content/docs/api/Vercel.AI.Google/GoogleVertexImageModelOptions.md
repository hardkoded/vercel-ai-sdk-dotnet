---
title: "GoogleVertexImageModelOptions"
description: "Vertex image options of Gemini image models: the language model options, written under googleVertex. ResponseModalities is ignored. Assign it to ProviderOpti..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleVertexImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleVertexImageModelOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleVertexImageModelOptions : GoogleLanguageModelOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Vertex image options of Gemini image models: the language model options, written under `googleVertex`.
[ResponseModalities](/api/Vercel.AI.Google/GoogleLanguageModelOptions/#Vercel_AI_Google_GoogleLanguageModelOptions_ResponseModalities) is ignored. Assign it to `ProviderOptions` as it
is. Maps to `GoogleVertexImageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/) → [GoogleLanguageModelOptions](/api/Vercel.AI.Google/GoogleLanguageModelOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModelOptions.cs#L12)
