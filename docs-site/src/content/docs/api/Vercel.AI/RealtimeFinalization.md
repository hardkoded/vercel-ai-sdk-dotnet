---
title: "RealtimeFinalization"
description: "How a realtime session ended. Maps to the finalization union of RealtimeSessionState."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeFinalization"
  hidden: true
---

<a id="Vercel_AI_RealtimeFinalization"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public enum RealtimeFinalization
```


How a realtime session ended. Maps to the `finalization` union of `RealtimeSessionState`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L10)

## Fields

<a id="Vercel_AI_RealtimeFinalization_Confirmed"></a>

### Confirmed


```csharp
Confirmed = 1
```


The provider confirmed the end of the session. Maps to `'confirmed'`.

**Value:** [RealtimeFinalization](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L16)

<a id="Vercel_AI_RealtimeFinalization_Pending"></a>

### Pending


```csharp
Pending = 0
```


Final usage has not arrived. Maps to `'pending'`.

**Value:** [RealtimeFinalization](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L13)

<a id="Vercel_AI_RealtimeFinalization_Unconfirmed"></a>

### Unconfirmed


```csharp
Unconfirmed = 2
```


The session ended without a confirmation. Maps to `'unconfirmed'`.

**Value:** [RealtimeFinalization](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L19)
