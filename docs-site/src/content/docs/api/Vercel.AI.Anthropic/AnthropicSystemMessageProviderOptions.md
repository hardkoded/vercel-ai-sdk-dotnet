---
title: "AnthropicSystemMessageProviderOptions"
description: "Provider options of a system message. Assign it to ProviderOptions of a system message as it is. Maps to AnthropicSystemMessageProviderOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicSystemMessageProviderOptions"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicSystemMessageProviderOptions"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicSystemMessageProviderOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of a system message. Assign it to `ProviderOptions` of a system message as it is. Maps to
`AnthropicSystemMessageProviderOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L858)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicSystemMessageProviderOptions_ClearAt_"></a>
<a id="Vercel_AI_Anthropic_AnthropicSystemMessageProviderOptions_ClearAt"></a>

### ClearAt


```csharp
public AnthropicSystemMessageClearAt? ClearAt { get; set; }
```


When the ephemeral system message is cleared. Only for a system message in the middle of a conversation.

**Value:** `AnthropicSystemMessageClearAt?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L888)

<a id="Vercel_AI_Anthropic_AnthropicSystemMessageProviderOptions_Effort_"></a>
<a id="Vercel_AI_Anthropic_AnthropicSystemMessageProviderOptions_Effort"></a>

### Effort


```csharp
public AnthropicSystemMessageEffort? Effort { get; set; }
```


Model effort from the next user turn until a later message changes it.

**Value:** `AnthropicSystemMessageEffort?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L891)

<a id="Vercel_AI_Anthropic_AnthropicSystemMessageProviderOptions_Entries_"></a>
<a id="Vercel_AI_Anthropic_AnthropicSystemMessageProviderOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L861)

<a id="Vercel_AI_Anthropic_AnthropicSystemMessageProviderOptions_ToolChanges_"></a>
<a id="Vercel_AI_Anthropic_AnthropicSystemMessageProviderOptions_ToolChanges"></a>

### ToolChanges


```csharp
public IReadOnlyList<AnthropicToolChange>? ToolChanges { get; set; }
```


Tools added to or removed from the conversation between turns.

**Value:** [IReadOnlyList&lt;AnthropicToolChange&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L894)
