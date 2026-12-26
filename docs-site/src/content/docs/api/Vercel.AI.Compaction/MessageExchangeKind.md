---
title: "MessageExchangeKind"
description: "Classification of an atomic exchange group returned by GroupMessageExchanges(IReadOnlyList<ModelMessage>). Maps to MessageExchangeKind."
editUrl: false
prev: false
next: false
sidebar:
  label: "MessageExchangeKind"
  hidden: true
---

<a id="Vercel_AI_Compaction_MessageExchangeKind"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public enum MessageExchangeKind
```


Classification of an atomic exchange group returned by [GroupMessageExchanges(IReadOnlyList&lt;ModelMessage&gt;)](/api/Vercel.AI.Compaction/MessageExchanges/#Vercel_AI_Compaction_MessageExchanges_GroupMessageExchanges_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ModelMessage__). Maps to `MessageExchangeKind`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L10)

## Fields

<a id="Vercel_AI_Compaction_MessageExchangeKind_Assistant"></a>

### Assistant


```csharp
Assistant = 3
```


An assistant message with no tool activity.

**Value:** [MessageExchangeKind](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L22)

<a id="Vercel_AI_Compaction_MessageExchangeKind_Custom"></a>

### Custom


```csharp
Custom = 1
```


An assistant message that has only provider `custom` parts.

**Value:** [MessageExchangeKind](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L16)

<a id="Vercel_AI_Compaction_MessageExchangeKind_System"></a>

### System


```csharp
System = 0
```


A system message.

**Value:** [MessageExchangeKind](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L13)

<a id="Vercel_AI_Compaction_MessageExchangeKind_ToolExchange"></a>

### ToolExchange


```csharp
ToolExchange = 4
```


An assistant tool call or approval request with the tool messages that answer it.

**Value:** [MessageExchangeKind](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L25)

<a id="Vercel_AI_Compaction_MessageExchangeKind_User"></a>

### User


```csharp
User = 2
```


A user message.

**Value:** [MessageExchangeKind](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L19)
