---
title: "MistralRealtimeModelOptions"
description: "Mistral voice agent options. Maps to mistralRealtimeModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "MistralRealtimeModelOptions"
  hidden: true
---

<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions"></a>

Namespace: [Vercel.AI.Mistral](/api/Vercel.AI.Mistral/)


```csharp
public sealed class MistralRealtimeModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Mistral voice agent options. Maps to `mistralRealtimeModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralRealtimeModelOptions.cs#L87)

## Properties

<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_AgentId_"></a>
<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_AgentId"></a>

### AgentId


```csharp
public string? AgentId { get; init; }
```


Saved agent whose configuration is overridden for this session. Maps to `agentId`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralRealtimeModelOptions.cs#L207)

<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_AgentVersion_"></a>
<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_AgentVersion"></a>

### AgentVersion


```csharp
public int? AgentVersion { get; init; }
```


Version of the saved agent. Omit to use its latest version. Maps to `agentVersion`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralRealtimeModelOptions.cs#L210)

<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_Entries_"></a>
<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralRealtimeModelOptions.cs#L90)

<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_Stt_"></a>
<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_Stt"></a>

### Stt


```csharp
public MistralRealtimeSttOptions? Stt { get; init; }
```


Speech recognition settings. Maps to `stt`.

**Value:** [MistralRealtimeSttOptions](/api/Vercel.AI.Mistral/MistralRealtimeSttOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralRealtimeModelOptions.cs#L195)

<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_Tts_"></a>
<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_Tts"></a>

### Tts


```csharp
public MistralRealtimeTtsOptions? Tts { get; init; }
```


Speech synthesis settings. Maps to `tts`.

**Value:** [MistralRealtimeTtsOptions](/api/Vercel.AI.Mistral/MistralRealtimeTtsOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralRealtimeModelOptions.cs#L198)

<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_Turn_"></a>
<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_Turn"></a>

### Turn


```csharp
public MistralRealtimeTurnOptions? Turn { get; init; }
```


Interruptions and reminders. Maps to `turn`.

**Value:** [MistralRealtimeTurnOptions](/api/Vercel.AI.Mistral/MistralRealtimeTurnOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralRealtimeModelOptions.cs#L201)

<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_WelcomeMessage_"></a>
<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_WelcomeMessage"></a>

### WelcomeMessage


```csharp
public string? WelcomeMessage { get; init; }
```


Text spoken when the session connects. Maps to `welcomeMessage`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralRealtimeModelOptions.cs#L204)

## Methods

<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_BuildMistralRealtimeSessionConfig_"></a>
<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_BuildMistralRealtimeSessionConfig_Vercel_AI_Provider_RealtimeModelV4SessionConfig_System_String_System_Boolean_"></a>

### BuildMistralRealtimeSessionConfig(RealtimeModelV4SessionConfig, string?, bool)


```csharp
public static JsonObject BuildMistralRealtimeSessionConfig(RealtimeModelV4SessionConfig config, string? modelId = null, bool update = false)
```


Builds the REST configuration, or with `update` the subset accepted by `session.update`.
Maps to `buildMistralRealtimeSessionConfig`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `config` | [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `update` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

**Exceptions**

| Type | Condition |
| --- | --- |
| [UnsupportedFunctionalityException](/api/Vercel.AI.Operations/UnsupportedFunctionalityException/) | A setting the managed voice agent cannot honor. |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | A provider option is invalid. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralRealtimeModelOptions.cs#L246)

<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_Parse_"></a>
<a id="Vercel_AI_Mistral_MistralRealtimeModelOptions_Parse_System_Text_Json_JsonElement_"></a>

### Parse(JsonElement)


```csharp
public static MistralRealtimeModelOptions? Parse(JsonElement providerOptions)
```


Parses `providerOptions.mistral` with a strict schema: unknown keys and out-of-range values are rejected.
Maps to `parseProviderOptions` with `mistralRealtimeModelOptions`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptions` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [MistralRealtimeModelOptions](./)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has the wrong shape or is out of range. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralRealtimeModelOptions.cs#L217)
