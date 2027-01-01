---
title: "AnthropicSkills"
description: "Anthropic Skills API."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicSkills"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicSkills"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicSkills : ISkillStore
```


Anthropic Skills API.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ISkillStore](/api/Vercel.AI.Operations/ISkillStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicSkills.cs#L15)

## Constructors

<a id="Vercel_AI_Anthropic_AnthropicSkills__ctor_"></a>
<a id="Vercel_AI_Anthropic_AnthropicSkills__ctor_Vercel_AI_ProviderUtils_ProviderHttp_System_Func_System_String__System_Func_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String___System_String_"></a>

### `AnthropicSkills(ProviderHttp, Func<string>, Func<IReadOnlyDictionary<string, string?>>, string)`


```csharp
public AnthropicSkills(ProviderHttp http, Func<string> baseUrl, Func<IReadOnlyDictionary<string, string?>> headers, string provider)
```


Creates a skills client.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `http` | [ProviderHttp](/api/Vercel.AI.ProviderUtils/ProviderHttp/) |  |
| `baseUrl` | [Func&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |
| `headers` | [Func&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicSkills.cs#L22)

<a id="Vercel_AI_Anthropic_AnthropicSkills__ctor_Vercel_AI_ProviderUtils_ProviderHttp_System_Func_System_String__System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String____System_String_"></a>

### `AnthropicSkills(ProviderHttp, Func<string>, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>>, string)`


```csharp
public AnthropicSkills(ProviderHttp http, Func<string> baseUrl, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers, string provider)
```


Creates a skills client whose provider headers resolve asynchronously on every call.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `http` | [ProviderHttp](/api/Vercel.AI.ProviderUtils/ProviderHttp/) |  |
| `baseUrl` | [Func&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |
| `headers` | [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicSkills.cs#L31)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicSkills_Provider_"></a>
<a id="Vercel_AI_Anthropic_AnthropicSkills_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicSkills.cs#L48)

<a id="Vercel_AI_Anthropic_AnthropicSkills_SpecificationVersion_"></a>
<a id="Vercel_AI_Anthropic_AnthropicSkills_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicSkills.cs#L45)

## Methods

<a id="Vercel_AI_Anthropic_AnthropicSkills_UploadSkillAsync_"></a>
<a id="Vercel_AI_Anthropic_AnthropicSkills_UploadSkillAsync_Vercel_AI_Operations_UploadSkillCall_System_Threading_CancellationToken_"></a>

### UploadSkillAsync(UploadSkillCall, CancellationToken)


```csharp
public Task<UploadSkillResult> UploadSkillAsync(UploadSkillCall call, CancellationToken cancellationToken)
```


Uploads skill files, then reads the metadata of the latest version when the response names one.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [UploadSkillCall](/api/Vercel.AI.Operations/UploadSkillCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;UploadSkillResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicSkills.cs#L63)
