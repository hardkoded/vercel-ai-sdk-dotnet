---
title: "MoonshotAIMessageProviderOptions"
description: "Moonshot AI options of a user message. Assign it to ProviderOptions as it is. Maps to MoonshotAIMessageProviderOptions in moonshotai-chat-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "MoonshotAIMessageProviderOptions"
  hidden: true
---

<a id="Vercel_AI_Moonshot_MoonshotAIMessageProviderOptions"></a>

Namespace: [Vercel.AI.Moonshot](/api/Vercel.AI.Moonshot/)


```csharp
public class MoonshotAIMessageProviderOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Moonshot AI options of a user message. Assign it to `ProviderOptions` as it is. Maps to
`MoonshotAIMessageProviderOptions` in `moonshotai-chat-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

**Derived:** [MoonshotAIAssistantMessageProviderOptions](/api/Vercel.AI.Moonshot/MoonshotAIAssistantMessageProviderOptions/), [MoonshotAISystemMessageProviderOptions](/api/Vercel.AI.Moonshot/MoonshotAISystemMessageProviderOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L17)

## Properties

<a id="Vercel_AI_Moonshot_MoonshotAIMessageProviderOptions_Entries_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAIMessageProviderOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L20)

<a id="Vercel_AI_Moonshot_MoonshotAIMessageProviderOptions_Name_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAIMessageProviderOptions_Name"></a>

### Name


```csharp
public string? Name { get; set; }
```


The name of the participant represented by the message.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L24)
