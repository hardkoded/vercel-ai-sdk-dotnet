---
title: "GoogleRealtimeOptions"
description: "Second argument of google.experimental_realtime(modelId, options). Maps to GoogleRealtimeOptions of google-realtime-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleRealtimeOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleRealtimeOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleRealtimeOptions
```


Second argument of `google.experimental_realtime(modelId, options)`. Maps to `GoogleRealtimeOptions` of
`google-realtime-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleRealtimeModelOptions.cs#L25)

## Properties

<a id="Vercel_AI_Google_GoogleRealtimeOptions_Api_"></a>
<a id="Vercel_AI_Google_GoogleRealtimeOptions_Api"></a>

### Api


```csharp
public GoogleRealtimeApi? Api { get; set; }
```


Selects the realtime API. Defaults to [Live](/api/Vercel.AI.Google/GoogleRealtimeApi/#Vercel_AI_Google_GoogleRealtimeApi_Live).

**Value:** `GoogleRealtimeApi?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleRealtimeModelOptions.cs#L28)

<a id="Vercel_AI_Google_GoogleRealtimeOptions_Conversation_"></a>
<a id="Vercel_AI_Google_GoogleRealtimeOptions_Conversation"></a>

### Conversation


```csharp
public GoogleInteractionsRealtimeConversation? Conversation { get; set; }
```


Conversation semantics for the Gemini Live Interactions API. Defaults to
[TurnBased](/api/Vercel.AI.Google/GoogleInteractionsRealtimeConversation/#Vercel_AI_Google_GoogleInteractionsRealtimeConversation_TurnBased). Requires [Interactions](/api/Vercel.AI.Google/GoogleRealtimeApi/#Vercel_AI_Google_GoogleRealtimeApi_Interactions).

**Value:** `GoogleInteractionsRealtimeConversation?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleRealtimeModelOptions.cs#L34)
