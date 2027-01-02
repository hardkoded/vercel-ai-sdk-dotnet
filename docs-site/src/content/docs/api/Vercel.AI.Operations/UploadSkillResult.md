---
title: "UploadSkillResult"
description: "Skill upload result. Maps to SkillsV4UploadSkillResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "UploadSkillResult"
  hidden: true
---

<a id="Vercel_AI_Operations_UploadSkillResult"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class UploadSkillResult
```


Skill upload result. Maps to `SkillsV4UploadSkillResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L462)

## Constructors

<a id="Vercel_AI_Operations_UploadSkillResult__ctor_"></a>
<a id="Vercel_AI_Operations_UploadSkillResult__ctor_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_String_System_String_System_String_System_String_System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_Vercel_AI_Operations_OperationWarning__"></a>

### `UploadSkillResult(IReadOnlyDictionary<string, string>, string?, string?, string?, string?, JsonElement?, IReadOnlyList<OperationWarning>?)`


```csharp
public UploadSkillResult(IReadOnlyDictionary<string, string> providerReference, string? displayTitle = null, string? name = null, string? description = null, string? latestVersion = null, JsonElement? providerMetadata = null, IReadOnlyList<OperationWarning>? warnings = null)
```


Creates a skill result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerReference` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `displayTitle` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `latestVersion` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `warnings` | [IReadOnlyList&lt;OperationWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L465)

## Properties

<a id="Vercel_AI_Operations_UploadSkillResult_Description_"></a>
<a id="Vercel_AI_Operations_UploadSkillResult_Description"></a>

### Description


```csharp
public string? Description { get; }
```


Description of what the skill does.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L495)

<a id="Vercel_AI_Operations_UploadSkillResult_DisplayTitle_"></a>
<a id="Vercel_AI_Operations_UploadSkillResult_DisplayTitle"></a>

### DisplayTitle


```csharp
public string? DisplayTitle { get; }
```


Human-readable title of the uploaded skill.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L489)

<a id="Vercel_AI_Operations_UploadSkillResult_LatestVersion_"></a>
<a id="Vercel_AI_Operations_UploadSkillResult_LatestVersion"></a>

### LatestVersion


```csharp
public string? LatestVersion { get; }
```


Latest version identifier of the skill.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L498)

<a id="Vercel_AI_Operations_UploadSkillResult_Name_"></a>
<a id="Vercel_AI_Operations_UploadSkillResult_Name"></a>

### Name


```csharp
public string? Name { get; }
```


Name of the uploaded skill.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L492)

<a id="Vercel_AI_Operations_UploadSkillResult_ProviderMetadata_"></a>
<a id="Vercel_AI_Operations_UploadSkillResult_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider-specific metadata.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L501)

<a id="Vercel_AI_Operations_UploadSkillResult_ProviderReference_"></a>
<a id="Vercel_AI_Operations_UploadSkillResult_ProviderReference"></a>

### ProviderReference


```csharp
public IReadOnlyDictionary<string, string> ProviderReference { get; }
```


Map from provider name to that provider's skill id.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L486)

<a id="Vercel_AI_Operations_UploadSkillResult_Warnings_"></a>
<a id="Vercel_AI_Operations_UploadSkillResult_Warnings"></a>

### Warnings


```csharp
public IReadOnlyList<OperationWarning> Warnings { get; }
```


Warnings of the call, such as unsupported settings.

**Value:** [IReadOnlyList&lt;OperationWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L504)
