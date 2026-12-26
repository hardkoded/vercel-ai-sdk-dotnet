---
title: "AnthropicFilePartProviderOptions"
description: "Provider options of a file part. Assign it to ProviderOptions of a file part as it is. Maps to AnthropicFilePartProviderOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicFilePartProviderOptions"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicFilePartProviderOptions"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicFilePartProviderOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of a file part. Assign it to `ProviderOptions` of a file part as it is. Maps to
`AnthropicFilePartProviderOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L695)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicFilePartProviderOptions_Citations_"></a>
<a id="Vercel_AI_Anthropic_AnthropicFilePartProviderOptions_Citations"></a>

### Citations


```csharp
public AnthropicCitationsOptions? Citations { get; set; }
```


Citation configuration of the document.

**Value:** [AnthropicCitationsOptions](/api/Vercel.AI.Anthropic/AnthropicCitationsOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L723)

<a id="Vercel_AI_Anthropic_AnthropicFilePartProviderOptions_ContainerUpload_"></a>
<a id="Vercel_AI_Anthropic_AnthropicFilePartProviderOptions_ContainerUpload"></a>

### ContainerUpload


```csharp
public bool? ContainerUpload { get; set; }
```


Uploads the file into the code execution container instead of sending it as a document or image block.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L720)

<a id="Vercel_AI_Anthropic_AnthropicFilePartProviderOptions_Context_"></a>
<a id="Vercel_AI_Anthropic_AnthropicFilePartProviderOptions_Context"></a>

### Context


```csharp
public string? Context { get; set; }
```


Context about the document that the model reads but does not cite.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L729)

<a id="Vercel_AI_Anthropic_AnthropicFilePartProviderOptions_Entries_"></a>
<a id="Vercel_AI_Anthropic_AnthropicFilePartProviderOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L698)

<a id="Vercel_AI_Anthropic_AnthropicFilePartProviderOptions_Title_"></a>
<a id="Vercel_AI_Anthropic_AnthropicFilePartProviderOptions_Title"></a>

### Title


```csharp
public string? Title { get; set; }
```


Title of the document. The file name is used when it is not set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L726)
