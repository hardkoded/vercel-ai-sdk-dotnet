---
title: "GoogleInteractionsRealtimeModelOptions"
description: "Provider options (providerOptions.google) for Gemini Live Interactions API sessions. Maps to GoogleInteractionsRealtimeModelOptions. Assign it to ProviderOpt..."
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
public sealed class GoogleInteractionsRealtimeModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options (`providerOptions.google`) for Gemini Live Interactions API sessions. Maps to
`GoogleInteractionsRealtimeModelOptions`. Assign it to
[ProviderOptions](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/#Vercel_AI_Provider_RealtimeModelV4SessionConfig_ProviderOptions) as it is, or put [ToJsonObject()](#Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_ToJsonObject) under
its `google` key.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L42)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L45)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_GoogleSearch_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_GoogleSearch"></a>

### GoogleSearch


```csharp
public bool? GoogleSearch { get; set; }
```


Adds the built-in Google Search tool to the session.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L52)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_Language_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


BCP-47 language code for speech, sent with the voice in `speech_config`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L49)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_ThinkingConfig_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_ThinkingConfig"></a>

### ThinkingConfig


```csharp
public GoogleInteractionsRealtimeThinkingConfig? ThinkingConfig { get; set; }
```


Reasoning depth. Model support for each level varies.

**Value:** [GoogleInteractionsRealtimeThinkingConfig](/api/Vercel.AI.Google/GoogleInteractionsRealtimeThinkingConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L55)

## Methods

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_ToJsonObject_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModelOptions_ToJsonObject"></a>

### ToJsonObject()


```csharp
public JsonObject ToJsonObject()
```


Converts the options to the JSON shape the session builder reads from `providerOptions.google`.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModelOptions.cs#L58)
