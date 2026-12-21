---
title: "OpenAIFilesOptions"
description: "Provider options of an OpenAI file upload. Maps to OpenAIFilesOptions of openai-files-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIFilesOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIFilesOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIFilesOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of an OpenAI file upload. Maps to `OpenAIFilesOptions` of `openai-files-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFilesOptions.cs#L14)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIFilesOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFilesOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFilesOptions.cs#L17)

<a id="Vercel_AI_OpenAI_OpenAIFilesOptions_ExpiresAfter_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFilesOptions_ExpiresAfter"></a>

### ExpiresAfter


```csharp
public double? ExpiresAfter { get; set; }
```


The number of seconds after which the file expires.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFilesOptions.cs#L23)

<a id="Vercel_AI_OpenAI_OpenAIFilesOptions_Purpose_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFilesOptions_Purpose"></a>

### Purpose


```csharp
public string? Purpose { get; set; }
```


The purpose of the uploaded file, such as `user_data`. The default is `assistants`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFilesOptions.cs#L20)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIFilesOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFilesOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the `openai` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFilesOptions.cs#L26)
