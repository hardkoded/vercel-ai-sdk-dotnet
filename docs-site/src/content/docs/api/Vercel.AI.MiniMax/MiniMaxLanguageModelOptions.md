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
public sealed class MiniMaxLanguageModelOptions
```


The `minimax` provider options of a chat call. Maps to `MiniMaxLanguageModelOptions` (`minimaxLanguageModelOptions`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L23)

## Properties

<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_Effort_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_Effort"></a>

### Effort


```csharp
public string? Effort { get; set; }
```


Reasoning effort for MiniMax M3.1 and later models: `low`, `medium`, `high`, `xhigh`, or `max`.
Higher levels can use more reasoning tokens and increase latency. Defaults to the server's setting.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L37)

<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_MiniMaxEfforts_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_MiniMaxEfforts"></a>

### MiniMaxEfforts


```csharp
public static IReadOnlyList<string> MiniMaxEfforts { get; }
```


Efforts accepted by [Effort](#Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_Effort).

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L26)

<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_MiniMaxServiceTiers_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_MiniMaxServiceTiers"></a>

### MiniMaxServiceTiers


```csharp
public static IReadOnlyList<string> MiniMaxServiceTiers { get; }
```


Service tiers accepted by [ServiceTier](#Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_ServiceTier).

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L30)

<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_ServiceTier_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_ServiceTier"></a>

### ServiceTier


```csharp
public string? ServiceTier { get; set; }
```


Request admission tier: `standard` or `priority`. Priority admission is billed at 1.5x standard.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L40)

<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_Thinking_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxLanguageModelOptions_Thinking"></a>

### Thinking


```csharp
public MiniMaxThinkingOptions? Thinking { get; set; }
```


Thinking mode.

**Value:** [MiniMaxThinkingOptions](/api/Vercel.AI.MiniMax/MiniMaxThinkingOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L43)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L50)
