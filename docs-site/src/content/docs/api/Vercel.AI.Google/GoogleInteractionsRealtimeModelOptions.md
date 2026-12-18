---
title: "GoogleInteractionsRealtimeModelOptions"
description: "Provider options (providerOptions.google) for Gemini Live Interactions API sessions. Maps to GoogleInteractionsRealtimeModelOptions. Put ToJsonObject() under..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsRealtimeModelOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsRealtimeModelOptions
```


Provider options (`providerOptions.google`) for Gemini Live Interactions API sessions. Maps to
`GoogleInteractionsRealtimeModelOptions`. Put [ToJsonObject()](#Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_ToJsonObject) under the `google` key of
[ProviderOptions](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/#Vercel_AI_Provider_RealtimeModelV4SessionConfig_ProviderOptions).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L39)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_GoogleSearch_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_GoogleSearch"></a>

### GoogleSearch


```csharp
public bool? GoogleSearch { get; set; }
```


Adds the built-in Google Search tool to the session.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L45)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_Language_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


BCP-47 language code for speech, sent with the voice in `speech_config`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L42)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_ThinkingConfig_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_ThinkingConfig"></a>

### ThinkingConfig


```csharp
public GoogleInteractionsRealtimeThinkingConfig? ThinkingConfig { get; set; }
```


Reasoning depth. Model support for each level varies.

**Value:** [GoogleInteractionsRealtimeThinkingConfig](/api/Vercel.AI.Google/GoogleInteractionsRealtimeThinkingConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L48)

## Methods

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_ToJsonObject_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_ToJsonObject"></a>

### ToJsonObject()


```csharp
public JsonObject ToJsonObject()
```


Converts the options to the JSON shape the session builder reads from `providerOptions.google`.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L51)
