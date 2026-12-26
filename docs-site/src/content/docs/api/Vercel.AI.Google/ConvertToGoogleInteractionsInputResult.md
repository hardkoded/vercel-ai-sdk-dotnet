---
title: "ConvertToGoogleInteractionsInputResult"
description: "The result of Convert(IReadOnlyList<ModelMessage>, string, bool?, string, IReadOnlyList<LanguageModelTool>). Maps to ConvertToGoogleInteractionsInputResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "ConvertToGoogleInteractionsInputResult"
  hidden: true
---

<a id="Vercel_AI_Google_ConvertToGoogleInteractionsInputResult"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class ConvertToGoogleInteractionsInputResult
```


The result of [Convert(IReadOnlyList&lt;ModelMessage&gt;, string, bool?, string, IReadOnlyList&lt;LanguageModelTool&gt;)](/api/Vercel.AI.Google/GoogleInteractionsInput/#Vercel_AI_Google_GoogleInteractionsInput_Convert_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ModelMessage__System_String_System_Nullable_System_Boolean__System_String_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_LanguageModelTool__). Maps to `ConvertToGoogleInteractionsInputResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractions.cs#L41)

## Constructors

<a id="Vercel_AI_Google_ConvertToGoogleInteractionsInputResult__ctor_"></a>
<a id="Vercel_AI_Google_ConvertToGoogleInteractionsInputResult__ctor_System_Text_Json_Nodes_JsonArray_System_String_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_CallWarning__"></a>

### `ConvertToGoogleInteractionsInputResult(JsonArray, string?, IReadOnlyList<CallWarning>)`


```csharp
public ConvertToGoogleInteractionsInputResult(JsonArray input, string? systemInstruction, IReadOnlyList<CallWarning> warnings)
```


Creates a result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `input` | [JsonArray](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonarray) |  |
| `systemInstruction` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `warnings` | [IReadOnlyList&lt;CallWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractions.cs#L44)

## Properties

<a id="Vercel_AI_Google_ConvertToGoogleInteractionsInputResult_Input_"></a>
<a id="Vercel_AI_Google_ConvertToGoogleInteractionsInputResult_Input"></a>

### Input


```csharp
public JsonArray Input { get; }
```


The `input` steps.

**Value:** [JsonArray](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonarray)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractions.cs#L56)

<a id="Vercel_AI_Google_ConvertToGoogleInteractionsInputResult_SystemInstruction_"></a>
<a id="Vercel_AI_Google_ConvertToGoogleInteractionsInputResult_SystemInstruction"></a>

### SystemInstruction


```csharp
public string? SystemInstruction { get; }
```


System messages joined with a blank line, or null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractions.cs#L59)

<a id="Vercel_AI_Google_ConvertToGoogleInteractionsInputResult_Warnings_"></a>
<a id="Vercel_AI_Google_ConvertToGoogleInteractionsInputResult_Warnings"></a>

### Warnings


```csharp
public IReadOnlyList<CallWarning> Warnings { get; }
```


Warnings produced while converting.

**Value:** [IReadOnlyList&lt;CallWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractions.cs#L62)
