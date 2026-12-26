---
title: "AnthropicDangerousToolUseSafeguard"
description: "A server-side safeguard that classifies every tool_use block for dangerous actions. Maps to an entry of safeguards with the type dangerous_tool_use."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicDangerousToolUseSafeguard"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicDangerousToolUseSafeguard"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicDangerousToolUseSafeguard
```


A server-side safeguard that classifies every `tool_use` block for dangerous actions. Maps to an entry of `safeguards` with the type `dangerous_tool_use`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L464)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicDangerousToolUseSafeguard_ClassifierContext_"></a>
<a id="Vercel_AI_Anthropic_AnthropicDangerousToolUseSafeguard_ClassifierContext"></a>

### ClassifierContext


```csharp
public IReadOnlyDictionary<string, string>? ClassifierContext { get; set; }
```


Context that the API passes through as `classifier_context`.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L467)
