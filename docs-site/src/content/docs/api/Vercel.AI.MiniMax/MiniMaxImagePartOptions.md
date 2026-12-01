---
title: "MiniMaxImagePartOptions"
description: "Provider options of an image file part for M3.1 and later models. Maps to MiniMaxImagePartOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "MiniMaxImagePartOptions"
  hidden: true
---

<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions"></a>

Namespace: [Vercel.AI.MiniMax](/api/Vercel.AI.MiniMax/)


```csharp
public sealed class MiniMaxImagePartOptions
```


Provider options of an image file part for M3.1 and later models. Maps to `MiniMaxImagePartOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L104)

## Properties

<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions_Detail_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions_Detail"></a>

### Detail


```csharp
public string? Detail { get; set; }
```


Image processing detail: `low`, `default`, or `high`. Omit to use the server default.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L111)

<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions_MiniMaxImageDetails_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions_MiniMaxImageDetails"></a>

### MiniMaxImageDetails


```csharp
public static IReadOnlyList<string> MiniMaxImageDetails { get; }
```


Details accepted by [Detail](#Vercel_AI_MiniMax_MiniMaxImagePartOptions_Detail).

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L107)

## Methods

<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them as provider options under `minimax`.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has the wrong value. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L115)
