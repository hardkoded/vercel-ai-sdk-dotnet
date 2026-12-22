---
title: "AnthropicToolResultProviderOptions"
description: "Provider options of a tool result. Assign it to ProviderOptions of a tool result part as it is. Maps to AnthropicToolResultProviderOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicToolResultProviderOptions"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicToolResultProviderOptions"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicToolResultProviderOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of a tool result. Assign it to `ProviderOptions` of a tool result part as it is. Maps to
`AnthropicToolResultProviderOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L659)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicToolResultProviderOptions_Entries_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolResultProviderOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L662)

<a id="Vercel_AI_Anthropic_AnthropicToolResultProviderOptions_Status_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolResultProviderOptions_Status"></a>

### Status


```csharp
public AnthropicToolResultStatus? Status { get; set; }
```


State of the call. A result without a status is final.

**Value:** `AnthropicToolResultStatus?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L680)
