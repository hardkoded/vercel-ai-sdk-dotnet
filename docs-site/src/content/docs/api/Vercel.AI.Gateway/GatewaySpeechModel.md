---
title: "GatewaySpeechModel"
description: "Gateway speech model, routed through /speech-model. Maps to GatewaySpeechModel in gateway-speech-model.ts. Streaming speech runs over the /speech-model WebSo..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewaySpeechModel"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewaySpeechModel"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewaySpeechModel : IStreamingSpeechCaller, ISpeechModel
```


Gateway speech model, routed through `/speech-model`. Maps to `GatewaySpeechModel` in
`gateway-speech-model.ts`. Streaming speech runs over the `/speech-model` WebSocket.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IStreamingSpeechCaller](/api/Vercel.AI.Operations/IStreamingSpeechCaller/), [ISpeechModel](/api/Vercel.AI.Provider/ISpeechModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewaySpeechModel.cs#L17)

## Constructors

<a id="Vercel_AI_Gateway_GatewaySpeechModel__ctor_"></a>
<a id="Vercel_AI_Gateway_GatewaySpeechModel__ctor_Vercel_AI_Gateway_GatewayProvider_System_String_"></a>

### GatewaySpeechModel(GatewayProvider, string)


```csharp
public GatewaySpeechModel(GatewayProvider provider, string modelId)
```


Creates a Gateway speech model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [GatewayProvider](/api/Vercel.AI.Gateway/GatewayProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewaySpeechModel.cs#L22)

## Properties

<a id="Vercel_AI_Gateway_GatewaySpeechModel_ModelId_"></a>
<a id="Vercel_AI_Gateway_GatewaySpeechModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewaySpeechModel.cs#L32)

<a id="Vercel_AI_Gateway_GatewaySpeechModel_Provider_"></a>
<a id="Vercel_AI_Gateway_GatewaySpeechModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewaySpeechModel.cs#L29)

## Methods

<a id="Vercel_AI_Gateway_GatewaySpeechModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Gateway_GatewaySpeechModel_DoGenerateAsync_Vercel_AI_Operations_SpeechModelCall_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(SpeechModelCall, CancellationToken)


```csharp
public Task<SpeechModelResult> DoGenerateAsync(SpeechModelCall call, CancellationToken cancellationToken)
```


Synthesizes speech. [GenerateSpeech](/api/Vercel.AI.Operations/GenerateSpeech/) calls the [SpeechModelCall](/api/Vercel.AI.Operations/SpeechModelCall/) overload.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [SpeechModelCall](/api/Vercel.AI.Operations/SpeechModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;SpeechModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewaySpeechModel.cs#L87)

<a id="Vercel_AI_Gateway_GatewaySpeechModel_DoGenerateAsync_Vercel_AI_Provider_SpeechCallOptions_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(SpeechCallOptions, CancellationToken)


```csharp
public Task<SpeechResult> DoGenerateAsync(SpeechCallOptions options, CancellationToken cancellationToken)
```


Synthesizes speech with the provider-level call settings.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [SpeechCallOptions](/api/Vercel.AI.Provider/SpeechCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;SpeechResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewaySpeechModel.cs#L35)

<a id="Vercel_AI_Gateway_GatewaySpeechModel_DoStreamAsync_"></a>
<a id="Vercel_AI_Gateway_GatewaySpeechModel_DoStreamAsync_Vercel_AI_Operations_SpeechModelStreamCall_System_Threading_CancellationToken_"></a>

### DoStreamAsync(SpeechModelStreamCall, CancellationToken)


```csharp
public Task<SpeechModelStreamResult> DoStreamAsync(SpeechModelStreamCall call, CancellationToken cancellationToken)
```


Streams speech audio for streamed text input.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [SpeechModelStreamCall](/api/Vercel.AI.Operations/SpeechModelStreamCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;SpeechModelStreamResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewaySpeechModel.cs#L231)

<a id="Vercel_AI_Gateway_GatewaySpeechModel_SplitTextDelta_"></a>
<a id="Vercel_AI_Gateway_GatewaySpeechModel_SplitTextDelta_System_String_"></a>

### SplitTextDelta(string)


```csharp
public static IReadOnlyList<string> SplitTextDelta(string delta)
```


Splits a long text delta into pieces of at most 8 Ki UTF-16 code units without separating a surrogate pair.
Maps to `splitTextDelta`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `delta` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewaySpeechModel.cs#L310)

<a id="Vercel_AI_Gateway_GatewaySpeechModel_ToGatewaySpeechUrl_"></a>
<a id="Vercel_AI_Gateway_GatewaySpeechModel_ToGatewaySpeechUrl_System_String_System_String_"></a>

### ToGatewaySpeechUrl(string, string)


```csharp
public static string ToGatewaySpeechUrl(string baseUrl, string modelId)
```


Gateway streaming speech WebSocket URL: the HTTP(S) base upgraded to WS(S), with the model id in
`?ai-model-id=` (slash-safe for qualified ids like `elevenlabs/eleven-flash-v2.5`). Maps to `toGatewaySpeechUrl`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `baseUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewaySpeechModel.cs#L335)
