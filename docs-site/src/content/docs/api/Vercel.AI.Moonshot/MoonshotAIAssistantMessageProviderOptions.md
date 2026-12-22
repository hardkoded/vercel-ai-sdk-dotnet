---
title: "MoonshotAIAssistantMessageProviderOptions"
description: "Moonshot AI options of an assistant message. Maps to MoonshotAIAssistantMessageProviderOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "MoonshotAIAssistantMessageProviderOptions"
  hidden: true
---

<a id="Vercel_AI_Moonshot_MoonshotAIAssistantMessageProviderOptions"></a>

Namespace: [Vercel.AI.Moonshot](/api/Vercel.AI.Moonshot/)


```csharp
public sealed class MoonshotAIAssistantMessageProviderOptions : MoonshotAIMessageProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Moonshot AI options of an assistant message. Maps to `MoonshotAIAssistantMessageProviderOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/) → [MoonshotAIMessageProviderOptions](/api/Vercel.AI.Moonshot/MoonshotAIMessageProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L36)

## Properties

<a id="Vercel_AI_Moonshot_MoonshotAIAssistantMessageProviderOptions_Partial_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAIAssistantMessageProviderOptions_Partial"></a>

### Partial


```csharp
public bool? Partial { get; set; }
```


Whether the message is a partial response that Moonshot continues. Only `true` is sent. Only the final
assistant message accepts it.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L42)
