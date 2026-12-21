---
title: "GoogleLanguageModelOptions"
description: "Provider options of Gemini GenerateContent, set under providerOptions.google. Only CacheControl is typed so far. Maps to GoogleLanguageModelOptions."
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
public sealed class GoogleLanguageModelOptions
```


Provider options of Gemini GenerateContent, set under `providerOptions.google`. Only [CacheControl](#Vercel_AI_Google_GoogleLanguageModelOptions_CacheControl) is
typed so far. Maps to `GoogleLanguageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L22)

## Properties

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_CacheControl_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_CacheControl"></a>

### CacheControl


```csharp
public GoogleCacheControl? CacheControl { get; set; }
```


Controls request-level context caching. `Mode = "OFF"` opts out of implicit cache writes for the request.

**Value:** [GoogleCacheControl](/api/Vercel.AI.Google/GoogleCacheControl/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L25)

## Methods

<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `google` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | [CacheControl](#Vercel_AI_Google_GoogleLanguageModelOptions_CacheControl) has a mode other than `OFF`. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L29)
