---
title: "GoogleLanguageModelInteractionsOptions"
description: "Provider options of google.Interactions(...) calls. Assign it to ProviderOptions as it is. Maps to GoogleLanguageModelInteractionsOptions of google-interacti..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleLanguageModelInteractionsOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleLanguageModelInteractionsOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of `google.Interactions(...)` calls. Assign it to `ProviderOptions` as it is. Maps to
`GoogleLanguageModelInteractionsOptions` of `google-interactions-language-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L439)

## Properties

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Agent_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Agent"></a>

### Agent


```csharp
public string? Agent { get; set; }
```


The agent to call.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L454)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_AgentConfig_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_AgentConfig"></a>

### AgentConfig


```csharp
public GoogleInteractionsAgentConfig? AgentConfig { get; set; }
```


The agent configuration.

**Value:** [GoogleInteractionsAgentConfig](/api/Vercel.AI.Google/GoogleInteractionsAgentConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L457)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Background_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Background"></a>

### Background


```csharp
public bool? Background { get; set; }
```


Runs the interaction in the background and polls until it completes.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L496)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L442)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Environment_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Environment"></a>

### Environment


```csharp
public GoogleInteractionsEnvironment? Environment { get; set; }
```


The sandbox environment of an agent call.

**Value:** [GoogleInteractionsEnvironment](/api/Vercel.AI.Google/GoogleInteractionsEnvironment/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L499)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ImageConfig_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ImageConfig"></a>

### ImageConfig


```csharp
public GoogleInteractionsImageConfig? ImageConfig { get; set; }
```


Image settings. Deprecated upstream: use [ResponseFormat](#Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ResponseFormat) with a [GoogleInteractionsImageResponseFormat](/api/Vercel.AI.Google/GoogleInteractionsImageResponseFormat/).

**Value:** [GoogleInteractionsImageConfig](/api/Vercel.AI.Google/GoogleInteractionsImageConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L469)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ImageTask_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ImageTask"></a>

### ImageTask


```csharp
public GoogleImageTask? ImageTask { get; set; }
```


The image task, sent as `generation_config.image_config.task`.

**Value:** `GoogleImageTask?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L475)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_InteractionId_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_InteractionId"></a>

### InteractionId


```csharp
public string? InteractionId { get; set; }
```


The interaction id the SDK sets on assistant messages.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L490)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Labels_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Labels"></a>

### Labels


```csharp
public IReadOnlyDictionary<string, string>? Labels { get; set; }
```


User-defined request metadata, including `safety_identifier`.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L445)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_MediaResolution_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_MediaResolution"></a>

### MediaResolution


```csharp
public GoogleInteractionsMediaResolution? MediaResolution { get; set; }
```


The media resolution.

**Value:** `GoogleInteractionsMediaResolution?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L472)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_PollingTimeoutMs_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_PollingTimeoutMs"></a>

### PollingTimeoutMs


```csharp
public int? PollingTimeoutMs { get; set; }
```


The maximum time in milliseconds to poll a background interaction. The default is 30 minutes.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L493)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_PreviousInteractionId_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_PreviousInteractionId"></a>

### PreviousInteractionId


```csharp
public string? PreviousInteractionId { get; set; }
```


The interaction this one continues. Earlier turns of that interaction are not sent again.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L448)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ResponseFormat_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ResponseFormat"></a>

### ResponseFormat


```csharp
public IReadOnlyList<GoogleInteractionsResponseFormat>? ResponseFormat { get; set; }
```


Output-format entries for image, audio, video or non-JSON text outputs. They are sent in order.

**Value:** [IReadOnlyList&lt;GoogleInteractionsResponseFormat&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L466)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ResponseModalities_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ResponseModalities"></a>

### ResponseModalities


```csharp
public IReadOnlyList<GoogleInteractionsResponseModality>? ResponseModalities { get; set; }
```


The output modalities.

**Value:** [IReadOnlyList&lt;GoogleInteractionsResponseModality&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L478)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ServiceTier_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ServiceTier"></a>

### ServiceTier


```csharp
public GoogleServiceTier? ServiceTier { get; set; }
```


The service tier.

**Value:** `GoogleServiceTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L481)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Signature_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Signature"></a>

### Signature


```csharp
public string? Signature { get; set; }
```


The signature of a `thought` or `function_call` block, round-tripped unchanged.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L487)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Store_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_Store"></a>

### Store


```csharp
public bool? Store { get; set; }
```


Whether the interaction is stored.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L451)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_SystemInstruction_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_SystemInstruction"></a>

### SystemInstruction


```csharp
public string? SystemInstruction { get; set; }
```


An alternative to a system message. A system message wins and a warning is emitted when both are set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L484)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ThinkingLevel_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ThinkingLevel"></a>

### ThinkingLevel


```csharp
public GoogleThinkingLevel? ThinkingLevel { get; set; }
```


The thinking depth.

**Value:** `GoogleThinkingLevel?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L460)

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ThinkingSummaries_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ThinkingSummaries"></a>

### ThinkingSummaries


```csharp
public GoogleInteractionsThinkingSummaries? ThinkingSummaries { get; set; }
```


Whether the model returns thinking summaries.

**Value:** `GoogleInteractionsThinkingSummaries?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L463)

## Methods

<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelInteractionsOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `google` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value the Interactions API does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L503)
