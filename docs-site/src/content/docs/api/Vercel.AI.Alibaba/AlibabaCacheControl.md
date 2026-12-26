---
title: "AlibabaCacheControl"
description: "A cache breakpoint. Maps to AlibabaCacheControl of alibaba-chat-prompt.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaCacheControl"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaCacheControl"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaCacheControl
```


A cache breakpoint. Maps to `AlibabaCacheControl` of `alibaba-chat-prompt.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L128)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaCacheControl_Ttl_"></a>
<a id="Vercel_AI_Alibaba_AlibabaCacheControl_Ttl"></a>

### Ttl


```csharp
public string? Ttl { get; set; }
```


The cache lifetime, such as `5m` or `1h`. The Alibaba API validates it.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L134)

<a id="Vercel_AI_Alibaba_AlibabaCacheControl_Type_"></a>
<a id="Vercel_AI_Alibaba_AlibabaCacheControl_Type"></a>

### Type


```csharp
public string Type { get; set; }
```


The cache type. Defaults to `ephemeral`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L131)
