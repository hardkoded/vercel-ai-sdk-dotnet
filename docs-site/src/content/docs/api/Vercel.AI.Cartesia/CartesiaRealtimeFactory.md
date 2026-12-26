---
title: "CartesiaRealtimeFactory"
description: "Creates Cartesia realtime models and client secrets. Maps to experimental_realtime."
editUrl: false
prev: false
next: false
sidebar:
  label: "CartesiaRealtimeFactory"
  hidden: true
---

<a id="Vercel_AI_Cartesia_CartesiaRealtimeFactory"></a>

Namespace: [Vercel.AI.Cartesia](/api/Vercel.AI.Cartesia/)


```csharp
public sealed class CartesiaRealtimeFactory
```


Creates Cartesia realtime models and client secrets. Maps to `experimental_realtime`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L550)

## Methods

<a id="Vercel_AI_Cartesia_CartesiaRealtimeFactory_GetTokenAsync_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeFactory_GetTokenAsync_System_String_Vercel_AI_Provider_RealtimeModelV4SessionConfig_System_Nullable_System_Int32__System_Threading_CancellationToken_"></a>

### GetTokenAsync(string, RealtimeModelV4SessionConfig?, int?, CancellationToken)


```csharp
public Task<CartesiaRealtimeClientSecret> GetTokenAsync(string model, RealtimeModelV4SessionConfig? sessionConfig = null, int? expiresAfterSeconds = null, CancellationToken cancellationToken = default)
```


Server-only: mints a client secret for a browser session. Maps to `getToken`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `sessionConfig` | [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/) |  |
| `expiresAfterSeconds` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;CartesiaRealtimeClientSecret&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L578)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeFactory_Model_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeFactory_Model_System_String_"></a>

### Model(string)


```csharp
public CartesiaRealtimeModel Model(string modelId)
```


Creates a realtime Ink speech-to-text model. Maps to calling the factory with a model id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [CartesiaRealtimeModel](/api/Vercel.AI.Cartesia/CartesiaRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L560)
