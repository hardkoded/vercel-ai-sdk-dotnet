---
title: "AnthropicToolOptions"
description: "Provider options of a tool. Assign it to Tool.ProviderOptions as it is. Maps to AnthropicToolOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicToolOptions"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicToolOptions"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicToolOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of a tool. Assign it to `Tool.ProviderOptions` as it is. Maps to `AnthropicToolOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicToolOptions.cs#L14)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicToolOptions_AllowedCallers_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolOptions_AllowedCallers"></a>

### AllowedCallers


```csharp
public IReadOnlyList<string>? AllowedCallers { get; set; }
```


Who may call the tool: `direct`, `code_execution_20250825`, or `code_execution_20260120`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicToolOptions.cs#L59)

<a id="Vercel_AI_Anthropic_AnthropicToolOptions_Async_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolOptions_Async"></a>

### Async


```csharp
public bool? Async { get; set; }
```


Runs this custom tool in the background when the wait tool is available.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicToolOptions.cs#L53)

<a id="Vercel_AI_Anthropic_AnthropicToolOptions_DeferLoading_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolOptions_DeferLoading"></a>

### DeferLoading


```csharp
public bool? DeferLoading { get; set; }
```


Defers loading the tool.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicToolOptions.cs#L56)

<a id="Vercel_AI_Anthropic_AnthropicToolOptions_EagerInputStreaming_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolOptions_EagerInputStreaming"></a>

### EagerInputStreaming


```csharp
public bool? EagerInputStreaming { get; set; }
```


Streams the input of the tool eagerly.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicToolOptions.cs#L62)

<a id="Vercel_AI_Anthropic_AnthropicToolOptions_Entries_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicToolOptions.cs#L17)
