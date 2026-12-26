---
title: "AzureImageModelOptions"
description: "Azure image options. Assign it to ProviderOptions as it is. Maps to AzureImageModelOptions and azureImageModelOptions in azure-image-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "AzureImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Azure_AzureImageModelOptions"></a>

Namespace: [Vercel.AI.Azure](/api/Vercel.AI.Azure/)


```csharp
public sealed class AzureImageModelOptions : AzureImageModelMaiOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Azure image options. Assign it to `ProviderOptions` as it is. Maps to `AzureImageModelOptions` and
`azureImageModelOptions` in `azure-image-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/) → [AzureImageModelMaiOptions](/api/Vercel.AI.Azure/AzureImageModelMaiOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureImageModelOptions.cs#L17)

## Properties

<a id="Vercel_AI_Azure_AzureImageModelOptions_Api_"></a>
<a id="Vercel_AI_Azure_AzureImageModelOptions_Api"></a>

### Api


```csharp
public AzureImageApi? Api { get; set; }
```


API to use. Defaults to MAI for MAI-Image models, OpenAI otherwise.

**Value:** `AzureImageApi?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureImageModelOptions.cs#L20)

## Methods

<a id="Vercel_AI_Azure_AzureImageModelOptions_IsMAIImageModel_"></a>
<a id="Vercel_AI_Azure_AzureImageModelOptions_IsMAIImageModel_System_String_"></a>

### IsMAIImageModel(string)


```csharp
public static bool IsMAIImageModel(string modelId)
```


True when `modelId` is a MAI-Image model. Maps to `isMAIImageModel`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureImageModelOptions.cs#L43)

<a id="Vercel_AI_Azure_AzureImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Azure_AzureImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public override IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `azure` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureImageModelOptions.cs#L23)
