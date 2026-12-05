---
title: "AzureTranscriptionProviderMetadata"
description: "Typed view of providerMetadata.azure of a transcription result: speaker IDs, locales and word timing. Maps to AzureTranscriptionProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "AzureTranscriptionProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_Azure_AzureTranscriptionProviderMetadata"></a>

Namespace: [Vercel.AI.Azure](/api/Vercel.AI.Azure/)


```csharp
public sealed class AzureTranscriptionProviderMetadata
```


Typed view of `providerMetadata.azure` of a transcription result: speaker IDs, locales and word timing. Maps to
`AzureTranscriptionProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L58)

## Properties

<a id="Vercel_AI_Azure_AzureTranscriptionProviderMetadata_Azure_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionProviderMetadata_Azure"></a>

### Azure


```csharp
public AzureTranscriptionProviderMetadataAzure Azure { get; set; }
```


The `azure` metadata.

**Value:** [AzureTranscriptionProviderMetadataAzure](/api/Vercel.AI.Azure/AzureTranscriptionProviderMetadataAzure/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L61)

## Methods

<a id="Vercel_AI_Azure_AzureTranscriptionProviderMetadata_FromProviderMetadata_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionProviderMetadata_FromProviderMetadata_System_Nullable_System_Text_Json_JsonElement__"></a>

### FromProviderMetadata(JsonElement?)


```csharp
public static AzureTranscriptionProviderMetadata? FromProviderMetadata(JsonElement? providerMetadata)
```


Reads the typed metadata from a result's provider metadata, for example `TranscribeResult.ProviderMetadata`.
Returns null when there is no `azure.phrases` entry. .NET-only.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [AzureTranscriptionProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L67)
