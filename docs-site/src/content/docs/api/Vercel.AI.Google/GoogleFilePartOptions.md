---
title: "GoogleFilePartOptions"
description: "Per-file options for Gemini GenerateContent, including tool-result files. Maps to GoogleFilePartOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleFilePartOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleFilePartOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleFilePartOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Per-file options for Gemini GenerateContent, including tool-result files. Maps to `GoogleFilePartOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L244)

## Properties

<a id="Vercel_AI_Google_GoogleFilePartOptions_AudioMetadata_"></a>
<a id="Vercel_AI_Google_GoogleFilePartOptions_AudioMetadata"></a>

### AudioMetadata


```csharp
public GoogleAudioMetadata? AudioMetadata { get; set; }
```


Clip selection for audio.

**Value:** [GoogleAudioMetadata](/api/Vercel.AI.Google/GoogleAudioMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L265)

<a id="Vercel_AI_Google_GoogleFilePartOptions_DocumentMetadata_"></a>
<a id="Vercel_AI_Google_GoogleFilePartOptions_DocumentMetadata"></a>

### DocumentMetadata


```csharp
public GoogleDocumentMetadata? DocumentMetadata { get; set; }
```


Page selection for documents.

**Value:** [GoogleDocumentMetadata](/api/Vercel.AI.Google/GoogleDocumentMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L259)

<a id="Vercel_AI_Google_GoogleFilePartOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleFilePartOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L247)

<a id="Vercel_AI_Google_GoogleFilePartOptions_ImageMetadata_"></a>
<a id="Vercel_AI_Google_GoogleFilePartOptions_ImageMetadata"></a>

### ImageMetadata


```csharp
public GoogleImageMetadata? ImageMetadata { get; set; }
```


Role of an input image in a mask-constrained edit: the editable `BASE_IMAGE`, or the binary PNG `MASK`
whose white pixels may change. Image parts only.

**Value:** [GoogleImageMetadata](/api/Vercel.AI.Google/GoogleImageMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L274)

<a id="Vercel_AI_Google_GoogleFilePartOptions_MediaProcessing_"></a>
<a id="Vercel_AI_Google_GoogleFilePartOptions_MediaProcessing"></a>

### MediaProcessing


```csharp
public GoogleMediaProcessing? MediaProcessing { get; set; }
```


How Gemini processes a video file part: `AUTO` uses static processing for short videos and agentic processing for long ones, `AGENTIC` lets the model navigate the video timeline on demand,
`STATIC` samples frames at a fixed rate.

**Value:** `GoogleMediaProcessing?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L256)

<a id="Vercel_AI_Google_GoogleFilePartOptions_MediaResolution_"></a>
<a id="Vercel_AI_Google_GoogleFilePartOptions_MediaResolution"></a>

### MediaResolution


```csharp
public GoogleMediaResolution? MediaResolution { get; set; }
```


Rendering resolution for this file, including tool-result files.

**Value:** [GoogleMediaResolution](/api/Vercel.AI.Google/GoogleMediaResolution/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L250)

<a id="Vercel_AI_Google_GoogleFilePartOptions_SpreadsheetMetadata_"></a>
<a id="Vercel_AI_Google_GoogleFilePartOptions_SpreadsheetMetadata"></a>

### SpreadsheetMetadata


```csharp
public GoogleSpreadsheetMetadata? SpreadsheetMetadata { get; set; }
```


Sheet selection for spreadsheets.

**Value:** [GoogleSpreadsheetMetadata](/api/Vercel.AI.Google/GoogleSpreadsheetMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L262)

<a id="Vercel_AI_Google_GoogleFilePartOptions_VideoMetadata_"></a>
<a id="Vercel_AI_Google_GoogleFilePartOptions_VideoMetadata"></a>

### VideoMetadata


```csharp
public GoogleVideoMetadata? VideoMetadata { get; set; }
```


Clip selection for video.

**Value:** [GoogleVideoMetadata](/api/Vercel.AI.Google/GoogleVideoMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L268)

## Methods

<a id="Vercel_AI_Google_GoogleFilePartOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleFilePartOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `google` provider options entry of a file part. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option does not match the Google file part options schema. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L280)
