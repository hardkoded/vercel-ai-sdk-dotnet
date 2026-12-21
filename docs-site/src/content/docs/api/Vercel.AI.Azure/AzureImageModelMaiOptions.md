---
title: "AzureImageModelMaiOptions"
description: "MAI image options. Assign it to ProviderOptions as it is. Maps to AzureImageModelMaiOptions and azureMaiImageModelOptionsShape in azure-mai-image-model-optio..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AzureImageModelMaiOptions"
  hidden: true
---

<a id="Vercel_AI_Azure_AzureImageModelMaiOptions"></a>

Namespace: [Vercel.AI.Azure](/api/Vercel.AI.Azure/)


```csharp
public class AzureImageModelMaiOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


MAI image options. Assign it to `ProviderOptions` as it is. Maps to `AzureImageModelMaiOptions` and
`azureMaiImageModelOptionsShape` in `azure-mai-image-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

**Derived:** [AzureImageModelOptions](/api/Vercel.AI.Azure/AzureImageModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureMaiImageModelOptions.cs#L39)

## Properties

<a id="Vercel_AI_Azure_AzureImageModelMaiOptions_AutoAspectRatio_"></a>
<a id="Vercel_AI_Azure_AzureImageModelMaiOptions_AutoAspectRatio"></a>

### AutoAspectRatio


```csharp
public bool? AutoAspectRatio { get; set; }
```


Let the model pick the output aspect ratio from the prompt and any reference images. MAI-Image-2.6 and MAI-Image-2.7 models only.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureMaiImageModelOptions.cs#L47)

<a id="Vercel_AI_Azure_AzureImageModelMaiOptions_Background_"></a>
<a id="Vercel_AI_Azure_AzureImageModelMaiOptions_Background"></a>

### Background


```csharp
public AzureImageBackground? Background { get; set; }
```


Image background: [Transparent](/api/Vercel.AI.Azure/AzureImageBackground/#Vercel_AI_Azure_AzureImageBackground_Transparent) returns a PNG with an alpha channel, the API defaults
to [Opaque](/api/Vercel.AI.Azure/AzureImageBackground/#Vercel_AI_Azure_AzureImageBackground_Opaque). MAI-Image-2.7 models only. The MAI image API does not send
[Auto](/api/Vercel.AI.Azure/AzureImageBackground/#Vercel_AI_Azure_AzureImageBackground_Auto).

**Value:** `AzureImageBackground?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureMaiImageModelOptions.cs#L57)

<a id="Vercel_AI_Azure_AzureImageModelMaiOptions_Entries_"></a>
<a id="Vercel_AI_Azure_AzureImageModelMaiOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureMaiImageModelOptions.cs#L42)

<a id="Vercel_AI_Azure_AzureImageModelMaiOptions_WebGrounding_"></a>
<a id="Vercel_AI_Azure_AzureImageModelMaiOptions_WebGrounding"></a>

### WebGrounding


```csharp
public bool? WebGrounding { get; set; }
```


Ground generation in Bing web search results. MAI-Image-2.6 and MAI-Image-2.7 models only.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureMaiImageModelOptions.cs#L50)

## Methods

<a id="Vercel_AI_Azure_AzureImageModelMaiOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Azure_AzureImageModelMaiOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public virtual IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `azure` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | The background is [Auto](/api/Vercel.AI.Azure/AzureImageBackground/#Vercel_AI_Azure_AzureImageBackground_Auto). |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureMaiImageModelOptions.cs#L61)
