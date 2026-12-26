---
title: "AnthropicMcpToolConfiguration"
description: "Tool settings of an MCP server. Maps to mcpServers[].toolConfiguration."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicMcpToolConfiguration"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicMcpToolConfiguration"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicMcpToolConfiguration
```


Tool settings of an MCP server. Maps to `mcpServers[].toolConfiguration`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L287)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicMcpToolConfiguration_AllowedTools_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMcpToolConfiguration_AllowedTools"></a>

### AllowedTools


```csharp
public IReadOnlyList<string>? AllowedTools { get; set; }
```


The tools the model may call.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L293)

<a id="Vercel_AI_Anthropic_AnthropicMcpToolConfiguration_Enabled_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMcpToolConfiguration_Enabled"></a>

### Enabled


```csharp
public bool? Enabled { get; set; }
```


Whether the tools of the server are enabled.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L290)
