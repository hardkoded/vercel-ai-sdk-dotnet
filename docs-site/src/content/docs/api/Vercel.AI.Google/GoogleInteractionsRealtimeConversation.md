---
title: "GoogleInteractionsRealtimeConversation"
description: "Conversation semantics of a Gemini Live Interactions API model. Maps to GoogleInteractionsRealtimeConversation of google-interactions-realtime-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsRealtimeConversation"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeConversation"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public enum GoogleInteractionsRealtimeConversation
```


Conversation semantics of a Gemini Live Interactions API model. Maps to
`GoogleInteractionsRealtimeConversation` of `google-interactions-realtime-model-options.ts`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L13)

## Fields

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeConversation_Continuous"></a>

### Continuous


```csharp
Continuous = 1
```


`continuous`: simultaneous audio in both directions with automatic turn-taking, no text input and
only custom function tool updates mid-session.

**Value:** [GoogleInteractionsRealtimeConversation](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L24)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeConversation_TurnBased"></a>

### TurnBased


```csharp
TurnBased = 0
```


`turn-based`: discrete turns with text and audio input and optional manual turn detection.

**Value:** [GoogleInteractionsRealtimeConversation](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L18)
