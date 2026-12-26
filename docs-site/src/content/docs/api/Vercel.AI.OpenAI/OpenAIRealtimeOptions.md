---
title: "OpenAIRealtimeOptions"
description: "Options of RealtimeModel(string, OpenAIRealtimeOptions). Maps to OpenAIRealtimeOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIRealtimeOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIRealtimeOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIRealtimeOptions
```


Options of [RealtimeModel(string, OpenAIRealtimeOptions)](/api/Vercel.AI.OpenAI/OpenAIProvider/#Vercel_AI_OpenAI_OpenAIProvider_RealtimeModel_System_String_Vercel_AI_OpenAI_OpenAIRealtimeOptions_). Maps to `OpenAIRealtimeOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Realtime/OpenAIRealtimeFactory.cs#L11)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIRealtimeOptions_Api_"></a>
<a id="Vercel_AI_OpenAI_OpenAIRealtimeOptions_Api"></a>

### Api


```csharp
public string? Api { get; set; }
```


Overrides model id routing, including for early-access models: `live` or `realtime`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Realtime/OpenAIRealtimeFactory.cs#L14)
