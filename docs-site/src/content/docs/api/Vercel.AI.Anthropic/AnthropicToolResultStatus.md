---
title: "AnthropicToolResultStatus"
description: "State of a client tool call. Maps to the status enum of a tool result."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicToolResultStatus"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicToolResultStatus"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public enum AnthropicToolResultStatus
```


State of a client tool call. Maps to the `status` enum of a tool result.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L644)

## Fields

<a id="Vercel_AI_Anthropic_AnthropicToolResultStatus_Completed"></a>

### Completed


```csharp
Completed = 1
```


`completed`.

**Value:** [AnthropicToolResultStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L650)

<a id="Vercel_AI_Anthropic_AnthropicToolResultStatus_Failed"></a>

### Failed


```csharp
Failed = 2
```


`failed`. An error output is always sent as failed.

**Value:** [AnthropicToolResultStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L653)

<a id="Vercel_AI_Anthropic_AnthropicToolResultStatus_Running"></a>

### Running


```csharp
Running = 0
```


`running`: the call has not finished. The request must declare the wait tool.

**Value:** [AnthropicToolResultStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L647)
