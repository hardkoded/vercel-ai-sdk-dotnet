---
title: "GladiaTranscriptionModelOptions"
description: "Gladia transcription options, sent under providerOptions.gladia. Assign it to GladiaTranscriptionRequest.ProviderOptions as it is. Maps to GladiaTranscriptio..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GladiaTranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions"></a>

Namespace: [Vercel.AI.Gladia](/api/Vercel.AI.Gladia/)


```csharp
public sealed class GladiaTranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Gladia transcription options, sent under `providerOptions.gladia`. Assign it to
`GladiaTranscriptionRequest.ProviderOptions` as it is. Maps to `GladiaTranscriptionModelOptions` of
`gladia-transcription-model-options.ts`. Source of truth: https://api.gladia.io/openapi.json,
InitTranscriptionRequest.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L460)

## Properties

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_AudioToLlm_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_AudioToLlm"></a>

### AudioToLlm


```csharp
public bool? AudioToLlm { get; set; }
```


Whether to run prompts on the audio.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L547)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_AudioToLlmConfig_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_AudioToLlmConfig"></a>

### AudioToLlmConfig


```csharp
public GladiaAudioToLlmConfig? AudioToLlmConfig { get; set; }
```


Configuration of the audio to LLM step.

**Value:** [GladiaAudioToLlmConfig](/api/Vercel.AI.Gladia/GladiaAudioToLlmConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L550)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Callback_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Callback"></a>

### Callback


```csharp
public bool? Callback { get; set; }
```


Whether to enable a callback when the transcription is complete.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L490)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CallbackConfig_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CallbackConfig"></a>

### CallbackConfig


```csharp
public GladiaCallbackConfig? CallbackConfig { get; set; }
```


Configuration of the callback.

**Value:** [GladiaCallbackConfig](/api/Vercel.AI.Gladia/GladiaCallbackConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L493)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Chapterization_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Chapterization"></a>

### Chapterization


```csharp
public bool? Chapterization { get; set; }
```


Whether to split the transcription into chapters. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L526)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CodeSwitchingConfig_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CodeSwitchingConfig"></a>

### CodeSwitchingConfig


```csharp
public GladiaCodeSwitchingConfig? CodeSwitchingConfig { get; set; }
```


Configuration for code switching. Deprecated upstream: use [LanguageConfig](#Vercel_AI_Gladia_GladiaTranscriptionModelOptions_LanguageConfig).

**Value:** [GladiaCodeSwitchingConfig](/api/Vercel.AI.Gladia/GladiaCodeSwitchingConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L481)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_ContextPrompt_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_ContextPrompt"></a>

### ContextPrompt


```csharp
public string? ContextPrompt { get; set; }
```


Context to guide the transcription. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L466)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CustomMetadata_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CustomMetadata"></a>

### CustomMetadata


```csharp
public IReadOnlyDictionary<string, string>? CustomMetadata { get; set; }
```


Custom metadata attached to the transcription.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L559)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CustomSpelling_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CustomSpelling"></a>

### CustomSpelling


```csharp
public bool? CustomSpelling { get; set; }
```


Whether to apply custom spelling.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L532)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CustomSpellingConfig_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CustomSpellingConfig"></a>

### CustomSpellingConfig


```csharp
public GladiaCustomSpellingConfig? CustomSpellingConfig { get; set; }
```


Configuration of the custom spelling.

**Value:** [GladiaCustomSpellingConfig](/api/Vercel.AI.Gladia/GladiaCustomSpellingConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L535)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CustomVocabulary_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CustomVocabulary"></a>

### CustomVocabulary


```csharp
public bool? CustomVocabulary { get; set; }
```


Whether to use custom vocabulary. The terms go in [CustomVocabularyConfig](#Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CustomVocabularyConfig).

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L469)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CustomVocabularyConfig_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_CustomVocabularyConfig"></a>

### CustomVocabularyConfig


```csharp
public GladiaCustomVocabularyConfig? CustomVocabularyConfig { get; set; }
```


Custom vocabulary configuration.

**Value:** [GladiaCustomVocabularyConfig](/api/Vercel.AI.Gladia/GladiaCustomVocabularyConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L472)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_DetectLanguage_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_DetectLanguage"></a>

### DetectLanguage


```csharp
public bool? DetectLanguage { get; set; }
```


Whether to detect the language automatically. Deprecated upstream: use [LanguageConfig](#Vercel_AI_Gladia_GladiaTranscriptionModelOptions_LanguageConfig).

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L475)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Diarization_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Diarization"></a>

### Diarization


```csharp
public bool? Diarization { get; set; }
```


Whether to enable speaker diarization.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L502)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_DiarizationConfig_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_DiarizationConfig"></a>

### DiarizationConfig


```csharp
public GladiaDiarizationConfig? DiarizationConfig { get; set; }
```


Configuration of the diarization.

**Value:** [GladiaDiarizationConfig](/api/Vercel.AI.Gladia/GladiaDiarizationConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L505)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_DisplayMode_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_DisplayMode"></a>

### DisplayMode


```csharp
public bool? DisplayMode { get; set; }
```


Whether to enable display mode. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L565)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_EnableCodeSwitching_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_EnableCodeSwitching"></a>

### EnableCodeSwitching


```csharp
public bool? EnableCodeSwitching { get; set; }
```


Whether to enable code switching. Deprecated upstream: use [LanguageConfig](#Vercel_AI_Gladia_GladiaTranscriptionModelOptions_LanguageConfig).

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L478)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L463)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


Specific language for transcription. Deprecated upstream: use [LanguageConfig](#Vercel_AI_Gladia_GladiaTranscriptionModelOptions_LanguageConfig).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L484)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_LanguageConfig_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_LanguageConfig"></a>

### LanguageConfig


```csharp
public GladiaLanguageConfig? LanguageConfig { get; set; }
```


Language configuration for transcription.

**Value:** [GladiaLanguageConfig](/api/Vercel.AI.Gladia/GladiaLanguageConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L487)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Moderation_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Moderation"></a>

### Moderation


```csharp
public bool? Moderation { get; set; }
```


Whether to moderate the content. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L520)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_NameConsistency_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_NameConsistency"></a>

### NameConsistency


```csharp
public bool? NameConsistency { get; set; }
```


Whether to keep names consistent. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L529)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_NamedEntityRecognition_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_NamedEntityRecognition"></a>

### NamedEntityRecognition


```csharp
public bool? NamedEntityRecognition { get; set; }
```


Whether to recognize named entities.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L523)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_PiiRedaction_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_PiiRedaction"></a>

### PiiRedaction


```csharp
public bool? PiiRedaction { get; set; }
```


Whether to redact personally identifiable information.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L553)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_PiiRedactionConfig_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_PiiRedactionConfig"></a>

### PiiRedactionConfig


```csharp
public GladiaPiiRedactionConfig? PiiRedactionConfig { get; set; }
```


Configuration of the PII redaction.

**Value:** [GladiaPiiRedactionConfig](/api/Vercel.AI.Gladia/GladiaPiiRedactionConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L556)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_PollIntervalMs_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_PollIntervalMs"></a>

### PollIntervalMs


```csharp
public int? PollIntervalMs { get; set; }
```


Polling interval in milliseconds. Defaults to 3000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L571)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_PollTimeoutMs_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_PollTimeoutMs"></a>

### PollTimeoutMs


```csharp
public int? PollTimeoutMs { get; set; }
```


Maximum wait time in milliseconds for the transcription. Defaults to 60000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L574)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_PunctuationEnhanced_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_PunctuationEnhanced"></a>

### PunctuationEnhanced


```csharp
public bool? PunctuationEnhanced { get; set; }
```


Whether to enhance punctuation in the transcription.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L568)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Sentences_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Sentences"></a>

### Sentences


```csharp
public bool? Sentences { get; set; }
```


Whether to include sentence-level segmentation.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L562)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_SentimentAnalysis_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_SentimentAnalysis"></a>

### SentimentAnalysis


```csharp
public bool? SentimentAnalysis { get; set; }
```


Whether to analyze sentiment.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L544)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_StructuredDataExtraction_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_StructuredDataExtraction"></a>

### StructuredDataExtraction


```csharp
public bool? StructuredDataExtraction { get; set; }
```


Whether to extract structured data. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L538)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_StructuredDataExtractionConfig_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_StructuredDataExtractionConfig"></a>

### StructuredDataExtractionConfig


```csharp
public GladiaStructuredDataExtractionConfig? StructuredDataExtractionConfig { get; set; }
```


Configuration of the structured data extraction. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.

**Value:** [GladiaStructuredDataExtractionConfig](/api/Vercel.AI.Gladia/GladiaStructuredDataExtractionConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L541)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Subtitles_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Subtitles"></a>

### Subtitles


```csharp
public bool? Subtitles { get; set; }
```


Whether to generate subtitles.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L496)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_SubtitlesConfig_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_SubtitlesConfig"></a>

### SubtitlesConfig


```csharp
public GladiaSubtitlesConfig? SubtitlesConfig { get; set; }
```


Configuration of the subtitles.

**Value:** [GladiaSubtitlesConfig](/api/Vercel.AI.Gladia/GladiaSubtitlesConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L499)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Summarization_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Summarization"></a>

### Summarization


```csharp
public bool? Summarization { get; set; }
```


Whether to generate a summary.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L514)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_SummarizationConfig_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_SummarizationConfig"></a>

### SummarizationConfig


```csharp
public GladiaSummarizationConfig? SummarizationConfig { get; set; }
```


Configuration of the summary.

**Value:** [GladiaSummarizationConfig](/api/Vercel.AI.Gladia/GladiaSummarizationConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L517)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Translation_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_Translation"></a>

### Translation


```csharp
public bool? Translation { get; set; }
```


Whether to translate the transcription.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L508)

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_TranslationConfig_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_TranslationConfig"></a>

### TranslationConfig


```csharp
public GladiaTranslationConfig? TranslationConfig { get; set; }
```


Configuration of the translation.

**Value:** [GladiaTranslationConfig](/api/Vercel.AI.Gladia/GladiaTranslationConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L511)

## Methods

<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Gladia_GladiaTranscriptionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `gladia`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has the wrong value. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L578)
