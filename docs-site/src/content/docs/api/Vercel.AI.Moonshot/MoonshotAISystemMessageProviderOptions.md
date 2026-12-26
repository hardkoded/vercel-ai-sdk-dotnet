---
title: "MoonshotAISystemMessageProviderOptions"
description: "Moonshot AI options of a system message. Maps to MoonshotAISystemMessageProviderOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "MoonshotAISystemMessageProviderOptions"
  hidden: true
---

<a id="Vercel_AI_Moonshot_MoonshotAISystemMessageProviderOptions"></a>

Namespace: [Vercel.AI.Moonshot](/api/Vercel.AI.Moonshot/)


```csharp
public sealed class MoonshotAISystemMessageProviderOptions : MoonshotAIMessageProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Moonshot AI options of a system message. Maps to `MoonshotAISystemMessageProviderOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/) → [MoonshotAIMessageProviderOptions](/api/Vercel.AI.Moonshot/MoonshotAIMessageProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L60)

## Properties

<a id="Vercel_AI_Moonshot_MoonshotAISystemMessageProviderOptions_Tools_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAISystemMessageProviderOptions_Tools"></a>

### Tools


```csharp
public IReadOnlyList<LanguageModelTool>? Tools { get; set; }
```


Function tools to load at this point in a Kimi K3 conversation.

**Value:** [IReadOnlyList&lt;LanguageModelTool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L63)
