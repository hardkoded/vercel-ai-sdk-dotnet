---
title: "AnthropicToolCapabilities"
description: "Maps to the tools section of AnthropicLanguageCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicToolCapabilities"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicToolCapabilities"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicToolCapabilities : LanguageToolCapabilities
```


Maps to the `tools` section of `AnthropicLanguageCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageToolCapabilities](/api/Vercel.AI/LanguageToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L227)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicToolCapabilities_Async_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolCapabilities_Async"></a>

### Async


```csharp
public ModelCapability Async { get; init; }
```


Upstream `async`: async client tools and the wait tool.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L239)

<a id="Vercel_AI_Anthropic_AnthropicToolCapabilities_ComputerUse_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolCapabilities_ComputerUse"></a>

### ComputerUse


```csharp
public ModelCapability ComputerUse { get; init; }
```


Upstream `computerUse`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L233)

<a id="Vercel_AI_Anthropic_AnthropicToolCapabilities_ForcedChoice_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolCapabilities_ForcedChoice"></a>

### ForcedChoice


```csharp
public bool ForcedChoice { get; init; }
```


Upstream `forcedChoice`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L230)

<a id="Vercel_AI_Anthropic_AnthropicToolCapabilities_ToolSearch_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolCapabilities_ToolSearch"></a>

### ToolSearch


```csharp
public ModelCapability ToolSearch { get; init; }
```


Upstream `toolSearch`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L242)

<a id="Vercel_AI_Anthropic_AnthropicToolCapabilities_WebSearch_"></a>
<a id="Vercel_AI_Anthropic_AnthropicToolCapabilities_WebSearch"></a>

### WebSearch


```csharp
public ModelCapability WebSearch { get; init; }
```


Upstream `webSearch`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L236)
