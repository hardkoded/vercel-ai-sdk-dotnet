---
title: "XaiVideoModelOptions"
description: "Provider options for xAI video generation, read from providerOptions.xai. Upstream XaiVideoModelOptions and XaiParsedVideoModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiVideoModelOptions"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiVideoModelOptions"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiVideoModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options for xAI video generation, read from `providerOptions.xai`. Upstream `XaiVideoModelOptions` and `XaiParsedVideoModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

Use [Mode](#Vercel_AI_Xai_XaiVideoModelOptions_Mode) to select the operation:

&lt;ul&gt;&lt;li&gt;`edit-video` with [VideoUrl](#Vercel_AI_Xai_XaiVideoModelOptions_VideoUrl): video editing (`POST /v1/videos/edits`).&lt;/li&gt;&lt;li&gt;`extend-video` with [VideoUrl](#Vercel_AI_Xai_XaiVideoModelOptions_VideoUrl): video extension (`POST /v1/videos/extensions`).&lt;/li&gt;&lt;li&gt;`reference-to-video` with [ReferenceImageUrls](#Vercel_AI_Xai_XaiVideoModelOptions_ReferenceImageUrls): R2V generation (`POST /v1/videos/generations`).&lt;/li&gt;&lt;li&gt;No mode: standard generation from text prompts or image input.&lt;/li&gt;&lt;/ul&gt;

Omitting the mode while providing [VideoUrl](#Vercel_AI_Xai_XaiVideoModelOptions_VideoUrl) behaves like `edit-video`. Omitting it while providing [ReferenceImageUrls](#Vercel_AI_Xai_XaiVideoModelOptions_ReferenceImageUrls) behaves like `reference-to-video`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L78)

## Properties

<a id="Vercel_AI_Xai_XaiVideoModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement> AdditionalProperties { get; set; }
```


Options this class does not model. They are sent to the API as they are. Upstream `z.looseObject`.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L121)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_Entries_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L81)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_Keyframes_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_Keyframes"></a>

### Keyframes


```csharp
public IReadOnlyList<XaiVideoKeyframe>? Keyframes { get; set; }
```


Mid-video image anchors (up to 4).

**Value:** [IReadOnlyList&lt;XaiVideoKeyframe&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L100)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_Mode_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_Mode"></a>

### Mode


```csharp
public XaiVideoMode? Mode { get; set; }
```


The operation. Null selects it from the other options.

**Value:** `XaiVideoMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L88)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_OutputUploadUrl_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_OutputUploadUrl"></a>

### OutputUploadUrl


```csharp
public string? OutputUploadUrl { get; set; }
```


Deliver directly to caller-managed storage using an HTTPS signed PUT URL. Upstream `output.uploadUrl`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L109)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_PollIntervalMs_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_PollIntervalMs"></a>

### PollIntervalMs


```csharp
public double? PollIntervalMs { get; set; }
```


Poll interval in milliseconds. Must be positive.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L112)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_PollTimeoutMs_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_PollTimeoutMs"></a>

### PollTimeoutMs


```csharp
public double? PollTimeoutMs { get; set; }
```


Poll timeout in milliseconds. Must be positive.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L115)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_ReferenceImageUrls_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_ReferenceImageUrls"></a>

### ReferenceImageUrls


```csharp
public IReadOnlyList<string>? ReferenceImageUrls { get; set; }
```


Reference image URLs (1-7) for R2V generation.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L94)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_ReferenceVoiceIds_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_ReferenceVoiceIds"></a>

### ReferenceVoiceIds


```csharp
public IReadOnlyList<string>? ReferenceVoiceIds { get; set; }
```


Preset voice ids (up to 3) that give the subject a voice.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L97)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_Resolution_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_Resolution"></a>

### Resolution


```csharp
public XaiVideoResolution? Resolution { get; set; }
```


The output resolution.

**Value:** `XaiVideoResolution?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L118)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_StorageOptions_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_StorageOptions"></a>

### StorageOptions


```csharp
public XaiVideoStorageOptions? StorageOptions { get; set; }
```


Store the generated video in the xAI Files API.

**Value:** [XaiVideoStorageOptions](/api/Vercel.AI.Xai/XaiVideoStorageOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L103)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_User_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


A unique identifier representing the end user, for abuse monitoring.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L106)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_VideoUrl_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_VideoUrl"></a>

### VideoUrl


```csharp
public string? VideoUrl { get; set; }
```


Source video URL to edit or extend.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L91)

## Methods

<a id="Vercel_AI_Xai_XaiVideoModelOptions_Parse_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_Parse_System_Text_Json_JsonElement_"></a>

### Parse(JsonElement)


```csharp
public static XaiVideoModelOptions? Parse(JsonElement providerOptions)
```


Reads `providerOptions.xai`. Returns null when absent. An invalid value throws [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/).
When `output` is present the error carries no details, so a signed upload URL never reaches a message.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptions` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [XaiVideoModelOptions](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L246)

<a id="Vercel_AI_Xai_XaiVideoModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Xai_XaiVideoModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `xai` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value that xAI does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L134)
