---
title: "LanguageModelUsage"
description: "Token counts for a model call."
editUrl: false
prev: false
next: false
sidebar:
  label: "LanguageModelUsage"
  hidden: true
---

<a id="Vercel_AI_Provider_LanguageModelUsage"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public sealed class LanguageModelUsage
```


Token counts for a model call.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L41)

## Constructors

<a id="Vercel_AI_Provider_LanguageModelUsage__ctor_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage__ctor_System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Double__System_Nullable_System_Double__"></a>

### LanguageModelUsage(double?, double?, double?, double?, double?, double?, JsonElement?, double?, double?)


```csharp
public LanguageModelUsage(double? inputTokens, double? outputTokens, double? totalTokens, double? cacheReadTokens = null, double? cacheWriteTokens = null, double? reasoningTokens = null, JsonElement? raw = null, double? noCacheInputTokens = null, double? textTokens = null)
```


Creates usage counts.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `inputTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `outputTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `totalTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `cacheReadTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `cacheWriteTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `reasoningTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `raw` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `noCacheInputTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `textTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L44)

## Properties

<a id="Vercel_AI_Provider_LanguageModelUsage_CacheReadTokens_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage_CacheReadTokens"></a>

### CacheReadTokens


```csharp
public double? CacheReadTokens { get; }
```


Input tokens read from cache, when the provider reports them.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L79)

<a id="Vercel_AI_Provider_LanguageModelUsage_CacheWriteTokens_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage_CacheWriteTokens"></a>

### CacheWriteTokens


```csharp
public double? CacheWriteTokens { get; }
```


Input tokens written to cache, when the provider reports them.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L82)

<a id="Vercel_AI_Provider_LanguageModelUsage_Empty_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage_Empty"></a>

### Empty


```csharp
public static LanguageModelUsage Empty { get; }
```


Zero usage.

**Value:** [LanguageModelUsage](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L115)

<a id="Vercel_AI_Provider_LanguageModelUsage_InputTokens_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage_InputTokens"></a>

### InputTokens


```csharp
public double? InputTokens { get; }
```


Prompt tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L70)

<a id="Vercel_AI_Provider_LanguageModelUsage_NoCacheInputTokens_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage_NoCacheInputTokens"></a>

### NoCacheInputTokens


```csharp
public double? NoCacheInputTokens { get; }
```


Input tokens that were not served from cache, when the provider reports them.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L91)

<a id="Vercel_AI_Provider_LanguageModelUsage_Null_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage_Null"></a>

### Null


```csharp
public static LanguageModelUsage Null { get; }
```


Usage with every count and [Raw](#Vercel_AI_Provider_LanguageModelUsage_Raw) unset. It is the start value for adding steps.

**Value:** [LanguageModelUsage](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L118)

<a id="Vercel_AI_Provider_LanguageModelUsage_OutputTokens_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage_OutputTokens"></a>

### OutputTokens


```csharp
public double? OutputTokens { get; }
```


Generated tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L73)

<a id="Vercel_AI_Provider_LanguageModelUsage_Raw_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage_Raw"></a>

### Raw


```csharp
public JsonElement? Raw { get; }
```


Provider usage object, unchanged.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L88)

<a id="Vercel_AI_Provider_LanguageModelUsage_ReasoningTokens_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage_ReasoningTokens"></a>

### ReasoningTokens


```csharp
public double? ReasoningTokens { get; }
```


Output tokens spent on reasoning, when the provider reports them.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L85)

<a id="Vercel_AI_Provider_LanguageModelUsage_TextTokens_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage_TextTokens"></a>

### TextTokens


```csharp
public double? TextTokens { get; }
```


Output tokens that were not reasoning tokens, when the provider reports them.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L94)

<a id="Vercel_AI_Provider_LanguageModelUsage_TotalTokens_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage_TotalTokens"></a>

### TotalTokens


```csharp
public double? TotalTokens { get; }
```


Input plus output tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L76)

## Methods

<a id="Vercel_AI_Provider_LanguageModelUsage_Add_"></a>
<a id="Vercel_AI_Provider_LanguageModelUsage_Add_Vercel_AI_Provider_LanguageModelUsage_Vercel_AI_Provider_LanguageModelUsage_"></a>

### Add(LanguageModelUsage, LanguageModelUsage)


```csharp
public static LanguageModelUsage Add(LanguageModelUsage left, LanguageModelUsage right)
```


Adds two usage values. [Raw](#Vercel_AI_Provider_LanguageModelUsage_Raw) survives only when one side is [Null](#Vercel_AI_Provider_LanguageModelUsage_Null).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `left` | [LanguageModelUsage](./) |  |
| `right` | [LanguageModelUsage](./) |  |

**Returns:** [LanguageModelUsage](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L97)
