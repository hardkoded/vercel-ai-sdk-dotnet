---
title: "OpenAIChatMessageOptions"
description: "The openai provider options of a chat message. Assign it to the ProviderOptions of a message as it is."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIChatMessageOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIChatMessageOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIChatMessageOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `openai` provider options of a chat message. Assign it to the `ProviderOptions` of a message as it is.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Chat/OpenAIChatMessageOptions.cs#L14)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIChatMessageOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAIChatMessageOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Chat/OpenAIChatMessageOptions.cs#L17)

<a id="Vercel_AI_OpenAI_OpenAIChatMessageOptions_Name_"></a>
<a id="Vercel_AI_OpenAI_OpenAIChatMessageOptions_Name"></a>

### Name


```csharp
public string? Name { get; set; }
```


The `name` of the participant of a user or assistant message.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Chat/OpenAIChatMessageOptions.cs#L20)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIChatMessageOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAIChatMessageOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `openai`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Chat/OpenAIChatMessageOptions.cs#L23)
