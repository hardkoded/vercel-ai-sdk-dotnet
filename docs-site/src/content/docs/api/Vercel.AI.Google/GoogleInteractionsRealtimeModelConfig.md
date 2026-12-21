---
title: "GoogleInteractionsRealtimeModelConfig"
description: "Settings of GoogleInteractionsRealtimeModel. Maps to GoogleInteractionsRealtimeModelConfig, which is GoogleRealtimeModelConfig plus conversation."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsRealtimeModelConfig"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelConfig"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsRealtimeModelConfig
```


Settings of [GoogleInteractionsRealtimeModel](/api/Vercel.AI.Google/GoogleInteractionsRealtimeModel/). Maps to `GoogleInteractionsRealtimeModelConfig`,
which is `GoogleRealtimeModelConfig` plus `conversation`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L17)

## Constructors

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelConfig__ctor_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelConfig__ctor_System_String_System_String_System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String____"></a>

### `GoogleInteractionsRealtimeModelConfig(string, string, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>>)`


```csharp
public GoogleInteractionsRealtimeModelConfig(string provider, string baseUrl, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers)
```


Creates a config.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `baseUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `headers` | [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L20)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelConfig_BaseUrl_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelConfig_BaseUrl"></a>

### BaseUrl


```csharp
public string BaseUrl { get; }
```


API base URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L35)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelConfig_Conversation_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelConfig_Conversation"></a>

### Conversation


```csharp
public GoogleInteractionsRealtimeConversation? Conversation { get; set; }
```


Conversation semantics. Defaults to [TurnBased](/api/Vercel.AI.Google/GoogleInteractionsRealtimeConversation/#Vercel_AI_Google_GoogleInteractionsRealtimeConversation_TurnBased).

**Value:** `GoogleInteractionsRealtimeConversation?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L41)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelConfig_Headers_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelConfig_Headers"></a>

### Headers


```csharp
public Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> Headers { get; }
```


Resolves the request headers, including the credential.

**Value:** [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L38)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelConfig_Provider_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelConfig_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id, for example `google.realtime`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L32)
