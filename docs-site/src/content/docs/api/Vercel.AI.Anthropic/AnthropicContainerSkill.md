---
title: "AnthropicContainerSkill"
description: "An Agent Skill of a container. Maps to an entry of container.skills."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicContainerSkill"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicContainerSkill"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicContainerSkill
```


An Agent Skill of a container. Maps to an entry of `container.skills`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L341)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicContainerSkill_ProviderReference_"></a>
<a id="Vercel_AI_Anthropic_AnthropicContainerSkill_ProviderReference"></a>

### ProviderReference


```csharp
public IReadOnlyDictionary<string, string>? ProviderReference { get; set; }
```


The provider references of a custom skill. Required for [Custom](/api/Vercel.AI.Anthropic/AnthropicSkillType/#Vercel_AI_Anthropic_AnthropicSkillType_Custom).

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L350)

<a id="Vercel_AI_Anthropic_AnthropicContainerSkill_SkillId_"></a>
<a id="Vercel_AI_Anthropic_AnthropicContainerSkill_SkillId"></a>

### SkillId


```csharp
public string? SkillId { get; set; }
```


The id of an Anthropic skill, such as `pptx`. Required for [Anthropic](/api/Vercel.AI.Anthropic/AnthropicSkillType/#Vercel_AI_Anthropic_AnthropicSkillType_Anthropic).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L347)

<a id="Vercel_AI_Anthropic_AnthropicContainerSkill_Type_"></a>
<a id="Vercel_AI_Anthropic_AnthropicContainerSkill_Type"></a>

### Type


```csharp
public AnthropicSkillType Type { get; set; }
```


Whether the skill is provided by Anthropic or custom.

**Value:** [AnthropicSkillType](/api/Vercel.AI.Anthropic/AnthropicSkillType/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L344)

<a id="Vercel_AI_Anthropic_AnthropicContainerSkill_Version_"></a>
<a id="Vercel_AI_Anthropic_AnthropicContainerSkill_Version"></a>

### Version


```csharp
public string? Version { get; set; }
```


The version of the skill.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L353)
