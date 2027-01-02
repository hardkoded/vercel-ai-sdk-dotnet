---
title: "GoogleTokenUsage"
description: "Token usage converted from Gemini usageMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleTokenUsage"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleTokenUsage"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleTokenUsage
```


Token usage converted from Gemini `usageMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleUsage.cs#L14)

## Constructors

<a id="Vercel_AI_Google_GoogleTokenUsage__ctor_"></a>
<a id="Vercel_AI_Google_GoogleTokenUsage__ctor_System_Double_System_Double_System_Double_System_Double_System_Double_System_Double_System_Nullable_System_Text_Json_JsonElement__"></a>

### GoogleTokenUsage(double, double, double, double, double, double, JsonElement?)


```csharp
public GoogleTokenUsage(double inputTotal, double noCache, double cacheRead, double outputTotal, double text, double reasoning, JsonElement? raw)
```


Creates converted usage. [CacheWrite](#Vercel_AI_Google_GoogleTokenUsage_CacheWrite) stays null because Gemini does not report cache writes.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `inputTotal` | [double](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `noCache` | [double](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `cacheRead` | [double](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `outputTotal` | [double](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `text` | [double](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `reasoning` | [double](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `raw` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleUsage.cs#L17)

## Properties

<a id="Vercel_AI_Google_GoogleTokenUsage_CacheRead_"></a>
<a id="Vercel_AI_Google_GoogleTokenUsage_CacheRead"></a>

### CacheRead


```csharp
public double CacheRead { get; }
```


Cached content tokens.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleUsage.cs#L43)

<a id="Vercel_AI_Google_GoogleTokenUsage_CacheWrite_"></a>
<a id="Vercel_AI_Google_GoogleTokenUsage_CacheWrite"></a>

### CacheWrite


```csharp
public double? CacheWrite { get; }
```


Always null. Gemini does not report cache writes.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleUsage.cs#L46)

<a id="Vercel_AI_Google_GoogleTokenUsage_InputTotal_"></a>
<a id="Vercel_AI_Google_GoogleTokenUsage_InputTotal"></a>

### InputTotal


```csharp
public double InputTotal { get; }
```


Prompt tokens plus tool-use prompt tokens.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleUsage.cs#L37)

<a id="Vercel_AI_Google_GoogleTokenUsage_NoCache_"></a>
<a id="Vercel_AI_Google_GoogleTokenUsage_NoCache"></a>

### NoCache


```csharp
public double NoCache { get; }
```


Input tokens that were not served from cache.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleUsage.cs#L40)

<a id="Vercel_AI_Google_GoogleTokenUsage_OutputTotal_"></a>
<a id="Vercel_AI_Google_GoogleTokenUsage_OutputTotal"></a>

### OutputTotal


```csharp
public double OutputTotal { get; }
```


Candidate tokens plus thought tokens.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleUsage.cs#L52)

<a id="Vercel_AI_Google_GoogleTokenUsage_Raw_"></a>
<a id="Vercel_AI_Google_GoogleTokenUsage_Raw"></a>

### Raw


```csharp
public JsonElement? Raw { get; }
```


The original usage object.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleUsage.cs#L61)

<a id="Vercel_AI_Google_GoogleTokenUsage_Reasoning_"></a>
<a id="Vercel_AI_Google_GoogleTokenUsage_Reasoning"></a>

### Reasoning


```csharp
public double Reasoning { get; }
```


Thought tokens.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleUsage.cs#L58)

<a id="Vercel_AI_Google_GoogleTokenUsage_Text_"></a>
<a id="Vercel_AI_Google_GoogleTokenUsage_Text"></a>

### Text


```csharp
public double Text { get; }
```


Candidate tokens.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleUsage.cs#L55)

## Methods

<a id="Vercel_AI_Google_GoogleTokenUsage_ToLanguageModelUsage_"></a>
<a id="Vercel_AI_Google_GoogleTokenUsage_ToLanguageModelUsage"></a>

### ToLanguageModelUsage()


```csharp
public LanguageModelUsage ToLanguageModelUsage()
```


Maps onto the shared usage type. Cache writes stay unset.

**Returns:** [LanguageModelUsage](/api/Vercel.AI.Provider/LanguageModelUsage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleUsage.cs#L64)
