---
title: "GoogleRealtimeModelOptions"
description: "Google realtime provider options, read from providerOptions.google. Maps to GoogleRealtimeModelOptions of google-realtime-model-options.ts. Assign it to Prov..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleRealtimeModelOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleRealtimeModelOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleRealtimeModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Google realtime provider options, read from `providerOptions.google`. Maps to
`GoogleRealtimeModelOptions` of `google-realtime-model-options.ts`. Assign it to
[ProviderOptions](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/#Vercel_AI_Provider_RealtimeModelV4SessionConfig_ProviderOptions) as it is, or put [ToJsonObject()](#Vercel_AI_Google_GoogleRealtimeModelOptions_ToJsonObject) under
its `google` key.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleRealtimeModelOptions.cs#L70)

## Properties

<a id="Vercel_AI_Google_GoogleRealtimeModelOptions_DefaultToolBehavior_"></a>
<a id="Vercel_AI_Google_GoogleRealtimeModelOptions_DefaultToolBehavior"></a>

### DefaultToolBehavior


```csharp
public string? DefaultToolBehavior { get; set; }
```


Default `behavior` stamped onto every function declaration in the session setup: `BLOCKING` or
`NON_BLOCKING`. Background-reasoning models accept only `NON_BLOCKING`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleRealtimeModelOptions.cs#L92)

<a id="Vercel_AI_Google_GoogleRealtimeModelOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleRealtimeModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleRealtimeModelOptions.cs#L73)

<a id="Vercel_AI_Google_GoogleRealtimeModelOptions_ThinkingConfig_"></a>
<a id="Vercel_AI_Google_GoogleRealtimeModelOptions_ThinkingConfig"></a>

### ThinkingConfig


```csharp
public GoogleRealtimeThinkingConfig? ThinkingConfig { get; set; }
```


Gemini Live thinking configuration. Supported by Live models with background reasoning (for example
`gemini-3.8-live-extended-thinking`). Not supported by latency-optimized models (for example `gemini-3.8-live`).

**Value:** [GoogleRealtimeThinkingConfig](/api/Vercel.AI.Google/GoogleRealtimeThinkingConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleRealtimeModelOptions.cs#L86)

<a id="Vercel_AI_Google_GoogleRealtimeModelOptions_TranslationConfig_"></a>
<a id="Vercel_AI_Google_GoogleRealtimeModelOptions_TranslationConfig"></a>

### TranslationConfig


```csharp
public GoogleRealtimeTranslationConfig? TranslationConfig { get; set; }
```


Gemini Live Translation configuration. Required for `gemini-3.5-live-translate-preview` when translating
speech to a target language.

**Value:** [GoogleRealtimeTranslationConfig](/api/Vercel.AI.Google/GoogleRealtimeTranslationConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleRealtimeModelOptions.cs#L80)

## Methods

<a id="Vercel_AI_Google_GoogleRealtimeModelOptions_ToJsonObject_"></a>
<a id="Vercel_AI_Google_GoogleRealtimeModelOptions_ToJsonObject"></a>

### ToJsonObject()


```csharp
public JsonObject ToJsonObject()
```


Converts the options to the JSON shape the session builder reads from `providerOptions.google`.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleRealtimeModelOptions.cs#L95)
