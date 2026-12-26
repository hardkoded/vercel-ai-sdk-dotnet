---
title: "CreateAgentUIStreamOptions"
description: "Options of CreateAgentUIStreamAsync(CreateAgentUIStreamOptions, CancellationToken). Maps to the options of createAgentUIStream."
editUrl: false
prev: false
next: false
sidebar:
  label: "CreateAgentUIStreamOptions"
  hidden: true
---

<a id="Vercel_AI_AspNetCore_CreateAgentUIStreamOptions"></a>

Namespace: [Vercel.AI.AspNetCore](/api/Vercel.AI.AspNetCore/)


```csharp
public class CreateAgentUIStreamOptions : CreateAgentUIStreamOptionsBase
```


Options of [CreateAgentUIStreamAsync(CreateAgentUIStreamOptions, CancellationToken)](/api/Vercel.AI.AspNetCore/UIMessageStreamConverter/#Vercel_AI_AspNetCore_UIMessageStreamConverter_CreateAgentUIStreamAsync_Vercel_AI_AspNetCore_CreateAgentUIStreamOptions_System_Threading_CancellationToken_). Maps to the options of `createAgentUIStream`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [CreateAgentUIStreamOptionsBase](/api/Vercel.AI.AspNetCore/CreateAgentUIStreamOptionsBase/)

**Derived:** [CreateAgentUIStreamResponseOptions](/api/Vercel.AI.AspNetCore/CreateAgentUIStreamResponseOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateAgentUIStream.cs#L65)

## Properties

<a id="Vercel_AI_AspNetCore_CreateAgentUIStreamOptions_Agent_"></a>
<a id="Vercel_AI_AspNetCore_CreateAgentUIStreamOptions_Agent"></a>

### Agent


```csharp
public IAgent? Agent { get; set; }
```


The agent to run. Maps to `agent`.

**Value:** [IAgent](/api/Vercel.AI/IAgent/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateAgentUIStream.cs#L68)
