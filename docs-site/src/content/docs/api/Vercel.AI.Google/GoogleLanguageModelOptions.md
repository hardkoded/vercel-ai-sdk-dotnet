---
title: "GoogleLanguageModelOptions"
description: "Provider options of Gemini GenerateContent. Assign it to ProviderOptions as it is. Maps to GoogleLanguageModelOptions of google-language-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleLanguageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleLanguageModelOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public class GoogleLanguageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of Gemini GenerateContent. Assign it to `ProviderOptions` as it is. Maps to
`GoogleLanguageModelOptions` of `google-language-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

**Derived:** [GoogleImageModelOptions](/api/Vercel.AI.Google/GoogleImageModelOptions/), [GoogleVertexImageModelOptions](/api/Vercel.AI.Google/GoogleVertexImageModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L450)

## Properties

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_AudioTimestamp_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_AudioTimestamp"></a>

### AudioTimestamp


```csharp
public bool? AudioTimestamp { get; set; }
```


Enables timestamp understanding for audio-only files.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L483)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_CacheControl_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_CacheControl"></a>

### CacheControl


```csharp
public GoogleCacheControl? CacheControl { get; set; }
```


Controls request-level context caching. [Off](/api/Vercel.AI.Google/GoogleCacheControlMode/#Vercel_AI_Google_GoogleCacheControlMode_Off) opts out of implicit cache writes for the request.

**Value:** [GoogleCacheControl](/api/Vercel.AI.Google/GoogleCacheControl/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L471)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_CachedContent_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_CachedContent"></a>

### CachedContent


```csharp
public string? CachedContent { get; set; }
```


The name of the cached content used as context, as `cachedContents/{cachedContent}`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L468)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ContinuationToken_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ContinuationToken"></a>

### ContinuationToken


```csharp
public string? ContinuationToken { get; set; }
```


The `continuationToken` of a previous response that stopped with `MAX_TOKENS`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L504)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L455)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ImageConfig_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ImageConfig"></a>

### ImageConfig


```csharp
public GoogleImageConfig? ImageConfig { get; set; }
```


Image generation settings: aspect ratio, size, background and more.

**Value:** [GoogleImageConfig](/api/Vercel.AI.Google/GoogleImageConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L492)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_Labels_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_Labels"></a>

### Labels


```csharp
public IReadOnlyDictionary<string, string>? Labels { get; set; }
```


Labels used in billing reports. Vertex AI only.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L486)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_MediaResolution_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_MediaResolution"></a>

### MediaResolution


```csharp
public GoogleMediaResolutionLevel? MediaResolution { get; set; }
```


The media resolution.

**Value:** `GoogleMediaResolutionLevel?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L489)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_RequestType_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_RequestType"></a>

### RequestType


```csharp
public GoogleRequestType? RequestType { get; set; }
```


Sets the `X-Vertex-AI-LLM-Request-Type` header. Vertex AI only.

**Value:** `GoogleRequestType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L510)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ResponseModalities_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ResponseModalities"></a>

### ResponseModalities


```csharp
public IReadOnlyList<GoogleResponseModality>? ResponseModalities { get; set; }
```


The output modalities of the response.

**Value:** [IReadOnlyList&lt;GoogleResponseModality&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L462)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_RetrievalConfig_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_RetrievalConfig"></a>

### RetrievalConfig


```csharp
public GoogleRetrievalConfig? RetrievalConfig { get; set; }
```


Location context for grounding retrieval.

**Value:** [GoogleRetrievalConfig](/api/Vercel.AI.Google/GoogleRetrievalConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L495)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_SafetySettings_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_SafetySettings"></a>

### SafetySettings


```csharp
public IReadOnlyList<GoogleSafetySetting>? SafetySettings { get; set; }
```


The safety settings for blocking unsafe content.

**Value:** [IReadOnlyList&lt;GoogleSafetySetting&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L477)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ServiceTier_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ServiceTier"></a>

### ServiceTier


```csharp
public GoogleServiceTier? ServiceTier { get; set; }
```


The service tier. Gemini API only.

**Value:** `GoogleServiceTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L501)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_SharedRequestType_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_SharedRequestType"></a>

### SharedRequestType


```csharp
public GoogleSharedRequestType? SharedRequestType { get; set; }
```


Selects a shared (PayGo) tier through the `X-Vertex-AI-LLM-Shared-Request-Type` header. Vertex AI only.

**Value:** `GoogleSharedRequestType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L507)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_StreamFunctionCallArguments_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_StreamFunctionCallArguments"></a>

### StreamFunctionCallArguments


```csharp
public bool? StreamFunctionCallArguments { get; set; }
```


Streams function call arguments incrementally. Vertex AI only, Gemini 3 and later.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L498)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_StructuredOutputs_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_StructuredOutputs"></a>

### StructuredOutputs


```csharp
public bool? StructuredOutputs { get; set; }
```


Enables structured output. The default is true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L474)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ThinkingConfig_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ThinkingConfig"></a>

### ThinkingConfig


```csharp
public GoogleThinkingConfig? ThinkingConfig { get; set; }
```


The thinking configuration.

**Value:** [GoogleThinkingConfig](/api/Vercel.AI.Google/GoogleThinkingConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L465)

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_Threshold_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_Threshold"></a>

### Threshold


```csharp
public GoogleHarmBlockThreshold? Threshold { get; set; }
```


The block threshold.

**Value:** `GoogleHarmBlockThreshold?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L480)

## Methods

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the `google` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value Google does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L514)
