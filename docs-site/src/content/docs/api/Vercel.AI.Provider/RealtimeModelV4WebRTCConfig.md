---
title: "RealtimeModelV4WebRTCConfig"
description: "Provider-specific setup for the WebRTC event channel. Maps to the result of RealtimeModelV4.getWebRTCConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeModelV4WebRTCConfig"
  hidden: true
---

<a id="Vercel_AI_Provider_RealtimeModelV4WebRTCConfig"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public sealed class RealtimeModelV4WebRTCConfig
```


Provider-specific setup for the WebRTC event channel. Maps to the result of
`RealtimeModelV4.getWebRTCConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4WebRTCConfig.cs#L11)

## Constructors

<a id="Vercel_AI_Provider_RealtimeModelV4WebRTCConfig__ctor_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4WebRTCConfig__ctor_System_String_"></a>

### RealtimeModelV4WebRTCConfig(string)


```csharp
public RealtimeModelV4WebRTCConfig(string dataChannelLabel)
```


Creates a WebRTC config.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `dataChannelLabel` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4WebRTCConfig.cs#L14)

## Properties

<a id="Vercel_AI_Provider_RealtimeModelV4WebRTCConfig_DataChannelLabel_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4WebRTCConfig_DataChannelLabel"></a>

### DataChannelLabel


```csharp
public string DataChannelLabel { get; }
```


The label of the data channel the client opens.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4WebRTCConfig.cs#L21)
