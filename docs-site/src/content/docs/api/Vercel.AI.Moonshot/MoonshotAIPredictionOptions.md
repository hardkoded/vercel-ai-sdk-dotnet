---
title: "MoonshotAIPredictionOptions"
description: "Static predicted content. Sent as { type: \"content\", content }. Set Content or ContentParts."
editUrl: false
prev: false
next: false
sidebar:
  label: "MoonshotAIPredictionOptions"
  hidden: true
---

<a id="Vercel_AI_Moonshot_MoonshotAIPredictionOptions"></a>

Namespace: [Vercel.AI.Moonshot](/api/Vercel.AI.Moonshot/)


```csharp
public sealed class MoonshotAIPredictionOptions
```


Static predicted content. Sent as `{ type: "content", content }`. Set [Content](#Vercel_AI_Moonshot_MoonshotAIPredictionOptions_Content) or
[ContentParts](#Vercel_AI_Moonshot_MoonshotAIPredictionOptions_ContentParts).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L155)

## Properties

<a id="Vercel_AI_Moonshot_MoonshotAIPredictionOptions_Content_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAIPredictionOptions_Content"></a>

### Content


```csharp
public string? Content { get; set; }
```


The predicted content as one string.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L158)

<a id="Vercel_AI_Moonshot_MoonshotAIPredictionOptions_ContentParts_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAIPredictionOptions_ContentParts"></a>

### ContentParts


```csharp
public IReadOnlyList<string>? ContentParts { get; set; }
```


The predicted content as text parts. Used when [Content](#Vercel_AI_Moonshot_MoonshotAIPredictionOptions_Content) is not set.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L161)
