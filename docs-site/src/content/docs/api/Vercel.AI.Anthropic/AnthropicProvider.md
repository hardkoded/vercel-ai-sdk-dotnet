---
title: "AnthropicProvider"
description: "Anthropic provider: the Messages, Files and Skills APIs."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicProvider"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicProvider"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public class AnthropicProvider : AnthropicMessagesProvider, IFileStoreProvider, ISkillStoreProvider, IBatchProvider, IDecisionProvider, IExtractionProvider
```


Anthropic provider: the Messages, Files and Skills APIs.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/) → [AnthropicMessagesProvider](/api/Vercel.AI.Anthropic/AnthropicMessagesProvider/)

**Implements:** [IFileStoreProvider](/api/Vercel.AI.Operations/IFileStoreProvider/), [ISkillStoreProvider](/api/Vercel.AI.Operations/ISkillStoreProvider/), [IBatchProvider](/api/Vercel.AI.Operations/IBatchProvider/), [IDecisionProvider](/api/Vercel.AI.Operations/IDecisionProvider/), [IExtractionProvider](/api/Vercel.AI.Operations/IExtractionProvider/)

**Derived:** [AnthropicAwsProvider](/api/Vercel.AI.Anthropic/AnthropicAwsProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L1089)

## Constructors

<a id="Vercel_AI_Anthropic_AnthropicProvider__ctor_"></a>
<a id="Vercel_AI_Anthropic_AnthropicProvider__ctor_System_Net_Http_HttpClient_Vercel_AI_Anthropic_AnthropicOptions_"></a>

### AnthropicProvider(HttpClient, AnthropicOptions?)


```csharp
public AnthropicProvider(HttpClient httpClient, AnthropicOptions? options = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |
| `options` | [AnthropicOptions](/api/Vercel.AI.Anthropic/AnthropicOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L1092)

## Methods

<a id="Vercel_AI_Anthropic_AnthropicProvider_Create_"></a>
<a id="Vercel_AI_Anthropic_AnthropicProvider_Create_Vercel_AI_Anthropic_AnthropicOptions_System_Net_Http_HttpMessageHandler_"></a>

### Create(AnthropicOptions?, HttpMessageHandler?)


```csharp
public static AnthropicProvider Create(AnthropicOptions? options = null, HttpMessageHandler? handler = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [AnthropicOptions](/api/Vercel.AI.Anthropic/AnthropicOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [AnthropicProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L1096)

<a id="Vercel_AI_Anthropic_AnthropicProvider_FileStore_"></a>
<a id="Vercel_AI_Anthropic_AnthropicProvider_FileStore"></a>

### FileStore()


```csharp
public override IFileStore? FileStore()
```


Returns a file store, or &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt; when the provider has none (upstream's optional `files`).

**Returns:** [IFileStore](/api/Vercel.AI.Operations/IFileStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L1125)

<a id="Vercel_AI_Anthropic_AnthropicProvider_Files_"></a>
<a id="Vercel_AI_Anthropic_AnthropicProvider_Files"></a>

### Files()


```csharp
public AnthropicFiles Files()
```


Files API client.

**Returns:** [AnthropicFiles](/api/Vercel.AI.Anthropic/AnthropicFiles/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L1108)

<a id="Vercel_AI_Anthropic_AnthropicProvider_SkillStore_"></a>
<a id="Vercel_AI_Anthropic_AnthropicProvider_SkillStore"></a>

### SkillStore()


```csharp
public override ISkillStore? SkillStore()
```


Returns a skill store, or &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt; when the provider has none (upstream's optional `skills`).

**Returns:** [ISkillStore](/api/Vercel.AI.Operations/ISkillStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L1131)

<a id="Vercel_AI_Anthropic_AnthropicProvider_Skills_"></a>
<a id="Vercel_AI_Anthropic_AnthropicProvider_Skills"></a>

### Skills()


```csharp
public AnthropicSkills Skills()
```


Skills API client.

**Returns:** [AnthropicSkills](/api/Vercel.AI.Anthropic/AnthropicSkills/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L1114)
