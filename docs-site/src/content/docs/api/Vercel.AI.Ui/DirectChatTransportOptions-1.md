---
title: "DirectChatTransportOptions<TCallOptions>"
description: "Options of DirectChatTransport%601. Maps to DirectChatTransportOptions with a CALLOPTIONS type."
editUrl: false
prev: false
next: false
sidebar:
  label: "DirectChatTransportOptions<TCallOptions>"
  hidden: true
---

<a id="Vercel_AI_Ui_DirectChatTransportOptions_1"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public class DirectChatTransportOptions<TCallOptions>
```


Options of `DirectChatTransport%601`. Maps to `DirectChatTransportOptions` with a `CALL_OPTIONS` type.

**Type parameters**

| Name | Description |
| --- | --- |
| `TCallOptions` | The type of the call options of the agent. Maps to `CALL_OPTIONS`. |

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L31)

## Properties

<a id="Vercel_AI_Ui_DirectChatTransportOptions_1_Agent_"></a>
<a id="Vercel_AI_Ui_DirectChatTransportOptions_1_Agent"></a>

### Agent


```csharp
public IAgent<TCallOptions>? Agent { get; init; }
```


The agent to use for generating responses. Maps to `agent`.

**Value:** `IAgent&lt;TCallOptions&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L34)

<a id="Vercel_AI_Ui_DirectChatTransportOptions_1_Options_"></a>
<a id="Vercel_AI_Ui_DirectChatTransportOptions_1_Options"></a>

### Options


```csharp
public TCallOptions? Options { get; init; }
```


Options to pass to the agent when calling it. Maps to `options`.

**Value:** `TCallOptions`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L37)

<a id="Vercel_AI_Ui_DirectChatTransportOptions_1_UIMessageStreamOptions_"></a>
<a id="Vercel_AI_Ui_DirectChatTransportOptions_1_UIMessageStreamOptions"></a>

### UIMessageStreamOptions


```csharp
public UIMessageStreamOptions? UIMessageStreamOptions { get; init; }
```


The UI message stream options, the `...UIMessageStreamOptions` rest of the upstream options.
Its [OnFinish](/api/Vercel.AI.AspNetCore/UIMessageStreamOptions/#Vercel_AI_AspNetCore_UIMessageStreamOptions_OnFinish) is ignored, and its
[OriginalMessages](/api/Vercel.AI.AspNetCore/UIMessageStreamOptions/#Vercel_AI_AspNetCore_UIMessageStreamOptions_OriginalMessages) default to the validated messages.

**Value:** [UIMessageStreamOptions](/api/Vercel.AI.AspNetCore/UIMessageStreamOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L44)
