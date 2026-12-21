---
title: "MiniMaxLanguageModelOptions"
description: "The minimax provider options of a chat call. Maps to MiniMaxLanguageModelOptions (minimaxLanguageModelOptions)."
editUrl: false
prev: false
next: false
sidebar:
  label: "MiniMaxLanguageModelOptions"
  hidden: true
---

<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions"></a>

Namespace: [Vercel.AI.MiniMax](/api/Vercel.AI.MiniMax/)


```csharp
public sealed class MiniMaxLanguageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `minimax` provider options of a chat call. Maps to `MiniMaxLanguageModelOptions` (`minimaxLanguageModelOptions`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L72)

## Properties

<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_Effort_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_Effort"></a>

### Effort


```csharp
public MiniMaxEffort? Effort { get; set; }
```


Reasoning effort for MiniMax M3.1 and later models: `low`, `medium`, `high`, `xhigh`, or `max`.
Higher levels can use more reasoning tokens and increase latency. Defaults to the server's setting.

**Value:** `MiniMaxEffort?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L81)

<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_Entries_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L75)

<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_ServiceTier_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_ServiceTier"></a>

### ServiceTier


```csharp
public MiniMaxServiceTier? ServiceTier { get; set; }
```


Request admission tier: `standard` or `priority`. Priority admission is billed at 1.5x standard.

**Value:** `MiniMaxServiceTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L84)

<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_Thinking_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_Thinking"></a>

### Thinking


```csharp
public MiniMaxThinkingOptions? Thinking { get; set; }
```


Thinking mode.

**Value:** [MiniMaxThinkingOptions](/api/Vercel.AI.MiniMax/MiniMaxThinkingOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L87)

## Methods

<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options (`minimaxLanguageModelOptions.parse`) and returns them as call provider options under
`minimax`, ready for `LanguageModelCallOptions.ProviderOptions`.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has the wrong value. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L94)
