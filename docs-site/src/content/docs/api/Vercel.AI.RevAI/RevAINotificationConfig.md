---
title: "RevAINotificationConfig"
description: "Webhook notification when the job is complete."
editUrl: false
prev: false
next: false
sidebar:
  label: "RevAINotificationConfig"
  hidden: true
---

<a id="Vercel_AI_RevAI_RevAINotificationConfig"></a>

Namespace: [Vercel.AI.RevAI](/api/Vercel.AI.RevAI/)


```csharp
public sealed class RevAINotificationConfig
```


Webhook notification when the job is complete.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L61)

## Properties

<a id="Vercel_AI_RevAI_RevAINotificationConfig_AuthHeaders_"></a>
<a id="Vercel_AI_RevAI_RevAINotificationConfig_AuthHeaders"></a>

### AuthHeaders


```csharp
public RevAIAuthHeaders? AuthHeaders { get; set; }
```


Headers of the notification request.

**Value:** [RevAIAuthHeaders](/api/Vercel.AI.RevAI/RevAIAuthHeaders/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L67)

<a id="Vercel_AI_RevAI_RevAINotificationConfig_Url_"></a>
<a id="Vercel_AI_RevAI_RevAINotificationConfig_Url"></a>

### Url


```csharp
public string? Url { get; set; }
```


URL of the notification. Required.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L64)
